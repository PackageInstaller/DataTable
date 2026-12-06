using UnityEngine;

public class SkillStatus234 : BaseSkillStatus
{
	private int _addDestroy;

	private int _distance = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addDestroy = int.Parse(_statusInfo.ParamArr[0]);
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
			int num = Target.model.pos.ManhattanDistanceTo(beforeDamageParam.Target.model.pos);
			if (num > _distance)
			{
				int origin = Target.model.GetOrigin(AttributeType.Destroy);
				int num2 = Mathf.RoundToInt((float)(origin * _addDestroy) * 0.01f);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num2;
			}
			RawRemoveBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, Target, null, StatusId);
		}
	}
}
