using UnityEngine;

public class SkillStatus342 : WarningFieldStatus100
{
	public override void OnWarningCheck(int id, IParam param)
	{
		if (Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return;
		}
		if (Target.model.AttackDisabled)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("攻击被禁用了，不能触发警戒");
			}
			return;
		}
		AttackWarningCheckParam attackWarningCheckParam = param as AttackWarningCheckParam;
		BaseUnitCtrl target = attackWarningCheckParam.Target;
		if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warningPos))
		{
			_attacker.view.bottomBar?.ShowWarningAlert();
			WaitPerformData.Create(attackWarningCheckParam.PerformData, Define.WarningAlertShowTime);
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, _attackTimelineName, _statusInfo.AppendStatus);
			PreviewUnit previewAttacker = attackWarningCheckParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			if (!DamageHelper.IsDodge(previewAttacker))
			{
				RawAddBuffCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, Target, statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
