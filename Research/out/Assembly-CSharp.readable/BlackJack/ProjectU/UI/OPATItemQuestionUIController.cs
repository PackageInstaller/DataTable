using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATItemQuestionUIController : MonoBehaviour
{
	protected ActivityParam m_itemMissionInfo;

	protected Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	public ButtonEx m_button;

	public CommonUIStateController m_stateCtrl;

	public Text m_contentTxt;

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
		m_button = GetComponent<ButtonEx>();
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_contentTxt = transform.Find("Text").GetComponent<Text>();
		m_button.onClick.AddListener(OnGetBtnClick);
	}

	public void SetInfo(ILBOperationalActivityBase p1, ActivityParam p2, Action<ILBOperationalActivityBase, ActivityParam> p3)
	{
		m_itemMissionInfo = p2;
		ActivityInstanceId = p1?._0024Eke() ?? 0;
		m_onPanelItemClickCb = p3;
		if (p1 != null && p2 != null)
		{
			m_contentTxt.text = OperateActivityUIUtil.GetMissionItemText(p1, p2);
			bool flag = OperateActivityUIUtil.GetMissionStatus(p1, p2) == OperationalActivityMissionStatus.Completed;
			bool flag2 = OperateActivityUIUtil.IsMissionUnLock(p1, p2);
			string p4;
			if (flag2)
			{
				p4 = (flag ? "Got" : "Goto");
			}
			else
			{
				p4 = "Lock";
			}
			m_button.interactable = flag2 && !flag;
			m_stateCtrl.SetToUIStateExtra(p4);
		}
	}

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, m_itemMissionInfo);
		}
	}
}
