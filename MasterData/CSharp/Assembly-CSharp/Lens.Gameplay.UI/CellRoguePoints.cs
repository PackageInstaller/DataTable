using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRoguePoints : UIModule
{
	private const string TXT_POINTS = "txt_points";

	private const string GO_NORMAL_POINTS = "go_normalPoints";

	private const string GO_EFFECT_POINTS = "go_effectPoints";

	private const string GO_COMPLETED_POINTS = "go_completedPoints";

	private LTextMeshProUGUIBinderWrap<string> m_txtPoints;

	private GameObjectBinderWrapBool m_goNormalPoints;

	private GameObjectBinderWrapBool m_goEffectPoints;

	private GameObjectBinderWrapBool m_goCompletedPoints;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtPoints = new LTextMeshProUGUIBinderWrap<string>("txt_points", bind);
		m_goNormalPoints = new GameObjectBinderWrapBool("go_normalPoints", bind);
		m_goEffectPoints = new GameObjectBinderWrapBool("go_effectPoints", bind);
		m_goCompletedPoints = new GameObjectBinderWrapBool("go_completedPoints", bind);
	}

	public override void Created()
	{
	}

	public void OnRefresh(RoguePointsReward pointsReward)
	{
		if (pointsReward != null)
		{
			m_txtPoints.Value = pointsReward.m_score.ToString();
			m_goNormalPoints.Value = false;
			m_goEffectPoints.Value = false;
			m_goCompletedPoints.Value = false;
			switch (pointsReward.claimOrNot)
			{
			case ERoguePointReward.Uncompleted:
				m_goNormalPoints.Value = true;
				break;
			case ERoguePointReward.Unclaimed:
				m_goEffectPoints.Value = true;
				break;
			case ERoguePointReward.Received:
				m_goCompletedPoints.Value = true;
				break;
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
