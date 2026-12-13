using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class PieceExchangeStoreTask(string _1) : UITask(typeof(PieceExchangeStoreTask).Name)
{
	private const string CardPoolInfo = "CardPoolInfo";

	private readonly List<(List<ItemInfo> before, List<ItemInfo> after, int cfgId, bool isNew)> m_allExchangeItems = new List<(List<ItemInfo>, List<ItemInfo>, int, bool)>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PieceExchangeStoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardExchangeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PieceExchangeStoreUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PieceExchangeStore"),
			m_ctrlName = "PieceExchangeStore"
		}
	};

	public Action OnCloseCb;

	public ConfigDataCardPoolInfo m_cardPoolInfo;

	public PieceExchangeStore m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PieceExchangeStoreTask StartTask(UIIntent _1, Action _1, ConfigDataCardPoolInfo _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PieceExchangeStoreTask).Name);
		uIIntentReturnable.SetParam("CardPoolInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is PieceExchangeStoreTask result))
		{
			Debug.LogError("start PieceExchangeStoreTask error! ");
			return null;
		}
		return result;
	}

	public static bool HasEnoughItemToExchange(ConfigDataCardPoolInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (ConfigDataCardPoolExchangeInfo exchangeCfg in _1.ExchangeCfgList)
		{
			if (GameStaticVar.gamePlayer._0024bxD(exchangeCfg.ID) < exchangeCfg.ExchangeTimes && exchangeCfg.BeforeExchangeItems.All((ItemInfo itemInfo) => GameStaticVar.gamePlayer._0024Qtd(itemInfo.ItemId, itemInfo.ItemType) >= itemInfo.Count))
			{
				return true;
			}
		}
		foreach (ConfigDataCardPoolExchangeNewInfo item in _1.ExchangeCfgNew)
		{
			if (!GameStaticVar.gamePlayer._0024ShD(item.OtherConsumeItems))
			{
				continue;
			}
			if (item.ExchangeItemIds == null || item.ExchangeItemIds.Count == 0)
			{
				return true;
			}
			CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(_1.ID);
			List<int> list = ((!cardPoolInfo._0024pKb()) ? item.ExchangeItemIds : (from num in cardPoolInfo._0024QKb()
				select ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(num) into configDataCardItemsInfo
				select ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCardItemsInfo.CardItems.get_Item(0).ItemId).FragmentItem_ID).ToList());
			foreach (int item2 in list)
			{
				foreach (int item3 in list)
				{
					if (item2 != item3 && GameStaticVar.gamePlayer._0024BxD(item.ID, item2, item3) < item.ExchangeTimes && GameStaticVar.gamePlayer._0024Qtd(item2, ItemType.ItemType_CharacterFragment) >= item.ItemNum)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_cardPoolInfo != null && m_cardPoolInfo.CanExchange())
		{
			FillCustomPoolExchangeItems();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PieceExchangeStore;
		m_mainCtrl.onClose = OnClose;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.Show(m_cardPoolInfo, m_allExchangeItems);
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(_1: true));
	}

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitParam(_1);
		return base.OnResume(_1, _1);
	}

	public void InitParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("CardPoolInfo", out var _2))
		{
			m_cardPoolInfo = (ConfigDataCardPoolInfo)_2;
			uIIntentCustom.RemoveParam("CardPoolInfo");
		}
	}

	public void OnClose()
	{
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(_1: false), delegate
		{
			Stop();
			ReturnPrevUITask();
			if (OnCloseCb != null)
			{
				OnCloseCb();
			}
		});
	}

	public void FillCustomPoolExchangeItems()
	{
		m_allExchangeItems.Clear();
		if (m_cardPoolInfo == null)
		{
			return;
		}
		foreach (ConfigDataCardPoolExchangeInfo exchangeCfg in m_cardPoolInfo.ExchangeCfgList)
		{
			m_allExchangeItems.Add((exchangeCfg.BeforeExchangeItems, exchangeCfg.AfterExchangeItems, exchangeCfg.ID, false));
		}
		foreach (ConfigDataCardPoolExchangeNewInfo item in m_cardPoolInfo.ExchangeCfgNew)
		{
			if (item.ExchangeItemIds == null || item.ExchangeItemIds.Count == 0)
			{
				m_allExchangeItems.Add((item.OtherConsumeItems, item.OtherGiveItems, item.ID, true));
				continue;
			}
			CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(m_cardPoolInfo.ID);
			List<int> list = ((!cardPoolInfo._0024pKb()) ? item.ExchangeItemIds : (from num in cardPoolInfo._0024QKb()
				select ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(num) into configDataCardItemsInfo
				select ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCardItemsInfo.CardItems.get_Item(0).ItemId).FragmentItem_ID).ToList());
			foreach (int item2 in list)
			{
				foreach (int item3 in list)
				{
					if (item2 != item3)
					{
						List<ItemInfo> list2 = new List<ItemInfo>
						{
							new ItemInfo
							{
								ItemType = ItemType.ItemType_CharacterFragment,
								ItemId = item2,
								Count = item.ItemNum
							}
						};
						list2.AddRange(item.OtherConsumeItems);
						List<ItemInfo> list3 = new List<ItemInfo>
						{
							new ItemInfo
							{
								ItemType = ItemType.ItemType_CharacterFragment,
								ItemId = item3,
								Count = item.ItemNum
							}
						};
						list3.AddRange(item.OtherGiveItems);
						m_allExchangeItems.Add((list2, list3, item.ID, true));
					}
				}
			}
		}
	}
}
