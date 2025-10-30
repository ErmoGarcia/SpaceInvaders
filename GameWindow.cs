using System.Text;
using SDL;
using static SDL.SDL3;
using static SDL.SDL3_image;
using static SDL.SDL3_ttf;

namespace SpaceInvaders 
{
  unsafe public class GameWindow
  {
    public SDL_Window* Window;
    public SDL_Renderer* Renderer;
    public SDL_Texture* SpriteSheet;
    public static readonly int ScreenWidth = 800;
    public static readonly int ScreenHeight = 600;
    public static readonly int ScreenPadding = 10;

    public GameWindow()
    {
      Init();

      Window = SDL_CreateWindow("Space Invaders"u8, ScreenWidth, ScreenHeight, 0);
      if (Window == null)
      {
        Log("Window could not be created! SDL error: %s\n");
      }
      Renderer = SDL_CreateRenderer(Window, (Utf8String)null);
      if (Renderer == null)
      {
        Log("Renderer could not be created! SDL error: %s\n");
      }
      SpriteSheet = IMG_LoadTexture(Renderer, "sprites.png");
      if (SpriteSheet == null)
      {
        Log("Sprite sheet could not be loaded! SDL error: %s\n");
      }
    }

    static void Init()
    {
      const SDL_InitFlags init_flags = SDL_InitFlags.SDL_INIT_VIDEO;
      if (!SDL_InitSubSystem(init_flags))
        throw new InvalidOperationException($"failed to initialise SDL. Error: {SDL_GetError()}");
      TTF_Init();
    }

    public void Close()
    {
      SDL_DestroyWindow(Window);
      SDL_Quit();
      TTF_Quit();
    }

    void Log(string msg)
    {
      byte[] bytes = Encoding.UTF8.GetBytes(msg);
      fixed (byte* ptr = bytes)
        SDL_Log(ptr, __arglist(SDL_GetError()));
    }

    public void Render(SDL_FRect srcRect, SDL_FRect dstRect)
    {
      SDL_RenderTexture(Renderer, SpriteSheet, &srcRect, &dstRect);
    }

    public void Draw(SDL_FRect rect, float r = 255, float g = 255, float b = 255, float a = 1)
    {
      SDL_SetRenderDrawColorFloat(Renderer, r, g, b, a);
      SDL_RenderFillRect(Renderer, &rect);
    }

  }
}