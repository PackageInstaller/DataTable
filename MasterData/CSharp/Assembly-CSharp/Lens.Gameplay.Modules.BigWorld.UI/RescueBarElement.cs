using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class RescueBarElement : MonoBehaviour
{
	public TextMeshProUGUI m_NumText;

	public void Fill(float percent)
	{
		m_NumText.text = (int)math.ceil(percent * 100f) + "%";
	}
}
