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

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshGGoodsUI(List<int> p1, List<int> p2, bool p3)
	{
		m_goodItemPool.Deactive();
		foreach (int item in p1)
		{
			bool p4 = false;
			BattleStoreGoodItemUI itemUI = m_goodItemPool.Allocate(out p4);
			if (p4)
			{
				itemUI.m_addListButton.OnClick.AddListener(() =>
				{
					if (EventOnAddGoodBtnClick != null)
					{
						EventOnAddGoodBtnClick(itemUI.m_goodId);
					}
				});
			}
			int p5 = BattleStoreHelper.LeftCanAddStoreItem(item, p2);
			itemUI.RefreshUI(item, p5);
		}
		if (p3)
		{
			m_goodsScrollView.ScrollToTop();
		}
	}

	public void RefreshRecipeListUI(List<int> p1, bool p2)
	{
		BattleStoreRecipeListUI battleStoreRecipeListUI = null;
		int count = p1.Count;
		if (count == 0)
		{
			m_rightListScrollUIState.SetToUIStateExtra("None", p2: true);
			return;
		}
		if (count >= 3)
		{
			battleStoreRecipeListUI = m_recipeListUILarge;
			m_rightListScrollUIState.SetToUIStateExtra("Large", p2: true);
		}
		else
		{
			battleStoreRecipeListUI = m_recipeListUISmall;
			m_rightListScrollUIState.SetToUIStateExtra("Small", p2: true);
		}
		battleStoreRecipeListUI.RefreshUI(p1, p2, EventOnRemoveItemFrimRecipeList);
	}

	public void RefreshRightBottomUI(List<int> p1, List<int> p2, int p3)
	{
		m_balanceNumberText.text = BattleStoreHelper.GetLeftStorePoint(p3).ToString();
		m_payNumberText.text = BattleStoreHelper.GetRecipeListCost(p2).ToString();
		RefreshBalanceNumTextColor(p1, p3);
		RefreshStoreCurrencyIcon();
	}

	private void RefreshStoreCurrencyIcon()
	{
		m_payiconImage.sprite = AssetUtility.GetSprite(BattleStoreHelper.GetBattleStoreCurrencyIcon());
		m_balanceiconImage.sprite = AssetUtility.GetSprite(BattleStoreHelper.GetBattleStoreCurrencyIcon());
	}

	private void RefreshBalanceNumTextColor(List<int> p1, int p2)
	{
		int leftStorePoint = BattleStoreHelper.GetLeftStorePoint(p2);
		bool flag = false;
		foreach (int item in p1)
		{
			int num = BattleStaticVar.mainBattle._0024bFd(item);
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
