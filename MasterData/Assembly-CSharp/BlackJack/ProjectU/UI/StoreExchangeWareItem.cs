using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreExchangeWareItem : StoreItem<StoreExchangeItemData>
{
	public Action<StoreExchangeItemData> OnBuyOperation;

	private BlackJack.UtilityTools.Tuple<GameObject, Image, Text>[] m_getItemInfoTuples;

	private Dictionary<Rarity, string> m_rarityDict = new Dictionary<Rarity, string>(3)
	{
		{
			Rarity.Rarity_R,
			"R"
		},
		{
			Rarity.Rarity_SR,
			"SR"
		},
		{
			Rarity.Rarity_SSR,
			"SSR"
		}
	};

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BigIconItem/Quality", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goodsItemQualityStateCtrl;

	[AutoBind("./BigIconItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goodsItemBtn;

	[AutoBind("./BigIconItem/ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_goodsItemIconImage;

	[AutoBind("./BigIconItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goodsItemName;

	[AutoBind("./BigIconItem/TextNUM", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goodsNum;

	[AutoBind("./LimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitGroupLeft;

	[AutoBind("./LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitTitleText;

	[AutoBind("./LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitValueText;

	[AutoBind("./Mask/BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockMaskText;

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getItem1;

	[AutoBind("./ItemGroup/Item1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_getIconImage1;

	[AutoBind("./ItemGroup/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getNumText1;

	[AutoBind("./ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getItem2;

	[AutoBind("./ItemGroup/Item2/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_getIconImage2;

	[AutoBind("./ItemGroup/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getNumText2;

	[AutoBind("./ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getItem3;

	[AutoBind("./ItemGroup/Item3/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_getIconImage3;

	[AutoBind("./ItemGroup/Item3/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getNumText3;

	[AutoBind("./Chances", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitGroupRight;

	[AutoBind("./Chances/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitTextRight;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyBtn;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyBtnState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_buyBtn", OnBuyBtnClick);
		m_getItemInfoTuples = new BlackJack.UtilityTools.Tuple<GameObject, Image, Text>[3]
		{
			new BlackJack.UtilityTools.Tuple<GameObject, Image, Text>(m_getItem1, m_getIconImage1, m_getNumText1),
			new BlackJack.UtilityTools.Tuple<GameObject, Image, Text>(m_getItem2, m_getIconImage2, m_getNumText2),
			new BlackJack.UtilityTools.Tuple<GameObject, Image, Text>(m_getItem3, m_getIconImage3, m_getNumText3)
		};
	}

	public override void FillItem(StoreExchangeItemData p1)
	{
		base.FillItem(p1);
		FillGoods(p1);
		FillMaterials(p1);
		FillLimit(p1);
		if (TrySetUnlockState(p1))
		{
			m_stateCtrl.SetToUIStateExtra(p1.itemfix._0024cIb() ? "Get" : "Normal");
		}
		m_buyBtnState.SetToUIStateExtra(p1.satisfy ? "Normal" : "Gray");
	}

	private void FillGoods(StoreExchangeItemData p1)
	{
		ConfigDataItemInfo getItemConfigInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataItemInfo(p1.goodsItemInfo.ItemId);
		if (getItemConfigInfo == null)
		{
			Debug.LogError($"Sell item {p1.goodsItemInfo.ItemId} not found!");
			return;
		}
		SetButtonClickListener("m_goodsItemBtn", (UIControllerBase uIControllerBase) =>
		{
			OnItemClick(getItemConfigInfo.ItemType, getItemConfigInfo.ID, m_goodsItemBtn.gameObject);
		});
		m_goodsItemIconImage.SetSpriteSafely(AssetUtility.GetSprite(getItemConfigInfo.ItemIcon));
		if (m_rarityDict.TryGetValue(getItemConfigInfo.Rarity, out var value))
		{
			m_goodsItemQualityStateCtrl.SetToUIStateExtra(value);
		}
		else
		{
			m_goodsItemQualityStateCtrl.SetActiveSafely(p2: false);
		}
		m_goodsItemName.SetTextSafely(ConfigDataUtils._0024Shb(getItemConfigInfo.ItemNameStrKey));
		m_goodsNum.SetTextSafely(p1.goodsItemInfo.Count);
	}

	private void FillMaterials(StoreExchangeItemData p1)
	{
		for (int i = 0; i < m_getItemInfoTuples.Length; i++)
		{
			BlackJack.UtilityTools.Tuple<GameObject, Image, Text> getItemTuple = m_getItemInfoTuples[i];
			if (i >= p1.materialItemInfos.Count)
			{
				getItemTuple.Item1.SetActiveSafely(p2: false);
				continue;
			}
			ItemInfo getItemInfo = p1.materialItemInfos.get_Item(i);
			getItemTuple.Item1.SetActiveSafely(p2: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataItemInfo(getItemInfo.ItemId);
			if (configDataItemInfo == null)
			{
				Debug.LogError($"Item {getItemInfo.ItemId} not found!");
				continue;
			}
			getItemTuple.Item2.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			getItemTuple.Item3.SetTextSafely(getItemInfo.Count);
			getItemTuple.Item1.GetComponent<ButtonEx>().AddClickListener(() =>
			{
				OnItemClick(getItemInfo.ItemType, getItemInfo.ItemId, getItemTuple.Item1);
			});
		}
	}

	private void FillLimit(StoreExchangeItemData p1)
	{
		m_limitTitleText.gameObject.SetActiveSafely(p2: false);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeExchangeGoodsDefaultLimit);
		m_limitGroupLeft.SetActiveSafely(p2: true);
		m_limitGroupRight.SetActiveSafely(p2: true);
		switch (p1.refreshType)
		{
		case StoreItemRefreshType.StoreItemRefreshType_Forever:
			m_limitGroupLeft.SetActiveSafely(p2: false);
			m_limitGroupRight.SetActiveSafely(p2: false);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeExchangeGoodsDayLimit);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeExchangeGoodsWeekLimit);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeExchangeGoodsMonthLimit);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_limitValueText.SetTextSafely(string.Format(text, p1.currentExchangeTimes, p1.maxLimitExchangeTimes));
			m_limitTextRight.SetTextSafely($"{p1.currentExchangeTimes}/{p1.maxLimitExchangeTimes}");
		}
	}

	private bool TrySetUnlockState(StoreExchangeItemData p1)
	{
		string p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeExchangeGoodsDefaultLock);
		if (p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
		{
			p1.isUnlock = true;
		}
		else if (p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			IHomeBuilding homeBuilding = PlayerContext.GamePlayer._0024Bce<IHomeBuilding>(p1.lockParam1);
			if (homeBuilding != null)
			{
				p1.isUnlock = homeBuilding.GetLevel() >= p1.lockLevel;
			}
			if (!p1.isUnlock)
			{
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeExchangeGoodsBuildingLock);
				string arg = ConfigDataUtils._0024Shb(ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeBuildingInfo(p1.lockParam1).BuildingNameStrKey);
				p2 = string.Format(format, arg, p1.lockLevel);
			}
		}
		else
		{
			Debug.LogError("Invalide lockedType " + p1.lockedType);
			p1.isUnlock = false;
		}
		if (!p1.isUnlock)
		{
			m_lockMaskText.SetTextSafely(p2);
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
		return p1.isUnlock;
	}

	private void OnItemClick(ItemType p1, int p2, GameObject p3)
	{
		CommonUITask.Instance.ShowItemDescView(p1, p2, p3);
	}

	private void OnBuyBtnClick(UIControllerBase p1)
	{
		if (!m_data.satisfy)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeMaterialNotEnough);
		}
		else if (OnBuyOperation != null)
		{
			OnBuyOperation(m_data);
		}
	}
}
