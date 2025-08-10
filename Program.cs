using System.Text;
using SDL;
using SpaceInvaders;
using static SDL.SDL3;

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

    var window = new GameWindow();

    Spaceship spaceship = GameObjectFactory.CreateSpaceship();

    var bullets = new List<Bullet>();

    var invadersPerRow = 10;
    var invaderRows = 4;
    Invader[] invaders = new Invader[invaderRows * invadersPerRow];
    for (int i = 0; i < invadersPerRow; i++)
    {
      for (int j = 0; j < invaderRows; j++)
      {
        invaders[i * invaderRows + j] = GameObjectFactory.CreateInvader(i, j);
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
              spaceship.MovementDirection = 1;
            if (events[i].key.scancode == SDL_Scancode.SDL_SCANCODE_LEFT)
              spaceship.MovementDirection = -1;
            if (events[i].key.scancode == SDL_Scancode.SDL_SCANCODE_SPACE)
              if (!spaceship.IsReloading())
                bullets.Add(spaceship.Shoot());
          }
          if (events[i].Type == SDL_EventType.SDL_EVENT_KEY_UP)
            if (events[i].key.scancode == SDL_Scancode.SDL_SCANCODE_RIGHT && spaceship.MovementDirection == 1)
              spaceship.MovementDirection = 0;
            else if (events[i].key.scancode == SDL_Scancode.SDL_SCANCODE_LEFT && spaceship.MovementDirection == -1)
              spaceship.MovementDirection = 0;
        }
      } while (eventsRead == events_per_peep);

      SDL_SetRenderDrawColor(window.Renderer, 0, 0, 0, 255); // Black background
      SDL_RenderClear(window.Renderer);

      spaceship.Render(window);

      foreach (var bullet in bullets)
        bullet.Render(window);

      foreach (var invader in invaders)
        invader.Render(window);

      SDL_RenderPresent(window.Renderer);
    } while (run);

    window.Close();
  }
}
