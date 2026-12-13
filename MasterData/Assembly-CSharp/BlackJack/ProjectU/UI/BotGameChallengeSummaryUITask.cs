using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameChallengeSummaryUITask(string _1) : UITask(typeof(BotGameChallengeSummaryUITask).Name)
{
	private Action<BotGameCompeteInfo> ActionOnUpdateCompeteInfo;

	private BotGameCompeteInfo m_competeInfo;

	private float m_timeTicker;

	private const int m_formationMaxCount = 8;

	public Dictionary<int, int> m_formationPosDic = new Dictionary<int, int>();

	private BotGameChallengeSummaryUIController m_challengeSummaryCtrl;

	private BotGameFormationSceneController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameChallengeLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuChallengeSummaryUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameChallengeFormationSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/Camp_LandScape_ABS/XiaZhu03.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameChallengeLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameChallengeSummaryUIController"),
			m_ctrlName = "BotGameChallengeSummaryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("botgamechallentgesummary", "下注玩法挑战总结", new string[] { })]
	public static BotGameChallengeSummaryUITask StartUITask(UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "BotGameChallengeSummaryUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as BotGameChallengeSummaryUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_formationPosDic.Clear();
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
		for (int i = 0; i < 8; i++)
		{
			m_formationPosDic.set_Item(i, (botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Count > i) ? botGameGSEntryInfo.DisplayInfo.FormationPosInfos.get_Item(i).CharId : 0);
		}
		UserSummary showUserSummaryInfo = GameStaticVar.gamePlayer._0024gyD();
		new BotGameRankQueryNetTask(botGameGSEntryInfo.EntryId, new List<string> { showUserSummaryInfo.UserId }).Send((BotGameRankQueryNetTask botGameRankQueryNetTask) =>
		{
			new BotGameGetCompeteUserNetTask().Send((BotGameGetCompeteUserNetTask botGameGetCompeteUserNetTask) =>
			{
				if (botGameGetCompeteUserNetTask.Result == 0)
				{
					m_competeInfo = botGameGetCompeteUserNetTask.CompeteUserInfo;
					if (botGameRankQueryNetTask.Result == 0 && botGameRankQueryNetTask != null && botGameRankQueryNetTask.UserRanks.ContainsKey(showUserSummaryInfo.UserId))
					{
						m_competeInfo.UserScores.set_Item(showUserSummaryInfo.UserId, botGameRankQueryNetTask.UserScores.get_Item(showUserSummaryInfo.UserId));
						m_competeInfo.UserRanks.set_Item(showUserSummaryInfo.UserId, botGameRankQueryNetTask.UserRanks.get_Item(showUserSummaryInfo.UserId));
					}
					ActionOnUpdateCompeteInfo?.Invoke(m_competeInfo);
				}
			});
		});
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		BotGameUtility.HideScene();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_challengeSummaryCtrl = m_uiCtrlArray[0] as BotGameChallengeSummaryUIController;
		if (m_challengeSummaryCtrl != null)
		{
			m_challengeSummaryCtrl.ActionOnCloseUI = OnCloseBtnClick;
			m_challengeSummaryCtrl.ActionOnRecorderBtnClick = OnRecorderBtnClick;
			m_challengeSummaryCtrl.ActionOnRankItemClick = OnRankItemClick;
			m_challengeSummaryCtrl.ActionOnReBattleClick = OnReBattleBtnClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "CampConfig");
		if (!(gameObject == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<BotGameFormationSceneController>(gameObject);
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.InitPanel(unitySceneLayer.UnitySceneRootObjs);
			}
		}
	}

	protected override void UpdateView()
	{
		m_sceneCtrl.UpdateCharacters(m_formationPosDic);
		m_challengeSummaryCtrl.ShowUI(m_competeInfo, m_formationPosDic.Values.ToList());
		if (m_competeInfo == null)
		{
			ActionOnUpdateCompeteInfo = (BotGameCompeteInfo botGameCompeteInfo) =>
			{
				m_challengeSummaryCtrl.FillInfo(botGameCompeteInfo, m_formationPosDic.Values.ToList());
			};
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseBtnClick()
	{
		m_challengeSummaryCtrl.CloseUI(() =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				BotGameUtility.ShowScene();
				ReturnPrevUITask(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					Stop();
				});
			});
		});
	}

	private void OnRecorderBtnClick(string _1)
	{
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
		{
			GetReportId(_1, (ulong num) =>
			{
				new BotGameBattleRecordReqNetTask(num).Send((BotGameBattleRecordReqNetTask botGameBattleRecordReqNetTask) =>
				{
					if (botGameBattleRecordReqNetTask.Result == 0)
					{
						BotGameUtility.PlayBackReport(botGameBattleRecordReqNetTask.Record, false);
						BattleStaticVar.PreIntent = CurrentIntent;
					}
				});
			});
		}, null);
	}

	private void GetReportId(string _1, Action<ulong> _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
		if (_1 == GameStaticVar.gamePlayer._0024ojD())
		{
			_1?.Invoke(botGameGSEntryInfo.HisReportId);
			return;
		}
		List<string> list = new List<string>();
		list.Add(_1);
		new BotGameGetPlayerInfoNetTask(list).Send((BotGameGetPlayerInfoNetTask botGameGetPlayerInfoNetTask) =>
		{
			if (botGameGetPlayerInfoNetTask.Result == 0 && botGameGetPlayerInfoNetTask.UserReportIds.TryGetValue(_1, out var value))
			{
				_1?.Invoke(value);
			}
		});
	}

	private void OnRankItemClick(UserSummary _1)
	{
		BotGameRecordFormationUITask.StartUITask(CurrentIntent, _1, (bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	private void OnReBattleBtnClick()
	{
		MessageBox.Show(StringTableId.StringTableId_BotGameReBattleTip1, () =>
		{
			new BotGameReBattleStartNetTask().Send((BotGameReBattleStartNetTask botGameReBattleStartNetTask) =>
			{
				if (botGameReBattleStartNetTask.Result == 0)
				{
					int num = GameStaticVar.gamePlayer._0024RkD();
					ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(num);
					Singleton<BattleManager>.Instance.StartBattle(configDataBotGameEntryInfo.RewardBattleSceneId);
					BattleStaticVar.PreIntent = CurrentIntent;
				}
			});
		}, null);
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_timeTicker -= Time.unscaledDeltaTime;
		if (m_challengeSummaryCtrl != null && m_challengeSummaryCtrl.gameObject.activeInHierarchy && m_timeTicker < 0.0001f)
		{
			m_challengeSummaryCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
	}
}
