using SDL;
using static SDL.SDL3;

namespace SpaceInvaders
{
  public interface GameObject
  {
    public void Render(GameWindow window);
  }

  public class Invader(SDL_FRect position) : GameObject
  {
    public SDL_FRect Position = position;

    public void Render(GameWindow window)
    {
      window.Render(SpritesManager.GetInvaderSprite(), Position);
    }
  }

  public class Spaceship(SDL_FRect position) : GameObject
  {
    public SDL_FRect Position = position;
    public int MovementDirection { get; set; } = 0;
    private readonly float MovementSpeed = 0.06F;
    private readonly ulong ReloadTime = 500;
    private ulong LastShot = 0;

    public bool IsReloading() => SDL_GetTicks() - LastShot < ReloadTime;

    public void Render(GameWindow window)
    {
      Position.x += MovementDirection * MovementSpeed;
      Position.x = Math.Min(Position.x, GameWindow.ScreenWidth - GameWindow.ScreenPadding - Position.w);
      Position.x = Math.Max(Position.x, GameWindow.ScreenPadding);
      window.Render(SpritesManager.GetSpaceshiptSprite(), Position);
    }

    public Bullet Shoot()
    {
      LastShot = SDL_GetTicks();
      float bulletPostionX = Position.x + Position.w / 2;
      float bulletPostionY = GameWindow.ScreenHeight - (GameWindow.ScreenPadding + Position.h);
      return GameObjectFactory.CreateBullet(bulletPostionX, bulletPostionY);
    }
  }

  public class Bullet(SDL_FRect position) : GameObject
  {
    public SDL_FRect Position = position;
    private readonly float MovementSpeed = 0.1F;
    
    public void Render(GameWindow window)
    {
      Position.y -= MovementSpeed;
      window.Draw(Position);
    }
  }

  public class GameObjectFactory
  {
    private static readonly int invaderScaleFactor = 4;
    private static readonly int invaderGap = 32;
    private static readonly int invaderPadding = 30;

    private static readonly int invaderWidth = SpritesManager.InvaderSpriteWidth * invaderScaleFactor;
    private static readonly int invaderHeight = SpritesManager.InvaderSpriteHeight * invaderScaleFactor;

    private static readonly int spaceshipScaleFactor = 5;
    private static readonly int spaceshipWidth = SpritesManager.SpaceshipSpriteWidth * spaceshipScaleFactor;
    private static readonly int spaceshipHeight = SpritesManager.SpaceshipSpriteHeight * spaceshipScaleFactor;

    private static readonly int bulletWidth = 5;
    private static readonly int bulletHeight = 10;

    public static Invader CreateInvader(int xOffset, int yOffset)
    {
      var position = new SDL_FRect
      {
        x = invaderPadding + xOffset * (invaderGap + invaderWidth),
        y = invaderPadding + yOffset * (invaderGap + invaderHeight),
        w = invaderWidth,
        h = invaderHeight
      };
      return new Invader(position);
    }
    public static Spaceship CreateSpaceship()
    {
      var position = new SDL_FRect
      {
        x = GameWindow.ScreenWidth / 2 - spaceshipWidth / 2,
        y = GameWindow.ScreenHeight - GameWindow.ScreenPadding - spaceshipHeight,
        w = spaceshipWidth,
        h = spaceshipHeight
      };
      return new Spaceship(position);
    }

    public static Bullet CreateBullet(float x, float y)
    {
      SDL_FRect position = new()
      {
        x = x,
        y = y,
        w = bulletWidth,
        h = bulletHeight
      };
      return new Bullet(position);
    }

  }
}