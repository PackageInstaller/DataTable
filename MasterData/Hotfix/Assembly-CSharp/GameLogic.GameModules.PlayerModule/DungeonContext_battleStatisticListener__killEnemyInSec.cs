using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__killEnemyInSec : DungeonContext_battleStatisticListener
{
	private int _interval;

	private List<Vector2> _listDamageInfo = new List<Vector2>();

	private int _max;

	public DungeonContext_battleStatisticListener__killEnemyInSec()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_interval = in_addedParam;
	}

	public override int GetValue()
	{
		return _max;
	}

	private void callBack_Signal_Combat__CombaterDying(DCombater in_combater, DCombater sourceCombater)
	{
		if (sourceCombater == null)
		{
			return;
		}
		DCombater owner = sourceCombater.Owner;
		if ((owner != null && !owner.InManual) || !sourceCombater.InManual || in_combater == null || in_combater.InManual || !(in_combater.BindChar != null) || in_combater.BindChar.Trait == null || in_combater.BindChar.Trait.Check(TagEnum.Object))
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
		_listDamageInfo.Add(new Vector2(frameTime, 1f));
		int num2 = 0;
		for (int num3 = _listDamageInfo.Count - 1; num3 >= 0; num3--)
		{
			float y = _listDamageInfo.get_Item(num3).y;
			num2 += (int)y;
		}
		if (num2 > _max)
		{
			_max = num2;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__killEnemyInSec>()?.Invoke(_max);
		}
	}
}
