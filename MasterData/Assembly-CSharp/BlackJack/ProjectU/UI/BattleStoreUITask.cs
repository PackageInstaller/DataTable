using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleStoreUITask(string p1) : UITask(typeof(BattleStoreUITask).Name)
{
	private List<int> m_recipeIdList = new List<int>();

	private List<int> m_goodList;

	private int m_storeActorId;

	private Action<List<int>> m_onShowEnd;

	private BattleStoreUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleStoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LevelStoreUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleStoreUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleStoreUIController"),
			m_ctrlName = "BattleStoreUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int p1, Action<List<int>> p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(BattleStoreUITask).Name);
		uIIntentReturnable.SetParam("storeActorId", p1);
		uIIntentReturnable.SetParam("onShowEnd", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleStoreUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnAddGoodBtnClick += OnAddGoodItemBtnClick;
			m_mainCtrl.EventOnRemoveItemFrimRecipeList += OnRemoveItemFromRecipeList;
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_buyButton", OnBuyBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainBtnClick);
		}
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		RefreshStoreUI(p1: true);
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_onShowEnd = uIIntentCustom.GetClassParam<Action<List<int>>>("onShowEnd");
			m_storeActorId = uIIntentCustom.GetStructParam<int>("storeActorId");
		}
		m_recipeIdList.Clear();
		BattleStaticVar.mainBattle._0024AFd(out m_goodList);
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		if (!MessageBox.NeedConfirm(ENMessageBoxConfirmMask.BattleStoreCloseTip))
		{
			OnExecuteDeal(p1: false);
			return;
		}
		MessageBox.Show(StringTableId.StringTableId_BattleStoreCloseTip.GetString(), () =>
		{
			OnExecuteDeal(p1: false);
		}, null, (bool flag) =>
		{
			MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.BattleStoreCloseTip, !flag);
		});
	}

	private void OnAddGoodItemBtnClick(int p1)
	{
		if (BattleStoreHelper.LeftCanAddStoreItem(p1, m_recipeIdList) > 0)
		{
			int leftStorePoint = BattleStoreHelper.GetLeftStorePoint(m_storeActorId);
			int recipeListCost = BattleStoreHelper.GetRecipeListCost(m_recipeIdList);
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(p1);
			if (recipeListCost + configDataBattleStoreItemInfo.NeedBufLevel > leftStorePoint)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleStoreNoCurrencyTip);
				return;
			}
			m_recipeIdList.Add(p1);
			RefreshStoreUI(p1: false);
		}
	}

	private void OnRemoveItemFromRecipeList(int p1)
	{
		m_recipeIdList.RemoveAt(p1);
		RefreshStoreUI(p1: false);
	}

	private void OnBuyBtnClick(UIControllerBase p1)
	{
		if (m_recipeIdList.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleStoreNoRecipeTip);
		}
		else
		{
			OnExecuteDeal(p1: true);
		}
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
	}

	private void OnExecuteDeal(bool p1)
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_onShowEnd != null)
			{
				if (p1)
				{
					m_onShowEnd(m_recipeIdList);
				}
				else
				{
					m_onShowEnd(null);
				}
			}
		});
	}

	private void RefreshStoreUI(bool p1)
	{
		m_mainCtrl.RefreshGGoodsUI(m_goodList, m_recipeIdList, p1);
		m_mainCtrl.RefreshRecipeListUI(m_recipeIdList, p1);
		m_mainCtrl.RefreshRightBottomUI(m_goodList, m_recipeIdList, m_storeActorId);
	}
}
