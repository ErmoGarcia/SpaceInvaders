using System.Text;
using SDL;
using static SDL.SDL3;
using static SDL.SDL3_image;
unsafe class SpaceInvaders {
  static void Init() {
    const SDL_InitFlags init_flags = SDL_InitFlags.SDL_INIT_VIDEO;
    if (!SDL_InitSubSystem(init_flags))
      throw new InvalidOperationException($"failed to initialise SDL. Error: {SDL_GetError()}");
  }

  static void Close() {
    SDL_Quit();
  }

  static void Log(string msg) {
    byte[] bytes = Encoding.UTF8.GetBytes(msg);
    fixed (byte* ptr = bytes)
      SDL_Log(ptr, __arglist(SDL_GetError()));
  }

  static void Main(string[] args) {
    Init();

    bool run = true;

    int screenWidth = 800;
    int screenHeight = 600;
    var window = SDL_CreateWindow("Space Invaders"u8, screenWidth, screenHeight, 0);
    if (window == null) {
      Log("Window could not be created! SDL error: %s\n");
    }
    var renderer = SDL_CreateRenderer(window, (Utf8String)null);

    var spriteSheet = IMG_LoadTexture(renderer, "sprites.png");
    SDL_FRect squidFrame1 = new SDL_FRect {
      x = 1,
      y = 1,
      w = 11,
      h = 8
    };
    
    SDL_FRect squidFrame2 = new SDL_FRect {
      x = 13,
      y = 1,
      w = 11,
      h = 8
    };
    
    SDL_FRect spaceship = new SDL_FRect {
      x = 1,
      y = 11,
      w = 9,
      h = 10
    };

    do {
      SDL_PumpEvents();

      int eventsRead;
      int events_per_peep = 64;
      SDL_Event[] events = new SDL_Event[events_per_peep];

      do {
        eventsRead = SDL_PeepEvents(events, SDL_EventAction.SDL_GETEVENT, SDL_EventType.SDL_EVENT_FIRST, SDL_EventType.SDL_EVENT_LAST);
        for (int i = 0; i < eventsRead; i++)
          if (events[i].Type == SDL_EventType.SDL_EVENT_QUIT)
            run = false;
      } while (eventsRead == events_per_peep);

      SDL_SetRenderDrawColor(renderer, 0, 0, 0, 255); // Black background
      SDL_RenderClear(renderer);

      for (int i = 0; i < 10; i++) {
        for (int j = 0; j < 4; j++) {
          SDL_FRect destRect = new SDL_FRect {
            x = 25 + 78 * i,
            y = 30 + 66 * j,
            w = 48,
            h = 36
          };
          var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
          if (timestamp % 2 == 0)
            SDL_RenderTexture(renderer, spriteSheet, &squidFrame1, &destRect);
          else SDL_RenderTexture(renderer, spriteSheet, &squidFrame2, &destRect);
        }
      }
      SDL_FRect spaceshipDest = new SDL_FRect {
        x = 378,
        y = 540,
        w = 45,
        h = 50
      };
      SDL_RenderTexture(renderer, spriteSheet, &spaceship, &spaceshipDest);

      SDL_RenderPresent(renderer);
    } while (run);

    SDL_DestroyWindow(window);
    Close();
  }
}

