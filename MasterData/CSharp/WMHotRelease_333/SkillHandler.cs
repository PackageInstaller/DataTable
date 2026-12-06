using System.Collections.Generic;

public class SkillHandler
{
	private List<SkillInfo> _SkillInfos = new List<SkillInfo>();

	public List<int> IssuedSkills = new List<int>();

	private BaseUnitModel _armyModel;

	private BaseUnitCtrl _armyCtrl;

	private BaseUnitView _armyView;

	private SkillController _skillCtrl;

	public IList<SkillInfo> SkillInfos => _SkillInfos.AsReadOnly();

	public SkillHandler(BaseUnitCtrl unit)
	{
		_armyCtrl = unit;
		_armyModel = unit.model;
		_armyView = unit.view;
		_skillCtrl = unit.skillCtrl;
		_SkillInfos.Clear();
		if (_armyModel.ActiveSkill != null)
		{
			_SkillInfos.AddRange(_armyModel.ActiveSkill);
		}
		if (_armyModel.PassiveSkill != null)
		{
			_SkillInfos.Add(_armyModel.PassiveSkill);
		}
		if (_armyModel.CommandSkill != null)
		{
			_SkillInfos.Add(_armyModel.CommandSkill);
		}
		if (_armyModel.TacticsSkill != null)
		{
			_SkillInfos.AddRange(_armyModel.TacticsSkill);
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _armyModel.dynamicId)
		{
			RefreshSkillCD();
		}
	}

	private void RefreshSkillCD()
	{
	}
}
