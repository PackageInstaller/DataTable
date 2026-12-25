using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreTurn : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.Turn;

	public override int GetScore(ConfigDataMoziBossScore p1, int[] p2)
	{
		if (p1 == null || p1.TurnScore.Count <= 0)
		{
			return 0;
		}
		int num = p2[0];
		for (int i = 0; i < p1.TurnScore.Count; i++)
		{
			if (num <= p1.TurnScore.get_Item(i).Turn)
			{
				return p1.TurnScore.get_Item(i).Score;
			}
		}
		return 0;
	}
}
