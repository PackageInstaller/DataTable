using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFMissionBottomScoreTextUIController : MonoBehaviour
{
	public Text m_valueText;

	private void Awake()
	{
		m_valueText = transform.Find("ValuText").GetComponent<Text>();
	}

	public void UpdateInfo(int p1)
	{
		m_valueText.text = p1.ToString();
	}
}
