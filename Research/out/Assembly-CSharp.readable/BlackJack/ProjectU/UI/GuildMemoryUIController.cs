using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildMemoryUIController : UIControllerBase
{
	public List<GuildLogInfo> m_tempLogs = new List<GuildLogInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/LiftDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_memoryScroll;

	[AutoBind("./Detail/LiftDescPanel/Viewport/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_memoryParent;

	[AutoBind("./Detail/LiftDescPanel/Viewport/Group/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_memoryItem;

	public event Action EventOnCloseBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnClick);
	}

	public void ShowInfo(IGuild p1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: true);
		if (p1 == null)
		{
			return;
		}
		IEnumerable<GuildLogInfo> collection = p1._0024wcC();
		m_tempLogs.Clear();
		m_tempLogs.AddRange(collection);
		m_tempLogs.Sort(SortLogByTime);
		StringBuilder stringBuilder = new StringBuilder();
		if (m_tempLogs.Count <= 0)
		{
			_ = DateTime.Now;
		}
		else
		{
			_ = m_tempLogs.get_Item(0).m_time;
		}
		int num = -1;
		int p2 = 0;
		for (int i = 0; i < m_tempLogs.Count; i++)
		{
			if (num >= 0 && (m_tempLogs.get_Item(i).m_time - m_tempLogs.get_Item(num).m_time).TotalMinutes < 30.0)
			{
				stringBuilder.AppendLine(m_tempLogs.get_Item(i)._0024Njb());
				continue;
			}
			if (num >= 0)
			{
				AddLog(m_tempLogs.get_Item(num).m_time, stringBuilder.ToString(), p2++);
			}
			num = i;
			stringBuilder.Length = 0;
			stringBuilder.AppendLine(m_tempLogs.get_Item(i)._0024Njb());
		}
		if (stringBuilder.Length > 0 && num < m_tempLogs.Count)
		{
			AddLog(m_tempLogs.get_Item(num).m_time, stringBuilder.ToString(), p2++);
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_memoryParent, p2);
		m_memoryScroll.verticalNormalizedPosition = 0f;
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: false);
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private int SortLogByTime(GuildLogInfo p1, GuildLogInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			return 0;
		}
		if (!(p1.m_time > p2.m_time))
		{
			return -1;
		}
		return 1;
	}

	private void AddLog(DateTime p1, string p2, int p3)
	{
		Transform transform = null;
		p2 = p2.TrimEnd(Environment.NewLine.ToCharArray());
		transform = ((m_memoryParent.transform.childCount <= p3) ? GameObjectInstanteUtil.Instantiate(m_memoryParent.transform.GetChild(0).gameObject, m_memoryParent.transform, p3: false).transform : m_memoryParent.transform.GetChild(p3));
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		transform.Find("Time/FrameImage/Text").GetComponent<Text>().text = string.Format(text + " {2:D2}:{3:D2}", p1.Month, p1.Day, p1.TimeOfDay.Hours, p1.TimeOfDay.Minutes);
		transform.Find("DescText").GetComponent<Text>().text = p2;
	}
}
