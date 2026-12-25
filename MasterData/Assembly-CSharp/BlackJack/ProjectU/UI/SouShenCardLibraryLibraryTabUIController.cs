using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardLibraryLibraryTabUIController : UIControllerBase
{
	private SouShenCardType m_cardType;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNumText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMask;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public SouShenCardType CardType => m_cardType;

	public event Action<SouShenCardType> EventOnButtonClick;

	public void InitTab(SouShenCardType p1)
	{
		m_cardType = p1;
		EventOnButtonClick = null;
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
		}
	}

	public void UpdateTab(SouShenCardType p1, int p2)
	{
		m_cardNumText.SetTextSafely(p2);
		m_stateCtrl.SetToUIStateExtra((m_cardType == p1) ? "Select" : "Normal");
		ENSouShenCardGroupCardType eNCardType = SouShenUIUtility.GetENCardType(m_cardType);
		List<int> p3 = new List<int>();
		SouShenCardGroupEditUtil.GetCardIdList(eNCardType, ref p3, ENSouShenCardGroupViewType.Have);
		bool p4 = false;
		for (int i = 0; i < p3.Count; i++)
		{
			if (SouShenCardGroupEditUtil.HaveRedPoint(eNCardType, p3.get_Item(i)))
			{
				p4 = true;
				break;
			}
		}
		m_redMask.SetActiveSafely(p4);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_cardType);
		}
	}
}
