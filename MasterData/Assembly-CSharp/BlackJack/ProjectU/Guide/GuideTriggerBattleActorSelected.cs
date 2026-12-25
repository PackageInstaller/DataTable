using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_BattleActorSelected)]
public class GuideTriggerBattleActorSelected : GuideTrigger
{
	private int m_actorId;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.BattleActorSelect, OnActorSelected);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024zob<int>(EventID.BattleActorSelect, OnActorSelected);
	}

	protected override void OnSetTrigger()
	{
		if (GetParam<bool>(1))
		{
			BattleStaticVar.forceNextActionActorId = GetParam<int>(0);
		}
	}

	private void OnActorSelected(int p1)
	{
		m_actorId = p1;
		TryTriggerWaitOneTick();
	}

	protected override bool CheckTrigger()
	{
		if (GetParam<int>(0) == 0)
		{
			return true;
		}
		return m_actorId == GetParam<int>(0);
	}
}
