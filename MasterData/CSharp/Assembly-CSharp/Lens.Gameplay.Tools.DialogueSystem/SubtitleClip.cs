using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.DialogueSystem;

public class SubtitleClip : PlayableAsset
{
	public string subtitleText;

	[CanBeNull]
	private string m_tempSubtitleContent;

	[CanBeNull]
	public string tempSubtitleContent
	{
		get
		{
			return m_tempSubtitleContent;
		}
		set
		{
			m_tempSubtitleContent = value;
		}
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<SubtitleBehaviour> scriptPlayable = ScriptPlayable<SubtitleBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().subtitleText = subtitleText;
		return scriptPlayable;
	}
}
