# Profiler finding

I ran the Profiler in Play mode and checked what my own scripts were doing.

The timer was the problem. It made a new string 5 times a second, 72 B each time. But the clock on screen only changes once a second. So most of those strings were wasted.

The fix is small. `HudView.ShowTime` now checks the second first. Same second, it does nothing.

I recorded again, about 1,100 frames both times. Timer allocations went from 45 (3,240 B) to 10 (720 B).

It's not a big saving. The scene was already running well within budget. This was in the Editor, I haven't profiled a build.

Before:

![before](profiler-before.png)

After:

![after](profiler-after.png)
