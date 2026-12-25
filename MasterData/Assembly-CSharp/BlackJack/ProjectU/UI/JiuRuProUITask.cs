using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProUITask(string p1) : UITask(typeof(JiuRuProUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		FromLastBattle,
		ShowLayerUnlock,
		ShowDifficultyAdjust,
		ShowChallengeUnlock,
		TestLayerUnlock
	}

	private static string ParamKey_EntryId = "EntryId";

	private const string ParamKey_IsWin = "IsWin";

	private const string ParamKey_FromLastBattle = "FromLastBattle";

	private const string ParamKey_FromBattleLevel = "FromBattleLevelId";

	private JiuRuProUIController m_mainCtrl;

	private JiuRuProChallengeUnlockUIController m_challengeUnlockCtrl;

	private JiuRuProDifficultyAdjustUIController m_difficultyAdjustCtrl;

	private int m_entryId;

	private int m_curLevel;

	private int m_selectAffixId;

	private int m_levelCount;

	private int m_fromBattleLevel;

	private bool m_battleWin;

	private JiuRuProEntryInfo m_entryInfo;

	private List<int> m_chooseAffixIdList = new List<int>();

	private Queue<PipeLineStateMaskType> m_actionQueue = new Queue<PipeLineStateMaskType>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuProUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaOB61UIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "JiuRuProChallengeUnlockUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaOB61ChallengeUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "JiuRuProDifficultyAdjustUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaOB61LevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuProUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuProUIController"),
			m_ctrlName = "JiuRuProUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuProChallengeUnlockUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuProChallengeUnlockUIController"),
			m_ctrlName = "JiuRuProChallengeUnlockUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuProDifficultyAdjustUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuProDifficultyAdjustUIController"),
			m_ctrlName = "JiuRuProDifficultyAdjustUIController"
		}
	};

	private string AffixIndexKey => m_playerContext.GamePlayer._0024qkD() + "_affixIndex";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JiuRuProUITask StartUITask(UIIntent p1, bool p2 = false, bool p3 = false, int p4 = 0)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		if (!JiuRuProUtility.IsJiuRuProOpen() || jiuRuProEntryInfo == null)
		{
			Debug.LogError("JiuRuProUITask.StartUITask JiuRuProUITask is not running");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(JiuRuProUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, jiuRuProEntryInfo.EntryId);
		uIIntentReturnable.SetParam("IsWin", p3);
		uIIntentReturnable.SetParam("FromLastBattle", p2);
		uIIntentReturnable.SetParam("FromBattleLevelId", p4);
		JiuRuProUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as JiuRuProUITask;
		if (obj == null)
		{
			Debug.LogError("start JiuRuProUITask failed.");
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(jiuRuProEntryInfo.Config.ESType);
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_missionButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankButton", null);
			m_mainCtrl.SetButtonClickListener("m_bookButton", null);
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_affixActiveButton", null);
			m_mainCtrl.EventOnChooseAffixItemClick -= OnAffixItemClick;
			m_mainCtrl.EventOnSelectLevel -= OnSelectLayer;
			m_mainCtrl.EventOnResetLayerPos -= OnResetLevelPos;
		}
		if (m_challengeUnlockCtrl != null)
		{
			m_challengeUnlockCtrl.SetButtonClickListener("m_backButton", null);
		}
		if (m_difficultyAdjustCtrl != null)
		{
			m_difficultyAdjustCtrl.SetButtonClickListener("m_backButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuProUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.InitPanel(IsChallenge());
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_missionButton", OnMissionButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bookButton", OnBookButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnFightButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorButtonClick);
			m_mainCtrl.SetButtonClickListener("m_affixActiveButton", OnAffixUseButtonClick);
			m_mainCtrl.EventOnChooseAffixItemClick += OnAffixItemClick;
			m_mainCtrl.EventOnSelectLevel += OnSelectLayer;
			m_mainCtrl.EventOnResetLayerPos += OnResetLevelPos;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_challengeUnlockCtrl = m_uiCtrlArray[1] as JiuRuProChallengeUnlockUIController;
		}
		if (m_challengeUnlockCtrl != null)
		{
			m_challengeUnlockCtrl.SetButtonClickListener("m_backButton", OnChallengeUnlockCloseButtonClick);
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_difficultyAdjustCtrl = m_uiCtrlArray[2] as JiuRuProDifficultyAdjustUIController;
		}
		if (m_difficultyAdjustCtrl != null)
		{
			m_difficultyAdjustCtrl.SetButtonClickListener("m_backButton", OnDifficultyAdjustCloseButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_entryInfo = GameStaticVar.gamePlayer._0024ude();
			m_levelCount = Mathf.Max(m_entryInfo.TopLevel + 3, 5);
			m_curLevel = Mathf.Max(1, m_entryInfo.TopLevel);
			m_chooseAffixIdList.Clear();
			ConfigDataJiuRuProAffixGroupInfo configDataJiuRuProAffixGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixGroupInfo(m_entryInfo.Config.AffixGroupId);
			int num = PlayerPrefs.GetInt(AffixIndexKey, 0);
			num = ((num < configDataJiuRuProAffixGroupInfo.AffixIds.Count) ? num : 0);
			m_selectAffixId = configDataJiuRuProAffixGroupInfo.AffixIds.GetValueSafely(num, 0);
			m_actionQueue.Clear();
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.FromLastBattle) && m_battleWin)
			{
				if (m_entryInfo.TopLevel > m_entryInfo.BattleHeighLevel + 1)
				{
					m_actionQueue.Enqueue(PipeLineStateMaskType.ShowDifficultyAdjust);
				}
				m_actionQueue.Enqueue(PipeLineStateMaskType.ShowLayerUnlock);
				ConfigDataJiuRuProLevelInfo levelInfo = m_entryInfo.Config.GetLevelInfo(m_entryInfo.TopLevel);
				ConfigDataJiuRuProLevelInfo levelInfo2 = m_entryInfo.Config.GetLevelInfo(m_entryInfo.BattleHeighLevel);
				if (levelInfo != null && levelInfo2 != null && levelInfo.GroupId != levelInfo2.GroupId)
				{
					m_actionQueue.Enqueue(PipeLineStateMaskType.ShowChallengeUnlock);
				}
			}
		}
		UpdateAffix();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			int fromBattleLevel = m_fromBattleLevel;
			m_mainCtrl.UpdatePanel(m_entryInfo, Mathf.Max(1, m_entryInfo.TopLevel), m_levelCount, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.FromLastBattle), fromBattleLevel);
		}
		m_mainCtrl.UpdateLevelInfo(m_entryInfo, m_curLevel, m_entryInfo.Config.GetLevelInfo(m_curLevel), m_selectAffixId, m_chooseAffixIdList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_canSelectLayer = false;
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				RaiseNotify(UIManager.UITaskNotifyType.UpdateViewComplete, m_currPipeLineCtx.m_taskNotifyDesc);
				m_mainCtrl.m_canSelectLayer = true;
				DoAction();
			});
		}
		JiuRuProUtility.UpdateRedPoint();
	}

	protected override void OnTick()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnTick();
		}
		base.OnTick();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask((bool flag2) =>
			{
				if (flag2)
				{
					Pause();
				}
			});
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_JiuRuPro);
	}

	private void OnSelectLayer(int p1)
	{
		if (p1 > Mathf.Max(1, m_entryInfo.TopLevel))
		{
			p1 = Mathf.Max(1, m_entryInfo.TopLevel);
		}
		if (m_curLevel != p1)
		{
			Debug.Log("JiuRuProUITask.OnSelectLayer");
			m_curLevel = p1;
			UpdateAffix();
			StartUpdateView();
		}
	}

	private void OnResetLevelPos()
	{
		m_mainCtrl.ShowLayerMoveAni(m_curLevel);
	}

	private void OnAffixItemClick(int p1, int p2)
	{
		Debug.Log("JiuRuProUITask.OnAffixItemClick");
		if (m_selectAffixId != p1)
		{
			m_selectAffixId = p1;
			PlayerPrefs.SetInt(AffixIndexKey, p2);
			PlayerPrefs.Save();
			StartUpdatePipeLine();
		}
	}

	private void OnAffixUseButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnAffixUseButtonClick");
		if (m_chooseAffixIdList.Contains(m_selectAffixId))
		{
			m_chooseAffixIdList.Remove(m_selectAffixId);
		}
		else
		{
			ConfigDataJiuRuProLevelInfo levelInfo = m_entryInfo.Config.GetLevelInfo(m_curLevel);
			while (m_chooseAffixIdList.Count >= levelInfo.AffixNum)
			{
				m_chooseAffixIdList.RemoveAt(0);
			}
			m_chooseAffixIdList.Add(m_selectAffixId);
		}
		JiuRuProUtility.SetSelectedAffixList(m_chooseAffixIdList);
		UpdateAffix();
		StartUpdateView();
	}

	private void OnFightButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnFightButtonClick");
		int activityId = GetActivityId();
		if (activityId == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else if (m_entryInfo.Config.GetLevelInfo(m_curLevel).AffixNum > m_chooseAffixIdList.Count)
		{
			MessageBox.Show(StringTableId.StringTableId_JiuRuProBattleAffixSelectTip, () =>
			{
				SendFightNetTask(activityId);
			}, () =>
			{
			});
		}
		else
		{
			SendFightNetTask(activityId);
		}
	}

	private void SendFightNetTask(int p1)
	{
		JiuRuProBattleStartNetTask jiuRuProBattleStartNetTask = new JiuRuProBattleStartNetTask(p1, m_curLevel, m_chooseAffixIdList);
		jiuRuProBattleStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is JiuRuProBattleStartNetTask jiuRuProBattleStartNetTask2)
			{
				if (jiuRuProBattleStartNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(jiuRuProBattleStartNetTask2.Result);
				}
				else
				{
					Singleton<BattleManager>.Instance.StartBattle(jiuRuProBattleStartNetTask2.BattleSceneId);
					BattleStaticVar.PreIntent = CurrentIntent;
				}
			}
		};
		jiuRuProBattleStartNetTask.Start();
	}

	private void OnMissionButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnMissionButtonClick");
		if (GetActivityId() == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else
		{
			CommonActivityAchievementUITask.StartUITask(m_currIntent, MissionType.MissionType_JiuRuPro);
		}
	}

	private void OnRankButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnRankButtonClick");
		JiuRuProRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_JiuRuProScore, m_entryId, null, null, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(JiuRuProRankUITask));
			Pause();
		});
	}

	private void OnBookButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnBookButtonClick");
		JiuRuProCollectionUITask.StartUITask();
	}

	private void OnEquipSeparatorButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnEquipSeparatorButtonClick");
		if (GetActivityId() == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		EquipSeparatorMainUITask.StartUITask(m_entryInfo.Config.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnChallengeUnlockCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnChallengeUnlockCloseButtonClick");
		PlayUIProcess(m_challengeUnlockCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
			DoAction();
		});
	}

	private void OnDifficultyAdjustCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProUITask.OnDifficultyAdjustCloseButtonClick");
		PlayUIProcess(m_difficultyAdjustCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_layerArray[2].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[2]);
			}
			DoAction();
		});
	}

	private bool IsChallenge()
	{
		if (m_entryInfo == null)
		{
			m_entryInfo = GameStaticVar.gamePlayer._0024ude();
		}
		return m_entryInfo.Config.GetLevelInfo(Mathf.Max(1, m_entryInfo.TopLevel)).GroupId == m_entryInfo.Config.InfinityGroupId;
	}

	private void UpdateAffix()
	{
		m_chooseAffixIdList.Clear();
		List<int> selectedAffixList = JiuRuProUtility.GetSelectedAffixList();
		m_chooseAffixIdList.AddRange(selectedAffixList);
		ConfigDataJiuRuProLevelInfo levelInfo = m_entryInfo.Config.GetLevelInfo(m_curLevel);
		if (levelInfo != null)
		{
			while (levelInfo.AffixNum < m_chooseAffixIdList.Count)
			{
				m_chooseAffixIdList.RemoveAt(m_chooseAffixIdList.Count - 1);
			}
		}
	}

	private void DoAction()
	{
		m_mainCtrl.m_canSelectLayer = false;
		if (m_actionQueue.Count == 0)
		{
			m_mainCtrl.m_canSelectLayer = true;
			return;
		}
		switch (m_actionQueue.Dequeue())
		{
		case PipeLineStateMaskType.ShowChallengeUnlock:
			ShowChallengeUnlock();
			break;
		case PipeLineStateMaskType.ShowDifficultyAdjust:
			ShowDifficultyAdjust();
			break;
		case PipeLineStateMaskType.ShowLayerUnlock:
			TryShowLayerUnlock();
			break;
		}
	}

	private void ShowChallengeUnlock()
	{
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		PlayUIProcess(m_challengeUnlockCtrl.GetShowOrCloseUIProcess(p1: true));
	}

	private void ShowDifficultyAdjust()
	{
		if (m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
		}
		m_difficultyAdjustCtrl.ShowPanel(m_entryInfo.BattleHeighLevel, m_entryInfo.TopLevel);
		PlayUIProcess(m_difficultyAdjustCtrl.GetShowOrCloseUIProcess(p1: true));
	}

	private int GetActivityId()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_JiuRuPro);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024eke();
	}

	private void TryShowLayerUnlock()
	{
		m_mainCtrl.EventOnLayerMoveEnd += m_mainCtrl.ShowCurLayerUnlock;
		m_mainCtrl.EventOnLayerUnlockAniEnd += DoAction;
		m_mainCtrl.ShowLayerMoveAni(m_entryInfo.TopLevel);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			if (uIIntentCustom.GetStructParam<bool>("FromLastBattle"))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.FromLastBattle);
				m_battleWin = uIIntentCustom.GetStructParam<bool>("IsWin");
			}
			m_fromBattleLevel = uIIntentCustom.GetStructParam<int>("FromBattleLevelId");
			uIIntentCustom.SetParam("FromLastBattle", false);
			uIIntentCustom.SetParam("IsWin", false);
			uIIntentCustom.SetParam("FromBattleLevelId", 0);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnMissionCompletedConfirmAck += OnMissionComp;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnMissionCompletedConfirmAck -= OnMissionComp;
	}

	private void OnMissionComp(int p1, ILBGamePlayerProcessingMissionBase p2, List<BagItem> p3, List<BagItem> p4, int p5)
	{
		JiuRuProUtility.UpdateRedPoint();
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianYingMiaoHui");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
