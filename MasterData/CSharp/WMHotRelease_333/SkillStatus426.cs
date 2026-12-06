using UnityEngine;

public class SkillStatus426 : BaseSkillStatus
{
	private int _repairPercent = 50;

	private SkillFlag _skillFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_repairPercent = int.Parse(_statusInfo.ParamArr[0]);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(39, OnBeforeDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 39);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 39);
	}

	public void OnBeforeDead(int id, IParam param)
	{
		if (!_skillFlag.GetFlag())
		{
			BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
			if (beforeUnitDeadEvtParam.dynamicId == Target.model.dynamicId)
			{
				int setValue = Mathf.RoundToInt((float)((int)Target.model.MaxHp * _repairPercent) * 0.01f);
				RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, Target.model.dynamicId, Target, AttributeType.Hp, setValue);
				RefreshHpBarData.RawRefreshHpBar(beforeUnitDeadEvtParam.PerformData, Target);
				_skillFlag.RawSetFlag(beforeUnitDeadEvtParam.PerformData, value: true);
			}
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
