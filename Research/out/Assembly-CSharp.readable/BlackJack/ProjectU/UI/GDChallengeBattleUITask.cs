using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDChallengeBattleUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDChallengeBattleUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiChallengeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDChallengeBattleUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDChallengeBattleUICtrl"),
			m_ctrlName = "GDChallengeBattleUICtrl"
		}
	};

	private GDChallengeBattleUICtrl m_mainCtrl;

	private ConfigDataGDTribulationLevelInfo m_levelInfo;

	private ConfigDataBattleSceneInfo m_battleSceneInfo;

	private static string m_levelIdParam = "p0";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDChallengeBattleUITask StartTask(int p1, Action<bool> p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GDChallengeBattleUITask).Name);
		uIIntentCustom.SetParam(m_levelIdParam, p1);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: false, p3: false, null, p2) as GDChallengeBattleUITask;
	}

	public GDChallengeBattleUITask(string p1)
		: base(typeof(GDChallengeBattleUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GDChallengeBattleUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_goToButton", OnGoToClick);
			m_mainCtrl.SetButtonClickListener("m_achieveButton", OnAchieveClick);
			m_mainCtrl.ActionOnReset = OnRecordResetClick;
			m_mainCtrl.ActionOnTeamClick = OnTeamClick;
			m_mainCtrl.ActionOnTreasureclick = OnRewardClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnReset = null;
			m_mainCtrl.ActionOnTeamClick = null;
			m_mainCtrl.ActionOnTreasureclick = null;
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnTick();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_levelInfo.ChallengeBattleInfo, m_battleSceneInfo);
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		int structParam = p1.GetStructParam<int>(m_levelIdParam);
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(structParam);
		GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024Ayd(m_levelInfo.EntryId, structParam);
		int index = ((gDTribulationLevelInfo != null) ? ((gDTribulationLevelInfo.BattleRecordInfos.Count < m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.Count) ? gDTribulationLevelInfo.BattleRecordInfos.Count : (m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.Count - 1)) : 0);
		GDChallengeLevelInfo gDChallengeLevelInfo = m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(index);
		m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId);
		p1.RemoveParam(m_levelIdParam);
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				Singleton<EventManager>.Instance._0024cOb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
			}
		});
	}

	private void OnEventCheckAchievement()
	{
		if (State == TaskState.Running)
		{
			OnAchieveClick(m_mainCtrl);
		}
	}

	private void OnAchieveClick(UIControllerBase p1)
	{
		GDChallengeLevelInfo gDChallengeLevelInfo = m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(0);
		AchievementUITask.Show(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId), p2: true, BattleType.BattleType_GDTribulation);
	}

	private void OnGoToClick(UIControllerBase p1)
	{
		List<GDTribulationBattleRecordInfo> list = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_levelInfo.ID)?.BattleRecordInfos;
		if (list != null && list.Count >= m_levelInfo.ChallengeBattleInfo.BattleRecordNum)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDBattleTip0));
			return;
		}
		_ = GameStaticVar.gamePlayer;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_levelInfo.EntryId);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		List<int> passedDiffs = ((list != null) ? list.Select((GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo) => gDTribulationBattleRecordInfo.Difficulty).ToList() : null) ?? new List<int>();
		GDChallengeLevelInfo currentBattleSceneInfo = m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.First((GDChallengeLevelInfo gDChallengeLevelInfo) => !passedDiffs.Contains(gDChallengeLevelInfo.Diff));
		new GDBattleStartNetTask(configDataGDTribulationEntryInfo.ID, m_levelInfo.ID, currentBattleSceneInfo.Diff).Send((GDBattleStartNetTask gDBattleStartNetTask) =>
		{
			if (gDBattleStartNetTask != null && gDBattleStartNetTask.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_levelInfo.ChallengeBattleInfo.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, currentBattleSceneInfo.BattleSceneId, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(m_levelInfo.EntryId);
			}
		});
	}

	private void OnRewardClick(LimitTreasureInfo p1, GDChallengeRewardState p2)
	{
		switch (p2)
		{
		case GDChallengeRewardState.Got:
			break;
		default:
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropID, out var p4);
			bool p5 = p2 == GDChallengeRewardState.Expired;
			PreviewRewardUITask.StartUITask(null, p4, p5);
			break;
		}
		case GDChallengeRewardState.CanGet:
		{
			_ = GameStaticVar.gamePlayer;
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_levelInfo.EntryId);
			if (configDataGDTribulationEntryInfo == null)
			{
				break;
			}
			GDLimitTreasureGetNetTask net = new GDLimitTreasureGetNetTask(configDataGDTribulationEntryInfo.ID, m_levelInfo.ID, p1.TId);
			Action<GDLimitTreasureGetNetTask> p3 = (GDLimitTreasureGetNetTask gDLimitTreasureGetNetTask) =>
			{
				if (gDLimitTreasureGetNetTask != null && gDLimitTreasureGetNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(net.Reward);
					if (m_mainCtrl != null && m_levelInfo != null)
					{
						m_mainCtrl.UpdateRewardInfo(m_levelInfo.ChallengeBattleInfo);
					}
				}
			};
			net.Send(p3);
			break;
		}
		}
	}

	private void OnRecordResetClick(int p1)
	{
		_ = GameStaticVar.gamePlayer;
		ConfigDataGDTribulationEntryInfo config = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_levelInfo.EntryId);
		if (config == null)
		{
			return;
		}
		Action p2 = () =>
		{
			int p3 = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_levelInfo.ID).BattleRecordInfos.FindIndex((GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo) => gDTribulationBattleRecordInfo.Difficulty == p1);
			GDBattleRecordResetNetTask gDBattleRecordResetNetTask = new GDBattleRecordResetNetTask(config.ID, m_levelInfo.ID, p3);
			Action<GDBattleRecordResetNetTask> p4 = (GDBattleRecordResetNetTask gDBattleRecordResetNetTask2) =>
			{
				if (gDBattleRecordResetNetTask2 != null && gDBattleRecordResetNetTask2.Result == 0 && m_mainCtrl != null && m_levelInfo != null)
				{
					m_mainCtrl.UpdateTeamInfo(m_levelInfo.ChallengeBattleInfo);
				}
			};
			gDBattleRecordResetNetTask.Send(p4);
		};
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTBattleRecordResetTip), p2, null);
	}

	private void OnTeamClick()
	{
	}
}
