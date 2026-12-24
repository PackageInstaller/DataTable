namespace Slate
{
	public abstract class StoryFlowAnimatorBlendTrack<TClip> : StoryFlowAnimatorBlendTrackBase where TClip : StoryFlowBlendableAnimationClip
	{
		protected override void CollectBlendableAnimationClips(List<StoryFlowBlendableAnimationClip> results)
		{
			if (((CutsceneTrack)(this)).clips == null)
			{
				return;
			}
			foreach (ActionClip item in ((CutsceneTrack)(this)).clips)
			{
				TClip val = item as TClip;
				if ((UnityEngine.Object)(val) != (UnityEngine.Object)(null) && ((Behaviour)(val)).enabled)
				{
					results.Add(val);
				}
			}
		}

		protected void CollectTypedBlendableAnimationClips(List<TClip> results)
		{
			if (((CutsceneTrack)(this)).clips == null || results == null)
			{
				return;
			}
			for (int i = 0; i < ((CutsceneTrack)(this)).clips.Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				TClip val = ((CutsceneTrack)(this)).clips[i] as TClip;
				if ((UnityEngine.Object)(val) != (UnityEngine.Object)(null))
				{
					results.Add(val);
				}
			}
		}
	}
}
