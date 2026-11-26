using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemCollisionWindowTrackMixer : PlayableBehaviour
{
	private WorldItemCollisionWindowReceiver m_Receiver;

	public GameObject owner;

	public override void ProcessFrame(UnityEngine.Playables.Playable playable, FrameData info, object playerData)
	{
		if (!Application.isPlaying || !TryResolveReceiver())
		{
			return;
		}
		bool collisionActive = false;
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (!(playable.GetInputWeight(i) <= 0f))
			{
				collisionActive = true;
				break;
			}
		}
		m_Receiver.SetCollisionActive(collisionActive);
	}

	public override void OnGraphStop(UnityEngine.Playables.Playable playable)
	{
		ReleaseReceiver();
	}

	public override void OnPlayableDestroy(UnityEngine.Playables.Playable playable)
	{
		ReleaseReceiver();
	}

	private bool TryResolveReceiver()
	{
		if (m_Receiver != null)
		{
			return true;
		}
		if (owner == null)
		{
			return false;
		}
		m_Receiver = owner.GetComponentInParent<WorldItemCollisionWindowReceiver>();
		if (m_Receiver == null)
		{
			m_Receiver = owner.GetComponentInChildren<WorldItemCollisionWindowReceiver>(includeInactive: true);
		}
		return m_Receiver != null;
	}

	private void ReleaseReceiver()
	{
		if (m_Receiver != null)
		{
			m_Receiver.SetCollisionActive(active: false);
		}
		m_Receiver = null;
	}
}
