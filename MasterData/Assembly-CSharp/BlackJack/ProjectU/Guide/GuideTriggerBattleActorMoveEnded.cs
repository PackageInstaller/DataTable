using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_BattleActorMoveEnded)]
public class GuideTriggerBattleActorMoveEnded : GuideTrigger
{
	private int m_actorId;

	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnMoveSectionEnd, OnMoveSectionEnd);
	}

	protected override void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnMoveSectionEnd, OnMoveSectionEnd);
	}

	private void OnMoveSectionEnd(int _1)
	{
		m_actorId = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_actorId == GetParam<int>(0);
	}
}
