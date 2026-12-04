using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_FakeDead : SkillEffective
{
	protected override bool attackDead => true;

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		DeadComponent component = target.GetComponent<DeadComponent>(ETComponentType.DeadComponent);
		if (component != null)
		{
			component.fakeDead = true;
		}
		return null;
	}
}
