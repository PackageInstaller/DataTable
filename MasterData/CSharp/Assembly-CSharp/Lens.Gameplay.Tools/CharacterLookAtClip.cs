using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CharacterLookAtClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public CharacterLookAtPlayable settingsTemplate = new CharacterLookAtPlayable();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CharacterLookAtPlayable>.Create(graph, settingsTemplate);
	}
}
