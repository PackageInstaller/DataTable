using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSkillCdMaxChange : DCombatBuff
{
	private List<int> _changedSkillId = new List<int>();

	private string _skillAlias;

	private int _msec;

	private float _percent;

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
		_msec = _buffData.intParam[0].Multi(GetCountBonus);
		_percent = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
		for (int i = 0; i < _changedSkillId.Count; i++)
		{
			_core.Self.ChangeSkillCdMax(_changedSkillId.get_Item(i), _msec, _percent);
		}
		if (!_skillAlias.IsNullOrEmpty())
		{
			List<DCombatSkill> skillStateByAlias = _core.Self.GetSkillStateByAlias(_skillAlias);
			for (int j = 0; j < skillStateByAlias.Count; j++)
			{
				_core.Self.ChangeSkillCdMax(skillStateByAlias.get_Item(j), _msec, _percent);
			}
		}
	}

	public override void Cancel()
	{
		for (int i = 0; i < _changedSkillId.Count; i++)
		{
			_core.Self.ChangeSkillCdMax(_changedSkillId.get_Item(i), -_msec, 0f - _percent);
		}
		if (!_skillAlias.IsNullOrEmpty())
		{
			List<DCombatSkill> skillStateByAlias = _core.Self.GetSkillStateByAlias(_skillAlias);
			for (int j = 0; j < skillStateByAlias.Count; j++)
			{
				_core.Self.ChangeSkillCdMax(skillStateByAlias.get_Item(j), -_msec, 0f - _percent);
			}
		}
	}
}
