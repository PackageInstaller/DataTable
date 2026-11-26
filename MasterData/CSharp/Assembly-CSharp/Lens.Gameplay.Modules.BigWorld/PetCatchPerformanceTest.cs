using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchPerformanceTest : MonoBehaviour
{
	public ModelControl[] modelControls;

	private RealTimePetCatchPerformance m_performance;

	private void Awake()
	{
		m_performance = new RealTimePetCatchPerformance();
	}

	private void OnDestroy()
	{
		if (m_performance != null)
		{
			m_performance.Exit();
			m_performance = null;
		}
	}
}
