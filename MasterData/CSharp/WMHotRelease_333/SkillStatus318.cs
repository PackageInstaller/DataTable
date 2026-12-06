public class SkillStatus318 : BaseSkillStatus
{
	private int _addPercent = 50;

	private int _subPercent = -25;

	private SkillCounter _currentCounter;

	private int _oldCount;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_currentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_currentCounter.SetTimes(2);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (_currentCounter.GetCounterTimes() <= 0)
		{
			return;
		}
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Type == DamageType.AttackDamage)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			int num = ((!probabilityTriggerData.GetIsTriggerByProbability(50f)) ? _subPercent : _addPercent);
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += num;
			bool flag = _currentCounter.GetCounterTimes() - 1 == 0;
			_currentCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
			if (flag)
			{
				RawRemoveBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, Target, null, StatusId);
			}
		}
	}

	public override void AddLayer(int number)
	{
		base.AddLayer(number);
		_oldCount = _currentCounter.GetCounterTimes();
		_currentCounter.SetTimes(2);
	}

	public override void RevertLayer(int layer)
	{
		base.RevertLayer(layer);
		_currentCounter.SetTimes(_oldCount);
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
