using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class BagUITask(string p1) : UITask(typeof(BagUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		TabItemInit,
		TabItemChange,
		TabItemLocation
	}

	public int m_isAscend = 1;

	private BagUIController m_mainCtrl;

	private UISceneLayer m_gmBagUILayer;

	private GmBagUIController m_gmBagUIController;

	private BagType m_displayType = BagType.BagType_Item;

	private List<BagItem> m_bagCache = new List<BagItem>();

	private List<BagItem> m_filteredBagCache = new List<BagItem>();

	private BagItem m_clickBagItemBase;

	private EnchantmentFiltrateInfo m_jewelryFiltrateInfo;

	private EnchantmentFiltrateInfo m_pendingFiltrateInfo;

	private List<Type> m_filtrateTypeList = new List<Type>
	{
		typeof(CharacterEquipType),
		typeof(CareerType),
		typeof(Rarity)
	};

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BagUILayer",
			m_layerResPath = ConstDefine.m_bagResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GmBagUILayer",
			m_layerResPath = ConstDefine.m_gmBagUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BagUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BagUIController"),
			m_ctrlName = "BagUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GmBagUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GmBagUIController"),
			m_ctrlName = "GmBagUIController"
		}
	};

	private const string ItemTypeParam = "ItemTypeParam";

	private const string ItemIdParam = "ItemIdParam";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BagUITask StartTask(UIIntent p1, BagType p2 = BagType.BagType_Item, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BagUITask).Name);
		uIIntentReturnable.SetParam("BagType", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is BagUITask result))
		{
			Debug.LogError("start BagUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(p1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation);
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation))
		{
			InitBagCahce();
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation);
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (BagItem item in m_bagCache)
		{
			CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
		}
		return list;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as BagUIController;
		if (m_mainCtrl != null)
		{
			if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				m_gmBagUILayer = m_layerArray[1] as UISceneLayer;
			}
			m_gmBagUIController = m_uiCtrlArray[1] as GmBagUIController;
			m_mainCtrl.SetButtonClickListener("m_quitButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_itemInfoGetPathButton", OnPathCb);
			m_mainCtrl.SetButtonClickListener("m_soulGetButton", OnPathCb);
			m_mainCtrl.SetButtonClickListener("m_orderButton", OnOrderCb);
			m_mainCtrl.SetButtonClickListener("m_arrangeButton", BagUIController_OnArrange);
			m_mainCtrl.SetButtonClickListener("m_autoDecomposedBtn", OnAutoDecomposeBtnClick);
			m_mainCtrl.EventOnUseItem += BagUIController_OnUseItem;
			m_mainCtrl.EventOnUseTreaaureBox += BagUIController_OnUseTreaaureBox;
			m_mainCtrl.EventOnComposeSoul += BagUIController_OnComposeSoulFrament;
			m_mainCtrl.EventOnLock += BagUIController_OnLock;
			m_mainCtrl.EventOnForge += BagUIController_OnForge;
			m_mainCtrl.EventOnRefine += BagUIController_OnRefine;
			m_mainCtrl.EventOnSuHun += BagUIController_OnSuHun;
			m_mainCtrl.m_soulDetailCtrl.EventOnDiscard += BagUIController_OnDiscard;
			m_mainCtrl.m_soulDetailCtrl.EventOnLock += BagUIController_OnLock;
			m_mainCtrl.EventOnRecommend += BagUIController_OnRecommend;
			m_mainCtrl.SetButtonClickListener("m_mainButton", (UIControllerBase p1) =>
			{
				QuickEnterUITask.SetBelongUITask(this);
			});
			m_mainCtrl.EventOnDissolveBtnClicked += BagUIController_OnDissolveSoulClicked;
			m_mainCtrl.EventOnJewelryFilterButtonClick += OnJewelryFilterButtonClick;
			m_mainCtrl.SetToggleValueChangedListener("m_fragmentToggle", (UIControllerBase p1, bool p2) =>
			{
				OnToggleCb(BagType.BagType_CharacterFragment, p2);
			});
			m_mainCtrl.SetToggleValueChangedListener("m_itemToggle", (UIControllerBase p1, bool p2) =>
			{
				OnToggleCb(BagType.BagType_Item, p2);
			});
			m_mainCtrl.SetToggleValueChangedListener("m_materialToggle", (UIControllerBase p1, bool p2) =>
			{
				OnToggleCb(BagType.BagType_EnchantmentScroll, p2);
			});
			m_mainCtrl.SetToggleValueChangedListener("m_equipToggle", (UIControllerBase p1, bool p2) =>
			{
				OnToggleCb(BagType.BagType_Soul, p2);
			});
			m_mainCtrl.SetToggleValueChangedListener("m_specialToggle", (UIControllerBase p1, bool p2) =>
			{
				OnToggleCb(BagType.BagType_Special, p2);
			});
		}
		RegisterListener();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnUseItem -= BagUIController_OnUseItem;
			m_mainCtrl.EventOnForge -= BagUIController_OnForge;
			m_mainCtrl.EventOnRefine -= BagUIController_OnRefine;
			m_mainCtrl.EventOnSuHun -= BagUIController_OnSuHun;
			m_mainCtrl.EventOnUseTreaaureBox -= BagUIController_OnUseTreaaureBox;
			m_mainCtrl.EventOnRecommend -= BagUIController_OnRecommend;
			m_mainCtrl.EventOnComposeSoul -= BagUIController_OnComposeSoulFrament;
			m_mainCtrl.EventOnLock -= BagUIController_OnLock;
			m_mainCtrl.m_soulDetailCtrl.EventOnLock -= BagUIController_OnLock;
			m_mainCtrl.m_soulDetailCtrl.EventOnDiscard -= BagUIController_OnDiscard;
			m_mainCtrl.EventOnDissolveBtnClicked -= BagUIController_OnDissolveSoulClicked;
			m_mainCtrl.EventOnJewelryFilterButtonClick -= OnJewelryFilterButtonClick;
		}
		UnregisterListener();
	}

	private void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
			StartUpdatePipeLine();
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			if (CommonUITask.Instance.m_mainCtrl.IsOpenDebugGUI && m_gmBagUILayer != null && m_gmBagUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_gmBagUILayer);
			}
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				UIProcess p = m_mainCtrl.CreateShowUIProcess(m_bagCache.Count == 0);
				DelayPlayProcess(p, 1uL);
			}
			BagItem bagItem = m_clickBagItemBase;
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemLocation))
			{
				int structParam = uIIntentCustom.GetStructParam<int>("ItemIdParam");
				BagItem displayItemById = GetDisplayItemById(structParam, 0L);
				bagItem = ((displayItemById != null) ? displayItemById : bagItem);
			}
			bool p2 = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemInit);
			List<BagItem> displayBagCache = GetDisplayBagCache();
			m_mainCtrl.UpdateView(m_displayType, displayBagCache, bagItem, m_isAscend, p2);
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
			{
				m_mainCtrl.ResetScrollViewToTop();
				m_mainCtrl.UpdateJeweryFilterButton(m_jewelryFiltrateInfo != null && m_jewelryFiltrateInfo.HasValue());
			}
			BagUtilty.UpdateRedPoint();
		}
	}

	private void BagUIController_OnLock(BagItem p1)
	{
		m_clickBagItemBase = p1;
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(p1.InstanceId, !p1.IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				BagUtilty.ShowLockTip(p1.m_type, m_clickBagItemBase.IsLocked);
				if (itemLockNetTask2.Result == 0)
				{
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemLockNetTask.Start();
	}

	private void BagUIController_OnDiscard(SoulItemInfo p1)
	{
		m_clickBagItemBase = p1;
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(p1.InstanceId, !p1.PreDiscard);
		itemDiscardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					StartUpdatePipeLine();
					TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024thb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024thb(StringTableId.StringTableId_BagDisCardTip2));
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemDiscardNetTask.Start();
	}

	private void BagUIController_OnArrange(UIControllerBase p1)
	{
		BagItem curBagItem = m_mainCtrl.CurBagItem;
		if (curBagItem != null && !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulArrange) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulArrage))
		{
			Pause();
			if (curBagItem is SoulItemInfo soulItemInfo)
			{
				SaveBagIntent(ItemType.ItemType_Soul, soulItemInfo.m_itemId);
				SoulArrangeUITask.StartTask(m_currIntent);
			}
		}
	}

	private void OnBackCb(UIControllerBase p1)
	{
		BagUIController_OnReturn();
	}

	private void OnPathCb(UIControllerBase p1)
	{
		BagItem curBagItem = m_mainCtrl.CurBagItem;
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (curBagItem != null && uIIntentCustom != null)
		{
			SaveBagIntent(curBagItem.m_type, curBagItem.m_itemId);
			ItemGetApproachUITask.StartUITask(curBagItem.m_type, curBagItem.m_itemId, m_currIntent);
		}
	}

	private void SaveBagIntent(ItemType p1, int p2)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("ItemIdParam", p2);
			uIIntentCustom.SetParam("ItemTypeParam", p1);
		}
	}

	private void OnOrderCb(UIControllerBase p1)
	{
		m_isAscend = -m_isAscend;
		m_clickBagItemBase = null;
		EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
		StartUpdatePipeLine();
		m_mainCtrl.ResetScrollViewToTop();
	}

	private void OnAutoDecomposeBtnClick(UIControllerBase p1)
	{
		if (GameStaticVar.gamePlayer._0024DVD(GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose))
		{
			TreasureBoxAutoDecomposeUITask.StartUITask().ActionOnConfirmDecomposed = () =>
			{
				EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
				StartUpdatePipeLine();
			};
		}
	}

	private void BagUIController_OnForge(BagItem p1)
	{
		if (m_displayType == BagType.BagType_Soul && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStarUp) && p1 is SoulItemInfo soulItemInfo)
		{
			SaveBagIntent(ItemType.ItemType_Soul, soulItemInfo.m_itemId);
			Pause();
			SoulIntensifyUITask.StartTask(soulItemInfo, m_currIntent);
		}
	}

	private void BagUIController_OnRefine(BagItem p1)
	{
		if (m_displayType != BagType.BagType_Soul || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine))
		{
			return;
		}
		SoulItemInfo soulItemInfo = p1 as SoulItemInfo;
		long p2 = soulItemInfo?.InstanceId ?? 0;
		if (soulItemInfo != null)
		{
			SaveBagIntent(ItemType.ItemType_Soul, soulItemInfo.m_itemId);
		}
		SoulPropRefineUITask.StartTask(p2, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void BagUIController_OnSuHun(BagItem p1)
	{
		if (m_displayType != BagType.BagType_Soul || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun))
		{
			return;
		}
		if (p1 is SoulItemInfo soulItemInfo)
		{
			SaveBagIntent(ItemType.ItemType_Soul, soulItemInfo.m_itemId);
		}
		SoulMergeUITask.StartTask(m_currIntent, SoulMergeUITask.SoulMergeUIType.Merge, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnToggleCb(BagType p1, bool p2)
	{
		if (p2 && p1 != m_displayType)
		{
			m_displayType = p1;
			m_clickBagItemBase = null;
			EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
			StartUpdatePipeLine();
		}
	}

	private void BagUIController_OnReturn()
	{
		m_bagCache.Clear();
		m_filteredBagCache.Clear();
		m_displayType = BagType.BagType_Item;
		m_clickBagItemBase = null;
		m_mainCtrl.ClearBagCahce();
		m_isAscend = 1;
		if (m_jewelryFiltrateInfo != null)
		{
			m_jewelryFiltrateInfo.ClearValue();
			m_jewelryFiltrateInfo = null;
		}
		SaveBagIntent(ItemType.ItemType_Unknow, 0);
		Pause();
		ReturnPrevUITask();
	}

	private void InitBagCahce()
	{
		m_bagCache.Clear();
		IEnumerable<BagItem> enumerable = null;
		if (m_displayType == BagType.BagType_CharacterFragment)
		{
			enumerable = m_playerContext.GamePlayer._0024qud<BagItem>(BagType.BagType_CharacterFragment);
		}
		else if (m_displayType == BagType.BagType_Item)
		{
			enumerable = m_playerContext.GamePlayer._0024qud<BagItem>(BagType.BagType_Item);
		}
		else if (m_displayType == BagType.BagType_EnchantmentScroll)
		{
			enumerable = m_playerContext.GamePlayer._0024qud<BagItem>(BagType.BagType_EnchantmentScroll);
		}
		else if (m_displayType == BagType.BagType_Soul)
		{
			enumerable = m_playerContext.GamePlayer._0024qud<BagItem>(BagType.BagType_Soul);
		}
		else if (m_displayType == BagType.BagType_Special)
		{
			enumerable = m_playerContext.GamePlayer._0024qud<BagItem>(BagType.BagType_Special);
		}
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
				if (configDataItemInfo != null && !configDataItemInfo.Hidden)
				{
					m_bagCache.Add(item);
				}
			}
		}
		if (m_displayType == BagType.BagType_Item)
		{
			m_bagCache.Sort(BagItemRareCompare);
		}
		else if (m_displayType == BagType.BagType_Soul)
		{
			m_bagCache.Sort(BagSoulItemRareCompare);
		}
		else
		{
			m_bagCache.Sort(SortBagItems);
		}
		ApplyJewelryFilter();
		CalClickBagItemBase();
	}

	public static int CompareBool(bool p1, bool p2)
	{
		if (p1)
		{
			if (!p2)
			{
				return -1;
			}
		}
		else if (p2 && !p1)
		{
			return 1;
		}
		return 0;
	}

	private int SortBagItems(BagItem p1, BagItem p2)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(p1.m_itemId, p1.m_type);
		int num = UIUtility.GetItemRarity(p2.m_itemId, p2.m_type) - itemRarity;
		int num2 = p1.m_itemId - p2.m_itemId;
		int num3 = 0;
		int num4 = CompareBool(p1.m_type == ItemType.ItemType_CommonCharacterFrag, p2.m_type == ItemType.ItemType_CommonCharacterFrag);
		if (num4 != 0)
		{
			return num4;
		}
		if (p1.m_type == ItemType.ItemType_EnchantmentScroll && p2.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			return BagUtilty.CompareJewelryByRarityAndIdDesc(p1, p2, m_isAscend);
		}
		num3 = ((num == 0) ? num2 : num);
		return m_isAscend * num3;
	}

	public int BagSoulItemRareCompare(BagItem p1, BagItem p2)
	{
		SoulItemInfo soulItemInfo = p1 as SoulItemInfo;
		SoulItemInfo soulItemInfo2 = p2 as SoulItemInfo;
		int num = soulItemInfo2.ItemConfig.Rarity - soulItemInfo.ItemConfig.Rarity;
		int result = soulItemInfo.m_itemId - soulItemInfo2.m_itemId;
		if (num != 0)
		{
			return m_isAscend * num;
		}
		int num2 = SoulInsertUIController.CommonMatID(soulItemInfo) - SoulInsertUIController.CommonMatID(soulItemInfo2);
		if (num2 != 0)
		{
			return m_isAscend * num2;
		}
		int num3 = soulItemInfo.Config.SoulNameId - soulItemInfo2.Config.SoulNameId;
		if (num3 != 0)
		{
			return m_isAscend * num3;
		}
		int num4 = soulItemInfo.Config.SoulType - soulItemInfo2.Config.SoulType;
		if (num4 != 0)
		{
			return m_isAscend * num4;
		}
		int num5 = soulItemInfo.Level - soulItemInfo2.Level;
		if (num5 != 0)
		{
			return -m_isAscend * num5;
		}
		return result;
	}

	public int BagItemRareCompare(BagItem p1, BagItem p2)
	{
		bool flag = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(p1.m_itemId) != null;
		bool flag2 = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(p2.m_itemId) != null;
		if (flag ^ flag2)
		{
			return m_isAscend * ((!flag) ? 1 : (-1));
		}
		ItemFunType funType = p1.ItemConfig.FunType;
		ItemFunType funType2 = p2.ItemConfig.FunType;
		int sortNumByFunType = BagUtilty.GetSortNumByFunType(funType);
		int num = BagUtilty.GetSortNumByFunType(funType2) - sortNumByFunType;
		int num2 = p2.ItemConfig.Rarity - p1.ItemConfig.Rarity;
		int num3 = p1.m_itemId - p2.m_itemId;
		int num4 = 0;
		if (num != 0)
		{
			num4 = num;
		}
		else
		{
			num4 = ((num2 == 0) ? num3 : num2);
		}
		return m_isAscend * num4;
	}

	private void CalClickBagItemBase()
	{
		List<BagItem> displayBagCache = GetDisplayBagCache();
		if (m_clickBagItemBase != null)
		{
			m_clickBagItemBase = GetDisplayItemById(m_clickBagItemBase.m_itemId, 0L);
		}
		else if (displayBagCache.Count > 0)
		{
			m_clickBagItemBase = displayBagCache.get_Item(0);
		}
	}

	private List<BagItem> GetDisplayBagCache()
	{
		if (m_displayType == BagType.BagType_EnchantmentScroll && m_jewelryFiltrateInfo != null && m_jewelryFiltrateInfo.HasValue())
		{
			return m_filteredBagCache;
		}
		return m_bagCache;
	}

	private BagItem GetDisplayItemById(int p1, long p2)
	{
		List<BagItem> displayBagCache = GetDisplayBagCache();
		foreach (BagItem item in displayBagCache)
		{
			if (item.m_itemId == p1)
			{
				return item;
			}
		}
		if (displayBagCache.Count <= 0)
		{
			return null;
		}
		return displayBagCache.get_Item(0);
	}

	private void BagUIController_OnUseItem(BagItem p1, int p2, BagType p3)
	{
		m_displayType = p3;
		m_clickBagItemBase = p1;
		SaveBagIntent(p1.m_type, p1.m_itemId);
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, p1.m_itemId))
		{
			return;
		}
		if (p1.m_type == ItemType.ItemType_Shenlinjindan)
		{
			ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p1.m_itemId);
			if (configDataShenlinjindanInfo.GetSpecificCharacter() != 0)
			{
				if (GameStaticVar.gamePlayer._0024snD(configDataShenlinjindanInfo.GetSpecificCharacter()) is StaticActor p4)
				{
					ImmediateDetailUITask.StartTask(p4, p1, null);
					return;
				}
				string arg = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataShenlinjindanInfo.GetSpecificCharacter()).NameStrKey);
				arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTipNoHero), arg);
				TipWindowUITask.ShowTipWindow(arg);
			}
			else
			{
				ImmediateGradeListUITask.StartTask(p1);
			}
		}
		else
		{
			StartUseItemNetTask(p1, p2);
		}
	}

	private void StartUseItemNetTask(BagItem p1, int p2)
	{
		ConfigDataItemInfo confItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(p1.m_itemId, p1.m_type, p2);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.TabItemLocation);
				StartUpdatePipeLine();
				List<BagItem> items = itemUseNetTask2.Items;
				ShowRewardGoodsUITask(items, p1.m_itemId, p1.m_type, p2);
				UserItemInterSpeical(confItem, p2);
			}
			else if (itemUseNetTask2.Result == 3001 && p1.ItemConfig.FunType == ItemFunType.ItemFunType_SoulParticle)
			{
				BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, CurrentIntent);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	private void UserItemInterSpeical(ConfigDataItemInfo p1, int p2)
	{
		if (p1.FunType == ItemFunType.ItemFunType_TriggerDialog && p1.FunParams.Count > 1)
		{
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1.FunParams.get_Item(1));
			if (configDataOperationInCamp != null)
			{
				DialogUITask.StartDialogUITask(configDataOperationInCamp.DialogueID);
			}
		}
		else if (p1.FunType == ItemFunType.ItemFunType_AddSecretsDailyRewardTimes && p1.FunParams.Count > 1)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_BagTip1);
			string arg = string.Empty;
			foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo())
			{
				if (item.Value.CopyType == (SecretsCopyType)p1.FunParams.get_Item(0))
				{
					arg = item.Value.SecretsTopName;
				}
			}
			TipWindowUITask.ShowTipWindow(string.Format(format, arg, p1.FunParams.get_Item(1) * p2));
		}
		else if (p1.FunType == ItemFunType.ItemFunType_UnlockDelegateMission)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GetDelegateMissionSucceed);
		}
		else if (p1.FunType == ItemFunType.ItemFunType_AddCliqueChallengeSweep)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JianghuSweepAddTimeTip);
		}
		else if (p1.FunType == ItemFunType.ItemFunType_AddEnergy)
		{
			int num = p1.FunParams.GetValueSafely(0, 1) * p2;
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuyEnergyTip4), num));
		}
	}

	private void BagUIController_OnComposeSoulFrament(BagItem p1, int p2, BagType p3)
	{
		m_displayType = p3;
		m_clickBagItemBase = p1;
		SaveBagIntent(p1.m_type, p1.m_itemId);
		ConfigDataSoulRarityInfo soulRarityInfoByParticleId = BagUtilty.GetSoulRarityInfoByParticleId(p1.m_itemId);
		if (soulRarityInfoByParticleId == null)
		{
			Debug.LogError("in BagUIController_OnComposeSoulFrament, get confSoulRarityInfo error!");
			return;
		}
		int p4 = 0;
		if (!m_playerContext.GamePlayer._0024AjD(soulRarityInfoByParticleId.Rarity, p2, out p4))
		{
			if (p4 == 3001)
			{
				BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, CurrentIntent);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p4);
			}
			return;
		}
		ComposeSoulNetTask composeSoulNetTask = new ComposeSoulNetTask(soulRarityInfoByParticleId, p2);
		composeSoulNetTask.EventOnStop += (Task task) =>
		{
			ComposeSoulNetTask composeSoulNetTask2 = task as ComposeSoulNetTask;
			if (composeSoulNetTask2.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.TabItemLocation);
				StartUpdatePipeLine();
				List<BagItem> bagItem = composeSoulNetTask2.BagItem;
				ShowRewardGoodsUITask(bagItem, p1.m_itemId, p1.m_type, p2);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(composeSoulNetTask2.Result);
			}
		};
		composeSoulNetTask.Start();
	}

	private void BagUIController_OnUseTreaaureBox(BagItem p1, int p2, BagType p3)
	{
		m_displayType = p3;
		m_clickBagItemBase = p1;
		if (p1.ItemConfig.FunType == ItemFunType.ItemFunType_SelfTreasureBox)
		{
			BagGiftUITask.StartUITask(p1, null, BagGiftUITask.ItemUseType.Bag, null, 0, p2);
		}
		else
		{
			BagSkinGiftUITask.StartUITask(p1);
		}
	}

	private void BagUIController_OnRecommend(BagItem p1)
	{
		if (p1.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
		{
			EnchantmentSuitableCharactersUITask.StartTask(null, p1.ItemConfig.ID);
		}
	}

	private void BagUIController_OnDissolveSoulClicked()
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulDecompose))
		{
			SoulDissolveUITask.StartTask(CurrentIntent);
		}
	}

	private void ShowRewardGoodsUITask(List<BagItem> p1, int p2, ItemType p3, int p4)
	{
		if (p1 == null)
		{
			Debug.LogError("in ShowRewardGoodsUITask , bagTask error ");
		}
		else
		{
			if (p1.Count <= 0)
			{
				return;
			}
			ShowRewardUITask.StartUITask(p1, p2: false, () =>
			{
				if (p1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul))
				{
					BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
				}
			});
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.TabItemLocation);
			StartUpdatePipeLine();
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			ItemType structParam = uIIntentCustom.GetStructParam<ItemType>("ItemTypeParam");
			int structParam2 = uIIntentCustom.GetStructParam<int>("ItemIdParam");
			if (structParam != ItemType.ItemType_Unknow && structParam2 > 0)
			{
				m_displayType = BagItemHelper._0024WmB(structParam);
				m_currPipeLineCtx.AddUpdateMask(2);
			}
			else
			{
				m_displayType = uIIntentCustom.GetStructParam<BagType>("BagType");
			}
		}
		m_currPipeLineCtx.AddUpdateMask(0);
	}

	private void ApplyJewelryFilter()
	{
		m_filteredBagCache.Clear();
		if (m_displayType != BagType.BagType_EnchantmentScroll || m_jewelryFiltrateInfo == null || !m_jewelryFiltrateInfo.HasValue())
		{
			return;
		}
		foreach (BagItem item in m_bagCache)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
			if (configDataEnchantmentScrollInfo != null && m_jewelryFiltrateInfo.Filtrate(configDataEnchantmentScrollInfo))
			{
				m_filteredBagCache.Add(item);
			}
		}
	}

	private void OnJewelryFilterButtonClick()
	{
		if (m_displayType == BagType.BagType_EnchantmentScroll)
		{
			if (m_jewelryFiltrateInfo == null)
			{
				m_jewelryFiltrateInfo = new EnchantmentFiltrateInfo();
			}
			m_pendingFiltrateInfo = new EnchantmentFiltrateInfo();
			m_pendingFiltrateInfo.Copy(m_jewelryFiltrateInfo);
			EnchantmentFiltrateUITask.StartUITask(m_currIntent, m_pendingFiltrateInfo, m_filtrateTypeList, OnJewelryFiltrateUITaskConfirm);
		}
	}

	private void OnJewelryFiltrateUITaskConfirm()
	{
		if (m_displayType != BagType.BagType_EnchantmentScroll || State != TaskState.Running)
		{
			return;
		}
		if (m_pendingFiltrateInfo != null && m_pendingFiltrateInfo.HasValue())
		{
			List<BagItem> list = new List<BagItem>();
			foreach (BagItem item in m_bagCache)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
				if (configDataEnchantmentScrollInfo != null && m_pendingFiltrateInfo.Filtrate(configDataEnchantmentScrollInfo))
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				TipWindowUITask.ShowTipWindow("没有符合条件的饰品");
				m_pendingFiltrateInfo = null;
				return;
			}
		}
		if (m_jewelryFiltrateInfo == null)
		{
			m_jewelryFiltrateInfo = new EnchantmentFiltrateInfo();
		}
		m_jewelryFiltrateInfo.Copy(m_pendingFiltrateInfo);
		m_pendingFiltrateInfo = null;
		EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
		StartUpdatePipeLine();
	}
}
