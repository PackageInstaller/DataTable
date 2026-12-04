using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ModifyCurrentDamageTagAction)]
public class ModifyCurrentDamageTagAction : SkillActionBase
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
			RealModifyDamage(applyDamageInfo, Config);
		}
	}

	protected void RealModifyDamage(ApplyDamageInfo? applyDamageInfo, SkillActionConfig Config)
	{
		if (applyDamageInfo == null)
		{
			return;
		}
		if (Config.ActionParamA.GetByIndex(0) == 0)
		{
			if (applyDamageInfo.DamageTags == null)
			{
				applyDamageInfo.DamageTags = CollectionPool<List<int>, int>.Get();
			}
			{
				foreach (int item in Config.ActionParamB)
				{
					if (!applyDamageInfo.DamageTags.Contains(item))
					{
						applyDamageInfo.DamageTags.Add(item);
					}
				}
				return;
			}
		}
		if (applyDamageInfo.DamageTags == null)
		{
			return;
		}
		foreach (int item2 in Config.ActionParamB)
		{
			applyDamageInfo.DamageTags.Remove(item2);
		}
	}
}
