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

	public void ShowView(HomeMainUITask _1)
	{
		belongTask = _1;
		ShowBubble();
		ShowGiftBubble();
		ShowUpgradeTip();
	}

	public void Tick(float _1, Camera _1)
	{
		foreach (HomeBuildingBubbleItemUIController item in m_pool.GetList())
		{
			item.Tick(_1, _1);
		}
		foreach (HomeBubbleTipItemUIController item2 in m_tipPool)
		{
			item2.Tick(_1, _1);
		}
		foreach (HomeDecBubbleUIItemController item3 in m_giftPool.GetList())
		{
			item3.Tick(_1, _1);
		}
		foreach (HomeBuildingUpgradeItemUIController item4 in m_upgradeTipPool)
		{
			item4.Tick(_1, _1);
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
			item.SetActiveSafely(_1: false);
		}
		int num = 0;
		foreach (HomeBuildingType item2 in list)
		{
			if (HomeUtility.GetHomeBubbleByType(item2).m_status != HomeBubbleStatus.None)
			{
				bool  = false;
				HomeBuildingBubbleItemUIController homeBuildingBubbleItemUIController = m_pool.Allocate(out );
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
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024iVD<HomeBuilding>(value.ID);
			if (homeBuilding == null)
			{
				continue;
			}
			ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel());
			if (levelConfInfo != null)
			{
				int _2 = 0;
				if (homeBuilding.GetLevel() == 0 && GameStaticVar.gamePlayer._0024kkD(levelConfInfo.Conditions, out _2))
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
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in GameStaticVar.gamePlayer._0024LVD().ToDictionary((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Key, (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Value))
		{
			if (item.Value.HasGift)
			{
				bool  = false;
				HomeDecBubbleUIItemController homeDecBubbleUIItemController = m_giftPool.Allocate(out );
				if ()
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
			item.SetActiveSafely(_1: false);
		}
		Dictionary<int, ConfigDataHomeBuildingInfo> allConfigDataHomeBuildingInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item2 in allConfigDataHomeBuildingInfo)
		{
			ConfigDataHomeBuildingInfo value = item2.Value;
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024iVD<HomeBuilding>(value.ID);
			if (homeBuilding != null && HomeUtility.CanFirstUpgrade(homeBuilding))
			{
				HomeBuildingUpgradeItemUIController upgradeTipCtrl = GetUpgradeTipCtrl(num);
				BuildingSlotSetting buildingSlot = belongTask.GetBuildingSlot(value.BuildingType);
				upgradeTipCtrl.ShowView(value.BuildingType, buildingSlot.gameObject, belongTask);
				num++;
			}
		}
	}

	private void CtrlOnOnActionClick(HomeDecBubbleUIItemController _1)
	{
		if (OnSceneActorClick != null)
		{
			OnSceneActorClick(_1);
		}
	}

	private HomeBubbleTipItemUIController GetBubbleTipCtrl(int _1)
	{
		HomeBubbleTipItemUIController homeBubbleTipItemUIController = null;
		if (_1 < m_tipPool.Count)
		{
			homeBubbleTipItemUIController = m_tipPool.get_Item(_1);
			homeBubbleTipItemUIController.SetActiveSafely(_1: true);
			return homeBubbleTipItemUIController;
		}
		homeBubbleTipItemUIController = CreateBubbleTipCtrl();
		homeBubbleTipItemUIController.SetActiveSafely(_1: true);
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

	private HomeBuildingUpgradeItemUIController GetUpgradeTipCtrl(int _1)
	{
		HomeBuildingUpgradeItemUIController homeBuildingUpgradeItemUIController = null;
		if (_1 < m_upgradeTipPool.Count)
		{
			homeBuildingUpgradeItemUIController = m_upgradeTipPool.get_Item(_1);
			homeBuildingUpgradeItemUIController.SetActiveSafely(_1: true);
			return homeBuildingUpgradeItemUIController;
		}
		homeBuildingUpgradeItemUIController = CreateUpgradeTipCtrl();
		homeBuildingUpgradeItemUIController.SetActiveSafely(_1: true);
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
