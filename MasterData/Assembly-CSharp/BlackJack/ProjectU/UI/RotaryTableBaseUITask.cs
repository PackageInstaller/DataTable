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

	public RotaryTableBaseUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected virtual void AnalyseIntent(UIIntent _1)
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
		m_playerContext.GamePlayer._0024gJd(PlayerContext_OnCurrencyChange);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024GJd(PlayerContext_OnCurrencyChange);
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
			PlayUIProcess(m_baseCtrl.GetUIProcess(_1: true));
			m_baseCtrl.SetRewardGroupShow(false, true);
		}
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType _1, long _1)
	{
		Debug.Log("RotaryTableBaseUITask.PlayerContext_OnCurrencyChange");
		m_baseCtrl.UpdateCostItem();
	}

	private void OnCostItemAddButtonClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCostItemAddButtonClick");
		ItemInfo curDiceConsumeItem = RotaryTableUtils.GetCurDiceConsumeItem();
		if (curDiceConsumeItem != null)
		{
			ItemGetApproachUITask.StartFromCurrency(curDiceConsumeItem.ItemType, curDiceConsumeItem.ItemId, m_currIntent);
		}
	}

	private void OnCatDiceButtonClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCatDiceButtonClick");
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Item, RotaryTableUtils.ExchangeTicketId, m_currIntent);
	}

	protected virtual void OnCloseBtnClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCloseBtnClick");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnExplainBtnClick");
		FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(RotaryTableUtils.GetActivityId()));
	}

	public void OnOpenExchangeBtnClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnOpenExchangeBtnClick");
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		PlayUIProcess(m_exchangeCtrl.GetUIProcess(_1: true));
		m_exchangeCtrl.RefreshView();
	}

	private void OnCloseExchangeBtnClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCloseExchangeBtnClick");
		SceneManager.Instance.PopLayer(m_layerArray[1]);
		m_baseCtrl.UpdateRedPoint();
	}

	private void OnOpenRewardRecordBtnClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnOpenRewardRecordBtnClick");
		SceneManager.Instance.PushLayer(m_layerArray[2]);
		PlayUIProcess(m_recordCtrl.GetUIProcess(_1: true));
		m_recordCtrl.RefreshView();
	}

	private void OnCloseRewardRecordBtnClick(UIControllerBase _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnCloseRewardRecordBtnClick");
		PlayUIProcess(m_recordCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			SceneManager.Instance.PopLayer(m_layerArray[2]);
		});
	}

	protected virtual void OnRollButtonClick(bool _1)
	{
		Debug.Log("RotaryTableBaseUITask.OnRollButtonClick");
		if (!RotaryTableUtils.CheckCanPlay(_1))
		{
			return;
		}
		int from = RotaryTableUtils.GetCurrentCell();
		new RotaryTableDiceRollReqNetTask(RotaryTableUtils.GetActivityId(), _1).Send((RotaryTableDiceRollReqNetTask rotaryTableDiceRollReqNetTask) =>
		{
			if (rotaryTableDiceRollReqNetTask.Result == 0)
			{
				int num = ((rotaryTableDiceRollReqNetTask.stopSlot < from) ? (rotaryTableDiceRollReqNetTask.stopSlot + m_totalRewardCount) : rotaryTableDiceRollReqNetTask.stopSlot);
				m_baseCtrl.Play(rotaryTableDiceRollReqNetTask.rollNum, rotaryTableDiceRollReqNetTask.isLucky, from, num, rotaryTableDiceRollReqNetTask.isTen, () =>
				{
					OnPlayAniEnd(rotaryTableDiceRollReqNetTask.rewardItems);
				});
			}
		});
	}

	protected virtual void OnPlayAniEnd(List<BagItem> _1)
	{
		ShowRewardUITask.StartUITask(_1, _1: false, () =>
		{
			if (_1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul))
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
