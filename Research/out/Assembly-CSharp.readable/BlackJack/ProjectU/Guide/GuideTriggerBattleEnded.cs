using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_BattleEnded)]
public class GuideTriggerBattleEnded : GuideTrigger
{
	private int m_battleId;

	private bool m_isWin;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024Wob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, OnBattleEnded);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024zob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, OnBattleEnded);
	}

	protected override void OnSetTrigger()
	{
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.All, p2: true);
	}

	private void OnBattleEnded(BattleResultDataCollection p1)
	{
		if (p1 != null)
		{
			m_battleId = p1.battleConfigId;
			m_isWin = p1.isWin;
			TryTrigger();
		}
	}

	protected override bool CheckTrigger()
	{
		if (!ContainsParam("true") || m_isWin)
		{
			return true;
		}
		return false;
	}
}
