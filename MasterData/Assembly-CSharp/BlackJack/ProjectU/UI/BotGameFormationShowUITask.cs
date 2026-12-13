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

public class BotGameFormationShowUITask(string _1) : UITask(typeof(BotGameFormationShowUITask).Name)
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

	public static BotGameFormationShowUITask StartUITask(UIIntent _1, UserSummary _1, BotGameDisplayInfo _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameFormationShowUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_UserSummary, _1);
		uIIntentReturnable.SetParam(ParamKey_DisplayInfo, _1);
		BotGameFormationShowUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as BotGameFormationShowUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameFormationShowUITask failed.");
		}
		return obj;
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
			m_sceneCtrl.UpdateCharacters(m_displayInfo.FormationPosInfos);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameFormationShowUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameFormationShowUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameShowFormation);
	}

	private void OnBotButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameFormationShowUITask.OnDescButtonClick");
		BotGameBotUITask.StartUITask(m_userSummary);
	}

	private void OnBotNetAck(int _1)
	{
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
