using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelCityIdScript : MonoBehaviour
{
	[Header("游历城市ID")]
	public int m_cityId;

	[Header("游历城市ID正确性检查（Editor）")]
	public bool m_checkCityIdValidInEditor = true;

	public void Start()
	{
	}
}
