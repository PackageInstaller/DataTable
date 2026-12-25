using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldWorldClassicMainUICtrl : UIControllerBase
{
	private List<OldWorldClassicItemUICtrl> m_itemCtrls;

	private OldWorldClassicRewardPopPanelUICtrl m_popPanelCtrl;

	public Action<GameFunctionType> ActionOnClick;

	public Action<GameFunctionType> ActionOnRewardClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_explainButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_storeButton;

	[AutoBind("./StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	private RedPointComponent m_storeRedPoint;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rewardState;

	[AutoBind("./Group", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroup;

	[AutoBind("./RewardGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_rewardBtn;

	[AutoBind("./RewardGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rewardBtnState;

	[AutoBind("./RewardGroup/IconGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardTxt1;

	[AutoBind("./RewardGroup/IconGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardTxt2;

	[AutoBind("./RewardGroup/Engry/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardEnergyCostTxt;

	[AutoBind("./PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonResourceGroupUIController m_playerCurrency;

	[AutoBind("./RewardGroup/IconGroup/Button01", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_coinBtn1;

	[AutoBind("./RewardGroup/IconGroup/Button02", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_coinBtn2;

	[AutoBind("./PopPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_popPanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		OldWorldClassicItemConfig[] componentsInChildren = m_itemGroup.GetComponentsInChildren<OldWorldClassicItemConfig>();
		m_itemCtrls = new List<OldWorldClassicItemUICtrl>(componentsInChildren.Length);
		OldWorldClassicItemConfig[] array = componentsInChildren;
		foreach (OldWorldClassicItemConfig oldWorldClassicItemConfig in array)
		{
			OldWorldClassicItemUICtrl oldWorldClassicItemUICtrl = oldWorldClassicItemConfig.gameObject.AddPrefabController<OldWorldClassicItemUICtrl>();
			oldWorldClassicItemUICtrl.Init(oldWorldClassicItemConfig);
			oldWorldClassicItemUICtrl.ActionOnClick = OnItemClick;
			oldWorldClassicItemUICtrl.ActionOnRewardClick = OnItemRewardClick;
			m_itemCtrls.Add(oldWorldClassicItemUICtrl);
		}
		m_coinBtn1.OnClick.AddListener(OnCoinClick1);
		m_coinBtn2.onClick.AddListener(OnCoinClick2);
		if (m_popPanel != null)
		{
			m_popPanelCtrl = m_popPanel.AddPrefabController<OldWorldClassicRewardPopPanelUICtrl>();
		}
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		foreach (OldWorldClassicItemUICtrl itemCtrl in m_itemCtrls)
		{
			itemCtrl.UpdateView();
		}
		RefreshRewardState();
		if (m_playerCurrency != null)
		{
			m_playerCurrency.UpdateAllCountText();
		}
		StoreUITask.UpdateRedPoint();
		m_storeRedPoint._0024nPb();
	}

	private void RefreshRewardState()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		bool flag = gamePlayer._0024sDe();
		m_rewardState.SetToUIStateExtra(flag ? "Got" : "Get");
		gamePlayer._0024SDe(out var p, out var p2, out var _);
		if (p.Count > 0)
		{
			m_rewardTxt1.SetTextSafely(p.get_Item(0).Count);
		}
		else
		{
			m_rewardTxt1.SetTextSafely(0);
		}
		if (p.Count > 1)
		{
			m_rewardTxt2.SetTextSafely(p.get_Item(1).Count);
		}
		else
		{
			m_rewardTxt2.SetTextSafely(0);
		}
		m_rewardEnergyCostTxt.SetTextSafely(p2);
		if (flag)
		{
			m_rewardBtnState.SetActiveSafely(p2: false);
		}
		else
		{
			m_rewardBtnState.SetToUIStateExtra((p2 == 0) ? "Gray" : "Normal");
		}
	}

	private void OnItemClick(GameFunctionType p1)
	{
		if (ActionOnClick != null)
		{
			ActionOnClick(p1);
		}
	}

	private void OnItemRewardClick(GameFunctionType p1, GameObject p2)
	{
		bool flag = GameStaticVar.gamePlayer._0024tDe(p1, out var p3);
		if (p3 == 2005 && p1 == GameFunctionType.GameFunctionType_Mountain)
		{
			flag = true;
		}
		if (!flag)
		{
			m_popPanelCtrl?.Show(p2, p1);
		}
		else if (ActionOnRewardClick != null)
		{
			ActionOnRewardClick(p1);
		}
	}

	private void OnCoinClick1()
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_Currency, 33, m_coinBtn1.gameObject);
	}

	private void OnCoinClick2()
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_Currency, 34, m_coinBtn2.gameObject);
	}
}
