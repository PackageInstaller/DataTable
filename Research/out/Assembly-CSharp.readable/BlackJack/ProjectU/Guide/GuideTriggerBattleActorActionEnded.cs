using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_BattleActorActionEnded)]
public class GuideTriggerBattleActorActionEnded : GuideTrigger
{
	private int m_actorId;

	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnActorActionEnd, OnActorActionEnd);
	}

	protected override void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnActorActionEnd, OnActorActionEnd);
	}

	private void OnActorActionEnd(int p1)
	{
		m_actorId = p1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_actorId == GetParam<int>(0);
	}
}
