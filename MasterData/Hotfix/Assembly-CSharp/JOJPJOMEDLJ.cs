using UnityEngine;
using UnityEngine.Playables;

public class JOJPJOMEDLJ : PlayableBehaviour
{
	public GlobalSceneColorClip LPGLJLFKGKP;

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		if (LPGLJLFKGKP != null)
		{
			double time = GJIMKFDJNAL.GetTime();
			double duration = GJIMKFDJNAL.GetDuration();
			float time2 = 0f;
			if (duration > 0.0)
			{
				time2 = Mathf.Clamp01((float)(time / duration));
			}
			Shader.SetGlobalFloat(GlobalSceneColorController._GlobalSceneColorWeight, 1f);
			Shader.SetGlobalColor(GlobalSceneColorController._GlobalSceneColor, LPGLJLFKGKP.colorLifetime.Evaluate(time2));
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		if (!(LPGLJLFKGKP != null) || !LPGLJLFKGKP.dontRevertWhenClipEnd)
		{
			Shader.SetGlobalFloat(GlobalSceneColorController._GlobalSceneColorWeight, 0f);
			Shader.SetGlobalColor(GlobalSceneColorController._GlobalSceneColor, Color.white);
		}
	}
}
