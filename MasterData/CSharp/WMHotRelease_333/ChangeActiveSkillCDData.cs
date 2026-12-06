public class ChangeActiveSkillCDData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private bool _setSkillReady;

	private bool _isChangeMaxCD;

	private int _changeCount;

	private int _skillId = -1;

	private bool _setEnterCD;

	private int _setCD;

	private int _oldCD;

	public void Init(BaseUnitCtrl unit, bool setSkillReady, bool isChangeMaxCD, int changeCount, int skillId)
	{
		_unit = unit;
		_setSkillReady = setSkillReady;
		_changeCount = changeCount;
		_isChangeMaxCD = isChangeMaxCD;
		_skillId = skillId;
	}

	public void Init(BaseUnitCtrl unit, int skillId, int cd)
	{
		_unit = unit;
		_setEnterCD = true;
		_setCD = cd;
		_skillId = skillId;
	}

	public override void PreExcute()
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
		if (activeSkill == null)
		{
			return;
		}
		SkillCDCtrl skillCDCtrl = activeSkill.CDCtrl as SkillCDCtrl;
		_oldCD = skillCDCtrl.GetCD();
		if (_setSkillReady)
		{
			skillCDCtrl.SetSkillReady();
			return;
		}
		if (_setEnterCD)
		{
			skillCDCtrl.AfterSkillTrigger(_setCD);
			return;
		}
		if (_isChangeMaxCD)
		{
			skillCDCtrl.ChangeMaxCD(_changeCount);
			return;
		}
		int num = skillCDCtrl.GetCD() + _changeCount;
		if (num > skillCDCtrl.MaxCD)
		{
			_changeCount = skillCDCtrl.MaxCD - skillCDCtrl.GetCD();
		}
		else if (_changeCount < 0 && num <= 0)
		{
			_changeCount = -skillCDCtrl.GetCD();
		}
		skillCDCtrl.AddCD(_changeCount);
	}

	public override void Undo()
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
		if (activeSkill != null)
		{
			SkillCDCtrl skillCDCtrl = activeSkill.CDCtrl as SkillCDCtrl;
			skillCDCtrl.SetCD(_oldCD);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_setSkillReady = false;
		_changeCount = 0;
		_skillId = -1;
		_isChangeMaxCD = false;
		_setEnterCD = false;
		_setCD = 0;
		_oldCD = 0;
	}

	public static void RawChangeActiveSkillCD(PerformData data, BaseUnitCtrl unit, int skillId, int value)
	{
		ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
		battleData.Init(unit, setSkillReady: false, isChangeMaxCD: false, value, skillId);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	public static void RawChangeActiveSkillMaxCD(PerformData data, BaseUnitCtrl unit, int skillId, int value)
	{
		ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
		battleData.Init(unit, setSkillReady: false, isChangeMaxCD: true, value, skillId);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	public static void RawSetActiveSkillReady(PerformData data, BaseUnitCtrl unit, int skillId)
	{
		ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
		battleData.Init(unit, setSkillReady: true, isChangeMaxCD: false, 1, skillId);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}
}
