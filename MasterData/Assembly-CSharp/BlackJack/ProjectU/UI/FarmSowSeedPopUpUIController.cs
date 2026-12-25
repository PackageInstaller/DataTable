using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FarmSowSeedPopUpUIController : UIControllerBase
{
	private int m_selectedSeedId;

	private int m_curLandIndex;

	private CommonItemIconUIController m_iconItemCtrl;

	private List<ConfigDataHomeSeedInfo> m_allSeedInfo = new List<ConfigDataHomeSeedInfo>();

	private GameObjectPool<CommonItemIconUIController> m_seedPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./ButtonGroup/LandButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_plantButton;

	[AutoBind("./ButtonGroup/OneStepButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_plantAllButton;

	[AutoBind("./ButtonGroup/Time/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_iconDummy;

	[AutoBind("./Border/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_seedText;

	[AutoBind("./Border/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numberText;

	[AutoBind("./Scroll/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Border", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_border;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scroll;

	[AutoBind("./TuoGuanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tuoGuanGroup;

	public event Action<int, int> EventOnConfirmPlantSeed;

	public event Action<int> EventOnPlantAllLandWithOneSeed;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(() =>
		{
			Close();
		});
		m_plantButton.onClick.AddListener(() =>
		{
			if (EventOnConfirmPlantSeed != null)
			{
				EventOnConfirmPlantSeed(m_curLandIndex, m_selectedSeedId);
			}
		});
		m_plantAllButton.onClick.AddListener(() =>
		{
			if (EventOnPlantAllLandWithOneSeed != null)
			{
				EventOnPlantAllLandWithOneSeed(m_selectedSeedId);
			}
		});
		m_iconItemCtrl = CommonItemIconUIController.CreateItemIcon(m_iconDummy.transform, null, p3: false);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_seedPool.Setup(asset, m_content);
	}

	public void UpdateView(PlantHomeBuilding p1)
	{
		if (GameStaticVar.gamePlayer._0024ECe().Count == 0)
		{
			Debug.LogError("FarmSowSeedPopUpUIController :: unlock seed count is zero");
			return;
		}
		bool flag = false;
		if (GameStaticVar.gamePlayer._0024nce() != null)
		{
			flag = GameStaticVar.gamePlayer._0024nce().IsAuto;
		}
		InitAllSeeds(flag);
		m_seedPool.Deactive();
		foreach (ConfigDataHomeSeedInfo item in m_allSeedInfo)
		{
			CommonItemIconUIController commonItemIconUIController = m_seedPool.Allocate(out var p2);
			if (item.SeedItemID == 0)
			{
				commonItemIconUIController.SetItemInfo(item.SeedIcon, Rarity.Rarity_N, 0, p4: false);
			}
			else
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.SeedItemID);
				int p3 = GameStaticVar.gamePlayer._0024Sud(item.SeedItemID, configDataItemInfo.ItemType);
				commonItemIconUIController.SetItemInfo(item.SeedIcon, configDataItemInfo.Rarity, p3);
				commonItemIconUIController.SetDark(flag && item.IsMutexWithAuto);
			}
			if (p2)
			{
				commonItemIconUIController.Init();
				commonItemIconUIController.RegisterItemClickEvent(OnItemClicked);
			}
		}
		SelectFirstSeed();
		UpdateAuto();
	}

	private void InitAllSeeds(bool p1)
	{
		List<int> list = GameStaticVar.gamePlayer._0024ECe();
		m_allSeedInfo.Clear();
		foreach (int item in list)
		{
			m_allSeedInfo.Add(ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(item));
		}
		if (p1)
		{
			m_allSeedInfo.Sort(ItemRareCompare);
		}
	}

	public int ItemRareCompare(ConfigDataHomeSeedInfo p1, ConfigDataHomeSeedInfo p2)
	{
		int num = ((!p1.IsMutexWithAuto) ? 1 : 0);
		int num2 = ((!p2.IsMutexWithAuto) ? 1 : 0) - num;
		if (num2 != 0)
		{
			return num2;
		}
		return p1.ID - p2.ID;
	}

	public void Show(GameObject p1, Camera p2, Transform p3)
	{
		UIUtility.UpdateTargetGoPosByReferenceGo(gameObject, p1, p3 as RectTransform, p2);
		m_state.SetToUIStateExtra("Show");
		if (m_curLandIndex == -1)
		{
			m_plantAllButton.SetActiveSafely(p2: true);
			m_plantButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_plantAllButton.SetActiveSafely(p2: false);
			m_plantButton.SetActiveSafely(p2: true);
		}
	}

	public void SetLandIndex(int p1)
	{
		m_curLandIndex = p1;
	}

	private void OnItemClicked(UIControllerBase p1)
	{
		CommonItemIconUIController commonItemIconUIController = p1 as CommonItemIconUIController;
		foreach (CommonItemIconUIController item in m_seedPool.GetList())
		{
			item.ShowFrame(p1: false);
		}
		commonItemIconUIController.ShowFrame(p1: true);
		int num = m_seedPool.GetList().IndexOf(commonItemIconUIController);
		if (num == -1)
		{
			Debug.LogError("FramSowSeedPopUpUIController :: clicked ctrl is not found in game object pool");
			return;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = m_allSeedInfo.get_Item(num);
		m_selectedSeedId = configDataHomeSeedInfo.ID;
		RefreshLowerPanelState(configDataHomeSeedInfo);
		UpdateAuto();
	}

	private void SelectFirstSeed()
	{
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = m_allSeedInfo.get_Item(0);
		m_seedPool.GetList().get_Item(0).ShowFrame(p1: true);
		m_selectedSeedId = configDataHomeSeedInfo.ID;
		RefreshLowerPanelState(configDataHomeSeedInfo);
	}

	private void RefreshLowerPanelState(ConfigDataHomeSeedInfo p1)
	{
		if (p1.SeedItemID == 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.Produce.get_Item(0).ItemId);
			m_iconItemCtrl.SetItemInfo(configDataItemInfo.ItemIcon, configDataItemInfo.Rarity, 0, p4: false);
			m_seedText.text = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.Produce.get_Item(0).ItemId).ItemNameStrKey);
			List<ItemInfo> list = GameStaticVar.gamePlayer._0024dCe(-1, p1.ID);
			m_numberText.text = list.get_Item(0).Count.ToString();
		}
		else
		{
			ItemInfo itemInfo = FarmUtility.FindFlowerFirstDropItem(p1.Produce2);
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_iconItemCtrl.SetItemInfo(configDataItemInfo2.ItemIcon, configDataItemInfo2.Rarity, 0, p4: false);
			m_seedText.text = ConfigDataUtils._0024Shb(configDataItemInfo2.ItemNameStrKey);
			m_numberText.text = itemInfo.Count.ToString();
		}
		m_timeText.text = UIUtility.TimeSpanToStringHMS(TimeSpan.FromSeconds(p1.CompleteTime));
	}

	public void Close()
	{
		m_state.SetToUIStateExtra("Close", p2: false, p3: false);
	}

	public void UpdateAuto()
	{
		m_border.SetActiveSafely(p2: true);
		m_buttonGroup.SetActiveSafely(p2: true);
		bool flag = false;
		if (GameStaticVar.gamePlayer._0024nce() != null)
		{
			flag = GameStaticVar.gamePlayer._0024nce().IsAuto;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(m_selectedSeedId);
		m_tuoGuanGroup.SetActiveSafely(p2: false);
		if ((configDataHomeSeedInfo != null) & flag)
		{
			m_tuoGuanGroup.SetActiveSafely(configDataHomeSeedInfo.IsMutexWithAuto);
			m_border.SetActiveSafely(!configDataHomeSeedInfo.IsMutexWithAuto);
			m_buttonGroup.SetActiveSafely(!configDataHomeSeedInfo.IsMutexWithAuto);
		}
	}
}
