using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.UI.RewardToastUI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameUITask(string _1) : UITask(typeof(FlopGameUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		RevealGrid,
		LevelChange,
		UseItem,
		EnterOrExitHideLevel
	}

	public enum E_UseItemShow
	{
		None,
		Single,
		All,
		Grid
	}

	private FlopGameContext m_context;

	private FlopGameUIController m_mainCtrl;

	private FlopGameUICutInUIController m_cutInCtrl;

	private UISceneLayer m_cutInLayer;

	private Grid2D m_revealGridPos;

	private FlopGameProcessHandle m_processHandle = new FlopGameProcessHandle();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsBoxUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FlopCutInUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsGainItemPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameUIController"),
			m_ctrlName = "FlopGameUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FlopCutInUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameUICutInUIController"),
			m_ctrlName = "FlopGameUICutInUIController"
		}
	};

	private Grid2D m_clickPos = Grid2D.Null;

	private E_UseItemShow m_useItemShow;

	public FlopGameContext GameContext => m_context;

	public FlopGameUIController MainCtrl => m_mainCtrl;

	public FlopGameProcessHandle ProcessHandle => m_processHandle;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void CheckStartUITask(int _1, List<int> _1, UIIntent _1, Action _1 = null)
	{
		if (GameStaticVar.gamePlayer._0024fyd() != null)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				StartUITask(_1, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameUITask));
				});
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			StartUITaskWithNet(_1, _1, _1, _1);
		}
	}

	public static void StartUITaskWithNet(int _1, List<int> _1, UIIntent _1, Action _1 = null)
	{
		TearlessGateGameStartNetTask tearlessGateGameStartNetTask = new TearlessGateGameStartNetTask(_1, _1);
		tearlessGateGameStartNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateGameStartNetTask tearlessGateGameStartNetTask2 = task as TearlessGateGameStartNetTask;
			if (tearlessGateGameStartNetTask2.Result == 0)
			{
				StartUITask(_1, () =>
				{
					if (_1 != null)
					{
						_1();
					}
					UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameUITask));
				}, tearlessGateGameStartNetTask2.m_result);
			}
			else
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateGameStartNetTask2.Result);
			}
		};
		tearlessGateGameStartNetTask.Start();
	}

	public static FlopGameUITask StartUITask(UIIntent _1, Action _1 = null, List<TearlessGateResultInfo> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateResultInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FlopGameUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_context != null)
		{
			m_context.Clear();
		}
		m_context = null;
		FlopGameFaBaoSelUITask.m_confs.Clear();
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (m_context != null)
		{
			m_context.Clear();
		}
		m_context = null;
		m_processHandle.Stop();
		m_mainCtrl.ClearItem();
		base.OnPause();
	}

	protected override void OnReconnectInitEnd()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_06.png@Wulei_06");
		m_assets.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_06.png@Wulei_06");
		m_assets.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_07.png@Wulei_07");
		m_assets.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_07.png@Wulei_07");
		return m_assets;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_teamButton", OnHeroCb);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnBagCb);
			m_mainCtrl.SetButtonClickListener("m_endButton", OnEndCb);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnConstStoreCb);
			m_mainCtrl.SetButtonClickListener("m_gridBtnMain", OnGridMainCb);
			m_mainCtrl.SetButtonClickListener("m_missionButton", OnMissionCb);
			m_mainCtrl.EventOnItemClick = OnItemClick;
			m_mainCtrl.EventOnFaBaoItemClick = OnFaBaoItemClick;
		}
		m_mainCtrl.SetContext(m_context);
		Singleton<EventManager>.Instance._0024nNb<TearlessGateGridInfo>(EventID.FlopGame_ClickGrid, OnGridClick);
		Singleton<EventManager>.Instance._0024nNb<TearlessGateGridInfo>(EventID.FlopGame_CharClick, OnActorClick);
		Singleton<EventManager>.Instance._0024MNb(EventID.FlopGame_CharMaskClick, CharMaskClick);
		Singleton<EventManager>.Instance._0024nNb<TearlessGateGridInfo>(EventID.FlopGame_ChooseEventEnd, OnChooseEventEnd);
		Singleton<EventManager>.Instance._0024oNb<string, Vector3, List<BagItem>>(EventID.FlopGame_ShowRewardTips, OnEventShowRewardTips);
		Singleton<EventManager>.Instance._0024ONb<string, Vector3, M_FatigueType, int>(EventID.FlopGame_ShowFatigueTips, OnEventShowFatigueTips);
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024MNb(EventID.FlopGame_GridBgMainClick, MainBtnClick);
		Singleton<EventManager>.Instance._0024MNb(EventID.FlopGame_Mask1Click, CharMaskClick);
		m_playerContext.EventOnTearlessGateSyncDataNtf += OnRegUpdateView;
		m_cutInCtrl = m_uiCtrlArray[1] as FlopGameUICutInUIController;
		_ = m_cutInCtrl != null;
		m_cutInLayer = m_layerArray[1] as UISceneLayer;
		m_processHandle.Init(this);
	}

	private void OnChooseEventEnd(TearlessGateGridInfo _1)
	{
		OnRegUpdateView();
	}

	private void OnRegUpdateView()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		Singleton<EventManager>.Instance._0024PNb<TearlessGateGridInfo>(EventID.FlopGame_ClickGrid, OnGridClick);
		Singleton<EventManager>.Instance._0024PNb<TearlessGateGridInfo>(EventID.FlopGame_CharClick, OnActorClick);
		Singleton<EventManager>.Instance._0024pNb(EventID.FlopGame_CharMaskClick, CharMaskClick);
		Singleton<EventManager>.Instance._0024PNb<TearlessGateGridInfo>(EventID.FlopGame_ChooseEventEnd, OnChooseEventEnd);
		Singleton<EventManager>.Instance._0024QNb<string, Vector3, List<BagItem>>(EventID.FlopGame_ShowRewardTips, OnEventShowRewardTips);
		Singleton<EventManager>.Instance._0024rNb<string, Vector3, M_FatigueType, int>(EventID.FlopGame_ShowFatigueTips, OnEventShowFatigueTips);
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024pNb(EventID.FlopGame_GridBgMainClick, MainBtnClick);
		Singleton<EventManager>.Instance._0024pNb(EventID.FlopGame_Mask1Click, CharMaskClick);
		m_playerContext.EventOnTearlessGateSyncDataNtf -= OnRegUpdateView;
		base.ClearAllContextAndRes();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		m_context.UpdateData();
		bool flag = false;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			flag = true;
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.SetContext(m_context);
		m_mainCtrl.UpdatePanel(m_context);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RevealGrid))
		{
			ShowRevealGrid();
		}
		CancelItemUseStatus();
		float num = (flag ? 0.5f : 0f);
		m_corutineHelper.StartCorutine(CheckWaitForComplete(num));
	}

	private IEnumerator CheckWaitForComplete(float _1)
	{
		yield return new WaitForSeconds(0.3f);
		yield return Singleton<GuideManager>.Instance.isGuiding;
		TearlessGateGridInfo[,] gridInfo = m_context.m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.WaitForComplete)
			{
				goto IL_00be;
			}
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal || tearlessGateGridInfo.EventId <= 0)
			{
				continue;
			}
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId);
			if (configDataTearlessGateEventInfo == null || !configDataTearlessGateEventInfo.IsAutoComplete)
			{
				continue;
			}
			goto IL_0150;
		}
		if (m_context.m_levelInfo == null)
		{
			StartEndGameTask();
		}
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		List<TearlessGateResultInfo> classParam = obj.GetClassParam<List<TearlessGateResultInfo>>("TearlessGateResultInfo");
		if (classParam != null && classParam.Count > 0)
		{
			m_processHandle.StartResultAction(null, 0, classParam, OnUserItemEnd);
		}
		obj.SetParam("TearlessGateResultInfo", null);
	}

	public FlopGameGridUIController GetCurGridCtrl()
	{
		return m_mainCtrl.GetCurGridCtrl();
	}

	public void ShowClearAni(Action _1, List<BagItem> _1)
	{
		m_mainCtrl.ShowClearAni(_1, _1);
	}

	public void UpdateCurrency()
	{
		m_mainCtrl.UpdateCurrencyCtrl();
	}

	private void OnBackCb(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnHeroCb(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FlopGameHeroUITask.StartUITask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameHeroUITask));
				Pause();
			});
		});
	}

	private void OnBagCb(UIControllerBase _1)
	{
		FlopGameBagUITask.StartUITask(m_currIntent);
	}

	private void OnEndCb(UIControllerBase _1)
	{
		MessageBox.Show(StringTableId.StringTableId_TearlessGateTip1, () =>
		{
			StartEndGameTask();
		}, null);
	}

	private void OnConstStoreCb(UIControllerBase _1)
	{
		FlopGameConstStoreUITask.StartUITask(m_currIntent);
	}

	private void OnEventShowRewardTips(string _1, Vector3 _1, List<BagItem> _1)
	{
		if ((bool)m_mainCtrl && m_mainCtrl.gameObject.activeSelf && (bool)m_mainCtrl.RewardToastUIManager)
		{
			m_mainCtrl.RewardToastUIManager.ShowRewards(_1, _1, _1);
		}
	}

	private void OnEventShowFatigueTips(string _1, Vector3 _1, M_FatigueType _1, int _1)
	{
		if ((bool)m_mainCtrl && m_mainCtrl.gameObject.activeSelf && (bool)m_mainCtrl.RewardToastUIManager)
		{
			m_mainCtrl.RewardToastUIManager.ShowFatigue(_1, _1, _1, _1);
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.UpdateBagInfo();
			m_mainCtrl.UpdateCurrencyCtrl();
		}
	}

	private void OnGridBgCb()
	{
		CancelItemUseStatus();
	}

	private void OnGridMainCb(UIControllerBase _1)
	{
		MainBtnClick();
	}

	private void OnMissionCb(UIControllerBase _1)
	{
		FlopGameFaBaoMissionCheckUITask.StartTask(null);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (m_context == null)
		{
			m_context = new FlopGameContext();
		}
		else
		{
			m_context.UpdateData();
		}
		m_context.m_flopGameState = FlopGameState.Start;
		_ = _1 is UIIntentCustom;
	}

	private void ShowRevealGrid()
	{
		m_mainCtrl.GetGridByGridInfo(m_revealGridPos, out var , out var actorCtrl);
		if ( != null)
		{
			.ShowOpenAni(() =>
			{
				actorCtrl.SetActiveSafely(_1: true);
			});
		}
		else
		{
			actorCtrl.SetActiveSafely(_1: true);
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private void HandleUIAudio()
	{
		if (m_context.m_gateGameInfo.GameConfId == 1)
		{
			AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiaXiaZhiKu");
		}
		else
		{
			AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ShiLunGong");
		}
	}

	protected override void OnTick()
	{
		m_processHandle.Tick(Time.deltaTime);
		base.OnTick();
	}

	public void ShowDoorOpen(Action _1)
	{
		UpdateView();
		_1?.Invoke();
	}

	private void CheckStartGridEvent(TearlessGateGridInfo _1)
	{
		if (_1.GridType == TearlessGateGridType.Empty || _1.GridType == TearlessGateGridType.Invalid)
		{
			if (IsGridInBossRange(_1))
			{
				TearlessGateGridInfo bossGridInfo = m_context.GetBossGridInfo();
				StartGridEvent(bossGridInfo);
			}
		}
		else
		{
			StartGridEvent(_1);
		}
	}

	private bool IsGridInBossRange(TearlessGateGridInfo _1)
	{
		TearlessGateGridInfo bossGridInfo = m_context.GetBossGridInfo();
		if (bossGridInfo == null)
		{
			return false;
		}
		if (Grid2D._0024YEb(_1.Pos, bossGridInfo.Pos) <= 2 && Math.Abs(_1.Pos.m_x - bossGridInfo.Pos.m_x) < 2 && Math.Abs(_1.Pos.m_y - bossGridInfo.Pos.m_y) < 2)
		{
			return true;
		}
		return false;
	}

	private void StartGridEvent(TearlessGateGridInfo _1)
	{
		TearlessGateGridType gridType = _1.GridType;
		if (_1 is TearlessGateBattleGridInfo && (_1 as TearlessGateBattleGridInfo)._0024wmb())
		{
			StartEventActionInternal(_1);
			return;
		}
		switch (gridType)
		{
		case TearlessGateGridType.Battle:
			if ((_1 as TearlessGateBattleGridInfo).Hp <= 0)
			{
				Debug.LogError("in StartGridEvent, hp is zero !!!");
			}
			else
			{
				FlopGameEnterLevelUITask.StartUITask(m_currIntent, _1 as TearlessGateBattleGridInfo);
			}
			break;
		case TearlessGateGridType.Destination:
			StartDestinationEvent(_1);
			break;
		case TearlessGateGridType.Shop:
			FlopGameRandomStoreUITask.StartUITask(m_currIntent, _1, null);
			break;
		case TearlessGateGridType.Choose:
			StartChooseEvent(_1);
			break;
		case TearlessGateGridType.EnterHiddenLevel:
			StartEnterHiddenLevel(_1);
			break;
		case TearlessGateGridType.ExitHiddenLevel:
			StartExitHiddenLevel(_1);
			break;
		case TearlessGateGridType.Drop:
		case TearlessGateGridType.Dialog:
		case TearlessGateGridType.Cost:
			StartEventActionInternal(_1);
			break;
		case TearlessGateGridType.Block:
			FlopGameUtils.ShowEventCode(_1.EventId, 0);
			break;
		case TearlessGateGridType.ChangeFabaoEnergy:
		case TearlessGateGridType.ChangeItemRarity:
		case TearlessGateGridType.AttachBuf:
			StartEventActionInternal(_1);
			break;
		default:
			Debug.LogError("StartGridEvent , GridType is " + gridType);
			break;
		}
	}

	private void StartDestinationEvent(TearlessGateGridInfo _1)
	{
		if (!FlopGameUtils.CanStartEvent(_1, 0, _1: true))
		{
			return;
		}
		if (m_context.HasDropEvent())
		{
			MessageBox.Show(StringTableId.StringTableId_TearlessGateTip2, () =>
			{
				StartEventActionInternal(_1);
			}, null);
		}
		else
		{
			StartEventActionInternal(_1);
		}
	}

	private void StartChooseEvent(TearlessGateGridInfo _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
		if (configDataTearlessGateEventInfo.PreDialogId != 0 && !LocalUserConfig.Instance.Data.m_flopSkipDialgue)
		{
			DialogUITask.StartDialogUITask(configDataTearlessGateEventInfo.PreDialogId, DialogCallType.Normal, delegate
			{
				FlopGameChooseUITask.StartUITask(m_currIntent, _1);
			}, true);
		}
		else
		{
			FlopGameChooseUITask.StartUITask(m_currIntent, _1);
		}
	}

	private void StartEventActionInternal(TearlessGateGridInfo _1)
	{
		if (FlopGameUtils.CanStartEvent(_1, 0, _1: true))
		{
			m_processHandle.StartEvent(_1, OnEventEndCb, 0, m_context.m_flopGameSkip);
		}
	}

	private void StartEnterHiddenLevel(TearlessGateGridInfo _1)
	{
		TearlessGateEnterHiddenLevelNetTask tearlessGateEnterHiddenLevelNetTask = new TearlessGateEnterHiddenLevelNetTask(_1.Pos);
		tearlessGateEnterHiddenLevelNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateEnterHiddenLevelNetTask tearlessGateEnterHiddenLevelNetTask2 = task as TearlessGateEnterHiddenLevelNetTask;
			if (tearlessGateEnterHiddenLevelNetTask2.Result == 0)
			{
				m_mainCtrl.ClearItem();
				EnablePipelineStateMask(PipeLineStateMaskType.EnterOrExitHideLevel);
				StartUpdatePipeLine();
				m_processHandle.StartResultAction(_1, 0, tearlessGateEnterHiddenLevelNetTask2.m_resultInfos, OnUserItemEnd);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateEnterHiddenLevelNetTask2.Result);
			}
		};
		tearlessGateEnterHiddenLevelNetTask.Start();
	}

	private void StartExitHiddenLevel(TearlessGateGridInfo _1)
	{
		TearlessGateExitHiddenLevelNetTask tearlessGateExitHiddenLevelNetTask = new TearlessGateExitHiddenLevelNetTask(_1.Pos);
		tearlessGateExitHiddenLevelNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateExitHiddenLevelNetTask tearlessGateExitHiddenLevelNetTask2 = task as TearlessGateExitHiddenLevelNetTask;
			if (tearlessGateExitHiddenLevelNetTask2.Result == 0)
			{
				m_mainCtrl.ClearItem();
				EnablePipelineStateMask(PipeLineStateMaskType.EnterOrExitHideLevel);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateExitHiddenLevelNetTask2.Result);
			}
		};
		tearlessGateExitHiddenLevelNetTask.Start();
	}

	private void OnActorClick(TearlessGateGridInfo _1)
	{
		if (m_context.m_flopGameState == FlopGameState.UseItem)
		{
			BagItem curBagItem = m_mainCtrl.LeftBagCtrl.CurBagItem;
			if (curBagItem == null)
			{
				Debug.LogError("in FlopGameUITask, get conf error !!!");
			}
			else
			{
				UseItem(curBagItem, _1);
			}
		}
		else if (m_context.m_flopGameState == FlopGameState.UseFaBao)
		{
			ConfigDataTearlessGateFaBaoFacultyInfo faBaoConf = m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_faBaoConf;
			if (faBaoConf == null)
			{
				Debug.LogError("in FlopGameUITask, get curFaBaoConf error !!!");
			}
			else if (m_useItemShow == E_UseItemShow.Grid)
			{
				if (Grid2D._0024ZEb(m_clickPos, Grid2D.Null) || !m_clickPos.Equals(_1.Pos))
				{
					m_clickPos = _1.Pos;
					m_mainCtrl.SetGridChoose(_1: true, m_clickPos, m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_gateItemInfo);
				}
				else
				{
					UseFaBao(faBaoConf, _1);
				}
			}
			else
			{
				UseFaBao(faBaoConf, _1);
			}
		}
		else
		{
			OnGridClick(_1);
		}
	}

	private void OnGridClick(TearlessGateGridInfo _1)
	{
		if (m_processHandle.IsRunning)
		{
			Debug.LogError("m_process is running ~~~");
		}
		else if (_1.GridState == TearlessGateGridState.Init)
		{
			RevealGrid(_1);
		}
		else if (_1.GridState == TearlessGateGridState.Reveal)
		{
			if (m_useItemShow == E_UseItemShow.Grid)
			{
				OnFaBaoUsedGridClick(_1);
			}
			else
			{
				CheckStartGridEvent(_1);
			}
		}
		else if (_1.GridState == TearlessGateGridState.Complete && m_useItemShow == E_UseItemShow.Grid)
		{
			OnFaBaoUsedGridClick(_1);
		}
	}

	private void OnFaBaoUsedGridClick(TearlessGateGridInfo _1)
	{
		if (!_1.Pos.Equals(m_clickPos))
		{
			m_clickPos = _1.Pos;
			m_mainCtrl.SetGridChoose(_1: true, m_clickPos, m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_gateItemInfo);
		}
		else if (FlopGameUtils.HasMonster(_1, m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_gateItemInfo))
		{
			UseFaBao(m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_faBaoConf, _1);
		}
	}

	private void OnEventEndCb(TearlessGateGridInfo _1)
	{
		OnRegUpdateView();
	}

	private void RevealGrid(TearlessGateGridInfo _1)
	{
		TearlessGateRevealGridNetTask tearlessGateRevealGridNetTask = new TearlessGateRevealGridNetTask(_1.Pos);
		tearlessGateRevealGridNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateRevealGridNetTask tearlessGateRevealGridNetTask2 = task as TearlessGateRevealGridNetTask;
			if (tearlessGateRevealGridNetTask2.Result == 0)
			{
				m_revealGridPos = _1.Pos;
				EnablePipelineStateMask(PipeLineStateMaskType.RevealGrid);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateRevealGridNetTask2.Result);
			}
		};
		tearlessGateRevealGridNetTask.Start();
	}

	public void StartEndGameTask(Action<int> _1 = null)
	{
		int entryId = m_context.m_gateGameInfo.GameConfId;
		TearlessGateGameEndNetTask tearlessGateGameEndNetTask = new TearlessGateGameEndNetTask();
		tearlessGateGameEndNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateGameEndNetTask tearlessGateGameEndNetTask2 = task as TearlessGateGameEndNetTask;
			if (_1 != null)
			{
				_1(tearlessGateGameEndNetTask2.Result);
			}
			if (tearlessGateGameEndNetTask2.Result == 0)
			{
				Stop();
				if ((m_currIntent as UIIntentReturnable).PrevTaskIntent is UIIntentCustom uIIntentCustom)
				{
					uIIntentCustom.SetParam("ConfId", entryId);
				}
				UITaskBase uITaskBase = ReturnPrevUITask();
				if (uITaskBase != null)
				{
					FlopGameSuccessUITask.StartUITask(uITaskBase.CurrentIntent, tearlessGateGameEndNetTask2.m_stateInfo);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateGameEndNetTask2.Result);
			}
		};
		tearlessGateGameEndNetTask.Start();
	}

	private void OnItemClick(FlopGameLeftBagItemUIController _1)
	{
		if (m_mainCtrl.LeftBagCtrl.CurBagItem != null)
		{
			ConfigDataTearlessGateItemInfo confGateItemInfo = _1.ConfGateItemInfo;
			if (confGateItemInfo == null || confGateItemInfo.Effects.Count == 0)
			{
				Debug.LogError("in OnItemClick, OnItemClick OnItemClick~~~ ");
				return;
			}
			m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl = null;
			StateChgOnFabaoItemUse();
			int num = confGateItemInfo.Effects.get_Item(0);
			ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num);
			if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
			{
				FlopGameBagUseUITask.StartUITask(m_mainCtrl.LeftBagCtrl.CurBagItem, m_currIntent);
				return;
			}
			m_mainCtrl.ShowEffTipCtrl(_1.BagItem);
			BagItem curBagItem = m_mainCtrl.LeftBagCtrl.CurBagItem;
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(curBagItem.m_itemId);
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
			m_useItemShow = E_UseItemShow.Single;
			if (configDataTearlessGateDamageInfo.SelectType == TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific)
			{
				m_mainCtrl.SetAllMonsterActorSelect(_1: true, configDataTearlessGateItemInfo);
			}
			else if (configDataTearlessGateDamageInfo.SelectType == TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid)
			{
				m_useItemShow = E_UseItemShow.Grid;
			}
			else
			{
				m_useItemShow = E_UseItemShow.All;
			}
			ItemClickGridShow(m_useItemShow);
			ActorSign allMonsterSignRestraint = ((configDataTearlessGateItemInfo != null) ? confGateItemInfo.Sign : ActorSign.ActorSign_None);
			m_mainCtrl.SetAllMonsterSignRestraint(allMonsterSignRestraint);
			m_context.m_flopGameState = FlopGameState.UseItem;
		}
		else
		{
			CancelItemUseStatus();
		}
	}

	private void ItemClickGridShow(E_UseItemShow _1)
	{
		FlopGameGridUIController curGridCtrl = m_mainCtrl.GetCurGridCtrl();
		m_mainCtrl.HideBufTip();
		curGridCtrl.SetGridMaskActive(_1: false);
		curGridCtrl.SetButtonMain(_1: false);
		curGridCtrl.SetGridMaskActive(_1: true);
		switch (_1)
		{
		case E_UseItemShow.All:
			curGridCtrl.SetButtonMain(_1: true);
			break;
		case E_UseItemShow.Grid:
			curGridCtrl.SetGridMaskActive(_1: false);
			curGridCtrl.SetBottomMask(_1: true);
			break;
		}
	}

	private void MainBtnClick()
	{
		if (m_context == null)
		{
			Debug.LogError("MainBtnClick ~~~~~~~~ m_context is null ");
		}
		else if (m_context.m_flopGameState == FlopGameState.UseItem && m_mainCtrl.LeftBagCtrl.CurBagItem != null)
		{
			UseItem(m_mainCtrl.LeftBagCtrl.CurBagItem, null);
		}
		else if (m_context.m_flopGameState == FlopGameState.UseFaBao && m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl != null)
		{
			UseFaBao(m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_faBaoConf, null);
		}
	}

	private void CharMaskClick()
	{
		CancelItemUseStatus();
	}

	public void UseItem(BagItem _1, TearlessGateGridInfo _1)
	{
		Grid2D grid2D = ((_1 != null) ? _1.Pos : Grid2D.Null);
		ConfigDataTearlessGateDamageInfo damageConf = FlopGameUtils.GetDamageConf(_1.m_itemId);
		if (damageConf != null && damageConf.SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific)
		{
			grid2D = Grid2D.Null;
		}
		if (!GameStaticVar.gamePlayer._0024lyd(_1.m_itemId, grid2D, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		TearlessGateUseItemNetTask tearlessGateUseItemNetTask = new TearlessGateUseItemNetTask(_1, grid2D);
		tearlessGateUseItemNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateUseItemNetTask tearlessGateUseItemNetTask2 = task as TearlessGateUseItemNetTask;
			if (tearlessGateUseItemNetTask2.Result == 0)
			{
				m_context.m_flopGameState = FlopGameState.Start;
				m_processHandle.StartResultAction(_1, _1.m_itemId, tearlessGateUseItemNetTask2.m_resultInfo, OnUserItemEnd);
				CancelItemUseStatus();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateUseItemNetTask2.Result);
			}
		};
		tearlessGateUseItemNetTask.Start();
	}

	private void OnUserItemEnd(TearlessGateGridInfo _1)
	{
		StartUpdatePipeLine();
	}

	public void CancelItemUseStatus()
	{
		m_context.m_flopGameState = FlopGameState.Start;
		m_useItemShow = E_UseItemShow.None;
		m_clickPos = Grid2D.Null;
		m_mainCtrl.LeftBagCtrl.CurBagItem = null;
		m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl = null;
		m_mainCtrl.SetAllMonsterActorSelect(_1: false, null);
		m_mainCtrl.SetGridChoose(_1: false, Grid2D.Null, null);
		m_mainCtrl.SetAllMonsterSignRestraint(ActorSign.ActorSign_None);
		m_mainCtrl.HideEffTipCtrl();
		m_mainCtrl.UpdateBagInfo();
		FlopGameGridUIController curGridCtrl = m_mainCtrl.GetCurGridCtrl();
		if ((bool)curGridCtrl)
		{
			curGridCtrl.SetGridMaskActive(_1: false);
			curGridCtrl.SetButtonMain(_1: false);
			curGridCtrl.SetBottomMask(_1: false);
		}
	}

	private void StateChgOnFabaoItemUse()
	{
		m_clickPos = Grid2D.Null;
		m_mainCtrl.SetAllMonsterActorSelect(_1: false, null);
		m_mainCtrl.SetGridChoose(_1: false, Grid2D.Null, null);
		m_mainCtrl.SetAllMonsterSignRestraint(ActorSign.ActorSign_None);
		m_mainCtrl.UpdateBagInfo();
		FlopGameGridUIController curGridCtrl = m_mainCtrl.GetCurGridCtrl();
		if ((bool)curGridCtrl)
		{
			curGridCtrl.SetGridMaskActive(_1: false);
			curGridCtrl.SetButtonMain(_1: false);
			curGridCtrl.SetBottomMask(_1: false);
		}
	}

	private void OnFaBaoItemClick(FlopGameLeftFaBaoItemUIController _1)
	{
		if (m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl != null)
		{
			ConfigDataTearlessGateFaBaoFacultyInfo faBaoConf = _1.m_faBaoConf;
			if (faBaoConf == null)
			{
				Debug.LogError("in OnFaBaoItemClick,~ ");
				return;
			}
			m_mainCtrl.LeftBagCtrl.CurBagItem = null;
			StateChgOnFabaoItemUse();
			m_useItemShow = E_UseItemShow.Single;
			int num = GameStaticVar.gamePlayer._0024SWD(faBaoConf.ID);
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num);
			ConfigDataTearlessGateDamageInfo gateDamageInfo = FlopGameUtils.GetGateDamageInfo(num);
			if (gateDamageInfo.SelectType == TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific)
			{
				m_mainCtrl.SetAllMonsterActorSelect(_1: true, configDataTearlessGateItemInfo);
			}
			else if (gateDamageInfo.SelectType == TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid)
			{
				m_useItemShow = E_UseItemShow.Grid;
			}
			else
			{
				m_useItemShow = E_UseItemShow.All;
			}
			ItemClickGridShow(m_useItemShow);
			m_mainCtrl.SetAllMonsterSignRestraint(configDataTearlessGateItemInfo.Sign);
			m_mainCtrl.ShowFaBaoTipCtrl(faBaoConf);
			m_context.m_flopGameState = FlopGameState.UseFaBao;
		}
		else
		{
			CancelItemUseStatus();
		}
	}

	public void UseFaBao(ConfigDataTearlessGateFaBaoFacultyInfo _1, TearlessGateGridInfo _1)
	{
		Grid2D grid2D = ((_1 != null) ? _1.Pos : Grid2D.Null);
		TearlessGateUseFaBaoItemNetTask tearlessGateUseFaBaoItemNetTask = new TearlessGateUseFaBaoItemNetTask(_1.ID, grid2D);
		tearlessGateUseFaBaoItemNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateUseFaBaoItemNetTask tearlessGateUseFaBaoItemNetTask2 = task as TearlessGateUseFaBaoItemNetTask;
			if (tearlessGateUseFaBaoItemNetTask2.Result == 0)
			{
				m_context.m_flopGameState = FlopGameState.Start;
				m_processHandle.StartFaBaoResultAction(_1, _1, tearlessGateUseFaBaoItemNetTask2.m_resultInfo, OnUserItemEnd);
				CancelItemUseStatus();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateUseFaBaoItemNetTask2.Result);
			}
		};
		tearlessGateUseFaBaoItemNetTask.Start();
	}

	public void ShowDamageInfo(TearlessGateDamageViewInfo _1, int _1, FlopDamageClientInfo _1, Action _1)
	{
		m_mainCtrl.GetGridByGridInfo(_1.Damage.Target, out var _, out var _3);
		m_context.UpdateData();
		if (_3 == null)
		{
			_1?.Invoke();
			Debug.LogError("ShowDamageInfo , grid is null ~~~~ ");
		}
		else
		{
			_3.OnHit(_1, _1, _1);
			CancelItemUseStatus();
		}
	}

	public void ShowHealInfo(TearlessGateHealViewInfo _1, int _1, Action _1)
	{
		m_mainCtrl.GetGridByGridInfo(_1.HealInfo.DestGrid, out var _, out var _3);
		m_context.UpdateData();
		if (_3 == null)
		{
			_1?.Invoke();
			Debug.LogError("ShowDamageInfo , grid is null ~~~~ ");
		}
		else
		{
			ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
			_3.OnHeal(_1, _1);
			CancelItemUseStatus();
		}
	}

	public void OnFatigueShow(int _1, Action _1)
	{
		m_mainCtrl.ShowFatigueAni(_1, _1);
	}

	public void ShowFaBaoCutIn(ConfigDataTearlessGateFaBaoFacultyInfo _1, Action _1)
	{
		ShowOrHideLayer(_1: true, m_cutInLayer);
		m_cutInCtrl.Show(_1, () =>
		{
			ShowOrHideLayer(_1: false, m_cutInLayer);
		});
	}
}
