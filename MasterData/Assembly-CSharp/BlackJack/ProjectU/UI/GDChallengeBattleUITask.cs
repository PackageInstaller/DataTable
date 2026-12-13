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

	public static GDChallengeBattleUITask StartTask(int _1, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GDChallengeBattleUITask).Name);
		uIIntentCustom.SetParam(m_levelIdParam, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1) as GDChallengeBattleUITask;
	}

	public GDChallengeBattleUITask(string _1)
		: base(typeof(GDChallengeBattleUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_levelInfo.ChallengeBattleInfo, m_battleSceneInfo);
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		int structParam = _1.GetStructParam<int>(m_levelIdParam);
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(structParam);
		GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024Usd(m_levelInfo.EntryId, structParam);
		int index = ((gDTribulationLevelInfo != null) ? ((gDTribulationLevelInfo.BattleRecordInfos.Count < m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.Count) ? gDTribulationLevelInfo.BattleRecordInfos.Count : (m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.Count - 1)) : 0);
		GDChallengeLevelInfo gDChallengeLevelInfo = m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(index);
		m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId);
		_1.RemoveParam(m_levelIdParam);
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				Singleton<EventManager>.Instance._0024SNb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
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

	private void OnAchieveClick(UIControllerBase _1)
	{
		GDChallengeLevelInfo gDChallengeLevelInfo = m_levelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(0);
		AchievementUITask.Show(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId), _1: true, BattleType.BattleType_GDTribulation);
	}

	private void OnGoToClick(UIControllerBase _1)
	{
		List<GDTribulationBattleRecordInfo> list = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_levelInfo.ID)?.BattleRecordInfos;
		if (list != null && list.Count >= m_levelInfo.ChallengeBattleInfo.BattleRecordNum)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GDBattleTip0));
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

	private void OnRewardClick(LimitTreasureInfo _1, GDChallengeRewardState _1)
	{
		switch (_1)
		{
		case GDChallengeRewardState.Got:
			break;
		default:
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropID, out var _2);
			bool flag = _1 == GDChallengeRewardState.Expired;
			PreviewRewardUITask.StartUITask(null, _2, flag);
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
			GDLimitTreasureGetNetTask net = new GDLimitTreasureGetNetTask(configDataGDTribulationEntryInfo.ID, m_levelInfo.ID, _1.TId);
			Action<GDLimitTreasureGetNetTask> action = (GDLimitTreasureGetNetTask gDLimitTreasureGetNetTask) =>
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
			net.Send(action);
			break;
		}
		}
	}

	private void OnRecordResetClick(int _1)
	{
		_ = GameStaticVar.gamePlayer;
		ConfigDataGDTribulationEntryInfo config = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_levelInfo.EntryId);
		if (config == null)
		{
			return;
		}
		Action action = () =>
		{
			int num = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_levelInfo.ID).BattleRecordInfos.FindIndex((GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo) => gDTribulationBattleRecordInfo.Difficulty == _1);
			GDBattleRecordResetNetTask gDBattleRecordResetNetTask = new GDBattleRecordResetNetTask(config.ID, m_levelInfo.ID, num);
			Action<GDBattleRecordResetNetTask> action2 = (GDBattleRecordResetNetTask gDBattleRecordResetNetTask2) =>
			{
				if (gDBattleRecordResetNetTask2 != null && gDBattleRecordResetNetTask2.Result == 0 && m_mainCtrl != null && m_levelInfo != null)
				{
					m_mainCtrl.UpdateTeamInfo(m_levelInfo.ChallengeBattleInfo);
				}
			};
			gDBattleRecordResetNetTask.Send(action2);
		};
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GDTBattleRecordResetTip), action, null);
	}

	private void OnTeamClick()
	{
	}
}
