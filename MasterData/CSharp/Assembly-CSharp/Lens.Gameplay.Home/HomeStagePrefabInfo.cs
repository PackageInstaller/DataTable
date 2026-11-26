using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeStagePrefabInfo : MonoBehaviour
{
	[SerializeField]
	[InspectorName("家园阶段")]
	private int m_HomeStage;

	[SerializeField]
	[InspectorName("Step")]
	private int m_Step;

	public int HomeStage => m_HomeStage;

	public int Step => m_Step;

	public void SetInfo(int homeStage, int step)
	{
		m_HomeStage = homeStage;
		m_Step = step;
	}
}
