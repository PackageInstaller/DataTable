using UnityEngine;

namespace Koenigz.PerfectCulling;

public abstract class SamplingProviderBase : MonoBehaviour, IActiveSamplingProvider
{
	private PerfectCullingBakingBehaviour m_behaviour;

	public abstract string Name { get; }

	protected virtual void OnEnable()
	{
		if (m_behaviour == null)
		{
			m_behaviour = GetComponent<PerfectCullingBakingBehaviour>();
		}
	}

	protected virtual void OnDisable()
	{
		if (m_behaviour == null)
		{
			m_behaviour = GetComponent<PerfectCullingBakingBehaviour>();
		}
	}

	public abstract void InitializeSamplingProvider();

	public abstract bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos);
}
