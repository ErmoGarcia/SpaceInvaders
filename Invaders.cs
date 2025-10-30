using static SDL.SDL3;

namespace SpaceInvaders
{
  public class InvaderCrew
  {
    private static readonly int InvaderCols = 10;
    private static readonly int InvaderRows = 4;
    private ulong LastMove = SDL_GetTicks(); 
    public Stack<Invader>[] InvadersGrid = CreateInvaderCrew();

    private static Stack<Invader>[] CreateInvaderCrew()
    {
      var invaderGrid = new Stack<Invader>[InvaderCols];
      for (int i = 0; i < InvaderCols; i++)
      {
        invaderGrid[i] = [];
        for (int j = 0; j < InvaderRows; j++)
        {
          invaderGrid[i].Push(GameObjectFactory.CreateInvader(i, j));
        }
      }
      return invaderGrid;
    }


    public bool CheckCollision(Bullet bullet)
    {
      int col = (int)Math.Floor(bullet.Position.x * InvaderCols / GameWindow.ScreenWidth);
      if (InvadersGrid[col].Count == 0)
        return false;
      Invader candidate = InvadersGrid[col].Peek();
      if (candidate.Position.y + candidate.Position.h < bullet.Position.y)
        return false;
      if (candidate.Position.x > bullet.Position.x + bullet.Position.w)
        return false;
      if (candidate.Position.x + candidate.Position.w < bullet.Position.x)
        return false;
      InvadersGrid[col].Pop();
      return true;
    }

    public void Render(GameWindow window)
    {
      bool moveDown = (SDL_GetTicks() - LastMove) / 1000 == 2;
      foreach (var invaderCol in InvadersGrid)
        foreach (var invader in invaderCol)
        {
          if (moveDown)
            invader.Position.y += 32;
          invader.Render(window);
        }
      if (moveDown)
        LastMove = SDL_GetTicks();
    }
  }
}