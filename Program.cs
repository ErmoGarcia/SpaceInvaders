using System.Text;
using SDL;
using SpaceInvaders;
using static SDL.SDL3;
using static SDL.SDL3_image;
unsafe class Program
{
  static void Init()
  {
    const SDL_InitFlags init_flags = SDL_InitFlags.SDL_INIT_VIDEO;
    if (!SDL_InitSubSystem(init_flags))
      throw new InvalidOperationException($"failed to initialise SDL. Error: {SDL_GetError()}");
  }

  static void Close()
  {
    SDL_Quit();
  }

  static void Log(string msg)
  {
    byte[] bytes = Encoding.UTF8.GetBytes(msg);
    fixed (byte* ptr = bytes)
      SDL_Log(ptr, __arglist(SDL_GetError()));
  }

  static void Main(string[] args)
  {
    Init();

    bool run = true;

    var window = new GameWindow(800, 600);
    var objectsFactory = new GameObjectFactory();

    var spaceship = objectsFactory.CreateSpaceship(378, 540, 45, 50);
    spaceship.Movement = 0;

    var invadersPerRow = 10;
    var invaderRows = 4;
    Invader[] invaders = new Invader[invaderRows * invadersPerRow];
    for (int i = 0; i < invadersPerRow; i++)
    {
      for (int j = 0; j < invaderRows; j++)
      {
        invaders[i * invaderRows + j] = objectsFactory.CreateInvader(25 + 78 * i, 30 + 66 * j, 48, 36);
      }
    }

    do
    {
      SDL_PumpEvents();

      int eventsRead;
      int events_per_peep = 64;
      SDL_Event[] events = new SDL_Event[events_per_peep];

      do
      {
        eventsRead = SDL_PeepEvents(events, SDL_EventAction.SDL_GETEVENT, SDL_EventType.SDL_EVENT_FIRST, SDL_EventType.SDL_EVENT_LAST);
        for (int i = 0; i < eventsRead; i++)
        {
          if (events[i].Type == SDL_EventType.SDL_EVENT_QUIT)
            run = false;
          if (events[i].Type == SDL_EventType.SDL_EVENT_KEY_DOWN)
          {
            if (events[i].key.scancode == SDL_Scancode.SDL_SCANCODE_RIGHT)
              spaceship.Movement = 1;
            else if (events[i].key.scancode == SDL_Scancode.SDL_SCANCODE_LEFT)
              spaceship.Movement = -1;
          }
          if (events[i].Type == SDL_EventType.SDL_EVENT_KEY_UP)
            spaceship.Movement = 0;
        }
      } while (eventsRead == events_per_peep);



      SDL_SetRenderDrawColor(window.Renderer, 0, 0, 0, 255); // Black background
      SDL_RenderClear(window.Renderer);

      spaceship.Render(window);
      for (int i = 0; i < invaders.Length; i++)
      {
        invaders[i].Render(window);
      }

      SDL_RenderPresent(window.Renderer);
    } while (run);

    window.Close();
  }
}
