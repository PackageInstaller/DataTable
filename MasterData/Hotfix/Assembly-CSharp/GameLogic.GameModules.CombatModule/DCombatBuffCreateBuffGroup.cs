using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffCreateBuffGroup : DCombatBuff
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
		int item = _buffData.intParam[0];
		string in_str = _buffData.stringParam[0];
		float in_lifeTime = _buffData.floatParam[0].ToFloat10000();
		if (_instigator != null && _core.Self != null)
		{
			List<int> list = in_str.ParseIntFromStr_noCache();
			if (list.Count == 0)
			{
				list.Add(item);
			}
			for (int i = 0; i < list.Count; i++)
			{
				_core.Self.CreateBuffGroup(list.get_Item(i), in_lifeTime, _instigator);
			}
		}
	}

	public void DoTrigger()
	{
		Trigger();
	}
}
