using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleStoreUIController : UIControllerBase
{
	public GameObjectPool<BattleStoreGoodItemUI> m_goodItemPool = new GameObjectPool<BattleStoreGoodItemUI>();

	public BattleStoreRecipeListUI m_recipeListUILarge;

	public BattleStoreRecipeListUI m_recipeListUISmall;

	public Color m_redTextColor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Detail/RightListScrollViewGroup/UpperLayer/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyButton;

	[AutoBind("./Detail/RightListScrollViewGroup/UpperLayer/PayGroup/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_payNumberText;

	[AutoBind("./Detail/RightListScrollViewGroup/UpperLayer/BalanceGroup/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_balanceNumberText;

	[AutoBind("./TitlegGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_goodsScrollView;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goodsContent;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_goodsItem;

	[AutoBind("./Detail/RightListScrollViewGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightListScrollUIState;

	[AutoBind("./Detail/RightListScrollViewGroup/ListScrollViewLargeQuantity", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recipeScrollViewLarge;

	[AutoBind("./Detail/RightListScrollViewGroup/ListScrollViewSmallAmount", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recipeScrollViewSmall;

	[AutoBind("./Detail/RightListScrollViewGroup/UpperLayer/PayGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_payiconImage;

	[AutoBind("./Detail/RightListScrollViewGroup/UpperLayer/BalanceGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_balanceiconImage;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LevelStoreUIPrefab.prefab";

	public event Action<int> EventOnAddGoodBtnClick;

	public event Action<int> EventOnRemoveItemFrimRecipeList;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recipeListUILarge = GameObjectUtility.AddControllerToGameObject<BattleStoreRecipeListUI>(m_recipeScrollViewLarge);
		m_recipeListUISmall = GameObjectUtility.AddControllerToGameObject<BattleStoreRecipeListUI>(m_recipeScrollViewSmall);
		m_goodItemPool.Setup(m_goodsItem, m_goodsContent.gameObject);
		m_redTextColor = m_balanceNumberText.color;
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshGGoodsUI(List<int> _1, List<int> _1, bool _1)
	{
		m_goodItemPool.Deactive();
		foreach (int item in _1)
		{
			bool _2 = false;
			BattleStoreGoodItemUI itemUI = m_goodItemPool.Allocate(out _2);
			if (_2)
			{
				itemUI.m_addListButton.OnClick.AddListener(() =>
				{
					if (EventOnAddGoodBtnClick != null)
					{
						EventOnAddGoodBtnClick(itemUI.m_goodId);
					}
				});
			}
			int num = BattleStoreHelper.LeftCanAddStoreItem(item, _1);
			itemUI.RefreshUI(item, num);
		}
		if (_1)
		{
			m_goodsScrollView.ScrollToTop();
		}
	}

	public void RefreshRecipeListUI(List<int> _1, bool _1)
	{
		BattleStoreRecipeListUI battleStoreRecipeListUI = null;
		int count = _1.Count;
		if (count == 0)
		{
			m_rightListScrollUIState.SetToUIStateExtra("None", true);
			return;
		}
		if (count >= 3)
		{
			battleStoreRecipeListUI = m_recipeListUILarge;
			m_rightListScrollUIState.SetToUIStateExtra("Large", true);
		}
		else
		{
			battleStoreRecipeListUI = m_recipeListUISmall;
			m_rightListScrollUIState.SetToUIStateExtra("Small", true);
		}
		battleStoreRecipeListUI.RefreshUI(_1, _1, EventOnRemoveItemFrimRecipeList);
	}

	public void RefreshRightBottomUI(List<int> _1, List<int> _1, int _1)
	{
		m_balanceNumberText.text = BattleStoreHelper.GetLeftStorePoint(_1).ToString();
		m_payNumberText.text = BattleStoreHelper.GetRecipeListCost(_1).ToString();
		RefreshBalanceNumTextColor(_1, _1);
		RefreshStoreCurrencyIcon();
	}

	private void RefreshStoreCurrencyIcon()
	{
		m_payiconImage.sprite = AssetUtility.GetSprite(BattleStoreHelper.GetBattleStoreCurrencyIcon());
		m_balanceiconImage.sprite = AssetUtility.GetSprite(BattleStoreHelper.GetBattleStoreCurrencyIcon());
	}

	private void RefreshBalanceNumTextColor(List<int> _1, int _1)
	{
		int leftStorePoint = BattleStoreHelper.GetLeftStorePoint(_1);
		bool flag = false;
		foreach (int item in _1)
		{
			int num = BattleStaticVar.mainBattle._0024zed(item);
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(item);
			if (num != configDataBattleStoreItemInfo.SellNumMax && leftStorePoint >= configDataBattleStoreItemInfo.NeedBufLevel)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_balanceNumberText.color = m_payNumberText.color;
		}
		else
		{
			m_balanceNumberText.color = m_redTextColor;
		}
	}
}
