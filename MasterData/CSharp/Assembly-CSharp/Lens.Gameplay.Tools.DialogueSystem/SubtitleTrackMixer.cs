using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.DialogueSystem;

public class SubtitleTrackMixer : PlayableBehaviour
{
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		SubtitleMiddleware subtitleMiddleware = playerData as SubtitleMiddleware;
		if (!subtitleMiddleware)
		{
			return;
		}
		string text = "";
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (playable.GetInputWeight(i) > 0f)
			{
				text = ((ScriptPlayable<SubtitleBehaviour>)playable.GetInput(i)).GetBehaviour().subtitleText;
			}
		}
		subtitleMiddleware.ShowSubtitle(text);
	}
}
