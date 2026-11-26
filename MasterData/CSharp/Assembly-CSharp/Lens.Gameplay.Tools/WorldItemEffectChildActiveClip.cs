using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("大世界物件/物件特效子节点开关")]
public class WorldItemEffectChildActiveClip : PlayableAsset, ITimelineClipAsset
{
	private GameObject m_EffectRoot;

	private GameObject m_ControllingChild;

	[SerializeField]
	private string m_ControllingChildPath;

	[SerializeField]
	private bool m_Active = true;

	public string controllingChildPath => m_ControllingChildPath;

	public bool active => m_Active;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<WorldItemEffectChildActiveBehaviour> scriptPlayable = ScriptPlayable<WorldItemEffectChildActiveBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().clipAsset = this;
		scriptPlayable.GetBehaviour().owner = owner;
		return scriptPlayable;
	}

	private void OnControllingChildChanged()
	{
		m_ControllingChildPath = GetPathToRoot(m_EffectRoot, m_ControllingChild);
	}

	private static string GetPathToRoot(GameObject root, GameObject child)
	{
		if (root == null || child == null)
		{
			return string.Empty;
		}
		string text = child.name;
		Transform parent = child.transform.parent;
		while (parent != null && parent != root.transform)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		if (!(parent == root.transform))
		{
			return string.Empty;
		}
		return text;
	}
}
