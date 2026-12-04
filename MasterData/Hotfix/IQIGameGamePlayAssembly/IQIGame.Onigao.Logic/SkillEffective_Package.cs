using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Package : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Package_ConfigData skillEffective_Package_ConfigData)
		{
			return PackageOnExecute(skillEffective_Package_ConfigData.actions, target, ref context, effectiveIndex);
		}
		return null;
	}

	public static ISerializeCustomPOD PackageOnExecute(List<SkillActionNode> actions, Unit rTarget, ref SkillEffectiveContext rContext, int effectiveIndex)
	{
		SkillEffectivePackageResponse skillEffectivePackageResponse = ClassPool.Get<SkillEffectivePackageResponse>();
		for (int i = 0; i < actions.Count; i++)
		{
			SkillActionNode skillActionNode = actions.get_Item(i);
			SkillEffectiveResponse rSkillResp = SkillFactory.GetEffective((ESkillEffectiveType)skillActionNode.actionType).ActionExecute(null, skillActionNode, rTarget, ref rContext, effectiveIndex);
			skillEffectivePackageResponse.Add(rTarget.guid, rSkillResp);
		}
		return skillEffectivePackageResponse;
	}
}
