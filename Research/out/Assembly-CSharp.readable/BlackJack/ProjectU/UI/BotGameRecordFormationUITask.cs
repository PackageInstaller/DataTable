using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameRecordFormationUITask(string p1) : UITask("BotGameRecordFormationUITask")
{
	public enum UIMode
	{
		Normal,
		History
	}

	private static string ParamKey_UserSummary = "0";

	private static string ParamKey_DisplayInfo = "1";

	private static string ParamKey_ChampionRedisInfo = "2";

	private static string ParamKey_RecordId = "3";

	private static string ParamKey_Mode = "4";

	private static string ParamKey_BattleResultContext = "5";

	private int m_botCount;

	private int m_rank;

	private ulong m_reportId;

	private RankingListPlayerInfo m_rankInfo;

	private UserSummary m_userSummary;

	private BotGameDisplayInfo m_displayInfo;

	private List<KeyValuePair<int, int>> m_joinModeIdList = new List<KeyValuePair<int, int>>();

	private BotGameSeasonStage m_seasonStage;

	private UIMode m_uiMode;

	private BotGameBattleResultContext m_battleResultContext;

	private bool m_isDataPage;

	private BotGameRecordFormationUIController m_mainCtrl;

	private BotGameTeamShowUICtrl m_dataCtrl;

	private BotGameFormationSceneController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "BotGameRecordFormationUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuRecordShowUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameRecordFormationDataUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuTeamShowUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameRecordFormationSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/Camp_LandScape_ABS/XiaZhu03.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameRecordFormationUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameRecordFormationUIController"),
			m_ctrlName = "BotGameRecordFormationUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameRecordFormationDataUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameTeamShowUICtrl"),
			m_ctrlName = "BotGameTeamShowUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, UserSummary p2, Action<bool> p3 = null, Action<bool> p4 = null, Action p5 = null, UIMode p6 = UIMode.Normal, BotGameChampionRedisInfo p7 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "BotGameRecordFormationUITask");
		uIIntentReturnable.SetParam(ParamKey_UserSummary, p2);
		uIIntentReturnable.SetParam(ParamKey_ChampionRedisInfo, p7);
		uIIntentReturnable.SetParam(ParamKey_Mode, p6);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4, p5);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		if (customIntent.GetStructParam<UIMode>(ParamKey_Mode) == UIMode.History)
		{
			BotGameChampionRedisInfo classParam = customIntent.GetClassParam<BotGameChampionRedisInfo>(ParamKey_ChampionRedisInfo);
			if (classParam == null)
			{
				Debug.LogError("BotGameRecordFormationUITask No BotGameChampionRedisInfo data");
				p2(obj: false);
				return;
			}
			UserSummary p3 = new UserSummary
			{
				UserId = classParam.UserId,
				Name = classParam.Name,
				HeadIcon = classParam.HeadIcon,
				EquipTitleId = classParam.EquipTitleId,
				Level = classParam.Level
			};
			Dictionary<int, BotGameJoinModeInfo> dictionary = new Dictionary<int, BotGameJoinModeInfo>();
			foreach (BotGameJoinModeInfo joinModeInfo in classParam.JoinModeInfos)
			{
				dictionary.set_Item(joinModeInfo.Id, joinModeInfo);
			}
			BotGameDisplayInfo p4 = new BotGameDisplayInfo
			{
				JoinModeInfos = dictionary,
				FormationPosInfos = classParam.FormationPosInfos
			};
			customIntent.SetParam(ParamKey_UserSummary, p3);
			customIntent.SetParam(ParamKey_DisplayInfo, p4);
			customIntent.SetParam(ParamKey_BattleResultContext, BotGameBattleResultContext.Create(classParam.EntryId, p3, classParam.FormationPosInfos, classParam.BattleDisplayInfo, null));
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameTotalScore, classParam.EntryId, (bool obj) =>
			{
				p2?.Invoke(obj);
			});
			return;
		}
		UserSummary userSummary = customIntent.GetClassParam<UserSummary>(ParamKey_UserSummary);
		BotGameGetPlayerInfoNetTask getPlayerInfoNetTask = new BotGameGetPlayerInfoNetTask(new List<string> { userSummary.UserId });
		getPlayerInfoNetTask.EventOnStop += (Task task) =>
		{
			if (task is BotGameGetPlayerInfoNetTask { IsNetworkError: false, Result: 0 })
			{
				BotGameDisplayInfo displayInfo = getPlayerInfoNetTask.DisplayInfos.GetValueSafely(0);
				ulong value = 0uL;
				getPlayerInfoNetTask.UserReportIds.TryGetValue(userSummary.UserId, out value);
				customIntent.SetParam(ParamKey_DisplayInfo, displayInfo);
				customIntent.SetParam(ParamKey_RecordId, value);
				CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameTotalScore, GameStaticVar.gamePlayer._0024TlD(), (bool flag) =>
				{
					if (p2 != null)
					{
						p2(flag && displayInfo != null);
					}
				});
			}
			else if (p2 != null)
			{
				p2(obj: false);
			}
		};
		getPlayerInfoNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_recordViewButton", null);
			m_mainCtrl.SetButtonClickListener("m_dataButton", null);
		}
		if (m_dataCtrl != null)
		{
			m_dataCtrl.SetButtonClickListener("m_backButton", null);
			m_dataCtrl.SetButtonClickListener("m_detailButton", null);
			m_dataCtrl.SetButtonClickListener("m_honourButton", null);
			m_dataCtrl.StopEntrance();
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameRecordFormationUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_dataCtrl = m_uiCtrlArray[1] as BotGameTeamShowUICtrl;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_recordViewButton", OnRecordViewButtonClick);
			m_mainCtrl.SetButtonClickListener("m_dataButton", OnDataButtonClick);
		}
		if (m_dataCtrl != null)
		{
			m_dataCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_dataCtrl.SetButtonClickListener("m_detailButton", OnDetailButtonClick);
			m_dataCtrl.SetButtonClickListener("m_honourButton", OnHonourButtonClick);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[2] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject p1) => p1.name == "CampConfig");
			if (!(gameObject == null))
			{
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<BotGameFormationSceneController>(gameObject);
				m_sceneCtrl.InitPanel(unitySceneLayer.UnitySceneRootObjs);
			}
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
			m_joinModeIdList.Clear();
			foreach (int botGameDisPlayJoinModeSortId in BotGameUtility.GetBotGameDisPlayJoinModeSortIdList(m_displayInfo))
			{
				foreach (int botGameJoinModeInfoRankKey in BotGameUtility.GetBotGameJoinModeInfoRankKeyList(m_displayInfo.JoinModeInfos.get_Item(botGameDisPlayJoinModeSortId)))
				{
					m_joinModeIdList.Add(new KeyValuePair<int, int>(botGameDisPlayJoinModeSortId, botGameJoinModeInfoRankKey));
				}
			}
			int p = GameStaticVar.gamePlayer._0024TlD();
			if (m_uiMode == UIMode.History && CurrentIntent is UIIntentCustom uIIntentCustom)
			{
				BotGameChampionRedisInfo classParam = uIIntentCustom.GetClassParam<BotGameChampionRedisInfo>(ParamKey_ChampionRedisInfo);
				if (classParam != null)
				{
					p = classParam.EntryId;
				}
			}
			string p2 = RankingListHelper._0024Elb(RankingListType.RankingListType_BotGameTotalScore, p);
			RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p2);
			m_rankInfo = rankingListInfo?.PlayerList.Find((RankingListPlayerInfo rankingListPlayerInfo) => rankingListPlayerInfo.UserSummary.UserId == m_userSummary.UserId);
			m_rank = ((m_rankInfo != null) ? rankingListInfo.PlayerList.IndexOf(m_rankInfo) : (-1));
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
			m_seasonStage = botGameGSEntryInfo._0024zFb(GameStaticVar.playerContext.GetCurrServerTime());
		}
		Dictionary<string, int> myBotUserInfos = BotGameUtility.GetMyBotUserInfos();
		m_botCount = (myBotUserInfos.ContainsKey(m_userSummary.UserId) ? myBotUserInfos.get_Item(m_userSummary.UserId) : 0);
	}

	protected override void UpdateView()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		BotGameUtility.HideScene();
		bool flag = m_battleResultContext != null && m_battleResultContext.IsValid;
		m_mainCtrl.UpdatePanel(m_rank, m_userSummary, m_displayInfo, m_rankInfo, m_joinModeIdList, m_botCount, m_seasonStage, m_uiMode, flag);
		bool flag2 = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			ShowDataPage(p1: false, flag2);
		}
		else
		{
			ShowHonourPage(flag2);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameRecordFormationUITask.OnBackButtonClick");
		UIProcess p2 = (m_isDataPage ? m_dataCtrl.CreateUIProcess(p1: false) : m_mainCtrl.GetShowOrCloseUIProcess(p1: false));
		PlayUIProcess(p2, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				BotGameUtility.ShowScene();
				Stop();
				ReturnPrevUITask(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
			});
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameRecordFormationUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameRecordFormation);
	}

	private void OnDataButtonClick(UIControllerBase p1)
	{
		ShowDataPage(p1: false, p2: true);
	}

	private void OnHonourButtonClick(UIControllerBase p1)
	{
		ShowHonourPage(p1: false);
	}

	private void OnDetailButtonClick(UIControllerBase p1)
	{
		BotGameDetailDataUITask.StartTask(m_battleResultContext);
	}

	private void OnRecordViewButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameRecordFormationUITask.OnRecordViewButtonClick");
		if (m_seasonStage < BotGameSeasonStage.RewardStage)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_BotGameRecordLockTip), () =>
			{
			});
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
		{
			new BotGameBattleRecordReqNetTask(m_reportId).Send((BotGameBattleRecordReqNetTask botGameBattleRecordReqNetTask) =>
			{
				if (botGameBattleRecordReqNetTask.Result == 0)
				{
					BotGameUtility.PlayBackReport(botGameBattleRecordReqNetTask.Record, p2: false);
					BattleStaticVar.PreIntent = CurrentIntent;
				}
			});
		}, null);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_userSummary = uIIntentCustom.GetClassParam<UserSummary>(ParamKey_UserSummary);
			m_displayInfo = uIIntentCustom.GetClassParam<BotGameDisplayInfo>(ParamKey_DisplayInfo);
			m_reportId = uIIntentCustom.GetStructParam<ulong>(ParamKey_RecordId);
			m_uiMode = uIIntentCustom.GetStructParam<UIMode>(ParamKey_Mode);
			m_battleResultContext = uIIntentCustom.GetClassParam<BotGameBattleResultContext>(ParamKey_BattleResultContext);
		}
	}

	private void ShowDataPage(bool p1, bool p2)
	{
		if (m_battleResultContext != null && m_battleResultContext.IsValid && !(m_dataCtrl == null))
		{
			SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 2) ? m_layerArray[1] : null);
			if (sceneLayerBase != null && sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
			m_isDataPage = true;
			m_mainCtrl.SetActiveSafely(p2: false);
			m_dataCtrl.SetPageVisible(p1: true);
			m_dataCtrl.UpdateView(m_battleResultContext, m_sceneCtrl, p3: true, p1, p2, () =>
			{
				PlayUIProcess(m_dataCtrl.CreateUIProcess(p1: true));
			});
		}
	}

	private void ShowHonourPage(bool p1)
	{
		m_isDataPage = false;
		if (m_dataCtrl != null)
		{
			m_dataCtrl.SetPageVisible(p1: false);
		}
		m_mainCtrl.SetActiveSafely(p2: true);
		m_sceneCtrl.UpdateCharacters(m_displayInfo.FormationPosInfos);
		if (p1)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		else
		{
			m_mainCtrl.m_mainStateCtrl.SetToUIStateExtra("Show", p2: true);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
