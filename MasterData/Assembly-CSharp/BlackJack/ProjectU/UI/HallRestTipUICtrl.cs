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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(SouShenDayPeriod _1, SouShenDayPeriod _1, Action _1 = null)
	{
		m_endAction = _1;
		m_mainStateController.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_textGroup.SetToUIStateExtra("TurnText");
			ShowTimerAction(_1, _1);
		});
		SetGroupState(m_forwardGroup, _1);
		SetGroupState(m_backGroup, _1);
		SetGroupState(m_timeIconMask, _1);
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

	private void SetGroupState(CommonUIStateController _1, SouShenDayPeriod _1, Action _1 = null)
	{
		string text = "Morning";
		switch (_1)
		{
		case SouShenDayPeriod.SouShenDayPeriod_Morning:
			text = "Morning";
			break;
		case SouShenDayPeriod.SouShenDayPeriod_Noon:
			text = "Noon";
			break;
		case SouShenDayPeriod.SouShenDayPeriod_Evening:
			text = "Evening";
			break;
		case SouShenDayPeriod.SouShenDayPeriod_MidNight:
			text = "Midnight";
			break;
		}
		_1.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void ShowTimerAction(SouShenDayPeriod _1, SouShenDayPeriod _1)
	{
		int num = m_showPeroid.FindIndex((SouShenDayPeriod souShenDayPeriod) => souShenDayPeriod == _1);
		int num2 = num + 1;
		for (int num3 = num; num3 < m_showPeroid.Count; num3++)
		{
			if (m_showPeroid.get_Item(num3) == _1)
			{
				num2 = num3;
				break;
			}
		}
		ShowTimeState(num, num2);
	}

	private void ShowTimeState(int _1, int _1, Action _1 = null)
	{
		if (_1 > _1)
		{
			if (m_endAction != null)
			{
				m_endAction();
			}
			m_endAction = null;
			return;
		}
		SouShenDayPeriod souShenDayPeriod = m_showPeroid.get_Item(_1);
		Debug.LogWarning("startIndex is " + _1 + "  endIndex is " + _1 + "    state is " + souShenDayPeriod);
		SetGroupState(m_timeIconMask, souShenDayPeriod, () =>
		{
			ShowTimeState(_1 + 1, _1, _1);
		});
	}
}
