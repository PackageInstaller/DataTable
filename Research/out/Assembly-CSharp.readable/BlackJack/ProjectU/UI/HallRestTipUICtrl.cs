using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallRestTipUICtrl : UIControllerBase
{
	private Action m_endAction;

	private List<SouShenDayPeriod> m_showPeroid = new List<SouShenDayPeriod>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/Detail/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_textGroup;

	[AutoBind("./Root/Detail/TextGroup/ForwardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_forwardGroup;

	[AutoBind("./Root/Detail/TextGroup/BackGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_backGroup;

	[AutoBind("./Root/Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickButton;

	[AutoBind("./Root/Detail/TimeIconMask", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_timeIconMask;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(SouShenDayPeriod p1, SouShenDayPeriod p2, Action p3 = null)
	{
		m_endAction = p3;
		m_mainStateController.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_textGroup.SetToUIStateExtra("TurnText");
			ShowTimerAction(p1, p2);
		});
		SetGroupState(m_forwardGroup, p1);
		SetGroupState(m_backGroup, p2);
		SetGroupState(m_timeIconMask, p1);
		m_textGroup.SetToUIStateExtra("ForwardLoop");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_Morning);
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_Noon);
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_Evening);
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_MidNight);
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_Morning);
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_Noon);
		m_showPeroid.Add(SouShenDayPeriod.SouShenDayPeriod_Evening);
	}

	private void SetGroupState(CommonUIStateController p1, SouShenDayPeriod p2, Action p3 = null)
	{
		string p4 = "Morning";
		switch (p2)
		{
		case SouShenDayPeriod.SouShenDayPeriod_Morning:
			p4 = "Morning";
			break;
		case SouShenDayPeriod.SouShenDayPeriod_Noon:
			p4 = "Noon";
			break;
		case SouShenDayPeriod.SouShenDayPeriod_Evening:
			p4 = "Evening";
			break;
		case SouShenDayPeriod.SouShenDayPeriod_MidNight:
			p4 = "Midnight";
			break;
		}
		p1.SetToUIStateExtra(p4, p2: false, p3: true, (bool flag) =>
		{
			if (p3 != null)
			{
				p3();
			}
		});
	}

	private void ShowTimerAction(SouShenDayPeriod p1, SouShenDayPeriod p2)
	{
		int num = m_showPeroid.FindIndex((SouShenDayPeriod souShenDayPeriod) => souShenDayPeriod == p1);
		int p3 = num + 1;
		for (int num2 = num; num2 < m_showPeroid.Count; num2++)
		{
			if (m_showPeroid.get_Item(num2) == p2)
			{
				p3 = num2;
				break;
			}
		}
		ShowTimeState(num, p3);
	}

	private void ShowTimeState(int p1, int p2, Action p3 = null)
	{
		if (p1 > p2)
		{
			if (m_endAction != null)
			{
				m_endAction();
			}
			m_endAction = null;
			return;
		}
		SouShenDayPeriod p4 = m_showPeroid.get_Item(p1);
		Debug.LogWarning("startIndex is " + p1 + "  endIndex is " + p2 + "    state is " + p4);
		SetGroupState(m_timeIconMask, p4, () =>
		{
			ShowTimeState(p1 + 1, p2, p3);
		});
	}
}
