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
		m_iconItemCtrl = CommonItemIconUIController.CreateItemIcon(m_iconDummy.transform, null, _1: false);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_seedPool.Setup(asset, m_content);
	}

	public void UpdateView(PlantHomeBuilding _1)
	{
		if (GameStaticVar.gamePlayer._0024lwD().Count == 0)
		{
			Debug.LogError("FarmSowSeedPopUpUIController :: unlock seed count is zero");
			return;
		}
		bool flag = false;
		if (GameStaticVar.gamePlayer._0024TVD() != null)
		{
			flag = GameStaticVar.gamePlayer._0024TVD().IsAuto;
		}
		InitAllSeeds(flag);
		m_seedPool.Deactive();
		foreach (ConfigDataHomeSeedInfo item in m_allSeedInfo)
		{
			CommonItemIconUIController commonItemIconUIController = m_seedPool.Allocate(out var _2);
			if (item.SeedItemID == 0)
			{
				commonItemIconUIController.SetItemInfo(item.SeedIcon, Rarity.Rarity_N, 0, _1: false);
			}
			else
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.SeedItemID);
				int num = GameStaticVar.gamePlayer._0024MOd(item.SeedItemID, configDataItemInfo.ItemType);
				commonItemIconUIController.SetItemInfo(item.SeedIcon, configDataItemInfo.Rarity, num);
				commonItemIconUIController.SetDark(flag && item.IsMutexWithAuto);
			}
			if (_2)
			{
				commonItemIconUIController.Init();
				commonItemIconUIController.RegisterItemClickEvent(OnItemClicked);
			}
		}
		SelectFirstSeed();
		UpdateAuto();
	}

	private void InitAllSeeds(bool _1)
	{
		List<int> list = GameStaticVar.gamePlayer._0024lwD();
		m_allSeedInfo.Clear();
		foreach (int item in list)
		{
			m_allSeedInfo.Add(ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(item));
		}
		if (_1)
		{
			m_allSeedInfo.Sort(ItemRareCompare);
		}
	}

	public int ItemRareCompare(ConfigDataHomeSeedInfo _1, ConfigDataHomeSeedInfo _1)
	{
		int num = ((!_1.IsMutexWithAuto) ? 1 : 0);
		int num2 = ((!_1.IsMutexWithAuto) ? 1 : 0) - num;
		if (num2 != 0)
		{
			return num2;
		}
		return _1.ID - _1.ID;
	}

	public void Show(GameObject _1, Camera _1, Transform _1)
	{
		UIUtility.UpdateTargetGoPosByReferenceGo(gameObject, _1, _1 as RectTransform, _1);
		m_state.SetToUIStateExtra("Show");
		if (m_curLandIndex == -1)
		{
			m_plantAllButton.SetActiveSafely(_1: true);
			m_plantButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_plantAllButton.SetActiveSafely(_1: false);
			m_plantButton.SetActiveSafely(_1: true);
		}
	}

	public void SetLandIndex(int _1)
	{
		m_curLandIndex = _1;
	}

	private void OnItemClicked(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		foreach (CommonItemIconUIController item in m_seedPool.GetList())
		{
			item.ShowFrame(_1: false);
		}
		commonItemIconUIController.ShowFrame(_1: true);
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
		m_seedPool.GetList().get_Item(0).ShowFrame(_1: true);
		m_selectedSeedId = configDataHomeSeedInfo.ID;
		RefreshLowerPanelState(configDataHomeSeedInfo);
	}

	private void RefreshLowerPanelState(ConfigDataHomeSeedInfo _1)
	{
		if (_1.SeedItemID == 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.Produce.get_Item(0).ItemId);
			m_iconItemCtrl.SetItemInfo(configDataItemInfo.ItemIcon, configDataItemInfo.Rarity, 0, _1: false);
			m_seedText.text = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.Produce.get_Item(0).ItemId).ItemNameStrKey);
			List<ItemInfo> list = GameStaticVar.gamePlayer._0024JwD(-1, _1.ID);
			m_numberText.text = list.get_Item(0).Count.ToString();
		}
		else
		{
			ItemInfo itemInfo = FarmUtility.FindFlowerFirstDropItem(_1.Produce2);
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_iconItemCtrl.SetItemInfo(configDataItemInfo2.ItemIcon, configDataItemInfo2.Rarity, 0, _1: false);
			m_seedText.text = ConfigDataUtils._0024kGb(configDataItemInfo2.ItemNameStrKey);
			m_numberText.text = itemInfo.Count.ToString();
		}
		m_timeText.text = UIUtility.TimeSpanToStringHMS(TimeSpan.FromSeconds(_1.CompleteTime));
	}

	public void Close()
	{
		m_state.SetToUIStateExtra("Close", false, false);
	}

	public void UpdateAuto()
	{
		m_border.SetActiveSafely(_1: true);
		m_buttonGroup.SetActiveSafely(_1: true);
		bool flag = false;
		if (GameStaticVar.gamePlayer._0024TVD() != null)
		{
			flag = GameStaticVar.gamePlayer._0024TVD().IsAuto;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(m_selectedSeedId);
		m_tuoGuanGroup.SetActiveSafely(_1: false);
		if ((configDataHomeSeedInfo != null) & flag)
		{
			m_tuoGuanGroup.SetActiveSafely(configDataHomeSeedInfo.IsMutexWithAuto);
			m_border.SetActiveSafely(!configDataHomeSeedInfo.IsMutexWithAuto);
			m_buttonGroup.SetActiveSafely(!configDataHomeSeedInfo.IsMutexWithAuto);
		}
	}
}
