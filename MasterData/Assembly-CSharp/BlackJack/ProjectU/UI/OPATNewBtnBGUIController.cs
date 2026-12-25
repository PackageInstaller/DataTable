using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATNewBtnBGUIController : MonoBehaviour
{
	public Action<ILBOperationalActivityBase> m_onSelectActivity;

	public CommonUIStateController m_statePosCtrl;

	public CommonUIStateController m_stateSizeCtrl;

	public ButtonEx m_button;

	public Text m_titleTxt;

	public GameObject m_redMark;

	public ulong ActivityInstanceId { get; private set; }

	public ILBOperationalActivityBase ActivityInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024xZD(ActivityInstanceId);
		}
	}

	private void Awake()
	{
		m_statePosCtrl = transform.GetComponent<CommonUIStateController>();
		m_stateSizeCtrl = transform.Find("Detail").GetComponent<CommonUIStateController>();
		m_button = m_stateSizeCtrl.gameObject.GetComponent<ButtonEx>();
		m_titleTxt = transform.Find("Detail/Text").GetComponent<Text>();
		m_button.onClick.AddListener(BtnClick);
		m_redMark = transform.Find("Detail/RedMark").gameObject;
	}

	public static string GetSizeCtrlName(int p1)
	{
		p1 %= 4;
		switch (p1)
		{
		case 0:
			return "Small";
		case 1:
		case 3:
			return "Middle";
		default:
			return "Big";
		}
	}

	public static string GetPosCtrlName(int p1)
	{
		p1 %= 4;
		switch (p1)
		{
		case 0:
			return "Middle";
		case 1:
		case 3:
			return "Left";
		default:
			return "Right";
		}
	}

	public static void UpdateStateCtrls(CommonUIStateController p1, CommonUIStateController p2, int p3)
	{
		p1.SetToUIStateExtra(GetPosCtrlName(p3));
		p2.SetToUIStateExtra(GetSizeCtrlName(p3));
	}

	public static void UpdateTitle(Text p1, ILBOperationalActivityBase p2)
	{
		p1.text = ((p2 != null) ? ConfigDataUtils._0024Shb(p2._0024Fke().TitleStrKey) : p1.text);
	}

	public void UpdateInfo(ILBOperationalActivityBase p1)
	{
		ActivityInstanceId = p1?._0024Eke() ?? 0;
		m_redMark.SetActiveSafely(OperateActivityUIUtil.HaveRedPoint(p1));
		UpdateStateCtrls(m_statePosCtrl, m_stateSizeCtrl, transform.GetSiblingIndex());
		UpdateTitle(m_titleTxt, p1);
	}

	private void BtnClick()
	{
		if (m_onSelectActivity != null)
		{
			m_onSelectActivity(ActivityInfo);
		}
	}
}
