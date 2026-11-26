using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CharacterFadeClip : PlayableAsset, ITimelineClipAsset
{
	public enum FadeMode
	{
		None,
		Show,
		Hide
	}

	public FadeMode fadeMode;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public float targetVisibility
	{
		get
		{
			if (fadeMode != FadeMode.Show)
			{
				return 0f;
			}
			return 1f;
		}
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CharacterFadeBehaviour>.Create(graph);
	}
}
