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

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(IPointNode _1)
	{
		PointNode = _1 as PointNode;
		m_sweepItemId = 0;
		m_itemPool.Deactive();
		foreach (IPointEvent item in _1._0024wME())
		{
			if (WorldMapUtil.CanEventStart(item))
			{
				bool _2 = false;
				WorldMapEventItemUIController worldMapEventItemUIController = m_itemPool.Allocate(out _2);
				worldMapEventItemUIController.ShowItem(item);
				if (_2)
				{
					worldMapEventItemUIController.EventOnItem += OnItemCb;
					worldMapEventItemUIController.EventOnBless += OnBlessCb;
					worldMapEventItemUIController.EventOnSweepCb += OnEventSweepCb;
				}
				ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024LME().EventId);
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
			m_borderImage.SetActiveSafely(_1: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId);
			m_sweepIconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_sweepTextNum.text = m_playerContext.GamePlayer._0024Qtd(m_sweepItemId, configDataItemInfo.ItemType).ToString();
		}
		else
		{
			m_borderImage.SetActiveSafely(_1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bGBlackImage.onClick.AddListener(OnBackCb);
		m_itemPool.Setup(m_item1, m_itemGroup);
		m_item1.SetActiveSafely(_1: false);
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

	private void OnItemCb(IPointEvent _1)
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(_1);
		}
	}

	private void OnBlessCb(GameObject _1, ConfigDataWayPointEventInfo _1)
	{
		if (EventOnBless != null)
		{
			EventOnBless(_1, _1);
		}
	}

	private void OnEventSweepCb(IPointEvent _1)
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(_1);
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
