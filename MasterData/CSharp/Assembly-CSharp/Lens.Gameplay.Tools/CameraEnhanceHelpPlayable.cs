using System;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CameraEnhanceHelpPlayable : PlayableBehaviour
{
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
	}
}
