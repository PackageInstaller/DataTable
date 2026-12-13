using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATBtnActivityUIController : MonoBehaviour
{
	public Action<ILBOperationalActivityBase> EventActivityBtnClickCb;

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_btn;

	public Text m_title;

	public Text m_time;

	public GameObject m_redMark;

	public Text m_activityIdText;

	public ulong ActivityInstanceId { get; private set; }

	public ILBOperationalActivityBase ActivityInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024DTD(ActivityInstanceId);
		}
	}

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_btn = GetComponent<ButtonEx>();
		m_btn.OnClick.AddListener(BtnClick);
		m_title = transform.Find("NameText").GetComponent<Text>();
		m_time = transform.Find("TimeText").GetComponent<Text>();
		m_redMark = transform.Find("RedMark").gameObject;
		m_activityIdText = transform.Find("ActivityIdText").GetComponent<Text>();
		if (m_activityIdText != null)
		{
			if (GMManager.Instance.IsOpen)
			{
				m_activityIdText.SetActiveSafely(_1: true);
			}
			else
			{
				m_activityIdText.SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdateInfo(ILBOperationalActivityBase _1)
	{
		ActivityInstanceId = _1?._0024DCe() ?? 0;
		RefreshRedPoint();
		m_title.text = ((_1 != null) ? ConfigDataUtils._0024kGb(_1._0024ECe().TitleStrKey) : m_title.text);
		DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ((_1 != null && _1._0024ECe() != null) ? ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(_1._0024ECe().PanelParam) : null);
		bool flag = configDataOperationalPanelParam != null && configDataOperationalPanelParam.TimeShow == OperationalTimeShowType.OperationalTimeShowType_Show;
		if (flag)
		{
			TimeSpan timeSpan = _1._0024GCe() - dateTime;
			if (timeSpan.Days > 0)
			{
				m_time.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityRemainTime), UIUtility.TimeSpanToStringJustDay(timeSpan));
			}
			else
			{
				m_time.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityRemainTime), UIUtility.TimeSpanToString2(timeSpan));
			}
		}
		m_time.SetActiveSafely(flag);
		if (GMManager.Instance.IsOpen && m_activityIdText != null && _1 != null && _1._0024ECe() != null)
		{
			m_activityIdText.text = _1._0024ECe().ID.ToString();
		}
	}

	public void RefreshRedPoint()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024DTD(ActivityInstanceId);
		m_redMark.SetActiveSafely(OperateActivityUIUtil.HaveRedPoint(iLBOperationalActivityBase));
	}

	public void UpdateSelect(ILBOperationalActivityBase _1)
	{
		bool flag = _1 != null && _1._0024DCe() == ActivityInstanceId;
		int num = transform.GetSiblingIndex() % 2;
		string text = ((num == 0) ? "Select1" : "Select2");
		string text2 = ((num == 0) ? "Unselect1" : "Unselect2");
		m_stateCtrl.SetToUIStateExtra(flag ? text : text2);
	}

	private void BtnClick()
	{
		if (EventActivityBtnClickCb != null)
		{
			EventActivityBtnClickCb(ActivityInfo);
		}
	}
}
