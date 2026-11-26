using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_Party : GameEventData
{
	private int score;

	private int scoreLimit;

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		if (protoData.data != null && protoData.data.popperParty != null)
		{
			Protocal.Cs.PopperParty popperParty = protoData.data.popperParty;
			score = (int)popperParty.score;
			scoreLimit = (int)popperParty.scoreLimit;
		}
	}
}
