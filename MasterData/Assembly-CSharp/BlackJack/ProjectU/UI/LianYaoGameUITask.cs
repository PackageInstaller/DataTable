using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LianYaoGameUITask(string _1) : UITask(typeof(LianYaoGameUITask).Name)
{
	private int m_currentSelectFurnaceIndex;

	private RefineDemonGameInstance m_gameInstance;

	private Action m_onReturnMsgBoxConfirm;

	private Action m_onReturnMsgBoxCancel;

	private LianYaoGameMainUIController m_mainUIController;

	private LianYaoScoreUIController m_scoreUIController;

	private LianYaoBookUIController m_bookUIController;

	private const string GameInstanceStrKey = "GameInstance";

	private readonly LayerDesc[] m_layers = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "LianYaoGameMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/LianYaoUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "LianYaoGameScoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/LianYaoScoreUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LianYaoGameMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LianYaoGameMainUIController"),
			m_ctrlName = "LianYaoGameMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "LianYaoGameScoreUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LianYaoScoreUIController"),
			m_ctrlName = "LianYaoScoreUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LianYaoGameUITask StartUITask(RefineDemonGameInstance _1, UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(LianYaoGameUITask).Name);
		uIIntentReturnable.SetParam("GameInstance", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is LianYaoGameUITask result))
		{
			Debug.LogError("start LianYaoGameUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.LianYaoGame, _1: false);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.LianYaoGame, _1: true);
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.LianYaoGame, _1: true);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.LianYaoGame, _1: false);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUIController = m_uiCtrlArray[0] as LianYaoGameMainUIController;
			m_scoreUIController = m_uiCtrlArray[1] as LianYaoScoreUIController;
			if (m_mainUIController == null)
			{
				Debug.LogError("LianYaoGameMainUIController is Null!");
			}
			else
			{
				RegisterListener();
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void ClearAllContextAndRes()
	{
		UnRegisterListener();
		base.ClearAllContextAndRes();
	}

	private void RegisterListener()
	{
		m_mainUIController.SetButtonClickListener("m_returnBtn", OnReturnBtnClick);
		m_mainUIController.SetButtonClickListener("m_lianhuaBtn", OnLianHuaBtnClick);
		m_mainUIController.SetButtonClickListener("m_retryLianhua", OnRetryLianHuaClick);
		m_mainUIController.SetButtonClickListener("m_firePowerBtn", OnFirePowerBtnClick);
		m_mainUIController.EventOnDemonMatClick += OnDemonMatClick;
		m_mainUIController.EventOnGemMatClick += OnGemMatClick;
		m_mainUIController.EventOnWeaponMatClick += OnWeaponMatClick;
		m_onReturnMsgBoxConfirm = (Action)Delegate.Combine(m_onReturnMsgBoxConfirm, new Action(OnReturnMsgBoxConfirmBtnClick));
		m_onReturnMsgBoxCancel = (Action)Delegate.Combine(m_onReturnMsgBoxCancel, new Action(OnReturnMsgBoxCancelBtnClick));
		m_mainUIController.EventOnFurnaceSelect += OnSelectFurnaceBtnClick;
		m_mainUIController.EventOnFuraceSubmit += OnSubmitFurnaceBtnClick;
		m_mainUIController.EventOnFurnaceCancel += OnFurnaceCancel;
		m_scoreUIController.SetButtonClickListener("m_bgButton", OnScoreBgBtnClick);
	}

	private void UnRegisterListener()
	{
		m_mainUIController.EventOnDemonMatClick -= OnDemonMatClick;
		m_mainUIController.EventOnGemMatClick -= OnGemMatClick;
		m_mainUIController.EventOnWeaponMatClick -= OnWeaponMatClick;
		m_onReturnMsgBoxConfirm = (Action)Delegate.Remove(m_onReturnMsgBoxConfirm, new Action(OnReturnMsgBoxConfirmBtnClick));
		m_onReturnMsgBoxCancel = (Action)Delegate.Remove(m_onReturnMsgBoxCancel, new Action(OnReturnMsgBoxCancelBtnClick));
		m_mainUIController.EventOnFurnaceSelect -= OnSelectFurnaceBtnClick;
		m_mainUIController.EventOnFuraceSubmit -= OnSubmitFurnaceBtnClick;
		m_mainUIController.EventOnFurnaceCancel -= OnFurnaceCancel;
	}

	protected override void UpdateView()
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		if (pipeLineCtx.m_isTaskResume || pipeLineCtx.m_isInitPipeLine)
		{
			m_scoreUIController.m_mainUIState.SetToUIStateExtra("Close", true);
			m_scoreUIController.SetActiveSafely(_1: false);
			InitInternal();
			PlayUIProcess(m_mainUIController.ShowMainUI(_1: true), _1: true, delegate
			{
				ShowRoundUIAndStartGame();
			});
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_gameInstance != null && m_gameInstance.m_state == RefineDemonGameInstance.State.Running)
		{
			m_gameInstance._0024poc((int)(Time.deltaTime * 1000f));
			int num = Math.Max(0, (m_gameInstance.m_context.m_totalMillSeconds - m_gameInstance.m_context.m_usedMillSeconds) / 1000);
			RefreshCurrentLeftSeconds(num);
			m_mainUIController.RefreshAllOrdersProgressUI();
			m_mainUIController.RefreshAllFurnaceProgressUI();
		}
	}

	private void OnReturnBtnClick(UIControllerBase _1)
	{
		Debug.Log("LianYaoGameUITask OnReturnBtnClick");
		if (m_gameInstance.m_state != RefineDemonGameInstance.State.Running)
		{
			ReturnPreUIInternal();
			return;
		}
		m_gameInstance.m_state = RefineDemonGameInstance.State.Pause;
		MessageBox.Show(StringTableId.StringTableId_LianYaoQuitInfo, m_onReturnMsgBoxConfirm, m_onReturnMsgBoxCancel);
	}

	private void OnLianHuaBtnClick(UIControllerBase _1)
	{
		int num = m_gameInstance._0024Loc(m_currentSelectFurnaceIndex);
		Debug.Log($"LianYaoGameUITask OnLianHuaBtnClick furnaceIndex:{m_currentSelectFurnaceIndex.ToString()} result:{num.ToString()}");
	}

	private void OnSelectFurnaceBtnClick(LianYaoFurnaceItemUI _1)
	{
		Debug.Log($"LianYaoGameUITask OnSelectFurnaceBtnClick furnaceIndex:{_1.m_furnace.m_index.ToString()}");
		foreach (LianYaoFurnaceItemUI furnaceItemUi in m_mainUIController.m_furnaceItemUis)
		{
			furnaceItemUi.SetSelect(_1 == furnaceItemUi);
		}
		m_currentSelectFurnaceIndex = _1.m_furnace.m_index;
		OnUpdateFireLevel(_1.m_furnace, _1: false);
		RefreshRefineBtnUI();
		UpdateCanSelectMatBtnUI();
	}

	private void OnSubmitFurnaceBtnClick(LianYaoFurnaceItemUI _1)
	{
		int num = m_gameInstance._0024moc(_1.m_furnace.m_index);
		Debug.Log($"LianYaoGameUITask OnSubmitBtnClick furnaceIndex:{_1.m_furnace.m_index.ToString()} result:{num.ToString()}");
	}

	private void OnRetryLianHuaClick(UIControllerBase _1)
	{
		bool flag = m_gameInstance._0024Noc(m_currentSelectFurnaceIndex);
		Debug.Log($"LianYaoGameUITask OnRetryLianHuaClick furnaceIndex:{m_currentSelectFurnaceIndex} result:{flag}");
	}

	private void OnFirePowerBtnClick(UIControllerBase _1)
	{
		Debug.Log("LianYaoGameUITask OnFirePowerBtnClick");
		DemonRefiningFurnace currentSelectFurnace = GetCurrentSelectFurnace();
		if (currentSelectFurnace.m_state == DemonRefiningFurnace.State.Idle)
		{
			switch (currentSelectFurnace.m_fireLevel)
			{
			case RefineDemonFireLevel.RefineDemonFireLevel_LowFire:
				m_gameInstance._0024joc(m_currentSelectFurnaceIndex, RefineDemonFireLevel.RefineDemonFireLevel_MediumFire);
				break;
			case RefineDemonFireLevel.RefineDemonFireLevel_MediumFire:
				m_gameInstance._0024joc(m_currentSelectFurnaceIndex, (!m_gameInstance.m_context.m_canUseHighFireLevel) ? RefineDemonFireLevel.RefineDemonFireLevel_LowFire : RefineDemonFireLevel.RefineDemonFireLevel_HighFire);
				break;
			case RefineDemonFireLevel.RefineDemonFireLevel_HighFire:
				m_gameInstance._0024joc(m_currentSelectFurnaceIndex, RefineDemonFireLevel.RefineDemonFireLevel_LowFire);
				break;
			}
		}
	}

	private void OnDemonMatClick(LianYaoDemonMatItemUI _1)
	{
		if (!_1.m_isEmpty && GetCurrentSelectFurnace().m_state == DemonRefiningFurnace.State.Idle)
		{
			m_gameInstance._0024loc(m_currentSelectFurnaceIndex, _1.m_matConfig.ID);
		}
	}

	private void OnGemMatClick(LianYaoGemMatItemUI _1)
	{
		if (!_1.m_isEmpty && GetCurrentSelectFurnace().m_state == DemonRefiningFurnace.State.Idle)
		{
			m_gameInstance._0024loc(m_currentSelectFurnaceIndex, _1.m_matConfig.ID);
		}
	}

	private void OnWeaponMatClick(LianYaoWeaponMatItemUI _1)
	{
		Debug.Log("LianYaoGameUITask OnWeaponMatClick");
		if (!_1.m_isEmpty && GetCurrentSelectFurnace().m_state == DemonRefiningFurnace.State.Idle)
		{
			m_gameInstance._0024loc(m_currentSelectFurnaceIndex, _1.m_matConfig.ID);
		}
	}

	private void OnReturnMsgBoxConfirmBtnClick()
	{
		EndLianYaoGameInternal();
	}

	private void OnReturnMsgBoxCancelBtnClick()
	{
		if (m_gameInstance.m_state == RefineDemonGameInstance.State.Pause)
		{
			m_gameInstance.m_state = RefineDemonGameInstance.State.Running;
		}
	}

	private void OnScoreBgBtnClick(UIControllerBase _1)
	{
		EndLianYaoGameInternal();
	}

	private void InitInternal()
	{
		Debug.Log("InitInternal");
		m_currentSelectFurnaceIndex = 0;
		RefreshCurrentScore(0);
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		m_gameInstance = uIIntentReturnable.GetClassParam<RefineDemonGameInstance>("GameInstance");
		m_gameInstance.EventOnChangeFireLevel += (DemonRefiningFurnace demonRefiningFurnace) =>
		{
			OnUpdateFireLevel(demonRefiningFurnace, _1: true);
		};
		m_gameInstance.EventOnAddOrder += OnAddOrder;
		m_gameInstance.EventOnRemoveOrder += OnRemoveOrder;
		m_gameInstance.EventOnUpdateScore += RefreshCurrentScore;
		m_gameInstance.EventOnUpdateFurnaceMat += OnUpdateFurnaceFurnaceMat;
		m_gameInstance.EventOnFurnaceAddScore += OnFurnaceAddScore;
		m_gameInstance.EventOnEndGame += OnEndGame;
		for (int num = 0; num < m_mainUIController.m_furnaceItemUis.Count; num++)
		{
			m_mainUIController.m_furnaceItemUis.get_Item(num).SetData(m_gameInstance.m_context.m_furnaces.get_Item(num));
			m_gameInstance.m_context.m_furnaces.get_Item(num).EventOnFurnaceStateUpdate += OnFurnaceStateUpdate;
		}
		InitMatsBtn();
		InitOrderItemInFurnace();
		ResetAllFurnace();
		OnSelectFurnaceBtnClick(m_mainUIController.m_furnaceItemUis.get_Item(0));
		RefreshCurrentLeftSeconds(m_gameInstance.m_context.m_totalMillSeconds / 1000);
		m_mainUIController.ClearOrderListUI();
		m_mainUIController.RefreshAllFurnaceProgressUI();
		m_mainUIController.RefreshAllFurnaceFireLevelUI();
	}

	private void InitMatsBtn()
	{
		List<int> list = m_gameInstance._0024xoc(RefineDemonMaterialType.RefineDemonMaterialType_Demon);
		for (int i = 0; i < m_mainUIController.m_demonMatItemUis.Count; i++)
		{
			m_mainUIController.m_demonMatItemUis.get_Item(i).SetData((list.Count >= i + 1) ? list.get_Item(i) : 0);
		}
		List<int> list2 = m_gameInstance._0024xoc(RefineDemonMaterialType.RefineDemonMaterialType_Armor);
		for (int j = 0; j < m_mainUIController.m_weaponMatItemUis.Count; j++)
		{
			m_mainUIController.m_weaponMatItemUis.get_Item(j).SetData((list2.Count >= j + 1) ? list2.get_Item(j) : 0);
		}
		List<int> list3 = m_gameInstance._0024xoc(RefineDemonMaterialType.RefineDemonMaterialType_Color);
		for (int k = 0; k < m_mainUIController.m_gemMatItemUis.Count; k++)
		{
			m_mainUIController.m_gemMatItemUis.get_Item(k).SetData((list3.Count >= k + 1) ? list3.get_Item(k) : 0);
		}
	}

	private void InitOrderItemInFurnace()
	{
		foreach (DemonRefiningFurnace furnace in m_gameInstance.m_context.m_furnaces)
		{
			OnUpdateFurnaceFurnaceMat(furnace);
		}
	}

	private void ResetAllFurnace()
	{
		foreach (DemonRefiningFurnace furnace in m_gameInstance.m_context.m_furnaces)
		{
			m_gameInstance._0024Noc(furnace.m_index);
		}
	}

	private DemonRefiningFurnace GetCurrentSelectFurnace()
	{
		try
		{
			return m_gameInstance.m_context.m_furnaces.get_Item(m_currentSelectFurnaceIndex);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}

	private void StartLianYaoGameInternal()
	{
		Debug.Log("StartLianYaoGameInternal");
		m_gameInstance._0024ooc();
	}

	private void EndLianYaoGameInternal()
	{
		Debug.Log("EndLianYaoGameInternal");
		m_gameInstance._0024Ooc();
		m_gameInstance.EventOnAddOrder -= OnAddOrder;
		m_gameInstance.EventOnRemoveOrder -= OnRemoveOrder;
		m_gameInstance.EventOnUpdateScore -= RefreshCurrentScore;
		m_gameInstance.EventOnUpdateFurnaceMat -= OnUpdateFurnaceFurnaceMat;
		m_gameInstance.EventOnFurnaceAddScore -= OnFurnaceAddScore;
		m_gameInstance.EventOnEndGame -= OnEndGame;
		for (int i = 0; i < m_mainUIController.m_furnaceItemUis.Count; i++)
		{
			m_mainUIController.m_furnaceItemUis.get_Item(i).SetData(m_gameInstance.m_context.m_furnaces.get_Item(i));
			m_gameInstance.m_context.m_furnaces.get_Item(i).EventOnFurnaceStateUpdate -= OnFurnaceStateUpdate;
		}
		PlayUIProcess(m_scoreUIController.ShowMainUI(_1: false));
		ReturnPreUIInternal();
	}

	private void ReturnPreUIInternal()
	{
		PlayUIProcess(m_mainUIController.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void RefreshCurrentScore(int _1)
	{
		m_mainUIController.m_scoreValueText.text = _1.ToString();
	}

	private void RefreshCurrentLeftSeconds(int _1)
	{
		m_mainUIController.m_countDownSecondsText.text = _1.ToString();
	}

	private void OnUpdateFireLevel(DemonRefiningFurnace _1, bool _1)
	{
		if (_1.m_index != m_currentSelectFurnaceIndex)
		{
			Debug.LogError($"更新炉子火力错误 目标炉子index:{_1.m_index} 当前选中炉子index:{m_currentSelectFurnaceIndex}");
			return;
		}
		PlayUIProcess(m_mainUIController.UpdateFireLevel((int)_1.m_fireLevel));
		LianYaoFurnaceItemUI lianYaoFurnaceItemUI = m_mainUIController.m_furnaceItemUis.get_Item(m_currentSelectFurnaceIndex);
		lianYaoFurnaceItemUI.RefreshFireLevelUI();
		if (_1)
		{
			bool flag = _1.m_fireLevel != RefineDemonFireLevel.RefineDemonFireLevel_LowFire;
			lianYaoFurnaceItemUI.ShowChangeFireLevelUI(flag);
		}
	}

	private void OnAddOrder(RefineDemonOrder _1)
	{
		m_mainUIController.AddOrderItemUI(_1);
	}

	private void OnRemoveOrder(RefineDemonOrder _1)
	{
		m_mainUIController.RemoveOrderItemUI(_1);
	}

	private void RefreshRefineBtnUI()
	{
		DemonRefiningFurnace currentSelectFurnace = GetCurrentSelectFurnace();
		m_mainUIController.m_refiningAndRetryUIState.SetToUIStateExtra((currentSelectFurnace.m_state == DemonRefiningFurnace.State.Idle) ? "Refining" : "Retry", true);
	}

	private void OnUpdateFurnaceFurnaceMat(DemonRefiningFurnace _1)
	{
		m_mainUIController.m_furnaceItemUis.get_Item(_1.m_index).m_orderItemUI.RefreshUI();
		UpdateCanSelectMatBtnUI();
	}

	private void OnFurnaceAddScore(int _1, int _1, RefineDemonOrder _1)
	{
		m_mainUIController.m_furnaceItemUis.get_Item(_1).ShowAddScoreUI(_1._0024aOc(), _1);
	}

	private void UpdateCanSelectMatBtnUI()
	{
		DemonRefiningFurnace currentSelectFurnace = GetCurrentSelectFurnace();
		foreach (LianYaoWeaponMatItemUI weaponMatItemUi in m_mainUIController.m_weaponMatItemUis)
		{
			weaponMatItemUi.SetSelect(weaponMatItemUi.m_matConfig != null && weaponMatItemUi.m_matConfig.ID == currentSelectFurnace.m_weaponId);
		}
		foreach (LianYaoDemonMatItemUI demonMatItemUi in m_mainUIController.m_demonMatItemUis)
		{
			demonMatItemUi.SetSelect(demonMatItemUi.m_matConfig != null && demonMatItemUi.m_matConfig.ID == currentSelectFurnace.m_demonId);
		}
		foreach (LianYaoGemMatItemUI gemMatItemUi in m_mainUIController.m_gemMatItemUis)
		{
			gemMatItemUi.SetSelect(gemMatItemUi.m_matConfig != null && currentSelectFurnace.m_gemIds.Contains(gemMatItemUi.m_matConfig.ID));
		}
	}

	private void OnFurnaceStateUpdate(DemonRefiningFurnace _1, DemonRefiningFurnace.State _1)
	{
		RefreshRefineBtnUI();
		m_mainUIController.m_furnaceItemUis.get_Item(_1.m_index).SetProgressStageUI();
	}

	private void OnFurnaceCancel(LianYaoFurnaceItemUI _1)
	{
		m_gameInstance._0024Noc(_1.m_furnace.m_index);
	}

	private void ShowRoundUIAndStartGame()
	{
		Debug.Log("ShowRoundUIAndStartGame");
		PlayUIProcess(m_mainUIController.ShowRoundUI(), _1: true, delegate
		{
			StartLianYaoGameInternal();
		});
	}

	private void OnEndGame()
	{
		Debug.Log("OnEndGame");
		RefineDemonGameContext context = m_gameInstance.m_context;
		if (context.m_totalMillSeconds - context.m_usedMillSeconds > 0)
		{
			return;
		}
		LianYaoHelper.FinishGameReq(m_gameInstance, (bool flag) =>
		{
			if (flag)
			{
				m_scoreUIController.SetScore(m_gameInstance._0024Koc());
				PlayUIProcess(m_scoreUIController.ShowMainUI(_1: true));
			}
			else
			{
				EndLianYaoGameInternal();
			}
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Humor_1");
	}
}
