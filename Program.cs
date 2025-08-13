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

    var state = new GameState(true, false, 0);

    var window = new GameWindow();

    Spaceship spaceship = GameObjectFactory.CreateSpaceship();

    Bullet? bullet = null;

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
      state.ProcessInput();

      SDL_SetRenderDrawColor(window.Renderer, 0, 0, 0, 255); // Black background
      SDL_RenderClear(window.Renderer);

      spaceship.MovementDirection = state.MovementDirection;
      spaceship.Render(window);

      if (bullet == null && state.Shooting)
        bullet = spaceship.Shoot();

      if (bullet != null)
        bullet.Render(window);

      if (bullet?.Position.y < 0)
        bullet = null;

      foreach (var invader in invaders)
          invader.Render(window);

      SDL_RenderPresent(window.Renderer);
    } while (state.Running);

    window.Close();
  }
}
