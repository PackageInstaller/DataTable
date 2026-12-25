using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMirrorUIController : UIControllerBase
{
	public IPointNode m_pointNode;

	private int m_curIndex = -1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./FormationGroup/Crystal1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_crystal1;

	[AutoBind("./FormationGroup/Crystal2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_crystal2;

	[AutoBind("./FormationGroup/Crystal3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_crystal3;

	[AutoBind("./ChooseDirectionPannel/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goToButton;

	[AutoBind("./LeaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leaveButton;

	public event Action<IPointEvent> EventOnEnter;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(IPointNode p1)
	{
		m_pointNode = p1;
		UpdateEventInfos();
		UpdateChooseDirPanel();
	}

	public void CleanCache()
	{
		m_pointNode = null;
		m_curIndex = -1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_crystal1.onClick.AddListener(() =>
		{
			SelectIndexEvent(0);
		});
		m_crystal2.onClick.AddListener(() =>
		{
			SelectIndexEvent(1);
		});
		m_crystal3.onClick.AddListener(() =>
		{
			SelectIndexEvent(2);
		});
		m_goToButton.onClick.AddListener(OnGotoBtnCb);
	}

	private void SelectIndexEvent(int p1)
	{
		m_curIndex = p1;
		UpdateEventInfos();
		UpdateChooseDirPanel();
	}

	private void UpdateEventInfos()
	{
		for (int i = 0; i < 3; i++)
		{
			CommonUIStateController p = null;
			IPointEvent p2 = null;
			GetIndexStateCtrlAndEvent(i, ref p, ref p2);
			UpdateSingleEventInfo(p, p2, m_curIndex == i);
		}
	}

	private void UpdateSingleEventInfo(CommonUIStateController p1, IPointEvent p2, bool p3)
	{
		Text text = UIUtility.FindChildComponent<Text>(p1.gameObject, "TitleBoard/Text", p3: false);
		Text text2 = UIUtility.FindChildComponent<Text>(p1.gameObject, "TextGroup/Text", p3: false);
		Text text3 = UIUtility.FindChildComponent<Text>(p1.gameObject, "TextGroup/Text1", p3: false);
		Transform p4 = UIUtility.FindChildComponent<Transform>(p1.gameObject, "TitleBoard", p3: false);
		if (p2 == null)
		{
			p1.SetToUIStateExtra("Locked");
			p4.SetActiveSafely(p2: false);
			return;
		}
		p1.SetToUIStateExtra(p3 ? "Selected" : "Unselected");
		WorldWayPointEventInfo worldWayPointEventInfo = p2._0024doE();
		_ = p2._0024doE().Config;
		if ((bool)text)
		{
			text.text = ConfigDataUtils._0024Shb(worldWayPointEventInfo.Config.NameStrKey);
		}
		if ((bool)text2)
		{
			text2.text = ConfigDataUtils._0024Shb(worldWayPointEventInfo.Config.DescStrKey);
		}
		if ((bool)text3)
		{
			text3.SetActiveSafely(p2: false);
		}
		p4.SetActiveSafely(p2: true);
	}

	private void UpdateChooseDirPanel()
	{
		CommonUIStateController p = null;
		IPointEvent p2 = null;
		GetIndexStateCtrlAndEvent(m_curIndex, ref p, ref p2);
		CommonUIStateController component = m_goToButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra((m_curIndex != -1 && p2 != null) ? "Exsist" : "Disappear");
		}
	}

	private void GetIndexStateCtrlAndEvent(int p1, ref CommonUIStateController p2, ref IPointEvent p3)
	{
		List<IPointEvent> list = m_pointNode._0024NoE().ToList();
		p3 = null;
		switch (p1)
		{
		case 0:
			p2 = m_crystal1.GetComponent<CommonUIStateController>();
			if (list.Count > 0)
			{
				p3 = list.get_Item(0);
			}
			break;
		case 1:
			p2 = m_crystal2.GetComponent<CommonUIStateController>();
			if (list.Count > 1)
			{
				p3 = list.get_Item(1);
			}
			break;
		default:
			p2 = m_crystal3.GetComponent<CommonUIStateController>();
			if (list.Count > 2)
			{
				p3 = list.get_Item(2);
			}
			break;
		}
	}

	private void OnGotoBtnCb()
	{
		if (m_curIndex != -1)
		{
			CommonUIStateController p = null;
			IPointEvent p2 = null;
			GetIndexStateCtrlAndEvent(m_curIndex, ref p, ref p2);
			if (EventOnEnter != null && p2 != null)
			{
				EventOnEnter(p2);
			}
		}
	}
}
