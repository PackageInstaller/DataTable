using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditSelectConditionUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Text m_contentTxt;

	public Text m_numTxt;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_contentTxt = transform.Find("Text").GetComponent<Text>();
		m_numTxt = transform.Find("TextNum").GetComponent<Text>();
		m_numTxt.text = string.Empty;
	}

	public void UpdateText(string p1, bool p2 = false)
	{
		m_contentTxt.text = p1;
		m_stateCtrl.SetToUIStateExtra(p2 ? "Normal" : "Grey");
	}
}
