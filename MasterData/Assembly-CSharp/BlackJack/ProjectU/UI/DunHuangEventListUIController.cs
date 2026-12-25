using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DunHuangEventListUIController : UIControllerBase
{
	private int m_sweepItemId;

	private GameObjectPool<DunHuangEventItemUIController> m_itemPool = new GameObjectPool<DunHuangEventItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/BGImages/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public ConfigDataUnrealSeaBattleSectionInfo ConfUnrealSeaBattleSectionInfo { get; private set; }

	public event Action EventOnBack;

	public event Action<ConfigDataUnrealSeaLevelInfo> EventOnEnter;

	public event Action<GameObject, ConfigDataUnrealSeaLevelInfo> EventOnBless;

	public event Action<ConfigDataUnrealSeaLevelInfo> EventOnSweepCb;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataUnrealSeaBattleSectionInfo p1)
	{
		ConfUnrealSeaBattleSectionInfo = p1;
		m_sweepItemId = 0;
		m_itemPool.Deactive();
		List<ConfigDataUnrealSeaLevelInfo> list = new List<ConfigDataUnrealSeaLevelInfo>();
		GreenSnakeUtils.GetBattleLevelList(ConfUnrealSeaBattleSectionInfo, list);
		foreach (ConfigDataUnrealSeaLevelInfo item in list)
		{
			bool p2 = false;
			DunHuangEventItemUIController dunHuangEventItemUIController = m_itemPool.Allocate(out p2);
			dunHuangEventItemUIController.ShowItem(item);
			if (p2)
			{
				dunHuangEventItemUIController.EventOnItem += OnItemCb;
				dunHuangEventItemUIController.EventOnBless += OnBlessCb;
				dunHuangEventItemUIController.EventOnSweepCb += OnEventSweepCb;
			}
			if (item.LoopStage && item.ItemId != 0)
			{
				m_sweepItemId = item.ItemId;
			}
		}
		UpdateSweep();
	}

	private void UpdateSweep()
	{
		if (m_sweepItemId != 0 && ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId) != null)
		{
			ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bGBlackImage.onClick.AddListener(OnBackCb);
		m_closeButton.onClick.AddListener(OnBackCb);
		m_itemPool.Setup(m_item1, m_itemGroup);
		m_item1.SetActiveSafely(p2: false);
	}

	private void OnBackCb()
	{
		if (EventOnBack != null)
		{
			EventOnBack();
		}
	}

	private void OnItemCb(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(p1);
		}
	}

	private void OnBlessCb(GameObject p1, ConfigDataUnrealSeaLevelInfo p2)
	{
		if (EventOnBless != null)
		{
			EventOnBless(p1, p2);
		}
	}

	private void OnEventSweepCb(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(p1);
		}
	}

	private void OnShowSweepItem()
	{
		ConfigDataLoader.Instance.GetConfigDataItemInfo(m_sweepItemId);
	}
}
