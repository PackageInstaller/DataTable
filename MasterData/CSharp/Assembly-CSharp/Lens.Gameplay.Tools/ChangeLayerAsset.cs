using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class ChangeLayerAsset : PlayableBehaviour
{
	[SerializeField]
	[Layer]
	public int layer;

	private bool m_inited;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_inited)
		{
			m_inited = false;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (playerData != null)
		{
			GameObject gameObject = playerData as GameObject;
			if (!m_inited)
			{
				m_inited = true;
				ChangeGameObjectLayer(gameObject);
			}
		}
	}

	private void ChangeGameObjectLayer(GameObject gameObject)
	{
		if (!(gameObject != null))
		{
			return;
		}
		gameObject.layer = layer;
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			Transform child = gameObject.transform.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				ChangeGameObjectLayer(child.gameObject);
			}
		}
	}
}
