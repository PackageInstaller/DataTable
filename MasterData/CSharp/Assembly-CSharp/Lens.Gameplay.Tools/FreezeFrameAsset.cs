using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class FreezeFrameAsset : PlayableBehaviour
{
	public bool freezing;

	private bool m_init;

	private GameObject m_object;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		Release();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (!m_init)
		{
			m_init = true;
			m_object = new GameObject("[Temp]");
			m_object.AddComponent<FreezeCurrentFrame>();
		}
		FreezeCurrentFrame.m_Freezing = freezing;
	}

	private void Release()
	{
		if (m_init)
		{
			UnityEngine.Object.DestroyImmediate(m_object);
			m_init = false;
		}
	}
}
