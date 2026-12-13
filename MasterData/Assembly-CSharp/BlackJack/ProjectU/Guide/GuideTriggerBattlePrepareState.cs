using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_BattlePrepareState)]
public class GuideTriggerBattlePrepareState : GuideTrigger
{
	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.BeforeBattlePrepareEnd, OnBattlePrepareStateEnd);
	}

	protected override void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.BeforeBattlePrepareEnd, OnBattlePrepareStateEnd);
	}

	private void OnBattlePrepareStateEnd()
	{
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			int param = GetParam<int>(0);
			if (Singleton<BattleManager>.Instance.curBattle._0024YYC() == param)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
