using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSkillCdSpeedUp : DCombatBuff
{
	private List<int> _changedSkillId = new List<int>();

	private string _skillAlias;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		_changedSkillId = _buffData.stringParam[0].ParseIntFromStr_cache();
		_skillAlias = _buffData.stringParam[1];
		float in_speedUp = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
		for (int i = 0; i < _changedSkillId.Count; i++)
		{
			_core.Self.ChangeSkillCdSpeedUp(_changedSkillId.get_Item(i), in_speedUp);
		}
		if (!_skillAlias.IsNullOrEmpty())
		{
			List<DCombatSkill> skillStateByAlias = _core.Self.GetSkillStateByAlias(_skillAlias);
			for (int j = 0; j < skillStateByAlias.Count; j++)
			{
				_core.Self.ChangeSkillCdSpeedUp(skillStateByAlias.get_Item(j), in_speedUp);
			}
		}
	}

	public override void Cancel()
	{
		float num = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
		for (int i = 0; i < _changedSkillId.Count; i++)
		{
			_core.Self.ChangeSkillCdSpeedUp(_changedSkillId.get_Item(i), -1f * num);
		}
		if (!_skillAlias.IsNullOrEmpty())
		{
			List<DCombatSkill> skillStateByAlias = _core.Self.GetSkillStateByAlias(_skillAlias);
			for (int j = 0; j < skillStateByAlias.Count; j++)
			{
				_core.Self.ChangeSkillCdSpeedUp(skillStateByAlias.get_Item(j), 0f - num);
			}
		}
	}
}
