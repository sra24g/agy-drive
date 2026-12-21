"""Optional Agy Drive session bridge. No changes for normal CS sessions."""
import os
import win32event
from cs.win32.input import (send_inputs, INPUT_MOUSE, InputAbortedError,
    MOUSEEVENTF_LEFTUP, MOUSEEVENTF_RIGHTUP, MOUSEEVENTF_MIDDLEUP)

UP = {MOUSEEVENTF_LEFTUP, MOUSEEVENTF_RIGHTUP, MOUSEEVENTF_MIDDLEUP}

def checked_sender(enabled, dispatch=send_inputs):
    def send(events):
        if paused() and any((e.mi.dwFlags not in UP if e.type == INPUT_MOUSE else not (e.ki.dwFlags & KEYEVENTF_KEYUP)) for e in events):
            raise InputAbortedError("Agy Drive paused by user. Do not retry.")
        if any(e.type == INPUT_MOUSE and e.mi.dwFlags not in UP for e in events) and not enabled():
            raise InputAbortedError("Agy Drive agent mouse is off. Stop mouse actions until enabled.")
        return dispatch(events)
    return send

def connect(config, overlay):
    name = os.environ.get("AGY_DRIVE_EVENT")
    if not name:
        return None
    global pause, busy
    pause = win32event.CreateEvent(None, True, False, name + "_pause")
    busy = win32event.CreateEvent(None, True, False, name + "_busy")
    gate = win32event.OpenEvent(0x100000, False, name)
    ready = win32event.OpenEvent(2, False, name + "_ready")
    if config.mode != "interactive":
        win32event.SetEvent(win32event.CreateEvent(None, True, False, name + "_readonly"))
    else:
        config.require_approval_for_launch = False
    overlay._cursor = None
    win32event.SetEvent(ready)
    return checked_sender(lambda: win32event.WaitForSingleObject(gate, 0) == 0)

from contextlib import contextmanager
from cs.win32.input import KEYEVENTF_KEYUP

pause = busy = None

def paused():
    return pause is not None and win32event.WaitForSingleObject(pause, 0) == 0

@contextmanager
def activity():
    if busy is not None:
        win32event.SetEvent(busy)
    try:
        yield
    finally:
        if busy is not None:
            win32event.ResetEvent(busy)

