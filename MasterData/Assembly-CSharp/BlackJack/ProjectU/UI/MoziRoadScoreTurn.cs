using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreTurn : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.Turn;

	public override int GetScore(ConfigDataMoziBossScore _1, int[] _1)
	{
		if (_1 == null || _1.TurnScore.Count <= 0)
		{
			return 0;
		}
		int num = _1[0];
		for (int i = 0; i < _1.TurnScore.Count; i++)
		{
			if (num <= _1.TurnScore.get_Item(i).Turn)
			{
				return _1.TurnScore.get_Item(i).Score;
			}
		}
		return 0;
	}
}
