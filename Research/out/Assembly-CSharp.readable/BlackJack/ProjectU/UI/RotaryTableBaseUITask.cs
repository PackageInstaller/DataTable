using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RotaryTableBaseUITask : UITask
{
	private List<string> m_resList;

	private PlayerCurrencyUIController m_exchangeUICurrencyCtrl;

	private RotaryTableBaseUIController m_baseCtrl;

	private RotaryTableTicketExchangeUIController m_exchangeCtrl;

	private RotaryTableRewardRecordUIController m_recordCtrl;

	protected int m_totalRewardCount;

	public RotaryTableBaseUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected virtual void AnalyseIntent(UIIntent p1)
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		if (m_resList == null)
		{
			m_resList = new List<string>();
			CollectSprite(m_resList, "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/shaizi/shaizi_Graphic_Prefab.prefab");
			CollectSprite(m_resList, "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/mao/mao_Graphic_Prefab.prefab");
		}
		return m_resList;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		m_resList = null;
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.GamePlayer._0024lpd(PlayerContext_OnCurrencyChange);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024Lpd(PlayerContext_OnCurrencyChange);
		base.UnregisterPlayerContextEvents();
	}

	protected virtual void AddUIEventListener()
	{
		m_baseCtrl = m_uiCtrlArray[0] as RotaryTableBaseUIController;
		if ((bool)m_baseCtrl)
		{
			m_baseCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_baseCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_baseCtrl.SetButtonClickListener("m_recordBtn", OnOpenRewardRecordBtnClick);
			m_baseCtrl.SetButtonClickListener("m_exchangeBtn", OnOpenExchangeBtnClick);
			m_baseCtrl.SetButtonClickListener("m_costItemAddButton", OnCostItemAddButtonClick);
			m_baseCtrl.SetButtonClickListener("m_catDiceButton", OnCatDiceButtonClick);
			m_baseCtrl.EventOnRollButtonClick += OnRollButtonClick;
		}
		m_exchangeCtrl = m_uiCtrlArray[1] as RotaryTableTicketExchangeUIController;
		if ((bool)m_exchangeCtrl)
		{
			m_exchangeCtrl.SetButtonClickListener("m_closeBtn", OnCloseExchangeBtnClick);
			m_exchangeCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseExchangeBtnClick);
			m_exchangeCtrl.EventOnCurrencyChange = UpdatePlayerCurrency;
		}
		m_exchangeUICurrencyCtrl = m_uiCtrlArray[2] as PlayerCurrencyUIController;
		if ((bool)m_exchangeUICurrencyCtrl)
		{
			m_exchangeUICurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.CatDice);
			m_exchangeUICurrencyCtrl.m_belongTask = this;
		}
		m_recordCtrl = m_uiCtrlArray[3] as RotaryTableRewardRecordUIController;
		if ((bool)m_recordCtrl)
		{
			m_recordCtrl.SetButtonClickListener("m_closeBtn", OnCloseRewardRecordBtnClick);
			m_recordCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseRewardRecordBtnClick);
		}
	}

	protected virtual void RemoveUIEventListener()
	{
		if ((bool)m_baseCtrl)
		{
			m_baseCtrl.SetButtonClickListener("m_closeBtn", null);
			m_baseCtrl.SetButtonClickListener("m_explainBtn", null);
			m_baseCtrl.SetButtonClickListener("m_recordBtn", null);
			m_baseCtrl.SetButtonClickListener("m_exchangeBtn", null);
			m_baseCtrl.SetButtonClickListener("m_costItemAddButton", null);
			m_baseCtrl.SetButtonClickListener("m_catDiceButton", null);
			m_baseCtrl.EventOnRollButtonClick -= OnRollButtonClick;
		}
		if ((bool)m_exchangeCtrl)
		{
			m_exchangeCtrl.EventOnCurrencyChange = null;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		UpdatePlayerCurrency();
		m_baseCtrl.RefreshView();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_baseCtrl.GetUIProcess(p1: true));
			m_baseCtrl.SetRewardGroupShow(p1: false, p2: true);
		}
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType p1, long p2)
	{
		Debug.Log("RotaryTableBaseUITask.PlayerContext_OnCurrencyChange");
		m_baseCtrl.UpdateCostItem();
	}

	private void OnCostItemAddButtonClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCostItemAddButtonClick");
		ItemInfo curDiceConsumeItem = RotaryTableUtils.GetCurDiceConsumeItem();
		if (curDiceConsumeItem != null)
		{
			ItemGetApproachUITask.StartFromCurrency(curDiceConsumeItem.ItemType, curDiceConsumeItem.ItemId, m_currIntent);
		}
	}

	private void OnCatDiceButtonClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCatDiceButtonClick");
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Item, RotaryTableUtils.ExchangeTicketId, m_currIntent);
	}

	protected virtual void OnCloseBtnClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCloseBtnClick");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnExplainBtnClick");
		FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(RotaryTableUtils.GetActivityId()));
	}

	public void OnOpenExchangeBtnClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnOpenExchangeBtnClick");
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		PlayUIProcess(m_exchangeCtrl.GetUIProcess(p1: true));
		m_exchangeCtrl.RefreshView();
	}

	private void OnCloseExchangeBtnClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCloseExchangeBtnClick");
		SceneManager.Instance.PopLayer(m_layerArray[1]);
		m_baseCtrl.UpdateRedPoint();
	}

	private void OnOpenRewardRecordBtnClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnOpenRewardRecordBtnClick");
		SceneManager.Instance.PushLayer(m_layerArray[2]);
		PlayUIProcess(m_recordCtrl.GetUIProcess(p1: true));
		m_recordCtrl.RefreshView();
	}

	private void OnCloseRewardRecordBtnClick(UIControllerBase p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCloseRewardRecordBtnClick");
		PlayUIProcess(m_recordCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[2]);
		});
	}

	protected virtual void OnRollButtonClick(bool p1)
	{
		Debug.Log("RotaryTableBaseUITask.OnRollButtonClick");
		if (!RotaryTableUtils.CheckCanPlay(p1))
		{
			return;
		}
		int from = RotaryTableUtils.GetCurrentCell();
		new RotaryTableDiceRollReqNetTask(RotaryTableUtils.GetActivityId(), p1).Send((RotaryTableDiceRollReqNetTask rotaryTableDiceRollReqNetTask) =>
		{
			if (rotaryTableDiceRollReqNetTask.Result == 0)
			{
				int p2 = ((rotaryTableDiceRollReqNetTask.stopSlot < from) ? (rotaryTableDiceRollReqNetTask.stopSlot + m_totalRewardCount) : rotaryTableDiceRollReqNetTask.stopSlot);
				m_baseCtrl.Play(rotaryTableDiceRollReqNetTask.rollNum, rotaryTableDiceRollReqNetTask.isLucky, from, p2, rotaryTableDiceRollReqNetTask.isTen, () =>
				{
					OnPlayAniEnd(rotaryTableDiceRollReqNetTask.rewardItems);
				});
			}
		});
	}

	protected virtual void OnPlayAniEnd(List<BagItem> p1)
	{
		ShowRewardUITask.StartUITask(p1, p2: false, () =>
		{
			if (p1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul))
			{
				BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
			}
		});
		StartUpdatePipeLine();
	}

	private void UpdatePlayerCurrency()
	{
		m_baseCtrl.UpdateCostItem();
		m_exchangeUICurrencyCtrl.UpdatePlayerResource();
	}

	private void UpdateData()
	{
	}

	protected virtual void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Market_0");
	}
}
