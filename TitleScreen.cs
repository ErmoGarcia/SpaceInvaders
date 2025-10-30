using SDL;
using static SDL.SDL3;
using static SDL.SDL3_ttf;

namespace SpaceInvaders
{
  public class TitleScreens
  {
    unsafe public static void RenderGameOver(GameWindow window)
    {
      TTF_Font* Sans = TTF_OpenFont("Sans.ttf", 48);
      if (Sans == null)
        throw new InvalidOperationException($"failed to load font. Error: {SDL_GetError()}");

      SDL_Color White = new(){ r=255, g=255, b=255, a=255 };

      SDL_Surface* surfaceMessage = TTF_RenderText_Solid(Sans, "Game Over", 0, White);
      if (surfaceMessage == null)
        throw new InvalidOperationException($"failed to load text. Error: {SDL_GetError()}");

      SDL_Texture* Message = SDL_CreateTextureFromSurface(window.Renderer, surfaceMessage);
      SDL_DestroySurface(surfaceMessage);

      SDL_FRect Message_rect; //create a rect
      Message_rect.x = GameWindow.ScreenWidth / 4;  //controls the rect's x coordinate 
      Message_rect.y = GameWindow.ScreenHeight / 4; // controls the rect's y coordinte
      Message_rect.w = GameWindow.ScreenWidth / 2; // controls the width of the rect
      Message_rect.h = GameWindow.ScreenHeight / 2; // controls the height of the rect

      if (!SDL_RenderTexture(window.Renderer, Message, null, &Message_rect))
        throw new InvalidOperationException($"failed to render text. Error: {SDL_GetError()}");
    }
  }
}