using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationShowUITask(string p1) : UITask(typeof(BotGameFormationShowUITask).Name)
{
	private static string ParamKey_UserSummary = "UserSummary";

	private static string ParamKey_DisplayInfo = "DisplayInfo";

	private int m_botCount;

	private UserSummary m_userSummary;

	private BotGameDisplayInfo m_displayInfo;

	private List<KeyValuePair<int, int>> m_joinModeIdList = new List<KeyValuePair<int, int>>();

	private BotGameFormationShowUIController m_mainCtrl;

	private BotGameFormationSceneController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameFormationShowUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuLineUpShowUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameFormationShowSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/Camp_LandScape_ABS/XiaZhu03.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameFormationShowUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameFormationShowUIController"),
			m_ctrlName = "BotGameFormationShowUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameFormationShowUITask StartUITask(UIIntent p1, UserSummary p2, BotGameDisplayInfo p3, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BotGameFormationShowUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_UserSummary, p2);
		uIIntentReturnable.SetParam(ParamKey_DisplayInfo, p3);
		BotGameFormationShowUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as BotGameFormationShowUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameFormationShowUITask failed.");
		}
		return obj;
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
			m_mainCtrl.SetButtonClickListener("m_botButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameFormationShowUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_botButton", OnBotButtonClick);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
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
		}
		Dictionary<string, int> myBotUserInfos = BotGameUtility.GetMyBotUserInfos();
		m_botCount = (myBotUserInfos.ContainsKey(m_userSummary.UserId) ? myBotUserInfos.get_Item(m_userSummary.UserId) : 0);
	}

	protected override void UpdateView()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		BotGameUtility.HideScene();
		m_mainCtrl.UpdatePanel(m_userSummary, m_displayInfo, m_joinModeIdList, m_botCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_sceneCtrl.UpdateCharacters(m_displayInfo.FormationPosInfos, m_displayInfo.HiddenCharIds);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameFormationShowUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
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

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameFormationShowUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameShowFormation);
	}

	private void OnBotButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameFormationShowUITask.OnDescButtonClick");
		BotGameBotUITask.StartUITask(m_userSummary);
	}

	private void OnBotNetAck(int p1)
	{
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_userSummary = uIIntentCustom.GetClassParam<UserSummary>(ParamKey_UserSummary);
			m_displayInfo = uIIntentCustom.GetClassParam<BotGameDisplayInfo>(ParamKey_DisplayInfo);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnBotGameBotAck += OnBotNetAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnBotGameBotAck -= OnBotNetAck;
	}
}
