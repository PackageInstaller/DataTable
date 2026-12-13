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

public class BotGameRecordFormationUITask(string _1) : UITask("BotGameRecordFormationUITask")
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

	public static void StartUITask(UIIntent _1, UserSummary _1, Action<bool> _1 = null, Action<bool> _1 = null, Action _1 = null, UIMode _1 = UIMode.Normal, BotGameChampionRedisInfo _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "BotGameRecordFormationUITask");
		uIIntentReturnable.SetParam(ParamKey_UserSummary, _1);
		uIIntentReturnable.SetParam(ParamKey_ChampionRedisInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_Mode, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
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
				_1(obj: false);
				return;
			}
			UserSummary userSummary = new UserSummary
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
			BotGameDisplayInfo botGameDisplayInfo = new BotGameDisplayInfo
			{
				JoinModeInfos = dictionary,
				FormationPosInfos = classParam.FormationPosInfos
			};
			customIntent.SetParam(ParamKey_UserSummary, userSummary);
			customIntent.SetParam(ParamKey_DisplayInfo, botGameDisplayInfo);
			customIntent.SetParam(ParamKey_BattleResultContext, BotGameBattleResultContext.Create(classParam.EntryId, userSummary, classParam.FormationPosInfos, classParam.BattleDisplayInfo, null));
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameTotalScore, classParam.EntryId, (bool obj) =>
			{
				_1?.Invoke(obj);
			});
			return;
		}
		UserSummary userSummary2 = customIntent.GetClassParam<UserSummary>(ParamKey_UserSummary);
		BotGameGetPlayerInfoNetTask getPlayerInfoNetTask = new BotGameGetPlayerInfoNetTask(new List<string> { userSummary2.UserId });
		getPlayerInfoNetTask.EventOnStop += (Task task) =>
		{
			if (task is BotGameGetPlayerInfoNetTask { IsNetworkError: false, Result: 0 })
			{
				BotGameDisplayInfo displayInfo = getPlayerInfoNetTask.DisplayInfos.GetValueSafely(0);
				ulong value = 0uL;
				getPlayerInfoNetTask.UserReportIds.TryGetValue(userSummary2.UserId, out value);
				customIntent.SetParam(ParamKey_DisplayInfo, displayInfo);
				customIntent.SetParam(ParamKey_RecordId, value);
				CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameTotalScore, GameStaticVar.gamePlayer._0024tfD(), (bool flag) =>
				{
					if (_1 != null)
					{
						_1(flag && displayInfo != null);
					}
				});
			}
			else if (_1 != null)
			{
				_1(obj: false);
			}
		};
		getPlayerInfoNetTask.Start();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "CampConfig");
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
			int num = GameStaticVar.gamePlayer._0024tfD();
			if (m_uiMode == UIMode.History && CurrentIntent is UIIntentCustom uIIntentCustom)
			{
				BotGameChampionRedisInfo classParam = uIIntentCustom.GetClassParam<BotGameChampionRedisInfo>(ParamKey_ChampionRedisInfo);
				if (classParam != null)
				{
					num = classParam.EntryId;
				}
			}
			string text = RankingListHelper._0024vkb(RankingListType.RankingListType_BotGameTotalScore, num);
			RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
			m_rankInfo = rankingListInfo?.PlayerList.Find((RankingListPlayerInfo rankingListPlayerInfo) => rankingListPlayerInfo.UserSummary.UserId == m_userSummary.UserId);
			m_rank = ((m_rankInfo != null) ? rankingListInfo.PlayerList.IndexOf(m_rankInfo) : (-1));
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
			m_seasonStage = botGameGSEntryInfo._0024Rfb(GameStaticVar.playerContext.GetCurrServerTime());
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
			ShowDataPage(_1: false, flag2);
		}
		else
		{
			ShowHonourPage(flag2);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameRecordFormationUITask.OnBackButtonClick");
		UIProcess uIProcess = (m_isDataPage ? m_dataCtrl.CreateUIProcess(_1: false) : m_mainCtrl.GetShowOrCloseUIProcess(_1: false));
		PlayUIProcess(uIProcess, _1: true, delegate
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

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameRecordFormationUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameRecordFormation);
	}

	private void OnDataButtonClick(UIControllerBase _1)
	{
		ShowDataPage(false, true);
	}

	private void OnHonourButtonClick(UIControllerBase _1)
	{
		ShowHonourPage(_1: false);
	}

	private void OnDetailButtonClick(UIControllerBase _1)
	{
		BotGameDetailDataUITask.StartTask(m_battleResultContext);
	}

	private void OnRecordViewButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameRecordFormationUITask.OnRecordViewButtonClick");
		if (m_seasonStage < BotGameSeasonStage.RewardStage)
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BotGameRecordLockTip), () =>
			{
			});
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
		{
			new BotGameBattleRecordReqNetTask(m_reportId).Send((BotGameBattleRecordReqNetTask botGameBattleRecordReqNetTask) =>
			{
				if (botGameBattleRecordReqNetTask.Result == 0)
				{
					BotGameUtility.PlayBackReport(botGameBattleRecordReqNetTask.Record, false);
					BattleStaticVar.PreIntent = CurrentIntent;
				}
			});
		}, null);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_userSummary = uIIntentCustom.GetClassParam<UserSummary>(ParamKey_UserSummary);
			m_displayInfo = uIIntentCustom.GetClassParam<BotGameDisplayInfo>(ParamKey_DisplayInfo);
			m_reportId = uIIntentCustom.GetStructParam<ulong>(ParamKey_RecordId);
			m_uiMode = uIIntentCustom.GetStructParam<UIMode>(ParamKey_Mode);
			m_battleResultContext = uIIntentCustom.GetClassParam<BotGameBattleResultContext>(ParamKey_BattleResultContext);
		}
	}

	private void ShowDataPage(bool _1, bool _1)
	{
		if (m_battleResultContext != null && m_battleResultContext.IsValid && !(m_dataCtrl == null))
		{
			SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 2) ? m_layerArray[1] : null);
			if (sceneLayerBase != null && sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
			m_isDataPage = true;
			m_mainCtrl.SetActiveSafely(_1: false);
			m_dataCtrl.SetPageVisible(_1: true);
			m_dataCtrl.UpdateView(m_battleResultContext, m_sceneCtrl, _1: true, _1, _1, () =>
			{
				PlayUIProcess(m_dataCtrl.CreateUIProcess(_1: true));
			});
		}
	}

	private void ShowHonourPage(bool _1)
	{
		m_isDataPage = false;
		if (m_dataCtrl != null)
		{
			m_dataCtrl.SetPageVisible(_1: false);
		}
		m_mainCtrl.SetActiveSafely(_1: true);
		m_sceneCtrl.UpdateCharacters(m_displayInfo.FormationPosInfos);
		if (_1)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		else
		{
			m_mainCtrl.m_mainStateCtrl.SetToUIStateExtra("Show", true);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
