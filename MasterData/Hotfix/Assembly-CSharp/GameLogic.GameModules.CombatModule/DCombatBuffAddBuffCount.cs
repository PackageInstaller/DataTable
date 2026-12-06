using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAddBuffCount : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		int add = _buffData.intParam[0];
		string text = _buffData.stringParam[0];
		int show = _buffData.intParam[1];
		int num = _buffData.intParam[2];
		if (!(_core != null) || _core.Self == null)
		{
			return;
		}
		List<DCombatBuff> list = ((!text.IsNullOrEmpty()) ? _core.Self.GetBuffOfAlias(text) : _core.Self.GetBuffOfShow(show));
		if (list != null && list.Count > 0)
		{
			if (num == 0)
			{
				num = list.Count;
			}
			num = Mathf.Clamp(num, 1, list.Count);
			for (int i = 0; i < num; i++)
			{
				list.get_Item(i).AddBuffCount(add);
			}
		}
	}
}
