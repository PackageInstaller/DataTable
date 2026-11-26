namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public static class AnimatorTimelineUtility
{
	public static string GetBehaviorClass(string name)
	{
		return name switch
		{
			"AnimatorTimelineEffectBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineEffectBehavior", 
			"AnimatorTimelineAudioBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineAudioBehavior", 
			"AnimatorTimelineEntityGroupCountBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineEntityGroupCountBehavior", 
			"AnimatorTimelineFootAudioBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineFootAudioBehavior", 
			"AnimatorTimelineFrameFootAudioBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineFrameFootAudioBehavior", 
			"AnimatorTimelineEmoteBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineEmoteBehavior", 
			"AnimatorTimelineChangeAnimationOverrideBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineChangeAnimationOverrideBehavior", 
			"AnimatorTimelineBindModelBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineBindModelBehavior", 
			"AnimatorTimelineEventBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineEventBehavior", 
			"AnimatorTimelineMagicClothWeightBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineMagicClothWeightBehavior", 
			"AnimatorTimelineSpecialStateBehavior" => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.AnimatorTimelineSpecialStateBehavior", 
			_ => "Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.EmptyBehavior", 
		};
	}

	public static double StartTime(this IAnimatorTimelineBehavior animatorTimelineBehavior)
	{
		return (double)animatorTimelineBehavior.startFrame / 60.0;
	}

	public static double EndTime(this IAnimatorTimelineBehavior animatorTimelineBehavior)
	{
		return (double)animatorTimelineBehavior.endFrame / 60.0;
	}
}
