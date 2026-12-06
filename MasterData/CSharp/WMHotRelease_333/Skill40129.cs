public class Skill40129 : PassiveSkillCtrl
{
	private int _subLayerStatusId;

	private int _needSubLayersToDodge;

	private int _triggerCountMax;

	private SkillCounter _triggerCountCounter;

	private StatusData _addLayerStatusData;

	private bool _needChangeStatusLayers;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_subLayerStatusId = int.Parse(skill.skBase.SkillParameter[0]);
		_needSubLayersToDodge = int.Parse(skill.skBase.SkillParameter[1]);
		_triggerCountMax = int.Parse(skill.skBase.SkillParameter[2]);
		_triggerCountCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_triggerCountCounter.SetTimes(_triggerCountMax);
		_addLayerStatusData = skill.skBase.BuffData.get_Item(0);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (_triggerCountCounter.GetCounterTimes() != 0 && beforeDamageParam.Target.model.dynamicId == _dynamicId && _unit.BuffContainer.GetStatus(_subLayerStatusId) != null && _unit.BuffContainer.GetStatus(_subLayerStatusId).GetLayer() >= _needSubLayersToDodge)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (!DamageHelper.IsDodge(previewUnit))
			{
				previewUnit.IsDodge = true;
				RawReduceBuffLayerCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, _subLayerStatusId, _needSubLayersToDodge);
				_addLayerStatusData.Layer = 3;
				RawAddBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, _unit, _addLayerStatusData);
				_triggerCountCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_triggerCountCounter.SetTimes(_triggerCountMax);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_triggerCountCounter.Clear();
	}
}
