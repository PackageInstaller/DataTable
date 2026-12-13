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

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(IPointNode _1)
	{
		m_pointNode = _1;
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

	private void SelectIndexEvent(int _1)
	{
		m_curIndex = _1;
		UpdateEventInfos();
		UpdateChooseDirPanel();
	}

	private void UpdateEventInfos()
	{
		for (int i = 0; i < 3; i++)
		{
			CommonUIStateController  = null;
			IPointEvent _2 = null;
			GetIndexStateCtrlAndEvent(i, ref , ref _2);
			UpdateSingleEventInfo(, _2, m_curIndex == i);
		}
	}

	private void UpdateSingleEventInfo(CommonUIStateController _1, IPointEvent _1, bool _1)
	{
		Text text = UIUtility.FindChildComponent<Text>(_1.gameObject, "TitleBoard/Text", _1: false);
		Text text2 = UIUtility.FindChildComponent<Text>(_1.gameObject, "TextGroup/Text", _1: false);
		Text text3 = UIUtility.FindChildComponent<Text>(_1.gameObject, "TextGroup/Text1", _1: false);
		Transform transform = UIUtility.FindChildComponent<Transform>(_1.gameObject, "TitleBoard", _1: false);
		if (_1 == null)
		{
			_1.SetToUIStateExtra("Locked");
			transform.SetActiveSafely(_1: false);
			return;
		}
		_1.SetToUIStateExtra(_1 ? "Selected" : "Unselected");
		WorldWayPointEventInfo worldWayPointEventInfo = _1._0024LME();
		_ = _1._0024LME().Config;
		if ((bool)text)
		{
			text.text = ConfigDataUtils._0024MGb(worldWayPointEventInfo.Config.NameStrKey);
		}
		if ((bool)text2)
		{
			text2.text = ConfigDataUtils._0024MGb(worldWayPointEventInfo.Config.DescStrKey);
		}
		if ((bool)text3)
		{
			text3.SetActiveSafely(_1: false);
		}
		transform.SetActiveSafely(_1: true);
	}

	private void UpdateChooseDirPanel()
	{
		CommonUIStateController  = null;
		IPointEvent _2 = null;
		GetIndexStateCtrlAndEvent(m_curIndex, ref , ref _2);
		CommonUIStateController component = m_goToButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra((m_curIndex != -1 && _2 != null) ? "Exsist" : "Disappear");
		}
	}

	private void GetIndexStateCtrlAndEvent(int _1, ref CommonUIStateController _1, ref IPointEvent _1)
	{
		List<IPointEvent> list = m_pointNode._0024wME().ToList();
		_1 = null;
		switch (_1)
		{
		case 0:
			_1 = m_crystal1.GetComponent<CommonUIStateController>();
			if (list.Count > 0)
			{
				_1 = list.get_Item(0);
			}
			break;
		case 1:
			_1 = m_crystal2.GetComponent<CommonUIStateController>();
			if (list.Count > 1)
			{
				_1 = list.get_Item(1);
			}
			break;
		default:
			_1 = m_crystal3.GetComponent<CommonUIStateController>();
			if (list.Count > 2)
			{
				_1 = list.get_Item(2);
			}
			break;
		}
	}

	private void OnGotoBtnCb()
	{
		if (m_curIndex != -1)
		{
			CommonUIStateController  = null;
			IPointEvent _2 = null;
			GetIndexStateCtrlAndEvent(m_curIndex, ref , ref _2);
			if (EventOnEnter != null && _2 != null)
			{
				EventOnEnter(_2);
			}
		}
	}
}
