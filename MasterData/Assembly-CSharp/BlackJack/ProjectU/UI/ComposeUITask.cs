using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class ComposeUITask(string _1) : UITask(typeof(ComposeUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		UIModeChg,
		TabChangeOrInit,
		SelectCard,
		ItemDeCompose,
		ItemDecomposeLockItem,
		Compose,
		SelectEnchantment
	}

	public ComposeUIController m_mainCtrl;

	private PlayerCurrencyUIController m_playerResourceCtrl;

	private ComposeUIMode m_curMode;

	private ComposeDisplayType m_displayType;

	private int m_prevBagSoulCount;

	private List<BagItem> m_rewardItems = new List<BagItem>();

	private List<BagItem> m_bagChache = new List<BagItem>();

	private List<BagItem> m_bagItemList1 = new List<BagItem>();

	private List<BagItem> m_bagItemList2 = new List<BagItem>();

	private int m_deComposeGold;

	private List<BagItem> m_bagRecipeInfoCache = new List<BagItem>();

	private List<BagItem> m_bagRecipeInfoNoGetCache = new List<BagItem>();

	private int m_weaponCharId;

	private BagItem m_slectBagItem;

	private bool m_canAddEnhanctCompseReceiptNew;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ComposeUILayer",
			m_layerResPath = ConstDefine.m_composeUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ComposeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ComposeUIController"),
			m_ctrlName = "ComposeUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ComposeUILayer",
			m_attachPath = "./Margin/PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ComposeUITask StartTask(UIIntent _1, Action _1, ComposeUIMode _1 = ComposeUIMode.SelectCard, ComposeDisplayType _1 = ComposeDisplayType.Item, BagItem _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ComposeUITask).Name);
		uIIntentReturnable.SetParam("ComposeUIMode", (int)_1);
		uIIntentReturnable.SetParam("ComposeDisplayType", (int)_1);
		uIIntentReturnable.SetParam("SelectBagItem", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is ComposeUITask result))
		{
			Debug.LogError("start ComposeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom);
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
		SendClearWeaponRecipeNet();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		SaveUIStateToIntent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom);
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
		SendClearWeaponRecipeNet();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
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
		SendClearWeaponRecipeNet();
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			InitBagCahce();
		}
		if (m_curMode == ComposeUIMode.Compose)
		{
			InitComposeRecipe();
		}
		m_prevBagSoulCount = GameStaticVar.gamePlayer._0024McD<SoulItemInfo>().Count();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			CollectBagRes(list);
		}
		if (m_curMode == ComposeUIMode.Compose)
		{
			CollectComposeRecipeRes(list);
		}
		return list;
	}

	private void CollectBagRes(List<string> _1)
	{
		foreach (BagItem item in m_bagChache)
		{
			string itemIcon = UIUtility.GetItemIcon(item.m_itemId, item.m_type);
			CollectSprite(_1, itemIcon);
		}
	}

	private void CollectComposeRecipeRes(List<string> _1)
	{
		foreach (BagItem item in m_bagRecipeInfoCache)
		{
			string itemIcon = UIUtility.GetItemIcon(item.m_itemId, item.m_type);
			CollectSprite(_1, itemIcon);
		}
		CollectSprite(_1, "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991");
		CollectSprite(_1, "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999992.png@I439999992");
		CollectSprite(_1, "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999993.png@I439999993");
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

	protected override void OnReconnectInitEnd()
	{
		m_mainCtrl.CleanOnUIModeChg();
		StartUpdatePipeLine();
		base.OnReconnectInitEnd();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as ComposeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += ComposeUIController_OnCloseCb;
			m_mainCtrl.EventOnCompose += ComposeUIController_ComposeItemNetTask;
			m_mainCtrl.EventOnWeaponGradeUp += ComposeUIController_ComposeWeaponGradeNetTask;
			m_mainCtrl.EventOnComposeSoul += ComposeUIController_ComposeSoulNetTask;
			m_mainCtrl.EventOnDecompose += ComposeUIController_OnDecomposeCb;
			m_mainCtrl.EventOnLockItem += ComposeUIController_OnLockItem;
			m_mainCtrl.EventOnShowPanel += ComposeUIController_OnChgShowMode;
			m_mainCtrl.EventOnItemDisPlay += ComposeUIController_OnChgDisplayType;
			m_mainCtrl.EventOnSelectSkip += ComposeUIController_OnSelectSkip;
			m_mainCtrl.EventOnSelectRecipe += ComposeUIController_SelectCardCb;
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", ComposeUIController_OnExplainCb);
			m_mainCtrl.SetButtonClickListener("m_mainButton", delegate
			{
				QuickEnterUITask.SetBelongUITask(this);
			});
			m_mainCtrl.EventOnUseItem += ComposeUIController_OnUseItem;
			m_mainCtrl.EventOnShowEnchantSort += Compose_OnEventOnShowEnchantSort;
			m_mainCtrl.ActionOnRewardClose = OnRewardClose;
		}
		m_playerResourceCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if (m_playerResourceCtrl != null)
		{
			m_playerResourceCtrl.InitCurrencyInfo(new ShowCurrencyType[1]);
			m_playerResourceCtrl.m_belongTask = this;
		}
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void ComposeFliter_EventOnConfrim(EnchantmentResonanceInfoFliter _1)
	{
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= ComposeUIController_OnCloseCb;
			m_mainCtrl.EventOnCompose -= ComposeUIController_ComposeItemNetTask;
			m_mainCtrl.EventOnWeaponGradeUp -= ComposeUIController_ComposeWeaponGradeNetTask;
			m_mainCtrl.EventOnComposeSoul -= ComposeUIController_ComposeSoulNetTask;
			m_mainCtrl.EventOnDecompose -= ComposeUIController_OnDecomposeCb;
			m_mainCtrl.EventOnLockItem -= ComposeUIController_OnLockItem;
			m_mainCtrl.EventOnShowPanel -= ComposeUIController_OnChgShowMode;
			m_mainCtrl.EventOnItemDisPlay -= ComposeUIController_OnChgDisplayType;
			m_mainCtrl.EventOnSelectSkip -= ComposeUIController_OnSelectSkip;
			m_mainCtrl.EventOnSelectRecipe -= ComposeUIController_SelectCardCb;
			m_mainCtrl.EventOnUseItem -= ComposeUIController_OnUseItem;
			m_mainCtrl.EventOnShowEnchantSort -= Compose_OnEventOnShowEnchantSort;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void ComposeUIController_OnUseItem(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void ComposeUIController_OnSelectSkip()
	{
		m_mainCtrl.ShowSelectRecipeRewardView(m_rewardItems);
		m_mainCtrl.PlayerSelectCardSuccess(_1: true, () =>
		{
			m_mainCtrl.ShowSelectRecipeView();
			m_mainCtrl.EnableToggle(_1: true);
			m_mainCtrl.m_backButton.enabled = true;
		});
	}

	private void SendClearWeaponRecipeNet()
	{
		new SoulClearWeaponRecipeNetTask().Send(null);
	}

	protected override void UpdateView()
	{
		bool flag = false;
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			flag = true;
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.m_curMode = m_curMode;
		m_mainCtrl.m_displayType = m_displayType;
		m_mainCtrl.InitToggle();
		m_mainCtrl.UpdateRedPoint();
		m_mainCtrl.EnableToggle(_1: true);
		m_mainCtrl.m_backButton.enabled = true;
		m_mainCtrl.HideBatchCounter();
		if (m_curMode == ComposeUIMode.SelectCard)
		{
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectCard))
			{
				m_mainCtrl.m_backButton.enabled = false;
				m_mainCtrl.EnableToggle(_1: false);
				m_mainCtrl.PlayerSelectCardSuccess(_1: false, () =>
				{
					m_mainCtrl.ShowSelectRecipeView();
					m_mainCtrl.EnableToggle(_1: true);
					m_mainCtrl.m_backButton.enabled = true;
				});
				m_mainCtrl.ShowSelectRecipeRewardView(m_rewardItems);
			}
			else
			{
				m_mainCtrl.ShowSelectReceiptViewWithCheckout();
			}
		}
		else if (m_curMode == ComposeUIMode.DeCompose)
		{
			m_mainCtrl.InitBagItemToggle();
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UIModeChg) | flag)
			{
				PlayUIProcess(m_mainCtrl.CreateUIModeChangeProcess(_1: true));
				m_mainCtrl.ShowDecomposeView(m_bagChache, m_bagItemList1.Count);
			}
			else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ItemDeCompose))
			{
				m_mainCtrl.ShowDecomposeRewardView(m_rewardItems, m_deComposeGold);
				m_mainCtrl.HideDecomposeDetail();
				PlayUIProcess(m_mainCtrl.CreateDeComposeProcess(), _1: true, delegate
				{
					m_mainCtrl.ShowDecomposeView(m_bagChache, m_bagItemList1.Count);
				});
			}
			else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ItemDecomposeLockItem))
			{
				m_mainCtrl.ShowDecomposeAftLockItem(m_bagChache, m_bagItemList1.Count, _1: false);
				m_mainCtrl.ShowItemInPutCtrl();
			}
			else
			{
				m_mainCtrl.ShowDecomposeView(m_bagChache, m_bagItemList1.Count);
			}
		}
		else
		{
			if (m_curMode != ComposeUIMode.Compose)
			{
				return;
			}
			m_mainCtrl.InitBagItemToggle();
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.UIModeChg) | flag)
			{
				if (m_slectBagItem == null)
				{
					m_mainCtrl.ResetMatScrollViewToTop();
				}
				m_mainCtrl.ShowComposeView(m_bagRecipeInfoCache, m_bagRecipeInfoNoGetCache, m_slectBagItem);
				PostDelayTicksExecuteAction(PlayLianHuaItemProcess, (ulong)(int)(flag ? 1u : 0u));
				PlayUIProcess(m_mainCtrl.CreateUIModeChangeProcess(_1: false));
			}
			else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Compose))
			{
				PlayUIProcess(m_mainCtrl.CreateComposeSuccessProcess(m_mainCtrl.RecipeInfoNeedItemCount()), _1: true, delegate
				{
					if (m_displayType == ComposeDisplayType.Weapon)
					{
						m_mainCtrl.ShowWeaponSuccess(m_weaponCharId);
					}
					else
					{
						m_mainCtrl.ShowComposeSuccess(m_rewardItems);
					}
					m_mainCtrl.ShowComposeView(m_bagRecipeInfoCache, m_bagRecipeInfoNoGetCache);
					PlayLianHuaItemProcess();
				});
			}
			else
			{
				m_mainCtrl.ShowComposeView(m_bagRecipeInfoCache, m_bagRecipeInfoNoGetCache);
				m_mainCtrl.ResetMatScrollViewToTop();
				PlayerComposeShowprocess();
			}
		}
	}

	private void PlayerComposeShowprocess()
	{
		if (m_mainCtrl.CurRecipeItem == null)
		{
			PlayUIProcess(m_mainCtrl.CreateUIModeChangeProcess(_1: false));
		}
		else
		{
			PlayLianHuaItemProcess();
		}
	}

	private void PlayLianHuaItemProcess()
	{
		if (m_mainCtrl.CreateLianHuaItemProcess() != null)
		{
			PlayUIProcess(m_mainCtrl.CreateLianHuaItemProcess());
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void CleanCache()
	{
		m_bagChache.Clear();
		m_bagItemList1.Clear();
		m_bagItemList2.Clear();
		m_curMode = ComposeUIMode.SelectCard;
		m_displayType = ComposeDisplayType.Item;
		m_slectBagItem = null;
		m_bagRecipeInfoCache.Clear();
		m_rewardItems.Clear();
		m_mainCtrl.CleacChache();
		m_weaponCharId = 0;
		m_canAddEnhanctCompseReceiptNew = false;
	}

	private void InitBagCahce()
	{
		m_bagChache.Clear();
		m_bagItemList1.Clear();
		m_bagItemList2.Clear();
		IEnumerable<BagItem> enumerable = null;
		if (m_displayType == ComposeDisplayType.Item)
		{
			enumerable = m_playerContext.GamePlayer._0024kOd<BagItem>(BagType.BagType_Item);
		}
		else if (m_displayType == ComposeDisplayType.EnchantmentScroll)
		{
			enumerable = m_playerContext.GamePlayer._0024kOd<BagItem>(BagType.BagType_EnchantmentScroll);
		}
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				int decomposeItemCurrencyCount = ComposeUtils.GetDecomposeItemCurrencyCount(item, CurrencyType.CurrencyType_HeavenDust);
				int num = BagItemHelper._0024kKB(item);
				if ((decomposeItemCurrencyCount == 0 && num == 0) || UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, item.m_itemId, false))
				{
					continue;
				}
				if (item.m_type == ItemType.ItemType_Soul)
				{
					if (!(item is SoulItemInfo soulItemInfo) || m_playerContext.GamePlayer._0024zCD(soulItemInfo.InstanceId))
					{
						continue;
					}
				}
				else if (item.m_type == ItemType.ItemType_EnchantmentScroll && m_playerContext.GamePlayer._0024XcD(item.InstanceId) > 0)
				{
					continue;
				}
				m_bagItemList1.Add(item);
			}
		}
		m_bagItemList1.Sort(SortBagItems);
		m_bagItemList2.Sort(SortBagItems);
		m_bagChache.AddRange(m_bagItemList1);
		m_bagChache.AddRange(m_bagItemList2);
	}

	private int SortBagItems(BagItem _1, BagItem _1)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type);
		int num = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type) - itemRarity;
		int result = _1.m_itemId - _1.m_itemId;
		int num2 = 0;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private void InitComposeRecipe()
	{
		m_bagRecipeInfoCache.Clear();
		m_bagRecipeInfoNoGetCache.Clear();
		if (m_displayType == ComposeDisplayType.Weapon)
		{
			IEnumerable<BagItem> enumerable = m_playerContext.GamePlayer._0024NOd<BagItem>(ItemType.ItemType_WeaponRecipe);
			if (enumerable != null)
			{
				m_bagRecipeInfoCache.AddRange(enumerable);
			}
		}
		else if (m_displayType == ComposeDisplayType.Enchant)
		{
			ComposeUtils.GetAllEnchantItems(m_bagRecipeInfoCache, m_bagRecipeInfoNoGetCache, null);
		}
		else
		{
			IEnumerable<BagItem> enumerable = m_playerContext.GamePlayer._0024NOd<BagItem>(ItemType.ItemType_Recipe);
			if (enumerable != null)
			{
				foreach (BagItem item in enumerable)
				{
					if (ConfigDataLoader.Instance.GetConfigDataRecipeInfo(item.m_itemId) == null)
					{
						continue;
					}
					BagItem recipeItemByItemId = ComposeUtils.GetRecipeItemByItemId(item.m_itemId);
					if (recipeItemByItemId != null)
					{
						BagType bagTypeByItemType = UIUtility.GetBagTypeByItemType(recipeItemByItemId.m_type);
						if (m_displayType == ComposeDisplayType.Special && bagTypeByItemType == BagType.BagType_Special)
						{
							m_bagRecipeInfoCache.Add(item);
						}
					}
				}
			}
		}
		m_bagRecipeInfoCache.Sort(SortComposeBagItems);
		m_bagRecipeInfoNoGetCache.Sort(SortComposeBagItems);
	}

	private int SortComposeBagItems(BagItem _1, BagItem _1)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type);
		int num = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type) - itemRarity;
		int result = _1.m_itemId - _1.m_itemId;
		int num2 = 0;
		int _2 = 0;
		if (m_displayType == ComposeDisplayType.Enchant)
		{
			ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(_1.m_itemId);
			ConfigDataRecipeInfo configDataRecipeInfo2 = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(_1.m_itemId);
			int num3 = ((configDataRecipeInfo != null && m_playerContext.GamePlayer.CanComposeItem(_1.m_itemId, 1, out _2)) ? 1 : 0);
			int num4 = ((configDataRecipeInfo2 != null && m_playerContext.GamePlayer.CanComposeItem(_1.m_itemId, 1, out _2)) ? 1 : 0);
			int num5 = ((!ComposeUtils.IsInComposeEnhanctReceiptIds(_1)) ? 1 : 0);
			int num6 = ((!ComposeUtils.IsInComposeEnhanctReceiptIds(_1)) ? 1 : 0);
			ConfigDataEnchantmentScrollInfo enchantmentScrollByItemId = ComposeUtils.GetEnchantmentScrollByItemId(_1.m_itemId);
			ConfigDataEnchantmentScrollInfo enchantmentScrollByItemId2 = ComposeUtils.GetEnchantmentScrollByItemId(_1.m_itemId);
			CharacterEquipType num7 = enchantmentScrollByItemId?.Equip ?? CharacterEquipType.CharacterEquipType_Cuirass;
			int num8 = (int)(enchantmentScrollByItemId2?.Equip ?? CharacterEquipType.CharacterEquipType_Cuirass);
			int num9 = num3 - num4;
			int num10 = num5 - num6;
			int num11 = (int)(num7 - num8);
			if (num10 != 0)
			{
				return num10;
			}
			if (num9 != 0)
			{
				return num9;
			}
			if (num != 0)
			{
				return num;
			}
			if (num11 != 0)
			{
				return num11;
			}
			return result;
		}
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private void InitDataFromIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_curMode = (ComposeUIMode)_1.GetStructParam<int>("ComposeUIMode");
			m_displayType = (ComposeDisplayType)_1.GetStructParam<int>("ComposeDisplayType");
			if (m_curMode == ComposeUIMode.Compose && m_displayType < ComposeDisplayType.Weapon)
			{
				m_displayType = ComposeDisplayType.Weapon;
			}
			m_slectBagItem = _1.GetClassParam<BagItem>("SelectBagItem");
		}
	}

	private void SaveUIStateToIntent()
	{
		if (m_currIntent is UIIntentReturnable uIIntentReturnable)
		{
			uIIntentReturnable.SetParam("ComposeUIMode", (int)m_curMode);
			uIIntentReturnable.SetParam("ComposeDisplayType", (int)m_displayType);
			uIIntentReturnable.SetParam("SelectBagItem", null);
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private void ComposeUIController_SelectCardCb(SelectCardClientCostType _1, int _1)
	{
		if (_1 == SelectCardClientCostType.Free)
		{
			ComposeUIController_SelectRecipeNetTask(1, _1);
			return;
		}
		ConfigDataCardPoolInfo configDataCardPoolInfo = null;
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
		{
			_ = item;
		}
		if (configDataCardPoolInfo == null)
		{
			return;
		}
		int poolId = configDataCardPoolInfo.ID;
		int _2 = 0;
		bool isSingle = _1 == 1;
		DateTime dateTime = m_playerContext.GamePlayer._0024Jpd();
		m_playerContext.GamePlayer._0024eRD(poolId, isSingle, dateTime, out var _3, out _2);
		switch (_2)
		{
		case 3602:
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardCrystalLack), () =>
			{
			});
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(_2);
			break;
		case 0:
			if (!_3.CanSelect)
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectCardCrystalLack), () =>
				{
				});
			}
			else if (_3.CostType == SelectCardCostType.NormalTicketAndCrystal)
			{
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SmeltBuyTicket);
				int num = (isSingle ? 1 : 10);
				int num2 = m_playerContext.GamePlayer._0024MOd(configDataCardPoolInfo.Ticket, ItemType.ItemType_Item);
				int num3 = num - num2;
				int ticketPrice = configDataCardPoolInfo.TicketPrice;
				MessageBox.Show(string.Format(format, num3 * ticketPrice, num3, m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Crystal)), () =>
				{
					ComposeUIController_SelectCardNetTask(poolId, isSingle);
				}, () =>
				{
				});
			}
			else
			{
				ComposeUIController_SelectCardNetTask(poolId, isSingle);
			}
			break;
		}
	}

	private void ComposeUIController_SelectRecipeNetTask(int _1 = 1, int _1 = 1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltSelectCard))
		{
			return;
		}
		int _2 = 0;
		m_playerContext.GamePlayer.CanTripodSelect(_1, _1: true, out _2);
		switch (_2)
		{
		case 3015:
			BagUtilty.ShowBagSoulFullWarning(CurrentIntent);
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(_2);
			break;
		case 0:
		{
			ComposeSelectRecipeNetTask composeSelectRecipeNetTask = new ComposeSelectRecipeNetTask(_1, _1 == 1);
			composeSelectRecipeNetTask.EventOnStop += (Task task) =>
			{
				if (task is ComposeSelectRecipeNetTask { IsNetworkError: false } composeSelectRecipeNetTask2)
				{
					if (composeSelectRecipeNetTask2.Result == 0)
					{
						if (composeSelectRecipeNetTask2.Items != null)
						{
							m_rewardItems.Clear();
							foreach (KeyValuePair<TripodDropType, List<BagItem>> item in composeSelectRecipeNetTask2.Items)
							{
								m_rewardItems.AddRange(item.Value);
								if (_1 == 1)
								{
									m_mainCtrl.m_selectCardCtrl.m_preRecipeDropType = (int)item.Key;
								}
							}
						}
						EnablePipelineStateMask(PipeLineStateMaskType.SelectCard);
						StartUpdatePipeLine();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(composeSelectRecipeNetTask2.Result);
					}
				}
				else
				{
					Debug.LogError("ComposeSelectRecipeNetTask is null or error !");
				}
			};
			composeSelectRecipeNetTask.Start();
			break;
		}
		}
	}

	private void ComposeUIController_SelectCardNetTask(int _1, bool _1)
	{
		SelectCardNetTask selectCardNetTask = new SelectCardNetTask(_1, _1);
		selectCardNetTask.EventOnSelectCardAck += (int num, int num2, bool flag, List<BagItem> list, List<BagItem> list2, List<BagItem> list3, List<BagItem> list4) =>
		{
			if (num == 0)
			{
				if (list != null)
				{
					m_rewardItems = list;
				}
				EnablePipelineStateMask(PipeLineStateMaskType.SelectCard);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(num);
			}
		};
		selectCardNetTask.Start();
	}

	private void ComposeUIController_OnDecomposeCb(List<BagItem> _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltDeCompose))
		{
			return;
		}
		DecomposeNetTask decomposeNetTask = new DecomposeNetTask(_1);
		decomposeNetTask.EventOnStop += (Task task) =>
		{
			if (task is DecomposeNetTask { IsNetworkError: false } decomposeNetTask2)
			{
				if (decomposeNetTask2.Result == 0)
				{
					if (decomposeNetTask2.RewardItems != null)
					{
						m_rewardItems = decomposeNetTask2.RewardItems;
					}
					m_deComposeGold = decomposeNetTask2.m_gold;
					EnablePipelineStateMask(PipeLineStateMaskType.ItemDeCompose);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(decomposeNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		decomposeNetTask.Start();
	}

	private void ComposeUIController_OnLockItem(BagItem _1)
	{
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(_1.InstanceId, !_1.IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					BagUtilty.ShowLockTip(_1.m_type, _1.IsLocked);
					EnablePipelineStateMask(PipeLineStateMaskType.ItemDecomposeLockItem);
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

	private void ComposeUIController_ComposeItemNetTask(int _1, int _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltCompose))
		{
			return;
		}
		int _2 = 0;
		m_playerContext.GamePlayer.CanComposeItem(_1, _1, out _2);
		switch (_2)
		{
		case 2007:
		case 2008:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HeavenDustNotEnough);
			break;
		case 3018:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ScrollInFull);
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(_2);
			break;
		case 0:
		{
			ComposeItemNetTask composeItemNetTask = new ComposeItemNetTask(_1, _1);
			composeItemNetTask.EventOnStop += (Task task) =>
			{
				if (task is ComposeItemNetTask { IsNetworkError: false } composeItemNetTask2)
				{
					if (composeItemNetTask2.Result == 0)
					{
						if (composeItemNetTask2.Items != null)
						{
							m_rewardItems = composeItemNetTask2.Items;
						}
						ComposeUtils.ClearEnhanctReceiptSelectIds();
						EnablePipelineStateMask(PipeLineStateMaskType.Compose);
						StartUpdatePipeLine();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(composeItemNetTask2.Result);
					}
				}
				else
				{
					Debug.LogError("ComposeItemNetTask is null or error !");
				}
			};
			composeItemNetTask.Start();
			break;
		}
		}
	}

	private void ComposeUIController_ComposeWeaponGradeNetTask(ConfigDataWeaponGradeInfo _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltCompose))
		{
			return;
		}
		int _2 = 0;
		int charId = _1.CharId;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(charId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("in ComposeUIController_ComposeWeaponGradeNetTask, conf Charcater error !");
			return;
		}
		string arg = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
		if (staticActor == null)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ComposeTip7), arg));
			return;
		}
		int grade = staticActor._0024fid().Grade;
		if (_1.Grade != grade)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ComposeTip8), ConfigDataUtils._0024kGb(_1.NameStrKey)));
			return;
		}
		m_playerContext.GamePlayer._0024siD(charId, out _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		CharacterWeaponGradeUpNetTask characterWeaponGradeUpNetTask = new CharacterWeaponGradeUpNetTask(charId);
		characterWeaponGradeUpNetTask.EventOnStop += (Task task) =>
		{
			if (task is CharacterWeaponGradeUpNetTask { IsNetworkError: false } characterWeaponGradeUpNetTask2)
			{
				if (characterWeaponGradeUpNetTask2.Result == 0)
				{
					m_weaponCharId = charId;
					m_rewardItems.Clear();
					EnablePipelineStateMask(PipeLineStateMaskType.Compose);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(characterWeaponGradeUpNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		characterWeaponGradeUpNetTask.Start();
	}

	private void ComposeUIController_ComposeSoulNetTask(BagItem _1)
	{
	}

	private void ComposeUIController_OnCloseCb()
	{
		CheckEnhanctCompseReceipt();
		CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void ComposeUIController_OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulStoneSelect);
	}

	private void ComposeUIController_OnChgShowMode(ComposeUIMode _1)
	{
		m_curMode = _1;
		if (m_curMode == ComposeUIMode.Compose)
		{
			if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeEnchantment, _1: false))
			{
				m_displayType = ComposeDisplayType.Enchant;
			}
			else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeWeaponAtlas, _1: false))
			{
				m_displayType = ComposeDisplayType.Weapon;
			}
			else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeSpecial, _1: false))
			{
				m_displayType = ComposeDisplayType.Special;
			}
			else
			{
				m_displayType = ComposeDisplayType.Enchant;
			}
		}
		else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecomposeEnchantment, _1: false))
		{
			m_displayType = ComposeDisplayType.EnchantmentScroll;
		}
		else
		{
			m_displayType = ComposeDisplayType.Item;
		}
		m_mainCtrl.CleanOnUIModeChg();
		CheckEnhanctCompseReceipt();
		EnablePipelineStateMask(PipeLineStateMaskType.UIModeChg);
		StartUpdatePipeLine();
		if (m_displayType == ComposeDisplayType.Enchant)
		{
			m_canAddEnhanctCompseReceiptNew = true;
		}
	}

	private void ComposeUIController_OnChgDisplayType(ComposeDisplayType _1)
	{
		m_displayType = _1;
		if (_1 != ComposeDisplayType.Enchant)
		{
			CheckEnhanctCompseReceipt();
		}
		if (_1 == ComposeDisplayType.Enchant)
		{
			m_canAddEnhanctCompseReceiptNew = true;
		}
		EnablePipelineStateMask(PipeLineStateMaskType.TabChangeOrInit);
		StartUpdatePipeLine();
	}

	private void CheckEnhanctCompseReceipt()
	{
		if (m_canAddEnhanctCompseReceiptNew)
		{
			ComposeUtils.AddComposeEnhantReceiptIds();
			ComposeUtils.AddComposeEnhantReceiptSelectIds();
		}
	}

	private void Compose_OnEventOnShowEnchantSort()
	{
	}

	private void OnRewardClose()
	{
		BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
	}
}
