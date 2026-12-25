using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class SouShenCardTargetData
{
	public int CardInstanceId;

	public Grid2D FirstTarget = Grid2D.Null;

	public Grid2D SecondTarget = Grid2D.Null;

	public void Reset()
	{
		CardInstanceId = 0;
		FirstTarget = (SecondTarget = Grid2D.Null);
	}
}
