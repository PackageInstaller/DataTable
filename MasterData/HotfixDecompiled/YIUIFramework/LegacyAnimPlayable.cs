public class LegacyAnimPlayable : PlayableBehaviour
{
	public AnimationClip clip;

	private Animation _targetAnim;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (WrappersManagerImpl.IsPatched(13))
		{
			WrappersManagerImpl.GetPatch(13).__Gen_Wrap_7(this, playable, info, playerData);
			return;
		}
		_targetAnim = playerData as Animation;
		DoSample(playable);
	}

	public void SampleBoundary(Animation anim, float normalizedTime)
	{
		if (WrappersManagerImpl.IsPatched(6))
		{
			WrappersManagerImpl.GetPatch(6).__Gen_Wrap_3(this, anim, normalizedTime);
		}
		else if (!(anim == null) && !(clip == null))
		{
			SampleNormalizedTime(anim, clip, normalizedTime);
		}
	}

	private void DoSample(Playable playable)
	{
		if (WrappersManagerImpl.IsPatched(14))
		{
			WrappersManagerImpl.GetPatch(14).__Gen_Wrap_9(this, playable);
		}
		else if (!(_targetAnim == null) && !(clip == null))
		{
			string name = clip.name;
			if (_targetAnim.GetClip(name) == null)
			{
				_targetAnim.AddClip(clip, name);
			}
			AnimationState animationState = _targetAnim[name];
			animationState.weight = 1f;
			animationState.enabled = true;
			double time = playable.GetTime();
			animationState.normalizedTime = (float)(time / (double)clip.length);
			_targetAnim.Sample();
		}
	}

	private void SampleNormalizedTime(Animation anim, AnimationClip clip, float normalizedTime)
	{
		if (WrappersManagerImpl.IsPatched(7))
		{
			WrappersManagerImpl.GetPatch(7).__Gen_Wrap_2(this, anim, clip, normalizedTime);
		}
		else if (!(anim == null) && !(clip == null))
		{
			string name = clip.name;
			if (anim.GetClip(name) == null)
			{
				anim.AddClip(clip, name);
			}
			AnimationState animationState = anim[name];
			animationState.weight = 1f;
			animationState.enabled = true;
			animationState.normalizedTime = normalizedTime;
			anim.Sample();
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (WrappersManagerImpl.IsPatched(15))
		{
			WrappersManagerImpl.GetPatch(15).__Gen_Wrap_10(this, playable, info);
		}
		else if (_targetAnim != null && clip != null)
		{
			_targetAnim[clip.name].weight = 1f;
			_targetAnim[clip.name].enabled = true;
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (WrappersManagerImpl.IsPatched(16))
		{
			WrappersManagerImpl.GetPatch(16).__Gen_Wrap_9(this, playable);
		}
		else
		{
			SampleBoundary(_targetAnim, 1f);
		}
	}

	public void <>iFixBaseProxy_ProcessFrame(Playable P0, FrameData P1, object P2)
	{
		base.ProcessFrame(P0, P1, P2);
	}

	public void <>iFixBaseProxy_OnBehaviourPlay(Playable P0, FrameData P1)
	{
		base.OnBehaviourPlay(P0, P1);
	}

	public void <>iFixBaseProxy_OnPlayableDestroy(Playable P0)
	{
		base.OnPlayableDestroy(P0);
	}
}
