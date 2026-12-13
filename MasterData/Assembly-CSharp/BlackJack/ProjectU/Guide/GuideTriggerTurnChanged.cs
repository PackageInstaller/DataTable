using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_TurnChanged)]
public class GuideTriggerTurnChanged : GuideTrigger
{
	private int m_turn;

	private int m_camp;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.Battle_TeamActiveChangePerfromOver, OnTeamActiveChangePerfromOver);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.Battle_TeamActiveChangePerfromOver, OnTeamActiveChangePerfromOver);
	}

	private void OnTeamActiveChangePerfromOver(int _1, int _1)
	{
		m_turn = _1;
		m_camp = _1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		if (m_turn != GetParam<int>(0))
		{
			return false;
		}
		if (m_camp == (int)GetBattleCampFromParam2(GetParam<int>(1)))
		{
			return true;
		}
		return false;
	}

	private BattleCamp GetBattleCampFromParam2(int _1)
	{
		return _1 switch
		{
			0 => BattleCamp.Attack, 
			1 => BattleCamp.Defend, 
			_ => BattleCamp.Neutral, 
		};
	}
}
