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
    InvaderCrew invaderCrew = new();

    do
    {
      state.ProcessInput();

      SDL_SetRenderDrawColor(window.Renderer, 0, 0, 0, 255); // Black background
      SDL_RenderClear(window.Renderer);

      if (state.GameOver || state.CheckGameOver(invaderCrew))
      {
        TitleScreens.RenderGameOver(window);
        SDL_RenderPresent(window.Renderer);
        continue;
      }

      spaceship.MovementDirection = state.MovementDirection;
      spaceship.Render(window);

      if (bullet == null && state.Shooting)
        bullet = spaceship.Shoot();

      if (bullet != null)
      {
        bullet.Render(window);
        if (invaderCrew.CheckCollision(bullet))
          bullet = null;
      }

      if (bullet?.Position.y < 0)
        bullet = null;

      invaderCrew.Render(window);

      SDL_RenderPresent(window.Renderer);
    } while (state.Running);

    window.Close();
  }
}
