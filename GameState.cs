using SDL;
using static SDL.SDL3;

namespace SpaceInvaders
{
  public class GameState(bool running, bool shooting, int movementDirection)
  {
    public bool Running { get; set; } = running;
    public bool Shooting { get; set; } = shooting;
    public int MovementDirection { get; set; } = movementDirection;

    unsafe public void ProcessInput()
    {
      SDL_PumpEvents();
      SDL_Event newEvent;
      bool readEvents;
      do
      {
        readEvents = SDL_PollEvent(&newEvent);
        if (newEvent.Type == SDL_EventType.SDL_EVENT_QUIT)
        {
          Running = false;
          break;
        }
        if (newEvent.Type == SDL_EventType.SDL_EVENT_KEY_DOWN)
        {
          if (newEvent.key.scancode == SDL_Scancode.SDL_SCANCODE_RIGHT)
            MovementDirection = 1;
          if (newEvent.key.scancode == SDL_Scancode.SDL_SCANCODE_LEFT)
            MovementDirection = -1;
          if (newEvent.key.scancode == SDL_Scancode.SDL_SCANCODE_SPACE)
            Shooting = true;
        }
        if (newEvent.Type == SDL_EventType.SDL_EVENT_KEY_UP)
        {
          if (newEvent.key.scancode == SDL_Scancode.SDL_SCANCODE_RIGHT && MovementDirection == 1)
            MovementDirection = 0;
          if (newEvent.key.scancode == SDL_Scancode.SDL_SCANCODE_LEFT && MovementDirection == -1)
            MovementDirection = 0;
          if (newEvent.key.scancode == SDL_Scancode.SDL_SCANCODE_SPACE)
            Shooting = false;
        }
      } while (readEvents);
    }
  }
}