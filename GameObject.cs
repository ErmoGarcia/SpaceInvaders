using SDL;

namespace SpaceInvaders
{
  public interface GameObject
  {
    public void Render(GameWindow window);
  }

  public class Invader : GameObject
  {
    public SDL_FRect Position;

    public SDL_FRect Frame1;
    public SDL_FRect Frame2;
    public Invader(SDL_FRect position, SDL_FRect frame1, SDL_FRect frame2)
    {
      Position = position;
      Frame1 = frame1;
      Frame2 = frame2;
    }

    public void Render(GameWindow window)
    {
      var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
      if (timestamp % 2 == 0)
        window.Render(Frame1, Position);
      else window.Render(Frame2, Position);
    }
  }

  public class Spaceship : GameObject
  {
    public SDL_FRect Position;
    public SDL_FRect Source;

    public Spaceship(SDL_FRect position, SDL_FRect frame)
    {
      Position = position;
      Source = frame;
    }

    public void Render(GameWindow window)
    {
      window.Render(Source, Position);
    }
  }

  public class GameObjectFactory
  {
    private static readonly SDL_FRect InvaderFrame1 = new SDL_FRect
    {
      x = 1,
      y = 1,
      w = 11,
      h = 8
    };
    private static readonly SDL_FRect InvaderFrame2 = new SDL_FRect
    {
      x = 13,
      y = 1,
      w = 11,
      h = 8
    };
    private static readonly SDL_FRect SpaceshipFrame = new SDL_FRect
    {
      x = 1,
      y = 11,
      w = 9,
      h = 10
    };
    public Invader CreateInvader(int x, int y, int w, int h)
    {
      var position = new SDL_FRect { x = x, y = y, w = w, h = h };
      return new Invader(position, InvaderFrame1, InvaderFrame2);
    }
    public Spaceship CreateSpaceship(int x, int y, int w, int h)
    {
      var position = new SDL_FRect { x = x, y = y, w = w, h = h };
      return new Spaceship(position, SpaceshipFrame);
    }
  }
}