using SDL;
using static SDL.SDL3;

namespace SpaceInvaders
{
  public interface GameObject
  {
    public void Render(GameWindow window);
  }

  public class Invader : GameObject
  {
    public SDL_FRect Position;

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
    private ulong LastRender;

    public Invader(SDL_FRect position)
    {
      Position = position;
      LastRender = SDL_GetTicks();
    }

    public void Render(GameWindow window)
    {
      var ticks = SDL_GetTicks();
      var interval = ticks - LastRender;
      if (interval / 1000 % 2 == 0)
        window.Render(InvaderFrame1, Position);
      else window.Render(InvaderFrame2, Position);
    }
  }

  public class Spaceship : GameObject
  {
    public SDL_FRect Position;

    private static readonly SDL_FRect SpaceshipFrame1 = new SDL_FRect
    {
      x = 21,
      y = 11,
      w = 9,
      h = 10
    };
    private static readonly SDL_FRect SpaceshipFrame2 = new SDL_FRect
    {
      x = 11,
      y = 11,
      w = 9,
      h = 11
    };
    private static readonly SDL_FRect SpaceshipFrame3 = new SDL_FRect
    {
      x = 1,
      y = 11,
      w = 9,
      h = 12
    };
    private static SDL_FRect SpaceshipFrame = SpaceshipFrame1;
    private ulong LastRender;
    public int Movement = 0;
    private float MovementSpeed = 0.06F;

    public Spaceship(SDL_FRect position)
    {
      Position = position;
      LastRender = SDL_GetTicks();
    }

    public void Render(GameWindow window)
    {
      var ticks = SDL_GetTicks();
      var interval = ticks - LastRender;
      if (interval / 200 % 3 == 0)
        SpaceshipFrame = SpaceshipFrame1;
      else if (interval / 200 % 3 == 1)
        SpaceshipFrame = SpaceshipFrame2;
      else SpaceshipFrame = SpaceshipFrame3;

      Position.w = SpaceshipFrame.w * 5;
      Position.h = SpaceshipFrame.h * 5;
      Position.x += Movement * MovementSpeed;
      Position.x = Math.Min(Position.x, 800 - Position.w - 10);
      Position.x = Math.Max(Position.x, 10);
      window.Render(SpaceshipFrame, Position);
    }
  }

  public class GameObjectFactory
  {
    public Invader CreateInvader(int x, int y, int w, int h)
    {
      var position = new SDL_FRect { x = x, y = y, w = w, h = h };
      return new Invader(position);
    }
    public Spaceship CreateSpaceship(int x, int y, int w, int h)
    {
      var position = new SDL_FRect { x = x, y = y, w = w, h = h };
      return new Spaceship(position);
    }
  }
}