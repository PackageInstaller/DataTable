public class SkillStatus21 : BaseSkillStatus
{
	private int _damageSubRatio;

	private float _attriAddPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageSubRatio = int.Parse(_statusInfo.ParamArr[0]) * -1;
		_attriAddPercent = float.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(105, OnCheckDamageChange, this);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
		AddEventListener(performData, 59);
		SetUnitAttribute.ChangeAllAttribute(performData, Target, _attriAddPercent * (float)_layer, CasterId);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 105);
		RemoveEventListener(performData, 59);
		SetUnitAttribute.RevertAllAttributeChange(performData, Target, _attriAddPercent * (float)_layer, CasterId);
	}

	public void OnCheckDamageChange(int id, IParam param)
	{
		if ((int)Target.model.Armor != 0)
		{
			DamageChangeParam damageChangeParam = param as DamageChangeParam;
			if (damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
			{
				PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
				previewUnit.DamageChangePercent += _damageSubRatio * _layer;
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType))
		{
			RawReduceBuffLayerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, StatusId, 1);
		}
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		base.UpdateLayer(oldLayer, newLayer);
		if (oldLayer != newLayer)
		{
			SetUnitAttribute.RevertAllAttributeChange(Target, _attriAddPercent * (float)oldLayer, CasterId);
			SetUnitAttribute.ChangeAllAttribute(Target, _attriAddPercent * (float)newLayer, CasterId);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
