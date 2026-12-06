using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSetBuffLife : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (!(_core != null) || _core.Self == null)
		{
			return;
		}
		string text = _buffData.stringParam[0];
		float life = _buffData.floatParam[0].ToFloat10000();
		float num = _buffData.floatParam[1].ToFloat10000();
		int show = _buffData.intParam[0];
		int num2 = _buffData.intParam[1];
		List<DCombatBuff> list = ((!text.IsNullOrEmpty()) ? _core.Self.GetBuffOfAlias(text) : _core.Self.GetBuffOfShow(show));
		if (list == null || list.Count <= 0)
		{
			return;
		}
		if (num2 == 0)
		{
			num2 = list.Count;
		}
		num2 = Mathf.Clamp(num2, 1, list.Count);
		for (int i = 0; i < num2; i++)
		{
			DCombatBuff dCombatBuff = list.get_Item(i);
			if (dCombatBuff?.Data != null)
			{
				_ = dCombatBuff.Life;
				if (num > 0f)
				{
					life = dCombatBuff.MaxLife * num;
				}
				dCombatBuff.SetLife(life);
			}
		}
	}
}
