using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Prefab : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		SkillEffectivePackageResponse result = ClassPool.Get<SkillEffectivePackageResponse>();
		if (data.effectiveConfig.customConfig is SkillEffective_Prefab_ConfigData skillEffective_Prefab_ConfigData)
		{
			return SkillEffective_Package.PackageOnExecute(skillEffective_Prefab_ConfigData.package.actions, target, ref context, effectiveIndex);
		}
		return result;
	}
}
