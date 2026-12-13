using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleStoreUITask(string _1) : UITask(typeof(BattleStoreUITask).Name)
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

	public static void StartUITask(int _1, Action<List<int>> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(BattleStoreUITask).Name);
		uIIntentReturnable.SetParam("storeActorId", _1);
		uIIntentReturnable.SetParam("onShowEnd", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		RefreshStoreUI(_1: true);
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_onShowEnd = uIIntentCustom.GetClassParam<Action<List<int>>>("onShowEnd");
			m_storeActorId = uIIntentCustom.GetStructParam<int>("storeActorId");
		}
		m_recipeIdList.Clear();
		BattleStaticVar.mainBattle._0024Yed(out m_goodList);
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		if (!MessageBox.NeedConfirm(ENMessageBoxConfirmMask.BattleStoreCloseTip))
		{
			OnExecuteDeal(_1: false);
			return;
		}
		MessageBox.Show(StringTableId.StringTableId_BattleStoreCloseTip.GetString(), () =>
		{
			OnExecuteDeal(_1: false);
		}, null, (bool flag) =>
		{
			MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.BattleStoreCloseTip, !flag);
		});
	}

	private void OnAddGoodItemBtnClick(int _1)
	{
		if (BattleStoreHelper.LeftCanAddStoreItem(_1, m_recipeIdList) > 0)
		{
			int leftStorePoint = BattleStoreHelper.GetLeftStorePoint(m_storeActorId);
			int recipeListCost = BattleStoreHelper.GetRecipeListCost(m_recipeIdList);
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(_1);
			if (recipeListCost + configDataBattleStoreItemInfo.NeedBufLevel > leftStorePoint)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleStoreNoCurrencyTip);
				return;
			}
			m_recipeIdList.Add(_1);
			RefreshStoreUI(_1: false);
		}
	}

	private void OnRemoveItemFromRecipeList(int _1)
	{
		m_recipeIdList.RemoveAt(_1);
		RefreshStoreUI(_1: false);
	}

	private void OnBuyBtnClick(UIControllerBase _1)
	{
		if (m_recipeIdList.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattleStoreNoRecipeTip);
		}
		else
		{
			OnExecuteDeal(_1: true);
		}
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
	}

	private void OnExecuteDeal(bool _1)
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			Pause();
			if (m_onShowEnd != null)
			{
				if (_1)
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

	private void RefreshStoreUI(bool _1)
	{
		m_mainCtrl.RefreshGGoodsUI(m_goodList, m_recipeIdList, _1);
		m_mainCtrl.RefreshRecipeListUI(m_recipeIdList, _1);
		m_mainCtrl.RefreshRightBottomUI(m_goodList, m_recipeIdList, m_storeActorId);
	}
}
