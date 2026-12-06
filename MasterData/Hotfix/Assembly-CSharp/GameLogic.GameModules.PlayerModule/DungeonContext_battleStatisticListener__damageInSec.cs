using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__damageInSec : DungeonContext_battleStatisticListener
{
	private int _interval;

	private List<Vector2> _listDamageInfo = new List<Vector2>();

	private int _max;

	public DungeonContext_battleStatisticListener__damageInSec()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__DamageInfo>(callBack_Signal_Combat__DamageInfo);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__DamageInfo>(callBack_Signal_Combat__DamageInfo);
	}

	public override int GetValue()
	{
		return _max;
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_interval = in_addedParam;
	}

	private void callBack_Signal_Combat__DamageInfo(DCombater in_foot, DCombater in_ass, Vector3 hitPoint, HarmValue harmValue, bool fromBuff, bool continueBuff)
	{
		if (in_ass == null || harmValue.Harm <= 0 || in_ass.InManual || in_foot == null || !in_foot.InManual)
		{
			return;
		}
		float frameTime = GLMisc.GetFrameTime();
		for (int num = _listDamageInfo.Count - 1; num >= 0; num--)
		{
			float x = _listDamageInfo.get_Item(num).x;
			if (frameTime - x > (float)_interval)
			{
				_listDamageInfo.RemoveAt(num);
			}
		}
		_listDamageInfo.Add(new Vector2(frameTime, harmValue.Harm));
		int num2 = 0;
		for (int num3 = _listDamageInfo.Count - 1; num3 >= 0; num3--)
		{
			float y = _listDamageInfo.get_Item(num3).y;
			num2 += (int)y;
		}
		if (num2 > _max)
		{
			_max = num2;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__damageInSec>()?.Invoke(_max);
		}
	}
}
