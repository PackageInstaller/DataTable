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

	public override void FillItem(StoreExchangeItemData _1)
	{
		base.FillItem(_1);
		FillGoods(_1);
		FillMaterials(_1);
		FillLimit(_1);
		if (TrySetUnlockState(_1))
		{
			m_stateCtrl.SetToUIStateExtra(_1.itemfix._0024wHb() ? "Get" : "Normal");
		}
		m_buyBtnState.SetToUIStateExtra(_1.satisfy ? "Normal" : "Gray");
	}

	private void FillGoods(StoreExchangeItemData _1)
	{
		ConfigDataItemInfo getItemConfigInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataItemInfo(_1.goodsItemInfo.ItemId);
		if (getItemConfigInfo == null)
		{
			Debug.LogError($"Sell item {_1.goodsItemInfo.ItemId} not found!");
			return;
		}
		SetButtonClickListener("m_goodsItemBtn", delegate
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
			m_goodsItemQualityStateCtrl.SetActiveSafely(_1: false);
		}
		m_goodsItemName.SetTextSafely(ConfigDataUtils._0024MGb(getItemConfigInfo.ItemNameStrKey));
		m_goodsNum.SetTextSafely(_1.goodsItemInfo.Count);
	}

	private void FillMaterials(StoreExchangeItemData _1)
	{
		for (int i = 0; i < m_getItemInfoTuples.Length; i++)
		{
			BlackJack.UtilityTools.Tuple<GameObject, Image, Text> getItemTuple = m_getItemInfoTuples[i];
			if (i >= _1.materialItemInfos.Count)
			{
				getItemTuple.Item1.SetActiveSafely(_1: false);
				continue;
			}
			ItemInfo getItemInfo = _1.materialItemInfos.get_Item(i);
			getItemTuple.Item1.SetActiveSafely(_1: true);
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

	private void FillLimit(StoreExchangeItemData _1)
	{
		m_limitTitleText.gameObject.SetActiveSafely(_1: false);
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeExchangeGoodsDefaultLimit);
		m_limitGroupLeft.SetActiveSafely(_1: true);
		m_limitGroupRight.SetActiveSafely(_1: true);
		switch (_1.refreshType)
		{
		case StoreItemRefreshType.StoreItemRefreshType_Forever:
			m_limitGroupLeft.SetActiveSafely(_1: false);
			m_limitGroupRight.SetActiveSafely(_1: false);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeExchangeGoodsDayLimit);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeExchangeGoodsWeekLimit);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeExchangeGoodsMonthLimit);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_limitValueText.SetTextSafely(string.Format(text, _1.currentExchangeTimes, _1.maxLimitExchangeTimes));
			m_limitTextRight.SetTextSafely($"{_1.currentExchangeTimes}/{_1.maxLimitExchangeTimes}");
		}
	}

	private bool TrySetUnlockState(StoreExchangeItemData _1)
	{
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeExchangeGoodsDefaultLock);
		if (_1.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
		{
			_1.isUnlock = true;
		}
		else if (_1.lockedType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			IHomeBuilding homeBuilding = PlayerContext.GamePlayer._0024ZAe<IHomeBuilding>(_1.lockParam1);
			if (homeBuilding != null)
			{
				_1.isUnlock = homeBuilding.GetLevel() >= _1.lockLevel;
			}
			if (!_1.isUnlock)
			{
				string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeExchangeGoodsBuildingLock);
				string arg = ConfigDataUtils._0024MGb(ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeBuildingInfo(_1.lockParam1).BuildingNameStrKey);
				text = string.Format(format, arg, _1.lockLevel);
			}
		}
		else
		{
			Debug.LogError("Invalide lockedType " + _1.lockedType);
			_1.isUnlock = false;
		}
		if (!_1.isUnlock)
		{
			m_lockMaskText.SetTextSafely(text);
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
		return _1.isUnlock;
	}

	private void OnItemClick(ItemType _1, int _1, GameObject _1)
	{
		CommonUITask.Instance.ShowItemDescView(_1, _1, _1);
	}

	private void OnBuyBtnClick(UIControllerBase _1)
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
