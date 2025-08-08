using static SDL.SDL3;

const SDL.SDL_InitFlags init_flags = SDL.SDL_InitFlags.SDL_INIT_VIDEO | SDL.SDL_InitFlags.SDL_INIT_GAMEPAD;
if (!SDL_InitSubSystem(init_flags))
  throw new InvalidOperationException($"failed to initialise SDL. Error: {SDL_GetError()}");

float frame = 0;
bool run = true;

unsafe
{
  var sdlWindowHandle = SDL_CreateWindow("hello"u8, 800, 600, SDL.SDL_WindowFlags.SDL_WINDOW_RESIZABLE | SDL.SDL_WindowFlags.SDL_WINDOW_HIGH_PIXEL_DENSITY);
  var renderer = SDL_CreateRenderer(sdlWindowHandle, (SDL.Utf8String)null);

  do
  {
    SDL_PumpEvents();

    int eventsRead;
    int events_per_peep = 64;
    SDL.SDL_Event[] events = new SDL.SDL_Event[events_per_peep];

    do
    {
      eventsRead = SDL_PeepEvents(events, SDL.SDL_EventAction.SDL_GETEVENT, SDL.SDL_EventType.SDL_EVENT_FIRST, SDL.SDL_EventType.SDL_EVENT_LAST);
      for (int i = 0; i < eventsRead; i++)
        if (events[i].Type == SDL.SDL_EventType.SDL_EVENT_QUIT)
          run = false;
    } while (eventsRead == events_per_peep);

    SDL_SetRenderDrawColorFloat(renderer, SDL_sinf(frame) / 2 + 0.5f, SDL_cosf(frame) / 2 + 0.5f, 0.3f, 1.0f);
    SDL_RenderClear(renderer);
    SDL_RenderPresent(renderer);
    frame += 0.015f;
    Thread.Sleep(10);
  } while (run);
}