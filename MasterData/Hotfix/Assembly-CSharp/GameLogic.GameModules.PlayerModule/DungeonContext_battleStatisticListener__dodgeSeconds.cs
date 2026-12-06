using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__dodgeSeconds : DungeonContext_battleStatisticListener
{
	private int _countKillEnemyInDodge;

	private float _timeSum;

	private float _timeStopBeginTime;

	private bool _nowInDodge;

	public DungeonContext_battleStatisticListener__dodgeSeconds()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__DodgeTimeStopOn>(sig_Combat__DodgeTimeStopOn);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombater>(sig_Combat__RemoveCombater);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__DodgeTimeStopOn>(sig_Combat__DodgeTimeStopOn);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombater>(sig_Combat__RemoveCombater);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
	}

	public override int GetValue()
	{
		return (int)_timeSum;
	}

	public int GetKillCountInDodge()
	{
		return _countKillEnemyInDodge;
	}

	private void sig_Combat__DodgeTimeStopOn(bool in_on)
	{
		if (in_on)
		{
			_timeStopBeginTime = Time.realtimeSinceStartup;
		}
		else
		{
			float num = Time.realtimeSinceStartup - _timeStopBeginTime;
			if (num > 0f)
			{
				_timeSum += num;
			}
		}
		_nowInDodge = in_on;
	}

	private void sig_Combat__RemoveCombater(DCombater in_destroyed)
	{
		if (in_destroyed != null && in_destroyed.Data != null && _nowInDodge && (in_destroyed.Data.type == 2 || in_destroyed.Data.type == 3 || in_destroyed.Data.type == 4 || in_destroyed.Data.type == 14) && in_destroyed.Camp == Camp.Blue)
		{
			_countKillEnemyInDodge++;
		}
	}
}
