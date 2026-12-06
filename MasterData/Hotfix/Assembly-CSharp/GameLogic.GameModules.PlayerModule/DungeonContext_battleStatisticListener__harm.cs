using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__harm : DungeonContext_battleStatisticListener
{
	private long _this;

	private int _owner = -1;

	public DungeonContext_battleStatisticListener__harm()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__DamageInfo>(callBack_Signal_Combat__DamageInfo);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__DamageInfo>(callBack_Signal_Combat__DamageInfo);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_owner = in_addedParam;
	}

	public override int GetValue()
	{
		return (int)_this;
	}

	public long GetTotalHarm()
	{
		return _this;
	}

	private void callBack_Signal_Combat__DamageInfo(DCombater in_foot, DCombater in_ass, Vector3 hitPoint, HarmValue harmValue, bool fromBuff, bool continueBuff)
	{
		if (in_ass != null && harmValue.Harm > 0 && !in_ass.InManual && in_foot != null && in_foot.Team != null && in_foot.Valid && in_foot.Team.ID == _owner)
		{
			_this += harmValue.Harm;
		}
	}
}
