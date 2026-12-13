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
			return projectUPlayerContext.GamePlayer._0024vYD(ActivityInstanceId);
		}
	}

	private void Awake()
	{
		m_button = GetComponent<ButtonEx>();
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_contentTxt = transform.Find("Text").GetComponent<Text>();
		m_button.onClick.AddListener(OnGetBtnClick);
	}

	public void SetInfo(ILBOperationalActivityBase _1, ActivityParam _1, Action<ILBOperationalActivityBase, ActivityParam> _1)
	{
		m_itemMissionInfo = _1;
		ActivityInstanceId = _1?._0024PIe() ?? 0;
		m_onPanelItemClickCb = _1;
		if (_1 != null && _1 != null)
		{
			m_contentTxt.text = OperateActivityUIUtil.GetMissionItemText(_1, _1);
			bool flag = OperateActivityUIUtil.GetMissionStatus(_1, _1) == OperationalActivityMissionStatus.Completed;
			bool flag2 = OperateActivityUIUtil.IsMissionUnLock(_1, _1);
			string text;
			if (flag2)
			{
				text = (flag ? "Got" : "Goto");
			}
			else
			{
				text = "Lock";
			}
			m_button.interactable = flag2 && !flag;
			m_stateCtrl.SetToUIStateExtra(text);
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
