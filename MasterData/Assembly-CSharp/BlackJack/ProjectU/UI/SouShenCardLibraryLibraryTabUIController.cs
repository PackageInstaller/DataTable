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

	public void InitTab(SouShenCardType _1)
	{
		m_cardType = _1;
		EventOnButtonClick = null;
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
		}
	}

	public void UpdateTab(SouShenCardType _1, int _1)
	{
		m_cardNumText.SetTextSafely(_1);
		m_stateCtrl.SetToUIStateExtra((m_cardType == _1) ? "Select" : "Normal");
		ENSouShenCardGroupCardType eNCardType = SouShenUIUtility.GetENCardType(m_cardType);
		List<int> _2 = new List<int>();
		SouShenCardGroupEditUtil.GetCardIdList(eNCardType, ref _2, ENSouShenCardGroupViewType.Have);
		bool flag = false;
		for (int i = 0; i < _2.Count; i++)
		{
			if (SouShenCardGroupEditUtil.HaveRedPoint(eNCardType, _2.get_Item(i)))
			{
				flag = true;
				break;
			}
		}
		m_redMask.SetActiveSafely(flag);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_cardType);
		}
	}
}
