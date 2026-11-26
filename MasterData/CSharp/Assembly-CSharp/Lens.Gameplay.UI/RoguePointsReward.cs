using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class RoguePointsReward : UIOptions
{
	public int m_Id;

	public int m_score;

	public ERoguePointReward claimOrNot;

	public override void OnReset()
	{
		base.OnReset();
		m_Id = 0;
		m_score = 0;
		claimOrNot = ERoguePointReward.Uncompleted;
	}
}
