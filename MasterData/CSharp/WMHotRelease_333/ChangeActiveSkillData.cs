using System.Collections.Generic;

public class ChangeActiveSkillData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private int _oldSkillId;

	private int _newSkillId;

	private bool _refreshSkilCD;

	private SkillMode _skillMode;

	public void Init(BaseUnitCtrl unit, int oldSkillId, int newSkillId, bool refreshSkilCD, SkillMode skillMode)
	{
		_unit = unit;
		_oldSkillId = oldSkillId;
		_newSkillId = newSkillId;
		_refreshSkilCD = refreshSkilCD;
		_skillMode = skillMode;
	}

	public override void PreExcute()
	{
		int skLv = 0;
		if (_skillMode == SkillMode.Active)
		{
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_oldSkillId);
			if (activeSkill != null)
			{
				skLv = activeSkill.SkillInfo.Lv;
			}
		}
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(_skillMode, _newSkillId, skLv);
		ActiveSkillCtrl activeSkillCtrl = _unit.skillCtrl.CreateActiveSkill(skillInfo);
		activeSkillCtrl.Start(null);
		if (_refreshSkilCD)
		{
			activeSkillCtrl.RefreshSkillCD();
		}
		if (_skillMode == SkillMode.Command)
		{
			_unit.model.CommandSkill = skillInfo;
			return;
		}
		List<SkillInfo> activeSkill2 = _unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill2.Count; i++)
		{
			if (activeSkill2.get_Item(i).ID == _oldSkillId)
			{
				_unit.model.ActiveSkill.set_Item(i, skillInfo);
				break;
			}
		}
	}

	public override void Undo()
	{
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(_skillMode, _oldSkillId, 0);
		ActiveSkillCtrl activeSkillCtrl = _unit.skillCtrl.CreateActiveSkill(skillInfo);
		activeSkillCtrl.Start(null);
		if (_skillMode == SkillMode.Command)
		{
			_unit.model.CommandSkill = skillInfo;
			return;
		}
		List<SkillInfo> activeSkill = _unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).ID == _newSkillId)
			{
				_unit.model.ActiveSkill.set_Item(i, skillInfo);
				break;
			}
		}
	}

	public override void OnPerform()
	{
		base.OnPerform();
		OnUnitSkillChangeParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnUnitSkillChangeParam>();
		eventParamData.unit = _unit;
		eventParamData.oldSkillId = _oldSkillId;
		eventParamData.newSkillId = _newSkillId;
		BattleEventSystem.Inst.DispatchEvent(139, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_oldSkillId = 0;
		_newSkillId = 0;
		_refreshSkilCD = false;
	}

	public static void RawChangeActiveSkillData(PerformData performData, BaseUnitCtrl unit, int oldSkillId, int newSkillId, bool refreshSkilCD, SkillMode skillMode)
	{
		ChangeActiveSkillData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillData>();
		battleData.Init(unit, oldSkillId, newSkillId, refreshSkilCD, skillMode);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
