using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBubbleController : UIControllerBase
{
	private HomeMainUITask belongTask;

	private GameObjectPool<HomeBuildingBubbleItemUIController> m_pool = new GameObjectPool<HomeBuildingBubbleItemUIController>();

	private List<HomeBubbleTipItemUIController> m_tipPool = new List<HomeBubbleTipItemUIController>();

	private GameObjectPool<HomeDecBubbleUIItemController> m_giftPool = new GameObjectPool<HomeDecBubbleUIItemController>();

	private List<HomeBuildingUpgradeItemUIController> m_upgradeTipPool = new List<HomeBuildingUpgradeItemUIController>();

	[AutoBind("./Bubble", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bubble;

	[AutoBind("./PointBubble", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointBubble;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefab;

	[AutoBind("./Prefab/BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bubbleGroup;

	[AutoBind("./Prefab/PointBubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointBubbleGroup;

	[AutoBind("./GiftBubble", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftBubble;

	[AutoBind("./Prefab/PresentButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_presentButton;

	[AutoBind("./UpgradeBubble", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upgradeBubble;

	[AutoBind("./Prefab/UpgradeBubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_upgradeBubbleGroup;

	public event Action<HomeDecBubbleUIItemController> OnSceneActorClick;

	public void ShowView(HomeMainUITask p1)
	{
		belongTask = p1;
		ShowBubble();
		ShowGiftBubble();
		ShowUpgradeTip();
	}

	public void Tick(float p1, Camera p2)
	{
		foreach (HomeBuildingBubbleItemUIController item in m_pool.GetList())
		{
			item.Tick(p1, p2);
		}
		foreach (HomeBubbleTipItemUIController item2 in m_tipPool)
		{
			item2.Tick(p1, p2);
		}
		foreach (HomeDecBubbleUIItemController item3 in m_giftPool.GetList())
		{
			item3.Tick(p1, p2);
		}
		foreach (HomeBuildingUpgradeItemUIController item4 in m_upgradeTipPool)
		{
			item4.Tick(p1, p2);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_bubbleGroup, m_bubble);
		m_giftPool.Setup(m_presentButton.gameObject, m_giftBubble);
	}

	private void ShowBubble()
	{
		List<HomeBuildingType> list = new List<HomeBuildingType>
		{
			HomeBuildingType.HomeBuildingType_FlowerPool,
			HomeBuildingType.HomeBuildingType_Plant,
			HomeBuildingType.HomeBuildingType_Travel,
			HomeBuildingType.HomeBuildingType_Cook
		};
		m_pool.Deactive();
		foreach (HomeBubbleTipItemUIController item in m_tipPool)
		{
			item.SetActiveSafely(p2: false);
		}
		int num = 0;
		foreach (HomeBuildingType item2 in list)
		{
			if (HomeUtility.GetHomeBubbleByType(item2).m_status != HomeBubbleStatus.None)
			{
				bool p = false;
				HomeBuildingBubbleItemUIController homeBuildingBubbleItemUIController = m_pool.Allocate(out p);
				BuildingSlotSetting slotSettingByType = belongTask.HomeSceneController.GetSlotSettingByType(item2);
				homeBuildingBubbleItemUIController.ShowView(item2, slotSettingByType.gameObject);
				BuildingSlotSetting buildingSlot = belongTask.GetBuildingSlot(item2);
				GetBubbleTipCtrl(num).ShowView(item2, buildingSlot.gameObject, belongTask);
				num++;
			}
		}
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo())
		{
			ConfigDataHomeBuildingInfo value = item3.Value;
			if (list.Contains(value.BuildingType))
			{
				continue;
			}
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024Bce<HomeBuilding>(value.ID);
			if (homeBuilding == null)
			{
				continue;
			}
			ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel());
			if (levelConfInfo != null)
			{
				int p2 = 0;
				if (homeBuilding.GetLevel() == 0 && GameStaticVar.gamePlayer._0024cQD(levelConfInfo.Conditions, out p2))
				{
					BuildingSlotSetting buildingSlot2 = belongTask.GetBuildingSlot(value.BuildingType);
					GetBubbleTipCtrl(num).ShowView(value.BuildingType, buildingSlot2.gameObject, belongTask);
					num++;
				}
			}
		}
	}

	private void ShowGiftBubble()
	{
		m_giftPool.Deactive();
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in GameStaticVar.gamePlayer._0024fce().ToDictionary((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Key, (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Value))
		{
			if (item.Value.HasGift)
			{
				bool p = false;
				HomeDecBubbleUIItemController homeDecBubbleUIItemController = m_giftPool.Allocate(out p);
				if (p)
				{
					homeDecBubbleUIItemController.OnActionClick += CtrlOnOnActionClick;
				}
				HomeSceneActorBase actorByPos = belongTask.HomeSceneController.GetActorByPos(item.Key);
				if (actorByPos != null)
				{
					homeDecBubbleUIItemController.ShowView(item.Value, item.Key, actorByPos);
					homeDecBubbleUIItemController.UpdateRectTransform(0f, belongTask.GetCampCamera());
				}
			}
		}
	}

	private void ShowUpgradeTip()
	{
		foreach (HomeBuildingUpgradeItemUIController item in m_upgradeTipPool)
		{
			item.SetActiveSafely(p2: false);
		}
		Dictionary<int, ConfigDataHomeBuildingInfo> allConfigDataHomeBuildingInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item2 in allConfigDataHomeBuildingInfo)
		{
			ConfigDataHomeBuildingInfo value = item2.Value;
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024Bce<HomeBuilding>(value.ID);
			if (homeBuilding != null && HomeUtility.CanFirstUpgrade(homeBuilding))
			{
				GetUpgradeTipCtrl(num).ShowView(p2: belongTask.GetBuildingSlot(value.BuildingType).gameObject, p1: value.BuildingType, p3: belongTask);
				num++;
			}
		}
	}

	private void CtrlOnOnActionClick(HomeDecBubbleUIItemController p1)
	{
		if (OnSceneActorClick != null)
		{
			OnSceneActorClick(p1);
		}
	}

	private HomeBubbleTipItemUIController GetBubbleTipCtrl(int p1)
	{
		HomeBubbleTipItemUIController homeBubbleTipItemUIController = null;
		if (p1 < m_tipPool.Count)
		{
			homeBubbleTipItemUIController = m_tipPool.get_Item(p1);
			homeBubbleTipItemUIController.SetActiveSafely(p2: true);
			return homeBubbleTipItemUIController;
		}
		homeBubbleTipItemUIController = CreateBubbleTipCtrl();
		homeBubbleTipItemUIController.SetActiveSafely(p2: true);
		m_tipPool.Add(homeBubbleTipItemUIController);
		return homeBubbleTipItemUIController;
	}

	private HomeBubbleTipItemUIController CreateBubbleTipCtrl()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_pointBubbleGroup);
		HomeBubbleTipItemUIController result = GameObjectUtility.AddControllerToGameObject<HomeBubbleTipItemUIController>(gameObject);
		gameObject.transform.SetParent(m_pointBubble.transform, worldPositionStays: false);
		return result;
	}

	private HomeBuildingUpgradeItemUIController GetUpgradeTipCtrl(int p1)
	{
		HomeBuildingUpgradeItemUIController homeBuildingUpgradeItemUIController = null;
		if (p1 < m_upgradeTipPool.Count)
		{
			homeBuildingUpgradeItemUIController = m_upgradeTipPool.get_Item(p1);
			homeBuildingUpgradeItemUIController.SetActiveSafely(p2: true);
			return homeBuildingUpgradeItemUIController;
		}
		homeBuildingUpgradeItemUIController = CreateUpgradeTipCtrl();
		homeBuildingUpgradeItemUIController.SetActiveSafely(p2: true);
		m_upgradeTipPool.Add(homeBuildingUpgradeItemUIController);
		return homeBuildingUpgradeItemUIController;
	}

	private HomeBuildingUpgradeItemUIController CreateUpgradeTipCtrl()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_upgradeBubbleGroup.gameObject);
		HomeBuildingUpgradeItemUIController result = GameObjectUtility.AddControllerToGameObject<HomeBuildingUpgradeItemUIController>(gameObject);
		gameObject.transform.SetParent(m_upgradeBubble.transform, worldPositionStays: false);
		return result;
	}
}
