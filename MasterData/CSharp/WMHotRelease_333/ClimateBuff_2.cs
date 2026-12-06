public class ClimateBuff_2 : BaseSkillStatus, ITrigger
{
	private int _triggerCount;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_triggerCount = _statusData.MaxLayer;
		InitEventListenerInfo(67, OnStatusAdd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		DispatchHotLayerChangeEvent(_layer);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		BaseUnitCtrl target = onStatusAddParam.Target;
		if (target == null || target.model.dynamicId != Target.model.dynamicId || onStatusAddParam.StatusId != StatusId)
		{
			return;
		}
		ShowUnitTriggerBuffEffect();
		if (_layer >= _triggerCount)
		{
			for (int i = 0; i < _statusInfo.AppendStatus.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, null, target, _statusInfo.AppendStatus.get_Item(i));
			}
			DispatchHotLayerChangeEvent(0);
			RawRemoveBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, target, null, StatusId);
		}
	}

	private void DispatchHotLayerChangeEvent(int layer)
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
		twoIntNumberEvtParam.param1 = Target.model.dynamicId;
		twoIntNumberEvtParam.param2 = layer;
		BattleEventSystem.Inst.DispatchEvent(89, twoIntNumberEvtParam);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		DispatchHotLayerChangeEvent(_layer);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		DispatchHotLayerChangeEvent(0);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
