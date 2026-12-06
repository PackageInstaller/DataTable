using System.Collections.Generic;

public class SkillStatus100 : BaseSkillStatus
{
	private List<int> _targetCondition = new List<int>();

	private int _percent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		string[] array = _statusInfo.ParamArr[0].Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			_targetCondition.Add(int.Parse(array[i]));
		}
		_percent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 105);
		RemoveEventListener(performData, 43);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.AttackerId != Target.model.dynamicId || !DamageHelper.CheckIsActiveDamage(damageChangeParam.Type))
		{
			return;
		}
		PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			return;
		}
		for (int i = 0; i < _targetCondition.Count; i++)
		{
			if (damageChangeParam.Target.model.ArmySoldier == (ArmySoldier)_targetCondition.get_Item(i))
			{
				previewUnit.DamageChangePercent += _percent;
				previewUnit.DamageAppendBuff.Add(_statusInfo.AppendStatus.get_Item(1));
				break;
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageAppendBuff.Add(_statusInfo.AppendStatus.get_Item(0));
		}
	}
}
