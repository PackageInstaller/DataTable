using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class WorldItemEffectChildActiveBehaviour : PlayableBehaviour
{
	private GameObject m_TrackBindingObject;

	private bool m_MissingChildLogged;

	public WorldItemEffectChildActiveClip clipAsset { get; set; }

	public GameObject owner { get; set; }

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_MissingChildLogged = false;
	}

	public override void OnGraphStop(Playable playable)
	{
		ResetState();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		ProcessActiveFrame(playerData);
	}

	public void ProcessFrameFromTrack(Playable playable, FrameData info, object playerData)
	{
		if (!(clipAsset == null) && !Mathf.Approximately(info.weight, 0f))
		{
			ProcessActiveFrame(playerData);
		}
	}

	public void CompensateToClipEnd(object playerData)
	{
		ProcessActiveFrame(playerData);
	}

	private void ProcessActiveFrame(object playerData)
	{
		if (clipAsset == null)
		{
			return;
		}
		GameObject gameObject = ResolveTrackBindingObject(playerData);
		if (m_TrackBindingObject != gameObject)
		{
			m_TrackBindingObject = gameObject;
			m_MissingChildLogged = false;
		}
		if (m_TrackBindingObject == null)
		{
			return;
		}
		string controllingChildPath = clipAsset.controllingChildPath;
		ItemEffectControl component = m_TrackBindingObject.GetComponent<ItemEffectControl>();
		if ((bool)component)
		{
			if (!component.SetEffectChildActive(controllingChildPath, clipAsset.active) && (bool)component.EffectControl && !m_MissingChildLogged)
			{
				LogMissingChild(controllingChildPath, component.EffectControl.gameObject);
			}
			return;
		}
		EffectControl component2 = m_TrackBindingObject.GetComponent<EffectControl>();
		if (!component2)
		{
			return;
		}
		if (string.IsNullOrEmpty(controllingChildPath))
		{
			component2.gameObject.SetActive(clipAsset.active);
			return;
		}
		Transform transform = component2.transform.Find(controllingChildPath);
		if (transform != null)
		{
			transform.gameObject.SetActive(clipAsset.active);
		}
		else if (!m_MissingChildLogged)
		{
			LogMissingChild(controllingChildPath, component2.gameObject);
		}
	}

	private static GameObject ResolveTrackBindingObject(object playerData)
	{
		return playerData as GameObject;
	}

	private void LogMissingChild(string path, GameObject effectRoot)
	{
		m_MissingChildLogged = true;
		MJLog.LogError("WorldItemEffectChildActiveBehaviour，找不到需要控制的特效子节点。Name: {0}, path: {1}", effectRoot.name, path, ELogModule.WorldItem);
	}

	private void ResetState()
	{
		m_TrackBindingObject = null;
		m_MissingChildLogged = false;
	}
}
