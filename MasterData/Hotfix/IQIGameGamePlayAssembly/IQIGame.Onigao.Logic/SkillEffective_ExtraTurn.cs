using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtraTurn : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_ExtraTurn_ConfigData skillEffective_ExtraTurn_ConfigData)
		{
			BattleTurnQueueController queueCtrl = target.battle.playCtrl.queueCtrl;
			if (skillEffective_ExtraTurn_ConfigData.remove)
			{
				queueCtrl.RemoveExtraTurn(target, skillEffective_ExtraTurn_ConfigData.count);
			}
			else
			{
				queueCtrl.AddExtraTurn(target, skillEffective_ExtraTurn_ConfigData.count);
			}
		}
		return null;
	}
}
