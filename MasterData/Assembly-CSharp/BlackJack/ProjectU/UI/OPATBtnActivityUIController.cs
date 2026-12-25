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
			return projectUPlayerContext.GamePlayer._0024xZD(ActivityInstanceId);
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
				m_activityIdText.SetActiveSafely(p2: true);
			}
			else
			{
				m_activityIdText.SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdateInfo(ILBOperationalActivityBase p1)
	{
		ActivityInstanceId = p1?._0024Eke() ?? 0;
		RefreshRedPoint();
		m_title.text = ((p1 != null) ? ConfigDataUtils._0024Shb(p1._0024Fke().TitleStrKey) : m_title.text);
		DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
		ConfigDataOperationalPanelParam configDataOperationalPanelParam = ((p1 != null && p1._0024Fke() != null) ? ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(p1._0024Fke().PanelParam) : null);
		bool flag = configDataOperationalPanelParam != null && configDataOperationalPanelParam.TimeShow == OperationalTimeShowType.OperationalTimeShowType_Show;
		if (flag)
		{
			TimeSpan p2 = p1._0024Hke() - dateTime;
			if (p2.Days > 0)
			{
				m_time.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalActivityRemainTime), UIUtility.TimeSpanToStringJustDay(p2));
			}
			else
			{
				m_time.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalActivityRemainTime), UIUtility.TimeSpanToString2(p2));
			}
		}
		m_time.SetActiveSafely(flag);
		if (GMManager.Instance.IsOpen && m_activityIdText != null && p1 != null && p1._0024Fke() != null)
		{
			m_activityIdText.text = p1._0024Fke().ID.ToString();
		}
	}

	public void RefreshRedPoint()
	{
		ILBOperationalActivityBase p = GameStaticVar.gamePlayer._0024xZD(ActivityInstanceId);
		m_redMark.SetActiveSafely(OperateActivityUIUtil.HaveRedPoint(p));
	}

	public void UpdateSelect(ILBOperationalActivityBase p1)
	{
		bool flag = p1 != null && p1._0024Eke() == ActivityInstanceId;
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
