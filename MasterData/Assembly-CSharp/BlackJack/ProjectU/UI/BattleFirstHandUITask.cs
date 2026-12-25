using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleFirstHandUITask : UITask
{
	public enum SelectType
	{
		CardReplace,
		CardSelect
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleFirstHandUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodFirstHandPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleFirstHandUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleFirstHandUICtrl"),
			m_ctrlName = "BattleFirstHandUICtrl"
		}
	};

	private int m_currentShowCardInstanceId;

	private BattleFirstHandUICtrl m_mainCtrl;

	private List<int> m_cardInstanceIdList;

	private List<int> m_selectCardInstanceIdList = new List<int>();

	private List<int> m_selectIndexList = new List<int>();

	private Action<int> m_actionOnStop;

	private bool m_isFirstHand;

	private bool m_isPlayExchangeCardEffectEnd;

	private bool m_isMyTeamFormationEnd;

	private bool m_isConfirmClicked;

	private bool m_isClosing;

	private bool m_isPauseBattleStateMachine;

	private bool m_isFormationSetupEnd;

	private bool m_isNetDisconnected;

	private SelectType m_type;

	private const string m_paramCard = "p1";

	private const string m_paramActionOnStop = "p2";

	private const string m_paramIsFirstHand = "p3";

	private const string m_paramSelectType = "p4";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(BattleFirstHandUITask).Name) is BattleFirstHandUITask battleFirstHandUITask)
		{
			battleFirstHandUITask.Stop();
		}
	}

	public static BattleFirstHandUITask StartTask(Action<int> p1, SelectType p2 = SelectType.CardReplace, List<int> p3 = null)
	{
		bool flag = BattleStaticVar.HostIsFirstHand;
		switch (p2)
		{
		case SelectType.CardReplace:
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
			p3 = Singleton<SouShenBattleClientManager>.Instance.GetHandCardList(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId).ToList();
			break;
		case SelectType.CardSelect:
			flag = true;
			if (p3 == null)
			{
				p3 = new List<int>();
			}
			break;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleFirstHandUITask).Name);
		uIIntentCustom.SetParam("p1", p3);
		uIIntentCustom.SetParam("p2", p1);
		uIIntentCustom.SetParam("p3", flag);
		uIIntentCustom.SetParam("p4", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as BattleFirstHandUITask;
	}

	public BattleFirstHandUITask(string p1)
		: base(typeof(BattleFirstHandUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(p1: false);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(p1: false);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		Debug.Log("BattleFirstHandUITask OnStop");
		base.OnStop();
		try
		{
			ResumeBattleStateMachine();
			UIManager.Instance.GlobalUIInputEnable(GetType().Name, p2: true);
			if (m_type == SelectType.CardReplace && Singleton<BattleManager>.HasInstance)
			{
				Singleton<BattleManager>.Instance.ResumeBattleStateMachine(BattleStateMachine.PauseType.SouShenFirstHand);
			}
			if (BattlePerformUITask.HasInstance)
			{
				BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(p1: true);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		int p = ((m_type == SelectType.CardSelect) ? 100 : 50);
		UIUtility.SetLayerProperty(MainLayer, p);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleFirstHandUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_replaceButton", OnReplaceClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnReplaceClick);
			m_mainCtrl.ActionOnCardClick = OnCardItemClick;
			m_mainCtrl.ActionOnCardDetailBtnClick = OnCardDetailBtnClick;
			m_mainCtrl.EventOnCardDetailUIClose += OnCardInfoUIClose;
			m_mainCtrl.m_battleCardCharInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
			m_mainCtrl.m_battleCardYokaiInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
			m_mainCtrl.EventOnPvpTimeOut += EventOnPvpTimeOut;
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024Wob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, EventOnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.Formation_OnFormationSetupEnd, EventOnFormationSetupEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, EventOnReconnect);
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnGameServerDisconnected;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024zob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, EventOnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.Formation_OnFormationSetupEnd, EventOnFormationSetupEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, EventOnReconnect);
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnGameServerDisconnected;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_selectCardInstanceIdList.Clear();
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true, m_isFirstHand, m_type != SelectType.CardSelect));
		}
		m_mainCtrl.UpdateView(m_type, m_cardInstanceIdList, m_selectCardInstanceIdList);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_cardInstanceIdList = p1.GetClassParam<List<int>>("p1");
		m_actionOnStop = p1.GetClassParam<Action<int>>("p2");
		m_isFirstHand = p1.GetStructParam<bool>("p3");
		m_type = p1.GetStructParam<SelectType>("p4");
		m_isPlayExchangeCardEffectEnd = false;
		m_isMyTeamFormationEnd = false;
		m_isConfirmClicked = false;
		m_isClosing = false;
		m_isFormationSetupEnd = false;
		m_isNetDisconnected = false;
	}

	private void PauseBattleStateMachine()
	{
		if (Singleton<BattleManager>.HasInstance && !m_isPauseBattleStateMachine)
		{
			m_isPauseBattleStateMachine = true;
			if (!BattleHelper._0024Uvb())
			{
				UIManager.Instance.GlobalUIInputEnable(GetType().Name, p2: false);
			}
			Singleton<BattleManager>.Instance.PauseBattleStateMachine(BattleStateMachine.PauseType.SouShenFirstHand);
		}
	}

	private void ResumeBattleStateMachine()
	{
		if (Singleton<BattleManager>.HasInstance && m_isPauseBattleStateMachine)
		{
			m_isPauseBattleStateMachine = false;
			if (!BattleHelper._0024Uvb())
			{
				UIManager.Instance.GlobalUIInputEnable(GetType().Name, p2: true);
			}
			Singleton<BattleManager>.Instance.ResumeBattleStateMachine(BattleStateMachine.PauseType.SouShenFirstHand);
		}
	}

	private void OnCardItemClick(int p1)
	{
		if (m_type == SelectType.CardSelect)
		{
			OnCardItemClick4Select(p1);
		}
		else if (BattleStaticVar.isInPrepareState && !BattleStaticVar.mainBattle._0024GYC(BattleStaticVar.hostTeamControllerId))
		{
			if (m_selectCardInstanceIdList.Contains(p1))
			{
				m_selectCardInstanceIdList.Remove(p1);
			}
			else
			{
				m_selectCardInstanceIdList.Add(p1);
			}
			StartUpdatePipeLine(null, p2: true);
		}
	}

	private void OnCardItemClick4Select(int p1)
	{
		m_selectCardInstanceIdList.Clear();
		m_selectCardInstanceIdList.Add(p1);
		StartUpdatePipeLine(null, p2: true);
	}

	private void OnReplaceClick(UIControllerBase p1)
	{
		Debug.Log("BattleFirstHandUITask OnReplaceClick");
		if (m_type == SelectType.CardSelect)
		{
			OnReplaceClick4Select();
		}
		else
		{
			if (m_isMyTeamFormationEnd || (BattleHelper._0024Uvb() && m_isConfirmClicked))
			{
				return;
			}
			if (BattleStaticVar.mainBattle._0024GYC(BattleStaticVar.hostTeamControllerId))
			{
				Debug.LogError("BattleFirstHandUITask OnReplaceClick IsFormationConfirm");
				return;
			}
			if (m_isClosing)
			{
				Debug.LogError("BattleFirstHandUITask OnReplaceClick m_isClosing");
				return;
			}
			if (!BattleStaticVar.isInPrepareState)
			{
				Debug.LogError("BattleFirstHandUITask OnReplaceClick isInPrepareState");
				Stop();
				return;
			}
			Debug.Log("BattleFirstHandUITask OnReplaceClick Run");
			m_isConfirmClicked = true;
			m_selectIndexList.Clear();
			for (int i = 0; i < m_selectCardInstanceIdList.Count; i++)
			{
				m_selectIndexList.Add(m_cardInstanceIdList.IndexOf(m_selectCardInstanceIdList.get_Item(i)));
			}
			if (!GameStaticVar.playerContext.ManualActionCtxExchangeHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, m_selectCardInstanceIdList, 0L, out var p2))
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
		}
	}

	private void OnReplaceClick4Select()
	{
		if (BattleHelper._0024Uvb() || !m_selectCardInstanceIdList.IsNullOrEmpty())
		{
			Close();
		}
	}

	private void OnCardDetailBtnClick(int p1)
	{
		if (m_currentShowCardInstanceId != p1)
		{
			BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024BWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
			BattleCardInstanceInfo battleCardInstanceInfo = ((battleSouShenCard == null) ? new BattleCardInstanceInfo(0, p1, Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId) : new BattleCardInstanceInfo(p1, battleSouShenCard._0024hmA(), Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId));
			BattleCardDetailInfoUIBase battleCardDetailInfoUIBase = null;
			switch (battleCardInstanceInfo.CardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				battleCardDetailInfoUIBase = m_mainCtrl.m_battleCardCharInfoUI;
				break;
			case SouShenCardType.SouShenCardType_Monster:
				battleCardDetailInfoUIBase = m_mainCtrl.m_battleCardYokaiInfoUI;
				break;
			case SouShenCardType.SouShenCardType_Spell:
				battleCardDetailInfoUIBase = m_mainCtrl.m_battleCardSpellInfoUI;
				break;
			}
			if (!(battleCardDetailInfoUIBase == null))
			{
				m_currentShowCardInstanceId = p1;
				bool flag = BattleCardGameHelper.GetCurrentTouchPosition().x > (float)Screen.width / 2f;
				battleCardDetailInfoUIBase.RefreshUI(battleCardInstanceInfo, !flag);
				PlayUIProcess(battleCardDetailInfoUIBase.ShowMainUI(p1: true));
			}
		}
	}

	private void OnCardInfoUIClose(BattleCardDetailInfoUIBase p1)
	{
		if (p1.m_cardInstanceInfo != null)
		{
			_ = p1.m_cardInstanceInfo.CardInstanceId;
		}
		PlayUIProcess(p1.ShowMainUI(p1: false), p2: false, (UIProcess uIProcess, bool flag) =>
		{
			m_currentShowCardInstanceId = 0;
		});
	}

	private void Close()
	{
		Debug.Log("BattleFirstHandUITask Close");
		m_isClosing = true;
		try
		{
			m_mainCtrl.m_teamUIDummy.SetActiveSafely(p2: false);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false, m_isFirstHand), p2: true, (UIProcess p1, bool p2) =>
			{
				Stop();
				if (m_actionOnStop != null)
				{
					int valueSafely = m_selectCardInstanceIdList.GetValueSafely(0, -1);
					Debug.Log($"BattleFirstHandUITask discovery choose{valueSafely}");
					m_actionOnStop(valueSafely);
				}
			});
		}
		catch (Exception ex)
		{
			Stop();
			Debug.LogError($"close error:{ex.Message}");
			if (m_actionOnStop != null)
			{
				m_actionOnStop(0);
			}
		}
	}

	private void PlayExchangeCardEffect()
	{
		Debug.Log("BattleFirstHandUITask PlayExchangeCardEffect");
		if (m_isClosing)
		{
			Debug.LogError("BattleFirstHandUITask PlayExchangeCardEffect m_isClosing");
			return;
		}
		try
		{
			if (BattleHelper._0024Uvb())
			{
				m_mainCtrl.m_bottomBtnState.SetToUIStateExtra("ReadyTip");
				m_mainCtrl.m_readyTipsStateCtrl.SetToUIStateExtra("Waiting");
			}
			else
			{
				m_mainCtrl.m_bottomBtnState.SetActiveSafely(p2: false);
			}
			if (m_selectIndexList.Count > 0)
			{
				PlayUIProcess(m_mainCtrl.HideOldCardsUIProcess(m_selectIndexList), p2: true, (UIProcess p1, bool p2) =>
				{
					Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
					m_cardInstanceIdList.Clear();
					m_cardInstanceIdList.AddRange(Singleton<SouShenBattleClientManager>.Instance.GetHandCardList(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId));
					m_mainCtrl.RefreshCards(m_cardInstanceIdList);
					PlayUIProcess(m_mainCtrl.ShowNewCardsUIProcess(m_selectIndexList), p2: true, (UIProcess uIProcess, bool flag) =>
					{
						if (!m_isFirstHand && BattleHelper._0024Uvb())
						{
							PlayUIProcess(m_mainCtrl.ShowSecondHandChangeUIProcess(), p2: true, (UIProcess uIProcess2, bool flag2) =>
							{
								OnPlayExchangeCardEffectEnd();
							});
						}
						else
						{
							OnPlayExchangeCardEffectEnd();
						}
					});
				});
				return;
			}
			Debug.Log("BattleFirstHandUITask PlayExchangeCardEffect no selection");
			if (m_isFirstHand)
			{
				OnPlayExchangeCardEffectEnd();
				return;
			}
			PlayUIProcess(m_mainCtrl.ShowSecondHandChangeUIProcess(), p2: true, (UIProcess p1, bool p2) =>
			{
				OnPlayExchangeCardEffectEnd();
			});
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			Close();
		}
	}

	private void OnPlayExchangeCardEffectEnd()
	{
		Debug.Log("BattleFirstHandUITask OnPlayExchangeCardEffectEnd");
		m_isPlayExchangeCardEffectEnd = true;
		if (m_isFormationSetupEnd)
		{
			PostDelayTimeExecuteAction(Close, 1f);
		}
	}

	private void OnSkillDescBtnClick(BattleCardInstanceInfo p1, bool p2)
	{
		m_mainCtrl.m_skillDescUIController.ShowSouShenCardSkillDesc(p1, p2);
	}

	private void EventOnTeamFormationEnd(BattleTeamPlayer p1)
	{
		if ((!Singleton<BattleManager>.HasInstance || !Singleton<BattleManager>.Instance.isReportReplay) && !m_isMyTeamFormationEnd && p1._0024CiA() == BattleStaticVar.hostTeam._0024CiA())
		{
			Debug.Log("BattleFirstHandUITask EventOnTeamFormationEnd");
			m_isMyTeamFormationEnd = true;
			PauseBattleStateMachine();
			PlayExchangeCardEffect();
		}
	}

	private void EventOnFormationSetupEnd()
	{
		Debug.Log("BattleFirstHandUITask EventOnFormationSetupEnd " + m_isPlayExchangeCardEffectEnd);
		m_isFormationSetupEnd = true;
		if (m_isPlayExchangeCardEffectEnd)
		{
			PostDelayTimeExecuteAction(Close, 1f);
		}
	}

	private void EventOnPvpTimeOut()
	{
		if (BattleHelper._0024Uvb() && !m_isNetDisconnected)
		{
			OnReplaceClick(m_mainCtrl);
		}
	}

	private void OnGameServerDisconnected()
	{
		m_isNetDisconnected = true;
	}

	private void EventOnReconnect()
	{
		m_isNetDisconnected = false;
	}
}
