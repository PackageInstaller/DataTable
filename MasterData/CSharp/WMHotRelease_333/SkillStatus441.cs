using System.Collections.Generic;

public class SkillStatus441 : BaseSkillStatus
{
	private List<int> _targetStatusIds;

	private float _changeAttriValue;

	private int _maxLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		string[] array = _statusInfo.ParamArr[0].Split(',');
		_targetStatusIds = new List<int>();
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetStatusIds.Add(int.Parse(s));
		}
		_changeAttriValue = float.Parse(_statusInfo.ParamArr[1]);
		_maxLayer = int.Parse(_statusInfo.ParamArr[2]);
		InitEventListenerInfo(67, OnStatusAdd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (_targetStatusIds.Contains(onStatusAddParam.StatusId) && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			RawChangeBuffModifyAttriValueDataCommand.CreateAndExcute(onStatusAddParam.PerformData, Target, Target, onStatusAddParam.StatusId, _changeAttriValue);
			RawSetBuffMaxLayerCommand.CreateAndExcute(onStatusAddParam.PerformData, Target, Target, onStatusAddParam.StatusId, _maxLayer);
		}
	}
}
