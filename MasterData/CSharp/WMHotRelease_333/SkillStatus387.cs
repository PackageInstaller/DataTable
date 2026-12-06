using System.Collections.Generic;
using UnityEngine;

public class SkillStatus387 : BaseSkillStatus
{
	private List<int> _targetStatusIds;

	private int _modifyValue;

	private ModifyAttributeData _attriData;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusIds = new List<int>();
		string[] array = _statusInfo.ParamArr[0].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetStatusIds.Add(int.Parse(s));
		}
		_attriData = new ModifyAttributeData(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(67, OnStatusAdd, this);
		InitEventListenerInfo(68, OnStatusEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
		AddEventListener(performData, 68);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
		RemoveEventListener(performData, 68);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!_targetStatusIds.Contains(onStatusAddParam.StatusId) || onStatusAddParam.Target == null)
		{
			return;
		}
		BaseUnitModel model = Target.model;
		if (onStatusAddParam.Target.model.dynamicId == model.dynamicId)
		{
			float num = _attriData.ModifyValue;
			if (!_attriData.IsValue)
			{
				num = (float)((!_attriData.UseOrigin) ? model.GetDynamic(_attriData.BaseType) : model.GetOrigin(_attriData.BaseType)) * (num * 0.01f);
			}
			_modifyValue = Mathf.FloorToInt(num * (float)_layer);
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, model.dynamicId, Target, _attriData.AttributeType, _modifyValue);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (_targetStatusIds.Contains(onStatusEndParam.StatusId) && !(onStatusEndParam.Target == null))
		{
			BaseUnitModel model = Target.model;
			if (onStatusEndParam.Target.model.dynamicId == model.dynamicId)
			{
				RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, model.dynamicId, Target, _attriData.AttributeType, _modifyValue);
				_modifyValue = 0;
			}
		}
	}
}
