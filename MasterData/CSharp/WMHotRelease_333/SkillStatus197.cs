using System.Collections.Generic;

public class SkillStatus197 : BaseSkillStatus
{
	private ArmyType _armyType;

	private float _changeDestroyPercent;

	private int _aroundCircleRange;

	private int _randomCount;

	private int _forcePercent;

	private SkillSearchUnitAroundPos _aroundPos;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_armyType = (ArmyType)int.Parse(_statusInfo.ParamArr[0]);
		_changeDestroyPercent = int.Parse(_statusInfo.ParamArr[1]);
		_aroundCircleRange = int.Parse(_statusInfo.ParamArr[2]);
		_randomCount = int.Parse(_statusInfo.ParamArr[3]);
		_forcePercent = int.Parse(_statusInfo.ParamArr[4]);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = (int)((float)Target.model.GetOrigin(AttributeType.Destroy) * _changeDestroyPercent * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = (int)((float)Target.model.GetOrigin(AttributeType.Destroy) * _changeDestroyPercent * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		RemoveEventListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker != _attacker || !DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType))
		{
			return;
		}
		_aroundPos = new SkillSearchUnitAroundPos(_aroundCircleRange, isManhattan: false);
		List<int> list = _aroundPos.OnSearch(onAfterDamageEventParam.target.model.pos);
		if (list.Count == 0)
		{
			return;
		}
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		foreach (int item in list)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (unitCtrl.model.IsEnemyForce(Target.model) && (_armyType == ArmyType.Undefined || unitCtrl.model.ArmyTypes.Contains(_armyType)))
			{
				list2.Add(unitCtrl);
			}
		}
		if (list2.Count != 0)
		{
			List<BaseUnitCtrl> list3 = new List<BaseUnitCtrl>();
			LogicUtils.GetRandomTargets(list2, list3, _randomCount);
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_forcePercent);
			for (int i = 0; i < list3.Count; i++)
			{
				RawSplashAttackCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, list3.get_Item(i), needTimelineEvent: false, string.Empty);
			}
		}
	}
}
