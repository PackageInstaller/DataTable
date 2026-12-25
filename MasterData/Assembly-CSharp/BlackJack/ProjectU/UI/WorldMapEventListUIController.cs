using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapEventListUIController : UIControllerBase
{
	private int m_sweepItemId;

	private GameObjectPool<WorldMapEventItemUIController> m_itemPool = new GameObjectPool<WorldMapEventItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/ScrollRect/ViewPort/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/ScrollRect/ViewPort/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/BGImages/BorderImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_borderImage;

	[AutoBind("./Detail/BGImages/BorderImage/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sweepIconImage;

	[AutoBind("./Detail/BGImages/BorderImage/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTextNum;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public PointNode PointNode { get; private set; }

	public event Action EventOnBack;

	public event Action<IPointEvent> EventOnEnter;

	public event Action<GameObject, ConfigDataWayPointEventInfo> EventOnBless;

	public event Action<IPointEvent> EventOnSweepCb;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(IPointNode p1)
	{
		PointNode = p1 as PointNode;
		m_sweepItemId = 0;
		m_itemPool.Deactive();
		foreach (IPointEvent item in p1._0024NoE())
		{
			if (WorldMapUtil.CanEventStart(item))
			{
				bool p2 = false;
				WorldMapEventItemUIController worldMapEventItemUIController = m_itemPool.Allocate(out p2);
				worldMapEventItemUIController.ShowItem(item);
				if (p2)
				{
					worldMapEventItemUIController.EventOnItem += OnItemCb;
					worldMapEventItemUIController.EventOnBless += OnBlessCb;
					worldMapEventItemUIController.EventOnSweepCb += OnEventSweepCb;
				}
				ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024doE().EventId);
				if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.IsSweep && configDataWayPointEventLogicFuncInfo.ItemId != 0)
				{
					m_sweepItemId = configDataWayPointEventLogicFuncInfo.ItemId;
				}
			}
		}
		UpdateSweep();
	}

	private void UpdateSweep()
	{
		if (m_sweepItemId != 0 && ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId) != null)
		{
			m_borderImage.SetActiveSafely(p2: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId);
			m_sweepIconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_sweepTextNum.text = m_playerContext.GamePlayer._0024Sud(m_sweepItemId, configDataItemInfo.ItemType).ToString();
		}
		else
		{
			m_borderImage.SetActiveSafely(p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bGBlackImage.onClick.AddListener(OnBackCb);
		m_itemPool.Setup(m_item1, m_itemGroup);
		m_item1.SetActiveSafely(p2: false);
		m_borderImage.onClick.AddListener(OnShowSweepItem);
		m_borderImage.GetComponent<Image>().raycastTarget = true;
	}

	private void OnBackCb()
	{
		if (EventOnBack != null)
		{
			EventOnBack();
		}
	}

	private void OnItemCb(IPointEvent p1)
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(p1);
		}
	}

	private void OnBlessCb(GameObject p1, ConfigDataWayPointEventInfo p2)
	{
		if (EventOnBless != null)
		{
			EventOnBless(p1, p2);
		}
	}

	private void OnEventSweepCb(IPointEvent p1)
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(p1);
		}
	}

	private void OnShowSweepItem()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId);
		if (m_sweepItemId != 0 && configDataItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, m_sweepItemId, m_borderImage.gameObject);
		}
	}
}
