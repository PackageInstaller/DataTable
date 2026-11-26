using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("大世界物件/物件特效粒子管理")]
public class WorldItemControlParticleSystemClip : PlayableAsset, ITimelineClipAsset
{
	private GameObject m_EffectRoot;

	private ParticleSystem m_ControllingParticleSystem;

	[SerializeField]
	private string m_ControllingParticleSystemPath;

	[SerializeField]
	private bool m_StayActiveWhenComplete;

	public ParticleSystem controllingParticleSystem => m_ControllingParticleSystem;

	public string controllingParticleSystemPath => m_ControllingParticleSystemPath;

	public bool stayActiveWhenComplete => m_StayActiveWhenComplete;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<WorldItemControlParticleSystemBehaviour> scriptPlayable = ScriptPlayable<WorldItemControlParticleSystemBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().clipAsset = this;
		scriptPlayable.GetBehaviour().owner = owner;
		return scriptPlayable;
	}

	private void OnControllingParticleSystemsChanged()
	{
		m_ControllingParticleSystemPath = GetPathToRoot(m_EffectRoot, m_ControllingParticleSystem);
	}

	private string GetPathToRoot(GameObject root, ParticleSystem particleSystem)
	{
		if (root == null || particleSystem == null)
		{
			return string.Empty;
		}
		string text = particleSystem.gameObject.name;
		Transform parent = particleSystem.transform.parent;
		while (parent != null && parent != root.transform)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		return text;
	}
}
