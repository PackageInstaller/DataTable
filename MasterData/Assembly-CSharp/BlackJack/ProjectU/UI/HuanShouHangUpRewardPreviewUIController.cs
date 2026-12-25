using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpRewardPreviewUIController : UIControllerBase
{
	private List<int> m_resourcePointIdList = new List<int>();

	private int m_selectedResourcePointId;

	private GameObjectPool<HuanShouHangUpRewardPreviewTabUIController> m_tabPool = new GameObjectPool<HuanShouHangUpRewardPreviewTabUIController>();

	private const string ItemPoolName = "Item";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/Up/ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabObj;

	[AutoBind("./Detail/Up/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabRoot;

	[AutoBind("./Detail/Down/SummaryGroup/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/Down/SummaryGroup/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/Down/SummaryGroup/ListScrollView/ItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardPreviewItem;

	public event Action<int> EventOnTabClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<HuanShouHangUpRewardPreviewTabUIController>(m_tabObj);
		m_tabPool.Setup(m_tabObj, m_tabRoot);
		m_tabObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_rewardPreviewItem);
		GameObjectUtility.AddControllerToGameObject<HuanShouHangUpRewardPreviewItemUIController>(m_rewardPreviewItem);
		m_easyObjectPool.GetPoolInfoByName("Item").prefab = m_rewardPreviewItem;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_rewardPreviewItem.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("Item" != p1))
		{
			HuanShouHangUpRewardPreviewItemUIController component = p2.GetComponent<HuanShouHangUpRewardPreviewItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
		}
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		HuanShouHangUpRewardPreviewItemUIController huanShouHangUpRewardPreviewItemUIController = p1 as HuanShouHangUpRewardPreviewItemUIController;
		if (!(huanShouHangUpRewardPreviewItemUIController == null))
		{
			int index = huanShouHangUpRewardPreviewItemUIController.GetIndex();
			ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(m_selectedResourcePointId);
			huanShouHangUpRewardPreviewItemUIController.UpdateItem(configDataSBSectHuanShouResourcePointInfo.SeasonId, configDataSBSectHuanShouResourcePointInfo.RewardInfoList.get_Item(index));
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(List<int> p1, int p2)
	{
		m_selectedResourcePointId = p2;
		m_resourcePointIdList = p1;
		m_tabPool.Deactive();
		foreach (int item in p1)
		{
			bool p3 = false;
			HuanShouHangUpRewardPreviewTabUIController huanShouHangUpRewardPreviewTabUIController = m_tabPool.Allocate(out p3);
			if (p3)
			{
				huanShouHangUpRewardPreviewTabUIController.Init(OnTabClick);
			}
			huanShouHangUpRewardPreviewTabUIController.UpdateItem(item, p2);
		}
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(m_selectedResourcePointId);
		m_scrollRect.totalCount = configDataSBSectHuanShouResourcePointInfo.RewardInfoList.Count;
		m_scrollRect.RefillCells();
	}

	private void OnTabClick(int p1)
	{
		if (EventOnTabClick != null)
		{
			EventOnTabClick(p1);
		}
	}
}
