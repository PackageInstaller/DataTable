using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__xRankSeconds : DungeonContext_battleStatisticListener
{
	private float _lastXRankTime;

	private float _timeSum;

	public DungeonContext_battleStatisticListener__xRankSeconds()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CombatRank_Switch>(sig_Flush_CombatRank_Switch);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CombatRank_Switch>(sig_Flush_CombatRank_Switch);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
	}

	public override int GetValue()
	{
		return (int)_timeSum;
	}

	private void sig_Flush_CombatRank_Switch(EnumCombatRank ori, EnumCombatRank aft, string desc, bool max)
	{
		if (ori == aft)
		{
			return;
		}
		if (aft == EnumCombatRank.OD)
		{
			_lastXRankTime = Time.realtimeSinceStartup;
		}
		else if (ori == EnumCombatRank.OD)
		{
			float num = Time.realtimeSinceStartup - _lastXRankTime;
			if (num > 0f)
			{
				_timeSum += num;
			}
		}
	}
}
