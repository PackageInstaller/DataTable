public class RepairVehiclePassiveSkill : PassiveSkillCtrl
{
	private int _addPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(51, OnBeforeRepair, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 51);
	}

	public void OnBeforeRepair(int id, IParam param)
	{
		RepairValueCheckParam repairValueCheckParam = param as RepairValueCheckParam;
		if (repairValueCheckParam.Type == DamageType.RecoverHp || repairValueCheckParam.Type == DamageType.RecoverArmor || repairValueCheckParam.Type == DamageType.SkillRecover || repairValueCheckParam.Type == DamageType.NormalRecover)
		{
			PreviewUnit previewUnit = ((!(repairValueCheckParam.Attacker != null)) ? repairValueCheckParam.PerformData.PreviewUnits.get_Item(-1) : repairValueCheckParam.PerformData.PreviewUnits.get_Item(repairValueCheckParam.Attacker.model.dynamicId));
			previewUnit.RepairChangePercent += _addPercent;
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 51);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
