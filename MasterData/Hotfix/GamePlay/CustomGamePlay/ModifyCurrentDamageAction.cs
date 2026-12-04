using CSnap.Math;
using CSnapCheat;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ModifyCurrentDamageAction)]
public class ModifyCurrentDamageAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill)
		{
			ApplyDamageInfo applyDamageInfo = null;
			if (executeParam.PassiveCommandArgs is OnHitCommandArgs onHitCommandArgs)
			{
				applyDamageInfo = onHitCommandArgs.CurApplyDamageInfo;
			}
			else if (executeParam.PassiveCommandArgs is OnGetHitCommandArgs onGetHitCommandArgs)
			{
				applyDamageInfo = onGetHitCommandArgs.CurApplyDamageInfo;
			}
			else if (executeParam.PassiveCommandArgs is OnBeforeGetDamageCommandArgs onBeforeGetDamageCommandArgs)
			{
				applyDamageInfo = onBeforeGetDamageCommandArgs.CurApplyDamageInfo;
			}
			else if (executeParam.PassiveCommandArgs is OnCauseDamageCommandArgs onCauseDamageCommandArgs)
			{
				applyDamageInfo = onCauseDamageCommandArgs.CurApplyDamageInfo;
			}
			else if (executeParam.PassiveCommandArgs is OnHurtCommandArgs onHurtCommandArgs)
			{
				applyDamageInfo = onHurtCommandArgs.CurApplyDamageInfo;
			}
			RealModifyDamage(applyDamageInfo, Config, executeParam);
		}
	}

	protected void RealModifyDamage(ApplyDamageInfo? applyDamageInfo, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (applyDamageInfo != null)
		{
			float changeNum = (float)Config.ActionParamA.GetByIndex(0) * 0.001f;
			EModifyType byIndex = (EModifyType)Config.ActionParamA.GetByIndex(1);
			ObscuredFloat totalDamageNum = applyDamageInfo.DamageNum.TotalDamageNum;
			applyDamageInfo.DamageNum.ChangeDamageNum(changeNum, byIndex);
			ObscuredFloat totalDamageNum2 = applyDamageInfo.DamageNum.TotalDamageNum;
			applyDamageInfo.RegisterBDDamageValue(executeParam.BDSource, math.max(0f, (float)totalDamageNum2 - (float)totalDamageNum));
		}
	}
}
