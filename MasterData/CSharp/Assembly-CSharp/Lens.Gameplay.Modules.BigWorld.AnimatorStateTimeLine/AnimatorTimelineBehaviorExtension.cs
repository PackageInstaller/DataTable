using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public static class AnimatorTimelineBehaviorExtension
{
	public static bool IsDomain(this IAnimatorTimelineBehavior animatorTimelineBehavior, EntityHandle handle, RuntimeStateMotion state)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity?.data == null || entity.data.animator == null || animatorTimelineBehavior.data == null || state == null)
		{
			return true;
		}
		if (state.runtimeMotion is RuntimeBlendTree runtimeBlendTree)
		{
			switch (animatorTimelineBehavior.data.effectBlendType)
			{
			case AnimatorTimelineBehaviorData.EEffectBlendType.StateName:
				return (animatorTimelineBehavior.data.childMotionMask | (1 << runtimeBlendTree.GetDomainMotionIndex())) == animatorTimelineBehavior.data.childMotionMask;
			case AnimatorTimelineBehaviorData.EEffectBlendType.Param:
				switch (runtimeBlendTree.blendType)
				{
				case BlendTreeType.Simple1D:
				{
					float value3 = entity.data.animator.GetFloat(AnimParamHash.ToHash(runtimeBlendTree.blendParameterName));
					foreach (AnimatorTimelineBehaviorData.EffectCondition effectCondition in animatorTimelineBehavior.data.effectConditions)
					{
						if (effectCondition.compareName == runtimeBlendTree.blendParameterName && !effectCondition.Pass(value3))
						{
							return false;
						}
					}
					break;
				}
				case BlendTreeType.SimpleDirectional2D:
				case BlendTreeType.FreeformDirectional2D:
				case BlendTreeType.FreeformCartesian2D:
				{
					float value = entity.data.animator.GetFloat(AnimParamHash.ToHash(runtimeBlendTree.blendParameterName));
					float value2 = entity.data.animator.GetFloat(AnimParamHash.ToHash(runtimeBlendTree.blendParameterName2));
					foreach (AnimatorTimelineBehaviorData.EffectCondition effectCondition2 in animatorTimelineBehavior.data.effectConditions)
					{
						if (effectCondition2.compareName == runtimeBlendTree.blendParameterName && !effectCondition2.Pass(value))
						{
							return false;
						}
						if (effectCondition2.compareName == runtimeBlendTree.blendParameterName2 && !effectCondition2.Pass(value2))
						{
							return false;
						}
					}
					break;
				}
				}
				return true;
			}
		}
		return true;
	}
}
