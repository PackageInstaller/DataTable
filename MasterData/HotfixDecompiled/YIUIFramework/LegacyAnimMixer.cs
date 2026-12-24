public class LegacyAnimMixer : PlayableBehaviour
{
	private double[] _starts;

	private float[] _lengths;

	private bool _atZeroSampled;

	public void Init(double[] starts, float[] lengths)
	{
		if (WrappersManagerImpl.IsPatched(1))
		{
			WrappersManagerImpl.GetPatch(1).__Gen_Wrap_0(this, starts, lengths);
			return;
		}
		_starts = starts;
		_lengths = lengths;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (WrappersManagerImpl.IsPatched(2))
		{
			WrappersManagerImpl.GetPatch(2).__Gen_Wrap_7(this, playable, info, playerData);
			return;
		}
		Animation animation = playerData as Animation;
		if (animation == null || _starts == null)
		{
			return;
		}
		double time = playable.GetTime();
		if (time <= 0.0001)
		{
			if (!_atZeroSampled)
			{
				_atZeroSampled = true;
				SampleAllToZero(playable, animation);
			}
		}
		else
		{
			_atZeroSampled = false;
			SampleBoundary(playable, animation, time);
		}
	}

	private void SampleAllToZero(Playable playable, Animation anim)
	{
		if (WrappersManagerImpl.IsPatched(3))
		{
			WrappersManagerImpl.GetPatch(3).__Gen_Wrap_5(this, playable, anim);
			return;
		}
		Animation anim2 = anim;
		ForeachClip(playable, (Playable input, LegacyAnimPlayable behaviour, int i) =>
		{
			behaviour.SampleBoundary(anim2, 0f);
			return true;
		});
	}

	private void SampleBoundary(Playable playable, Animation anim, double directorTime)
	{
		if (WrappersManagerImpl.IsPatched(9))
		{
			WrappersManagerImpl.GetPatch(9).__Gen_Wrap_6(this, playable, anim, directorTime);
			return;
		}
		double directorTime2 = directorTime;
		Animation anim2 = anim;
		ForeachClip(playable, (Playable input, LegacyAnimPlayable behaviour, int i) =>
		{
			double num = directorTime2 - _starts[i];
			float normalizedTime;
			if (num < 0.0)
			{
				normalizedTime = 0f;
			}
			else
			{
				if (!(num >= (double)_lengths[i]))
				{
					return false;
				}
				normalizedTime = 1f;
			}
			behaviour.SampleBoundary(anim2, normalizedTime);
			return true;
		});
	}

	private void ForeachClip(Playable playable, Func<Playable, LegacyAnimPlayable, int, bool> sample)
	{
		if (WrappersManagerImpl.IsPatched(8))
		{
			WrappersManagerImpl.GetPatch(8).__Gen_Wrap_5(this, playable, sample);
			return;
		}
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (i >= _starts.Length || i >= _lengths.Length)
			{
				continue;
			}
			Playable input = playable.GetInput(i);
			if (input.IsValid())
			{
				LegacyAnimPlayable behaviour = ((ScriptPlayable<LegacyAnimPlayable>)input).GetBehaviour();
				if (behaviour != null && !(behaviour.clip == null))
				{
					sample(input, behaviour, i);
				}
			}
		}
	}

	public void <>iFixBaseProxy_ProcessFrame(Playable P0, FrameData P1, object P2)
	{
		base.ProcessFrame(P0, P1, P2);
	}
}
