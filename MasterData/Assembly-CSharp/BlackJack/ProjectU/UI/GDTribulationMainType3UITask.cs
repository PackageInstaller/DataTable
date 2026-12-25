using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType3UITask(string p1) : UITask(typeof(GDTribulationMainType3UITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_LevelFromBattle = "levelFromBattle";

	private GDTribulationMainType3UIController m_mainCtrl;

	private GDTribulationMainType3SceneController m_sceneCtrl;

	private RankingListInfo m_rankInfo;

	private List<GDTribulationSceneItemData> m_sceneItemDatas = new List<GDTribulationSceneItemData>();

	protected int m_entryId;

	private int m_curSelectLevelId;

	private int m_curLevelId;

	private int m_nextLevelId;

	private float m_tickCounter;

	private int m_levelFromBattleId;

	private int m_activityId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationMainType3UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiMain04UIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationMainType3BossUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiUltimate04UIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationMainType3SceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/QianNv01Series/Maps/Camp_SJ03B_ABS/Camp_SJ03B.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationMainType3UILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationMainType3UIController"),
			m_ctrlName = "GDTribulationMainType3UIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationMainType3BossUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationBossChallengeMainType3UIController"),
			m_ctrlName = "GDTribulationBossChallengeMainType3UIController"
		}
	};

	private GDTribulationBossChallengeMainType3UIController m_bossChallengeCtrl;

	private List<int> m_bossChallengeLevelIdList = new List<int>();

	public int EntryId => m_entryId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationMainType3UITask StartUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (!GDTribulationMainUtil.IsFuncOpen(p2, p2: true))
		{
			return null;
		}
		if (UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType3UITask).Name) is GDTribulationMainType3UITask gDTribulationMainType3UITask && gDTribulationMainType3UITask.EntryId != p2)
		{
			gDTribulationMainType3UITask.Stop();
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(configDataGDTribulationEntryInfo.ESType);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationMainType3UITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelFromBattle, p3);
		Action p5 = null;
		UIUtility.ShowUITaskFade<GDTribulationMainType3UITask>(out p5, () =>
		{
			if (p4 != null)
			{
				p4(obj: true);
			}
		}, 0.5f, 0.5f);
		GDTribulationMainType3UITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p5) as GDTribulationMainType3UITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationMainType3UITask failed.");
		}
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

	protected override void OnPause()
	{
		base.OnPause();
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
			m_mainCtrl.SetButtonClickListener("m_setOutButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_faBaoButton", null);
			m_mainCtrl.SetButtonClickListener("m_startPointButton", null);
			m_mainCtrl.SetButtonClickListener("m_residentRewardBtn", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationMainType3UIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_setOutButton", OnSetOutButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_faBaoButton", OnFaBaoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_startPointButton", OnStartPointClick);
			m_mainCtrl.SetButtonClickListener("m_residentRewardBtn", OnResidentRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_jump2ActivityBtn", OnJump2ActivityBtnClick);
			m_mainCtrl.SetButtonClickListener("m_heroButton", OnStartPointClick);
			GDTribulationMainUtil.InitRedPointComponent(m_entryId, m_mainCtrl.gameObject);
		}
		m_bossChallengeCtrl = m_uiCtrlArray[1] as GDTribulationBossChallengeMainType3UIController;
		InitBossChallengeCtrl(m_entryId);
		UnitySceneLayer unitySceneLayer = m_layerArray[2] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationMainType3SceneController>(unitySceneLayer.LayerCamera.gameObject);
			m_sceneCtrl.InitLayer(unitySceneLayer);
			m_sceneCtrl.EventOn3DSceneItemClick = On3DSceneItemClick;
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
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
			m_activityId = configDataGDTribulationEntryInfo.ActivityID;
			m_curLevelId = 0;
			m_nextLevelId = int.MaxValue;
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = null;
			foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
			{
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
				if (configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
				{
					continue;
				}
				if (configDataGDTribulationLevelInfo == null && configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
				{
					configDataGDTribulationLevelInfo = configDataGDTribulationLevelInfo2;
				}
				if (GDTribulationMainUtil.IsLevelPass(m_entryId, leveld))
				{
					ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
					if (m_curLevelId < leveld && (configDataGDTribulationLevelInfo3 == null || configDataGDTribulationLevelInfo3.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle))
					{
						m_curLevelId = leveld;
					}
				}
				else
				{
					ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_nextLevelId);
					if (leveld < m_nextLevelId && (configDataGDTribulationLevelInfo4 == null || configDataGDTribulationLevelInfo4.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle))
					{
						m_nextLevelId = leveld;
					}
				}
			}
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo5 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
			if (configDataGDTribulationLevelInfo5 != null && configDataGDTribulationLevelInfo5.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle && configDataGDTribulationLevelInfo != null)
			{
				m_curLevelId = configDataGDTribulationLevelInfo.ID;
				m_nextLevelId = int.MaxValue;
			}
			m_curSelectLevelId = ((m_levelFromBattleId != 0) ? m_levelFromBattleId : m_curLevelId);
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
			if (iLBOperationalActivityBase != null && ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out var value))
			{
				string p = RankingListHelper._0024Elb(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				m_rankInfo = GameStaticVar.gamePlayer._0024NaD(p);
			}
			m_sceneItemDatas.Clear();
			foreach (KeyValuePair<int, ConfigDataGDTribulation3DSceneItemInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataGDTribulation3DSceneItemInfo())
			{
				if (item2.Value.GroupId == configDataGDTribulationEntryInfo.Scene3DItemGroupId)
				{
					GDTribulationSceneItemData item = GDTribulationSceneItemData.Create(m_entryId, item2.Value);
					m_sceneItemDatas.Add(item);
				}
			}
		}
		m_tickCounter = 1f;
	}

	protected override void UpdateView()
	{
		bool isInit = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (MainLayer.State == SceneLayerBase.LayerState.InStack)
		{
			UpdateMainUILayer(isInit);
			EnableUIInput(p1: false, p2: false);
			float p = (isInit ? 0.3f : 0f);
			m_sceneCtrl.UpdateSceneItems(p, m_curSelectLevelId, m_sceneItemDatas, () =>
			{
				if (isInit)
				{
					GDTribulationMainUtil.Set3DSceneItemLocalState(m_sceneItemDatas);
				}
				EnableUIInput(p1: true, p2: true);
				Singleton<EventManager>.Instance._0024cOb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
				if (isInit)
				{
					ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curSelectLevelId);
					if (configDataGDTribulationLevelInfo != null && configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle && m_curSelectLevelId == m_levelFromBattleId)
					{
						OpenLevelDesc();
					}
				}
			});
		}
		else
		{
			UpdateBossUILayer(isInit);
		}
		GDTribulationMainUtil.UpdateRedPoint(m_entryId);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning || !IsUIInputEnable)
		{
			return;
		}
		m_tickCounter -= Time.unscaledDeltaTime;
		if (m_tickCounter < 0f)
		{
			m_tickCounter = 1f;
			if (m_mainCtrl != null && GDTribulationMainUtil.IsFuncOpen(m_entryId))
			{
				m_mainCtrl.UpdateFaBaoDynamicInfo(m_entryId);
			}
		}
	}

	private void OnResidentRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainUITask.OnResidentRewardButtonClick");
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			GDTribulationResidentRewardUITask.StartUITask(m_entryId, m_currIntent);
		}
	}

	private void OnStartPointClick(UIControllerBase p1)
	{
		OnStartPointClick();
	}

	private void OnStartPointClick()
	{
		Debug.Log("GDTribulationMainType3UITask.OnStartPointClick");
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			GDTribulationSpListUITask.StartUITask(m_entryId, m_currIntent);
		}
	}

	private void OnPathPointClick(int p1, bool p2 = false)
	{
		Debug.Log("GDTribulationMainType3UITask.OnPathPointClick");
		if (p1 == m_curSelectLevelId)
		{
			OpenLevelDesc();
			return;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curLevelId);
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1);
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (gDTribulationLevelInfo == null || configDataGDTribulationLevelInfo2 == null)
		{
			if (p1 != m_nextLevelId || m_nextLevelId != int.MaxValue)
			{
				return;
			}
			if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				GDTribulationLevelInfo gDTribulationLevelInfo2 = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_curLevelId);
				int p3 = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Max((GDChallengeLevelInfo gDChallengeLevelInfo) => gDChallengeLevelInfo.Diff);
				if (gDTribulationLevelInfo2 != null && gDTribulationLevelInfo2._0024Gjb(p3))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelCompTip);
				}
				else
				{
					OpenLevelDesc();
				}
			}
			else if (m_curSelectLevelId == m_curLevelId)
			{
				OpenLevelDesc();
			}
			else
			{
				m_curSelectLevelId = m_curLevelId;
				OpenLevelDesc();
			}
		}
		else if (configDataGDTribulationLevelInfo2.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog)
		{
			GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, p1);
			gDBattleStartNetTask.EventOnStop += (Task task) =>
			{
				if (task is GDBattleStartNetTask { IsNetworkError: false } gDBattleStartNetTask2)
				{
					if (gDBattleStartNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(gDBattleStartNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						List<BagItem> rewards = gDBattleStartNetTask2.Rewards;
						DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(p1).DialogId, DialogCallType.Normal, (int num) =>
						{
							if (rewards != null && rewards.Count > 0)
							{
								ShowRewardUITask.StartUITask(rewards);
							}
						});
						StartUpdatePipeLine();
					}
				}
			};
			gDBattleStartNetTask.Start();
		}
		else if (p1 > m_nextLevelId)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTPathPointCannotReachTip);
		}
		else if (p1 == m_nextLevelId && !GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, p1))
		{
			if (!p2 && configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
			{
				GDTribulationLevelInfo gDTribulationLevelInfo3 = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_curLevelId);
				int p4 = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Max((GDChallengeLevelInfo gDChallengeLevelInfo) => gDChallengeLevelInfo.Diff);
				if (gDTribulationLevelInfo3 != null && gDTribulationLevelInfo3._0024Gjb(p4))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelTimeLockTIp);
				}
				else
				{
					OpenLevelDesc();
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTLevelTimeLockTIp);
			}
		}
		else
		{
			m_curSelectLevelId = p1;
			OpenLevelDesc();
		}
	}

	private void OpenLevelDesc()
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_curSelectLevelId);
		if (configDataGDTribulationLevelInfo == null)
		{
			return;
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			GDTribulationSceneItemData gDTribulationSceneItemData = null;
			foreach (GDTribulationSceneItemData sceneItemData in m_sceneItemDatas)
			{
				if (sceneItemData.ContainsLevel(m_curSelectLevelId))
				{
					gDTribulationSceneItemData = sceneItemData;
					break;
				}
			}
			if (gDTribulationSceneItemData == null)
			{
				Debug.LogError($"GDTribulationMainType3UITask level {m_curSelectLevelId} not in GDTribulationSceneItemData");
			}
			else
			{
				GDTribulationGroupLevelsUITask.StartUITask(gDTribulationSceneItemData.EntryId, gDTribulationSceneItemData.SceneItemConfig.ID, m_currIntent);
			}
		}
		else if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			GDChallengeBattleUITask.StartTask(m_curSelectLevelId);
		}
		else
		{
			if (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				return;
			}
			GDTribulationMainType3SceneItemController bossTL = m_sceneCtrl.GetItemCtrl(GDTribulationMainType3SceneItemController.boss_tl);
			m_sceneCtrl.GetItemCtrl(GDTribulationMainType3SceneItemController.boss_1);
			m_sceneCtrl.ChangeToCamera(2);
			PopMainUILayer();
			if (null != bossTL && bossTL.Data != null && bossTL.Data.ShowUnlockActiveState())
			{
				bossTL.PlayTimeLine(() =>
				{
					bossTL.Data.FreshServerToLocal();
					UpdateBossUILayer();
				});
			}
			else
			{
				bossTL.PauseTimelineAtTime(1f);
				UpdateBossUILayer();
			}
		}
	}

	private void OnSetOutButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnSetOutButtonClick");
		OnPathPointClick(m_nextLevelId);
	}

	private void OnFaBaoButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnFaBaoButtonClick");
		if (GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			GDTribulationFaBaoDevelopUITask.StartUITask(m_entryId, m_currIntent);
			Pause();
		}
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnEquipSeparatorBtnClick");
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo == null || !GDTribulationMainUtil.IsFuncOpen(m_entryId))
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataGDTribulationEntryInfo.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void On3DSceneItemClick(GDTribulationMainType3SceneItemController p1)
	{
		Debug.Log("GDTribulationMainType3UITask.On3DSceneItemClick " + ((null != p1) ? p1.ItemName : "null"));
		if (!(null != p1) || p1.Data == null)
		{
			return;
		}
		if (p1.IsBossEntry)
		{
			m_sceneCtrl.GetItemCtrl(GDTribulationMainType3SceneItemController.boss_tl);
			GDTribulationMainType3SceneItemController itemCtrl = m_sceneCtrl.GetItemCtrl(GDTribulationMainType3SceneItemController.boss_1);
			if (!(null == itemCtrl) && itemCtrl.Data != null && GDTribulationMainUtil.IsLevelUnlock(m_entryId, itemCtrl.Data.SceneItemConfig.LevelIds.get_Item(0)))
			{
				OnPathPointClick(itemCtrl.Data.SceneItemConfig.LevelIds.get_Item(0));
			}
		}
		else if (p1.Data.SceneItemConfig.LevelIds.Count > 0 && GDTribulationMainUtil.IsLevelUnlock(m_entryId, p1.Data.SceneItemConfig.LevelIds.get_Item(0)))
		{
			OnPathPointClick(p1.Data.SceneItemConfig.LevelIds.get_Item(0));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnBackButtonClick");
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag2) =>
				{
					Stop();
				});
			}
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulation);
	}

	private void OnJump2ActivityBtnClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnJump2ActivityBtnClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		OperateActivityUITask.StartTask(CurrentIntent, iLBOperationalActivityBase, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
			Stop();
		});
	}

	private void OnEventMoveToLevelAndCheckAchievement(int p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnEventMoveToLevelAndCheckAchievement");
		OnPathPointClick(p1, p2: true);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_levelFromBattleId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelFromBattle);
			uIIntentCustom.SetParam(ParamKey_LevelFromBattle, 0);
		}
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GDTribulation_MoveToLevelAndCheckAchievement, OnEventMoveToLevelAndCheckAchievement);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_DaTiQin_YuanChuangQu");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}

	private void InitBossChallengeCtrl(int p1)
	{
		if (m_bossChallengeCtrl != null)
		{
			m_bossChallengeCtrl.SetButtonClickListener("m_backButton", OnBossChallengeBackButtonClick);
			m_bossChallengeCtrl.SetButtonClickListener("m_descButton", OnBossChallengeDescButtonClick);
			m_bossChallengeCtrl.SetButtonClickListener("m_rankButton", OnBossChallengeRankButtonClick);
			m_bossChallengeCtrl.SetButtonClickListener("m_rewardButton", OnBossChallengeRewardButtonClick);
			m_bossChallengeCtrl.EventOnLeveItemClick += OnBossChallengeLevelItemClick;
			GDTribulationMainUtil.InitRedPointComponent(p1, m_bossChallengeCtrl.gameObject);
		}
		InitBossChallengeLevelList();
		m_bossChallengeCtrl.InitPanel(p1);
	}

	public void UpdateBossChallengePanel(int p1, bool p2)
	{
		if (!(m_bossChallengeCtrl == null))
		{
			m_bossChallengeCtrl.UpdatePanel(p1, m_bossChallengeLevelIdList, p2);
			UpdateBossChallengeRankInfo(p1);
		}
	}

	private void UpdateBossChallengeRankInfo(int p1)
	{
		if (!(m_bossChallengeCtrl == null) && !ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1).IsResident)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationLS, p1, (bool flag) =>
			{
				m_bossChallengeCtrl.UpdateRankInfo(p1);
			}, p4: false);
		}
	}

	private void OnBossChallengeBackButtonClick(UIControllerBase p1)
	{
		UpdateMainUILayer();
	}

	private void UpdateMainUILayer(bool p1 = false)
	{
		Debug.Log("GDTribulationMainType3UITask.UpdateMainUILayer");
		if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		}
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
			p1 = (byte)((p1 ? 1u : 0u) | 1u) != 0;
		}
		if (p1)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_entryId, m_curSelectLevelId, m_activityId, m_rankInfo);
		m_sceneCtrl.ChangeToCamera(1);
	}

	private void PopMainUILayer()
	{
		if (MainLayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(MainLayer);
		}
	}

	private void UpdateBossUILayer(bool p1 = false)
	{
		Debug.Log("GDTribulationMainType3UITask.UpdateBossUILayer");
		PopMainUILayer();
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			p1 = (byte)((p1 ? 1u : 0u) | 1u) != 0;
		}
		if (p1)
		{
			PlayUIProcess(m_bossChallengeCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		UpdateBossChallengePanel(m_entryId, p1);
	}

	private void OnBossChallengeDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnBossChallengeDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationBossBattle);
	}

	private void OnBossChallengeRankButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnBossChallengeRankButtonClick");
		GDTribulationRankUITask.StartTask(m_entryId, m_currIntent, null, (bool flag) =>
		{
		});
	}

	private void OnBossChallengeRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnBossChallengeRewardButtonClick");
		GDTribulationAchievementUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnBossChallengeLevelItemClick(int p1)
	{
		Debug.Log("GDTribulationMainType3UITask.OnBossChallengeLevelItemClick");
		GDTribulationBossChallengeLevelUITask.StartUITask(m_currIntent, m_entryId, p1, m_bossChallengeLevelIdList, p5: false);
	}

	private void InitBossChallengeLevelList()
	{
		m_bossChallengeLevelIdList.Clear();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld).LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
			{
				m_bossChallengeLevelIdList.Add(leveld);
			}
		}
	}
}
