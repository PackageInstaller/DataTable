using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class MotionblurMixerV2 : PlayableBehaviour
{
	private MotionblurAssetV2 m_value = new MotionblurAssetV2();

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			playable.GetInputWeight(i);
			((ScriptPlayable<MotionblurAssetV2>)playable.GetInput(i)).GetBehaviour()?.SetVolumeProfile(playerData as VolumeProfile);
		}
	}
}
