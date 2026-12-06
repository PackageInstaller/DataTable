using Framework.Helper;
using Framework.Signal;

namespace GameLogic.WorldModule;

public class DungeonContext_endCondition__playerDieWin : DungeonContext_endCondition
{
	private bool _teamAllDie;

	public DungeonContext_endCondition__playerDieWin()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RespawnTeam>(callback_CombatRespawnTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play_WorldBoss__PlayerRevive>(callback_WorldBossPlayerRevive);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__GroupRiskTransit>(callback_GroupRiskPlayerRevive);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__EndEvent>(callBack_Signal_Level__EndEvent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RespawnTeam>(callback_CombatRespawnTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play_WorldBoss__PlayerRevive>(callback_WorldBossPlayerRevive);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__GroupRiskTransit>(callback_GroupRiskPlayerRevive);
	}

	public override bool IsTrue()
	{
		return _teamAllDie;
	}

	private void callBack_Signal_Level__EndEvent(DungeonEndEvent in_reason)
	{
		if (!IsTrue() && in_reason == DungeonEndEvent.PlayerDeadWin)
		{
			_teamAllDie = true;
			if (IsTrue())
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndConditionCheck>()?.Invoke();
			}
		}
	}

	private void callback_CombatRespawnTeam(bool in_success)
	{
		if (in_success)
		{
			_teamAllDie = false;
		}
	}

	private void callback_WorldBossPlayerRevive()
	{
		_teamAllDie = false;
	}

	private void callback_GroupRiskPlayerRevive()
	{
		_teamAllDie = false;
	}
}
