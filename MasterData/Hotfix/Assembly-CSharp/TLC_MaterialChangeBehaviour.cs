using Framework.Helper;
using UnityEngine.Playables;

public class TLC_MaterialChangeBehaviour : PlayableBehaviour
{
	public string MatModifier;

	public float Duration;

	public CommonModel Model;

	public override void OnBehaviourPlay(Playable playable, FrameData frameData)
	{
		base.OnBehaviourPlay(playable, frameData);
		if (!(Model == null) && !MatModifier.IsNullOrEmpty())
		{
			ModelMatModifier modelMatModifier = ModelMatModifier.Get(MatModifier);
			if (modelMatModifier != null)
			{
				Model.AddMatModifier(modelMatModifier, Duration);
			}
		}
	}
}
