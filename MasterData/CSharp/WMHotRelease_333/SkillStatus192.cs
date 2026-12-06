using UnityEngine;

public class SkillStatus192 : BaseSkillStatus
{
	private SkillCounter _subDamageCounter;

	private int _addForceValue = 10;

	private string _shieldHitEff;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_subDamageCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_subDamageCounter.SetTimes(Mathf.FloorToInt((float)((int)attacker.model.MaxArmor * int.Parse(_statusInfo.ParamArr[0])) * 0.01f));
		_addForceValue = Mathf.FloorToInt((float)((int)attacker.model.WeaponForce * int.Parse(_statusInfo.ParamArr[1])) * 0.01f);
		_shieldHitEff = _statusInfo.ParamArr[2];
		InitEventListenerInfo(84, OnAfterCalculateDamage, this);
		InitEventListenerInfo(126, OnHitPerform, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 84);
		AddEventListener(performData, 126);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, _addForceValue);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 84);
		RemoveEventListener(performData, 126);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, _addForceValue);
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		int counterTimes = _subDamageCounter.GetCounterTimes();
		if (counterTimes > 0)
		{
			if (afterCalculateDamageParam.DamageValue <= counterTimes)
			{
				afterCalculateDamageParam.PerformData.PreviewUnits.get_Item(afterCalculateDamageParam.Attacker.model.dynamicId).IsImmune = true;
				counterTimes -= afterCalculateDamageParam.DamageValue;
			}
			else
			{
				afterCalculateDamageParam.DamageValue -= counterTimes;
				counterTimes = 0;
				RawRemoveBuffCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, Target, null, StatusId);
			}
			_subDamageCounter.RawChangeCount(afterCalculateDamageParam.PerformData, isSet: true, counterTimes);
		}
	}

	private void OnHitPerform(int id, IParam param)
	{
		IntListEvtParam intListEvtParam = param as IntListEvtParam;
		if (intListEvtParam.param.Contains(Target.model.dynamicId))
		{
			Target.view.ShowOneEffect(_shieldHitEff);
		}
	}
}
