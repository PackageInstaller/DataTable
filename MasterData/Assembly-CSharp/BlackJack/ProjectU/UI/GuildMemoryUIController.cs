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

	public void ShowInfo(IGuild _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		if (_1 == null)
		{
			return;
		}
		IEnumerable<GuildLogInfo> collection = _1._0024fxc();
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
		int num2 = 0;
		for (int i = 0; i < m_tempLogs.Count; i++)
		{
			if (num >= 0 && (m_tempLogs.get_Item(i).m_time - m_tempLogs.get_Item(num).m_time).TotalMinutes < 30.0)
			{
				stringBuilder.AppendLine(m_tempLogs.get_Item(i)._0024fIb());
				continue;
			}
			if (num >= 0)
			{
				AddLog(m_tempLogs.get_Item(num).m_time, stringBuilder.ToString(), num2++);
			}
			num = i;
			stringBuilder.Length = 0;
			stringBuilder.AppendLine(m_tempLogs.get_Item(i)._0024fIb());
		}
		if (stringBuilder.Length > 0 && num < m_tempLogs.Count)
		{
			AddLog(m_tempLogs.get_Item(num).m_time, stringBuilder.ToString(), num2++);
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_memoryParent, num2);
		m_memoryScroll.verticalNormalizedPosition = 0f;
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private int SortLogByTime(GuildLogInfo _1, GuildLogInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return 0;
		}
		if (!(_1.m_time > _1.m_time))
		{
			return -1;
		}
		return 1;
	}

	private void AddLog(DateTime _1, string _1, int _1)
	{
		Transform transform = null;
		_1 = _1.TrimEnd(Environment.NewLine.ToCharArray());
		transform = ((m_memoryParent.transform.childCount <= _1) ? GameObjectInstanteUtil.Instantiate(m_memoryParent.transform.GetChild(0).gameObject, m_memoryParent.transform, _1: false).transform : m_memoryParent.transform.GetChild(_1));
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		transform.Find("Time/FrameImage/Text").GetComponent<Text>().text = string.Format(text + " {2:D2}:{3:D2}", _1.Month, _1.Day, _1.TimeOfDay.Hours, _1.TimeOfDay.Minutes);
		transform.Find("DescText").GetComponent<Text>().text = _1;
	}
}
