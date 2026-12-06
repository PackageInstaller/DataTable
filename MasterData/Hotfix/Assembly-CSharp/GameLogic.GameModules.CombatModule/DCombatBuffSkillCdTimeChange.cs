using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSkillCdTimeChange : DCombatBuff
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
		int num = _buffData.intParam[0];
		string text = _buffData.stringParam[0];
		if (num > 0)
		{
			_core.Self.ChangeSkillCd(num, _buffData.floatParam[0].ToFloat10000(), _buffData.floatParam[1].ToFloat10000(), GetCountBonus);
		}
		if (!text.IsNullOrEmpty())
		{
			List<DCombatSkill> skillStateByAlias = _core.Self.GetSkillStateByAlias(text);
			for (int i = 0; i < skillStateByAlias.Count; i++)
			{
				_core.Self.ChangeSkillCd(skillStateByAlias.get_Item(i), _buffData.floatParam[0].ToFloat10000(), _buffData.floatParam[1].ToFloat10000(), GetCountBonus);
			}
		}
	}
}
