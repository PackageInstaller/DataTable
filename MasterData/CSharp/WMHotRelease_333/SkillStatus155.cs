using UnityEngine;

public class SkillStatus155 : BaseSkillStatus
{
	private float _defense;

	private int _perAddDamagePercent;

	private int _maxAddDamagePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_defense = float.Parse(_statusInfo.ParamArr[0]);
		_perAddDamagePercent = int.Parse(_statusInfo.ParamArr[1]);
		_maxAddDamagePercent = int.Parse(_statusInfo.ParamArr[2]);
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
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.IsTraverse = false;
			int num = Mathf.FloorToInt((float)beforeDamageParam.Target.model.GetDynamic(AttributeType.Defense) / _defense);
			int num2 = Mathf.Min(num * _perAddDamagePercent, _maxAddDamagePercent);
			previewUnit.DamageChangePercent += num2;
		}
	}
}
