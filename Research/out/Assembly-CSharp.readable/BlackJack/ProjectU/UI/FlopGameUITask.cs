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

public class FlopGameUITask(string p1) : UITask(typeof(FlopGameUITask).Name)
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

	public static void CheckStartUITask(int p1, List<int> p2, UIIntent p3, Action p4 = null)
	{
		if (GameStaticVar.gamePlayer._0024rDD() != null)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				StartUITask(p3, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameUITask));
				});
				if (p4 != null)
				{
					p4();
				}
			});
		}
		else
		{
			StartUITaskWithNet(p1, p2, p3, p4);
		}
	}

	public static void StartUITaskWithNet(int p1, List<int> p2, UIIntent p3, Action p4 = null)
	{
		TearlessGateGameStartNetTask tearlessGateGameStartNetTask = new TearlessGateGameStartNetTask(p1, p2);
		tearlessGateGameStartNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateGameStartNetTask tearlessGateGameStartNetTask2 = task as TearlessGateGameStartNetTask;
			if (tearlessGateGameStartNetTask2.Result == 0)
			{
				StartUITask(p3, () =>
				{
					if (p4 != null)
					{
						p4();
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

	public static FlopGameUITask StartUITask(UIIntent p1, Action p2 = null, List<TearlessGateResultInfo> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameUITask).Name);
		uIIntentReturnable.SetParam("TearlessGateResultInfo", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2) as FlopGameUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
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
		Singleton<EventManager>.Instance._0024Wob<TearlessGateGridInfo>(EventID.FlopGame_ClickGrid, OnGridClick);
		Singleton<EventManager>.Instance._0024Wob<TearlessGateGridInfo>(EventID.FlopGame_CharClick, OnActorClick);
		Singleton<EventManager>.Instance._0024wob(EventID.FlopGame_CharMaskClick, CharMaskClick);
		Singleton<EventManager>.Instance._0024Wob<TearlessGateGridInfo>(EventID.FlopGame_ChooseEventEnd, OnChooseEventEnd);
		Singleton<EventManager>.Instance._0024Xob<string, Vector3, List<BagItem>>(EventID.FlopGame_ShowRewardTips, OnEventShowRewardTips);
		Singleton<EventManager>.Instance._0024yob<string, Vector3, M_FatigueType, int>(EventID.FlopGame_ShowFatigueTips, OnEventShowFatigueTips);
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024wob(EventID.FlopGame_GridBgMainClick, MainBtnClick);
		Singleton<EventManager>.Instance._0024wob(EventID.FlopGame_Mask1Click, CharMaskClick);
		m_playerContext.EventOnTearlessGateSyncDataNtf += OnRegUpdateView;
		m_cutInCtrl = m_uiCtrlArray[1] as FlopGameUICutInUIController;
		_ = m_cutInCtrl != null;
		m_cutInLayer = m_layerArray[1] as UISceneLayer;
		m_processHandle.Init(this);
	}

	private void OnChooseEventEnd(TearlessGateGridInfo p1)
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
		Singleton<EventManager>.Instance._0024zob<TearlessGateGridInfo>(EventID.FlopGame_ClickGrid, OnGridClick);
		Singleton<EventManager>.Instance._0024zob<TearlessGateGridInfo>(EventID.FlopGame_CharClick, OnActorClick);
		Singleton<EventManager>.Instance._0024Yob(EventID.FlopGame_CharMaskClick, CharMaskClick);
		Singleton<EventManager>.Instance._0024zob<TearlessGateGridInfo>(EventID.FlopGame_ChooseEventEnd, OnChooseEventEnd);
		Singleton<EventManager>.Instance._0024aOb<string, Vector3, List<BagItem>>(EventID.FlopGame_ShowRewardTips, OnEventShowRewardTips);
		Singleton<EventManager>.Instance._0024AOb<string, Vector3, M_FatigueType, int>(EventID.FlopGame_ShowFatigueTips, OnEventShowFatigueTips);
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024Yob(EventID.FlopGame_GridBgMainClick, MainBtnClick);
		Singleton<EventManager>.Instance._0024Yob(EventID.FlopGame_Mask1Click, CharMaskClick);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.SetContext(m_context);
		m_mainCtrl.UpdatePanel(m_context);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RevealGrid))
		{
			ShowRevealGrid();
		}
		CancelItemUseStatus();
		float p = (flag ? 0.5f : 0f);
		m_corutineHelper.StartCorutine(CheckWaitForComplete(p));
	}

	private IEnumerator CheckWaitForComplete(float p1)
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

	public void ShowClearAni(Action p1, List<BagItem> p2)
	{
		m_mainCtrl.ShowClearAni(p1, p2);
	}

	public void UpdateCurrency()
	{
		m_mainCtrl.UpdateCurrencyCtrl();
	}

	private void OnBackCb(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnHeroCb(UIControllerBase p1)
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

	private void OnBagCb(UIControllerBase p1)
	{
		FlopGameBagUITask.StartUITask(m_currIntent);
	}

	private void OnEndCb(UIControllerBase p1)
	{
		MessageBox.Show(StringTableId.StringTableId_TearlessGateTip1, () =>
		{
			StartEndGameTask();
		}, null);
	}

	private void OnConstStoreCb(UIControllerBase p1)
	{
		FlopGameConstStoreUITask.StartUITask(m_currIntent);
	}

	private void OnEventShowRewardTips(string p1, Vector3 p2, List<BagItem> p3)
	{
		if ((bool)m_mainCtrl && m_mainCtrl.gameObject.activeSelf && (bool)m_mainCtrl.RewardToastUIManager)
		{
			m_mainCtrl.RewardToastUIManager.ShowRewards(p2, p3, p1);
		}
	}

	private void OnEventShowFatigueTips(string p1, Vector3 p2, M_FatigueType p3, int p4)
	{
		if ((bool)m_mainCtrl && m_mainCtrl.gameObject.activeSelf && (bool)m_mainCtrl.RewardToastUIManager)
		{
			m_mainCtrl.RewardToastUIManager.ShowFatigue(p2, p4, p3, p1);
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

	private void OnGridMainCb(UIControllerBase p1)
	{
		MainBtnClick();
	}

	private void OnMissionCb(UIControllerBase p1)
	{
		FlopGameFaBaoMissionCheckUITask.StartTask(null);
	}

	private void InitPipeLineCtx(UIIntent p1)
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
		_ = p1 is UIIntentCustom;
	}

	private void ShowRevealGrid()
	{
		m_mainCtrl.GetGridByGridInfo(m_revealGridPos, out var p, out var actorCtrl);
		if (p != null)
		{
			p.ShowOpenAni(() =>
			{
				actorCtrl.SetActiveSafely(p2: true);
			});
		}
		else
		{
			actorCtrl.SetActiveSafely(p2: true);
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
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

	public void ShowDoorOpen(Action p1)
	{
		UpdateView();
		p1?.Invoke();
	}

	private void CheckStartGridEvent(TearlessGateGridInfo p1)
	{
		if (p1.GridType == TearlessGateGridType.Empty || p1.GridType == TearlessGateGridType.Invalid)
		{
			if (IsGridInBossRange(p1))
			{
				TearlessGateGridInfo bossGridInfo = m_context.GetBossGridInfo();
				StartGridEvent(bossGridInfo);
			}
		}
		else
		{
			StartGridEvent(p1);
		}
	}

	private bool IsGridInBossRange(TearlessGateGridInfo p1)
	{
		TearlessGateGridInfo bossGridInfo = m_context.GetBossGridInfo();
		if (bossGridInfo == null)
		{
			return false;
		}
		if (Grid2D._0024gFb(p1.Pos, bossGridInfo.Pos) <= 2 && Math.Abs(p1.Pos.m_x - bossGridInfo.Pos.m_x) < 2 && Math.Abs(p1.Pos.m_y - bossGridInfo.Pos.m_y) < 2)
		{
			return true;
		}
		return false;
	}

	private void StartGridEvent(TearlessGateGridInfo p1)
	{
		TearlessGateGridType gridType = p1.GridType;
		if (p1 is TearlessGateBattleGridInfo && (p1 as TearlessGateBattleGridInfo)._0024Fnb())
		{
			StartEventActionInternal(p1);
			return;
		}
		switch (gridType)
		{
		case TearlessGateGridType.Battle:
			if ((p1 as TearlessGateBattleGridInfo).Hp <= 0)
			{
				Debug.LogError("in StartGridEvent, hp is zero !!!");
			}
			else
			{
				FlopGameEnterLevelUITask.StartUITask(m_currIntent, p1 as TearlessGateBattleGridInfo);
			}
			break;
		case TearlessGateGridType.Destination:
			StartDestinationEvent(p1);
			break;
		case TearlessGateGridType.Shop:
			FlopGameRandomStoreUITask.StartUITask(m_currIntent, p1, null);
			break;
		case TearlessGateGridType.Choose:
			StartChooseEvent(p1);
			break;
		case TearlessGateGridType.EnterHiddenLevel:
			StartEnterHiddenLevel(p1);
			break;
		case TearlessGateGridType.ExitHiddenLevel:
			StartExitHiddenLevel(p1);
			break;
		case TearlessGateGridType.Drop:
		case TearlessGateGridType.Dialog:
		case TearlessGateGridType.Cost:
			StartEventActionInternal(p1);
			break;
		case TearlessGateGridType.Block:
			FlopGameUtils.ShowEventCode(p1.EventId, 0);
			break;
		case TearlessGateGridType.ChangeFabaoEnergy:
		case TearlessGateGridType.ChangeItemRarity:
		case TearlessGateGridType.AttachBuf:
			StartEventActionInternal(p1);
			break;
		default:
			Debug.LogError("StartGridEvent , GridType is " + gridType);
			break;
		}
	}

	private void StartDestinationEvent(TearlessGateGridInfo p1)
	{
		if (!FlopGameUtils.CanStartEvent(p1, 0, p3: true))
		{
			return;
		}
		if (m_context.HasDropEvent())
		{
			MessageBox.Show(StringTableId.StringTableId_TearlessGateTip2, () =>
			{
				StartEventActionInternal(p1);
			}, null);
		}
		else
		{
			StartEventActionInternal(p1);
		}
	}

	private void StartChooseEvent(TearlessGateGridInfo p1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
		if (configDataTearlessGateEventInfo.PreDialogId != 0 && !LocalUserConfig.Instance.Data.m_flopSkipDialgue)
		{
			DialogUITask.StartDialogUITask(configDataTearlessGateEventInfo.PreDialogId, DialogCallType.Normal, (int num) =>
			{
				FlopGameChooseUITask.StartUITask(m_currIntent, p1);
			}, p4: true);
		}
		else
		{
			FlopGameChooseUITask.StartUITask(m_currIntent, p1);
		}
	}

	private void StartEventActionInternal(TearlessGateGridInfo p1)
	{
		if (FlopGameUtils.CanStartEvent(p1, 0, p3: true))
		{
			m_processHandle.StartEvent(p1, OnEventEndCb, 0, m_context.m_flopGameSkip);
		}
	}

	private void StartEnterHiddenLevel(TearlessGateGridInfo p1)
	{
		TearlessGateEnterHiddenLevelNetTask tearlessGateEnterHiddenLevelNetTask = new TearlessGateEnterHiddenLevelNetTask(p1.Pos);
		tearlessGateEnterHiddenLevelNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateEnterHiddenLevelNetTask tearlessGateEnterHiddenLevelNetTask2 = task as TearlessGateEnterHiddenLevelNetTask;
			if (tearlessGateEnterHiddenLevelNetTask2.Result == 0)
			{
				m_mainCtrl.ClearItem();
				EnablePipelineStateMask(PipeLineStateMaskType.EnterOrExitHideLevel);
				StartUpdatePipeLine();
				m_processHandle.StartResultAction(p1, 0, tearlessGateEnterHiddenLevelNetTask2.m_resultInfos, OnUserItemEnd);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateEnterHiddenLevelNetTask2.Result);
			}
		};
		tearlessGateEnterHiddenLevelNetTask.Start();
	}

	private void StartExitHiddenLevel(TearlessGateGridInfo p1)
	{
		TearlessGateExitHiddenLevelNetTask tearlessGateExitHiddenLevelNetTask = new TearlessGateExitHiddenLevelNetTask(p1.Pos);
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

	private void OnActorClick(TearlessGateGridInfo p1)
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
				UseItem(curBagItem, p1);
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
				if (Grid2D._0024hFb(m_clickPos, Grid2D.Null) || !m_clickPos.Equals(p1.Pos))
				{
					m_clickPos = p1.Pos;
					m_mainCtrl.SetGridChoose(p1: true, m_clickPos, m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_gateItemInfo);
				}
				else
				{
					UseFaBao(faBaoConf, p1);
				}
			}
			else
			{
				UseFaBao(faBaoConf, p1);
			}
		}
		else
		{
			OnGridClick(p1);
		}
	}

	private void OnGridClick(TearlessGateGridInfo p1)
	{
		if (m_processHandle.IsRunning)
		{
			Debug.LogError("m_process is running ~~~");
		}
		else if (p1.GridState == TearlessGateGridState.Init)
		{
			RevealGrid(p1);
		}
		else if (p1.GridState == TearlessGateGridState.Reveal)
		{
			if (m_useItemShow == E_UseItemShow.Grid)
			{
				OnFaBaoUsedGridClick(p1);
			}
			else
			{
				CheckStartGridEvent(p1);
			}
		}
		else if (p1.GridState == TearlessGateGridState.Complete && m_useItemShow == E_UseItemShow.Grid)
		{
			OnFaBaoUsedGridClick(p1);
		}
	}

	private void OnFaBaoUsedGridClick(TearlessGateGridInfo p1)
	{
		if (!p1.Pos.Equals(m_clickPos))
		{
			m_clickPos = p1.Pos;
			m_mainCtrl.SetGridChoose(p1: true, m_clickPos, m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_gateItemInfo);
		}
		else if (FlopGameUtils.HasMonster(p1, m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_gateItemInfo))
		{
			UseFaBao(m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl.m_faBaoConf, p1);
		}
	}

	private void OnEventEndCb(TearlessGateGridInfo p1)
	{
		OnRegUpdateView();
	}

	private void RevealGrid(TearlessGateGridInfo p1)
	{
		TearlessGateRevealGridNetTask tearlessGateRevealGridNetTask = new TearlessGateRevealGridNetTask(p1.Pos);
		tearlessGateRevealGridNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateRevealGridNetTask tearlessGateRevealGridNetTask2 = task as TearlessGateRevealGridNetTask;
			if (tearlessGateRevealGridNetTask2.Result == 0)
			{
				m_revealGridPos = p1.Pos;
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

	public void StartEndGameTask(Action<int> p1 = null)
	{
		int entryId = m_context.m_gateGameInfo.GameConfId;
		TearlessGateGameEndNetTask tearlessGateGameEndNetTask = new TearlessGateGameEndNetTask();
		tearlessGateGameEndNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateGameEndNetTask tearlessGateGameEndNetTask2 = task as TearlessGateGameEndNetTask;
			if (p1 != null)
			{
				p1(tearlessGateGameEndNetTask2.Result);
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

	private void OnItemClick(FlopGameLeftBagItemUIController p1)
	{
		if (m_mainCtrl.LeftBagCtrl.CurBagItem != null)
		{
			ConfigDataTearlessGateItemInfo confGateItemInfo = p1.ConfGateItemInfo;
			if (confGateItemInfo == null || confGateItemInfo.Effects.Count == 0)
			{
				Debug.LogError("in OnItemClick, OnItemClick OnItemClick~~~ ");
				return;
			}
			m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl = null;
			StateChgOnFabaoItemUse();
			int p2 = confGateItemInfo.Effects.get_Item(0);
			ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(p2);
			if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
			{
				FlopGameBagUseUITask.StartUITask(m_mainCtrl.LeftBagCtrl.CurBagItem, m_currIntent);
				return;
			}
			m_mainCtrl.ShowEffTipCtrl(p1.BagItem);
			BagItem curBagItem = m_mainCtrl.LeftBagCtrl.CurBagItem;
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(curBagItem.m_itemId);
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
			m_useItemShow = E_UseItemShow.Single;
			if (configDataTearlessGateDamageInfo.SelectType == TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific)
			{
				m_mainCtrl.SetAllMonsterActorSelect(p1: true, configDataTearlessGateItemInfo);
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

	private void ItemClickGridShow(E_UseItemShow p1)
	{
		FlopGameGridUIController curGridCtrl = m_mainCtrl.GetCurGridCtrl();
		m_mainCtrl.HideBufTip();
		curGridCtrl.SetGridMaskActive(p1: false);
		curGridCtrl.SetButtonMain(p1: false);
		curGridCtrl.SetGridMaskActive(p1: true);
		switch (p1)
		{
		case E_UseItemShow.All:
			curGridCtrl.SetButtonMain(p1: true);
			break;
		case E_UseItemShow.Grid:
			curGridCtrl.SetGridMaskActive(p1: false);
			curGridCtrl.SetBottomMask(p1: true);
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

	public void UseItem(BagItem p1, TearlessGateGridInfo p2)
	{
		Grid2D p3 = ((p2 != null) ? p2.Pos : Grid2D.Null);
		ConfigDataTearlessGateDamageInfo damageConf = FlopGameUtils.GetDamageConf(p1.m_itemId);
		if (damageConf != null && damageConf.SelectType != TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific)
		{
			p3 = Grid2D.Null;
		}
		if (!GameStaticVar.gamePlayer._0024xDD(p1.m_itemId, p3, out var p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return;
		}
		TearlessGateUseItemNetTask tearlessGateUseItemNetTask = new TearlessGateUseItemNetTask(p1, p3);
		tearlessGateUseItemNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateUseItemNetTask tearlessGateUseItemNetTask2 = task as TearlessGateUseItemNetTask;
			if (tearlessGateUseItemNetTask2.Result == 0)
			{
				m_context.m_flopGameState = FlopGameState.Start;
				m_processHandle.StartResultAction(p2, p1.m_itemId, tearlessGateUseItemNetTask2.m_resultInfo, OnUserItemEnd);
				CancelItemUseStatus();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateUseItemNetTask2.Result);
			}
		};
		tearlessGateUseItemNetTask.Start();
	}

	private void OnUserItemEnd(TearlessGateGridInfo p1)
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
		m_mainCtrl.SetAllMonsterActorSelect(p1: false, null);
		m_mainCtrl.SetGridChoose(p1: false, Grid2D.Null, null);
		m_mainCtrl.SetAllMonsterSignRestraint(ActorSign.ActorSign_None);
		m_mainCtrl.HideEffTipCtrl();
		m_mainCtrl.UpdateBagInfo();
		FlopGameGridUIController curGridCtrl = m_mainCtrl.GetCurGridCtrl();
		if ((bool)curGridCtrl)
		{
			curGridCtrl.SetGridMaskActive(p1: false);
			curGridCtrl.SetButtonMain(p1: false);
			curGridCtrl.SetBottomMask(p1: false);
		}
	}

	private void StateChgOnFabaoItemUse()
	{
		m_clickPos = Grid2D.Null;
		m_mainCtrl.SetAllMonsterActorSelect(p1: false, null);
		m_mainCtrl.SetGridChoose(p1: false, Grid2D.Null, null);
		m_mainCtrl.SetAllMonsterSignRestraint(ActorSign.ActorSign_None);
		m_mainCtrl.UpdateBagInfo();
		FlopGameGridUIController curGridCtrl = m_mainCtrl.GetCurGridCtrl();
		if ((bool)curGridCtrl)
		{
			curGridCtrl.SetGridMaskActive(p1: false);
			curGridCtrl.SetButtonMain(p1: false);
			curGridCtrl.SetBottomMask(p1: false);
		}
	}

	private void OnFaBaoItemClick(FlopGameLeftFaBaoItemUIController p1)
	{
		if (m_mainCtrl.LeftBagCtrl.CurFaBaoItemCtrl != null)
		{
			ConfigDataTearlessGateFaBaoFacultyInfo faBaoConf = p1.m_faBaoConf;
			if (faBaoConf == null)
			{
				Debug.LogError("in OnFaBaoItemClick,~ ");
				return;
			}
			m_mainCtrl.LeftBagCtrl.CurBagItem = null;
			StateChgOnFabaoItemUse();
			m_useItemShow = E_UseItemShow.Single;
			int p2 = GameStaticVar.gamePlayer._0024mde(faBaoConf.ID);
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p2);
			ConfigDataTearlessGateDamageInfo gateDamageInfo = FlopGameUtils.GetGateDamageInfo(p2);
			if (gateDamageInfo.SelectType == TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific)
			{
				m_mainCtrl.SetAllMonsterActorSelect(p1: true, configDataTearlessGateItemInfo);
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

	public void UseFaBao(ConfigDataTearlessGateFaBaoFacultyInfo p1, TearlessGateGridInfo p2)
	{
		Grid2D p3 = ((p2 != null) ? p2.Pos : Grid2D.Null);
		TearlessGateUseFaBaoItemNetTask tearlessGateUseFaBaoItemNetTask = new TearlessGateUseFaBaoItemNetTask(p1.ID, p3);
		tearlessGateUseFaBaoItemNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateUseFaBaoItemNetTask tearlessGateUseFaBaoItemNetTask2 = task as TearlessGateUseFaBaoItemNetTask;
			if (tearlessGateUseFaBaoItemNetTask2.Result == 0)
			{
				m_context.m_flopGameState = FlopGameState.Start;
				m_processHandle.StartFaBaoResultAction(p2, p1, tearlessGateUseFaBaoItemNetTask2.m_resultInfo, OnUserItemEnd);
				CancelItemUseStatus();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateUseFaBaoItemNetTask2.Result);
			}
		};
		tearlessGateUseFaBaoItemNetTask.Start();
	}

	public void ShowDamageInfo(TearlessGateDamageViewInfo p1, int p2, FlopDamageClientInfo p3, Action p4)
	{
		m_mainCtrl.GetGridByGridInfo(p1.Damage.Target, out var _, out var p6);
		m_context.UpdateData();
		if (p6 == null)
		{
			p4?.Invoke();
			Debug.LogError("ShowDamageInfo , grid is null ~~~~ ");
		}
		else
		{
			p6.OnHit(p1, p3, p4);
			CancelItemUseStatus();
		}
	}

	public void ShowHealInfo(TearlessGateHealViewInfo p1, int p2, Action p3)
	{
		m_mainCtrl.GetGridByGridInfo(p1.HealInfo.DestGrid, out var _, out var p5);
		m_context.UpdateData();
		if (p5 == null)
		{
			p3?.Invoke();
			Debug.LogError("ShowDamageInfo , grid is null ~~~~ ");
		}
		else
		{
			ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p2);
			p5.OnHeal(p1, p3);
			CancelItemUseStatus();
		}
	}

	public void OnFatigueShow(int p1, Action p2)
	{
		m_mainCtrl.ShowFatigueAni(p1, p2);
	}

	public void ShowFaBaoCutIn(ConfigDataTearlessGateFaBaoFacultyInfo p1, Action p2)
	{
		ShowOrHideLayer(p1: true, m_cutInLayer);
		m_cutInCtrl.Show(p1, () =>
		{
			ShowOrHideLayer(p1: false, m_cutInLayer);
		});
	}
}
