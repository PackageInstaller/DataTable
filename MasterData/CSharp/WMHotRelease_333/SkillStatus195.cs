using System.Collections.Generic;
using UnityEngine;

public class SkillStatus195 : BaseSkillStatus
{
	private int _subDamage;

	private List<int> _selfRecords = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		_subDamage = Mathf.FloorToInt((float)((int)attacker.model.MaxArmor * num * _layer) * 0.01f);
		InitEventListenerInfo(84, OnAfterCalculateDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 84);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 84);
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId == Target.model.dynamicId && _subDamage > 0)
		{
			if (afterCalculateDamageParam.DamageValue <= _subDamage)
			{
				afterCalculateDamageParam.PerformData.PreviewUnits.get_Item(afterCalculateDamageParam.Attacker.model.dynamicId).IsImmune = true;
				_subDamage -= afterCalculateDamageParam.DamageValue;
			}
			else
			{
				afterCalculateDamageParam.DamageValue -= _subDamage;
				_subDamage = 0;
			}
			if (_subDamage == 0)
			{
				RawRemoveBuffCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, Target, null, StatusId);
			}
		}
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		int num = newLayer - oldLayer;
		int num2 = Mathf.FloorToInt((float)((int)Target.model.MaxArmor * int.Parse(_statusInfo.ParamArr[0]) * num) * 0.01f);
		_subDamage += num2;
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_subDamage = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_subDamage);
	}
}
