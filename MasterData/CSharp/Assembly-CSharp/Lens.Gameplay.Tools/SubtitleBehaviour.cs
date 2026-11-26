using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class SubtitleBehaviour : PlayableBehaviour
{
	public string subtitleText;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		SubtitleMiddleware subtitleMiddleware = playerData as SubtitleMiddleware;
		if ((bool)subtitleMiddleware)
		{
			subtitleMiddleware.ShowSubtitle(subtitleText);
		}
	}
}
