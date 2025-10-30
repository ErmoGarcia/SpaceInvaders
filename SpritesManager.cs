using SDL;
using static SDL.SDL3;

namespace SpaceInvaders
{
  public class SpritesManager
  {
    public static readonly int InvaderSpriteWidth = 11;
    public static readonly int InvaderSpriteHeight = 8;
    public static readonly int SpaceshipSpriteWidth = 9;
    public static readonly int SpaceshipSpriteHeight = 12;

    private static readonly SDL_FRect InvaderSprite1 = new()
    {
      x = 1,
      y = 1,
      w = InvaderSpriteWidth,
      h = InvaderSpriteHeight
    };
    private static readonly SDL_FRect InvaderSprite2 = new()
    {
      x = 13,
      y = 1,
      w = InvaderSpriteWidth,
      h = InvaderSpriteHeight
    };
    private static readonly SDL_FRect SpaceshipSprite1 = new()
    {
      x = 21,
      y = 11,
      w = SpaceshipSpriteWidth,
      h = SpaceshipSpriteHeight
    };
    private static readonly SDL_FRect SpaceshipSprite2 = new()
    {
      x = 11,
      y = 11,
      w = SpaceshipSpriteWidth,
      h = SpaceshipSpriteHeight
    };
    private static readonly SDL_FRect SpaceshipSprite3 = new()
    {
      x = 1,
      y = 11,
      w = SpaceshipSpriteWidth,
      h = SpaceshipSpriteHeight
    };
    private static readonly ulong invaderAnimationRateMs = 1000;
    private static readonly ulong spaceshipAnimationRateMs = 200;

    public static SDL_FRect GetInvaderSprite()
    {
      var ticks = SDL_GetTicks();
      if (ticks / invaderAnimationRateMs % 2 == 0)
        return InvaderSprite1;
      else return InvaderSprite2;
    }

    public static SDL_FRect GetSpaceshiptSprite()
    {
      var ticks = SDL_GetTicks();
      if (ticks / spaceshipAnimationRateMs % 3 == 0)
        return SpaceshipSprite1;
      else if (ticks / spaceshipAnimationRateMs % 3 == 1)
        return SpaceshipSprite2;
      else return SpaceshipSprite3;
    }
  }
}