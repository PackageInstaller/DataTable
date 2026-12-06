using System.Collections.Generic;

public class ShowCutInData : BattlePerformData
{
	private BaseUnitCtrl _attacker;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private List<GridVector> _targetPos = new List<GridVector>();

	private int _skillId = -1;

	public void Init(BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, int skillId)
	{
		_attacker = attacker;
		if (targets != null)
		{
			_targets.AddRange(targets);
		}
		_targets.Add(attacker);
		for (int i = 0; i < _targets.Count; i++)
		{
			_targetPos.Add(_targets.get_Item(i).model.pos);
		}
		_skillId = skillId;
	}

	public override void OnPerform()
	{
		ActiveSkillCtrl activeSkill = _attacker.skillCtrl.GetActiveSkill(_skillId);
		if (activeSkill != null)
		{
			SkillInfo skillInfo = activeSkill.SkillInfo;
			if (skillInfo.skBase.NeedCutin && BattleGameSettingCtrl.CutInOn())
			{
				_attacker.view.RecordBonePosOnSkillTrigger();
				SkillCutinCtrl.inst.Show(skillInfo.skBase, _attacker);
			}
			if (skillInfo.skBase.isReckonInAction && !string.IsNullOrEmpty(skillInfo.skBase.skillPerform))
			{
				BaseBattleScene.inst.SkillShow.ShowBegin(_targets, _targetPos, _attacker.model.pos, skillInfo.skBase, activeSkill);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_targets.Clear();
		_targetPos.Clear();
		_skillId = -1;
	}
}
