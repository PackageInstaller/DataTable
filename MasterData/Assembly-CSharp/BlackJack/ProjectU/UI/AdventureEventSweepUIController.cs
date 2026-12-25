using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AdventureEventSweepUIController : UIControllerBase
{
	public Action<AdventureEventSweepItemUIController> EventOnSweepEventClick;

	private GameObjectPool<AdventureEventSweepItemUIController> m_sweepEventPool = new GameObjectPool<AdventureEventSweepItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/LevelAndEnegryGroup/EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enegryValueText;

	[AutoBind("./Detail/BGImages/InfoImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_infoImage;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/CancellButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_cancellButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirmButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_confirmButtonStateController;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/EventItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_eventItem;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_listScrollView;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sweepEventPool.Setup(m_eventItem, m_content);
		m_eventItem.SetActive(value: false);
	}

	public void CleanComponent()
	{
		m_sweepEventPool.Destroy();
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public List<AdventureEventSweepItemUIController> UpdateEvents(List<RandomEvent> p1)
	{
		List<AdventureEventSweepItemUIController> list = new List<AdventureEventSweepItemUIController>();
		list.Clear();
		if (p1 == null || p1.Count <= 0)
		{
			return list;
		}
		m_sweepEventPool.Deactive();
		bool flag = AdventureEventSweepUtils.IsNiLunZhiHuangFull();
		foreach (RandomEvent item in p1)
		{
			bool p2 = true;
			AdventureEventSweepItemUIController controller = m_sweepEventPool.Allocate(out p2);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(item.EventId);
			if (configDataWayPointEventInfo == null)
			{
				Debug.LogError("in AdventureEventLstUIControl, event Conf is null !");
				continue;
			}
			controller.ShowItem(configDataWayPointEventInfo, item, () =>
			{
				OnSweepItemClicked(controller);
			});
			if (flag && AdventureEventSweepUtils.isShiLunZhiYuTask(configDataWayPointEventInfo))
			{
				controller.SetSelected(p1: false);
				continue;
			}
			controller.SetSelected(p1: true);
			list.Add(controller);
		}
		return list;
	}

	public void UpdateEnegryCount(int p1)
	{
		m_enegryValueText.text = p1.ToString();
	}

	public void UpdateButtons(bool p1)
	{
		m_confirmButtonStateController.SetToUIStateExtra(p1 ? "Normal" : "Grey");
	}

	private void OnSweepItemClicked(AdventureEventSweepItemUIController p1)
	{
		if (EventOnSweepEventClick != null && p1 != null)
		{
			EventOnSweepEventClick(p1);
		}
	}
}
