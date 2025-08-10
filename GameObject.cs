using SDL;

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

    public void Render(GameWindow window)
    {
      Position.x += MovementDirection * MovementSpeed;
      Position.x = Math.Min(Position.x, GameWindow.ScreenWidth - GameWindow.ScreenPadding - Position.w);
      Position.x = Math.Max(Position.x, GameWindow.ScreenPadding);
      window.Render(SpritesManager.GetSpaceshiptSprite(), Position);
    }
  }

  public class GameObjectFactory
  {
    public static Invader CreateInvader(int xOffset, int yOffset)
    {
      int scaleFactor = 4;
      int invaderGap = 32;
      int invaderPadding = 30;
      int invaderWidth = SpritesManager.InvaderSpriteWidth * scaleFactor;
      int invaderHeight = SpritesManager.InvaderSpriteHeight * scaleFactor;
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
      int scaleFactor = 5;
      int spaceshipWidth = SpritesManager.SpaceshipSpriteWidth * scaleFactor;
      int spaceshipHeight = SpritesManager.SpaceshipSpriteHeight * scaleFactor;
      var position = new SDL_FRect
      {
        x = GameWindow.ScreenWidth / 2 - spaceshipWidth / 2,
        y = GameWindow.ScreenHeight - GameWindow.ScreenPadding - spaceshipHeight,
        w = spaceshipWidth,
        h = spaceshipHeight
      };
      return new Spaceship(position);
    }
  }
}