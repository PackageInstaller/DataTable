using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistMainUITask(string p1) : UITask(typeof(BotGameAssistMainUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SelectUser,
		SelectChar
	}

	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private static string ParamKey_UserList = "UserList";

	private float m_tickCounter;

	private int m_entryId;

	private ILBOperationalActivityBase m_activityInfo;

	private BotGameAssistUserInfo m_selectUserInfo;

	private List<CharSimplestInfo> m_charList = new List<CharSimplestInfo>();

	private int m_selectUserHeroIndex;

	private List<BotGameAssistUserInfo> m_userList;

	private BotGameAssistMainUIController m_mainCtrl;

	private BotGameAssistMainSceneController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameAssistMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/KuiXingMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameAssistCharacterSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/BotGameSeries/Maps/BotGameAssistScene.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameAssistMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameAssistMainUIController"),
			m_ctrlName = "BotGameAssistMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action p2 = null)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen())
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			return;
		}
		ILBOperationalActivityBase activityInfo = BotGameAssistUIUtil.GetActivityInfo();
		if (activityInfo == null)
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BotGameAssistMainUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, activityInfo);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, p3: true, null, p2);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		BotGameAssistGetUserListNetTask botGameAssistGetUserListNetTask = new BotGameAssistGetUserListNetTask();
		botGameAssistGetUserListNetTask.EventOnStop += (Task task) =>
		{
			BotGameAssistGetUserListNetTask botGameAssistGetUserListNetTask2 = task as BotGameAssistGetUserListNetTask;
			if (botGameAssistGetUserListNetTask2.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(botGameAssistGetUserListNetTask2.Result);
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else
			{
				customIntent.SetParam(ParamKey_UserList, botGameAssistGetUserListNetTask2.UserList);
				if (p2 != null)
				{
					p2(obj: true);
				}
			}
		};
		botGameAssistGetUserListNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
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
			m_mainCtrl.SetButtonClickListener("m_preButton", null);
			m_mainCtrl.SetButtonClickListener("m_nextButton", null);
			m_mainCtrl.SetButtonClickListener("m_charDetailButton", null);
			m_mainCtrl.EventOnUserItemClick -= OnUserItemClick;
			m_mainCtrl.EventOnCharacterDrag -= OnCharacterDrag;
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.DespawnChar();
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameAssistMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_preButton", OnPreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_nextButton", OnNextButtonClick);
			m_mainCtrl.SetButtonClickListener("m_charDetailButton", OnCharDetailButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bubbleButton", OnBubbleBtnClick);
			m_mainCtrl.EventOnUserItemClick += OnUserItemClick;
			m_mainCtrl.EventOnCharacterDrag += OnCharacterDrag;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			m_sceneCtrl = unitySceneLayer.gameObject.GetOrAddComponent<BotGameAssistMainSceneController>();
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.Init(unitySceneLayer.UnitySceneRootObjs, (m_mainCtrl != null) ? m_mainCtrl.m_charPosObj : null);
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectChar);
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_userList == null)
			{
				m_userList = new List<BotGameAssistUserInfo>();
			}
			m_userList.Sort((BotGameAssistUserInfo p1, BotGameAssistUserInfo p2) => p1.Rank - p2.Rank);
			m_selectUserInfo = m_userList.GetValueSafely(0);
			m_selectUserHeroIndex = 0;
			m_entryId = ConfigDataBotGameBattleHelperSetupInfo.Setup.EntryId;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			EnablePipelineStateMask(PipeLineStateMaskType.SelectUser);
			m_tickCounter = 1f;
		}
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectUser))
		{
			return;
		}
		m_charList.Clear();
		if (m_selectUserInfo != null)
		{
			m_charList.AddRange(m_selectUserInfo.DisplayInfo.FormationPosInfos);
			m_charList.Sort((CharSimplestInfo p1, CharSimplestInfo p2) => p2.BattlePower - p1.BattlePower);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			WorldMapUtil.HideScene();
			m_mainCtrl.InitPanel(m_entryId, m_activityInfo, m_userList);
		}
		CharSimplestInfo valueSafely = m_charList.GetValueSafely(m_selectUserHeroIndex);
		m_mainCtrl.UpdatePanel(m_selectUserInfo, valueSafely, m_selectUserHeroIndex, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectChar))
		{
			m_sceneCtrl.ChangeCharacter(valueSafely);
		}
		m_sceneCtrl.UpdateSceneOverlay();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_BotGameAssistance, 0);
		ILBOperationalActivityBase activityInfo = BotGameAssistUIUtil.GetActivityInfo();
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_BotGameAssistance, 0, activityInfo?._0024eke() ?? 0);
		BotGameAssistUIUtil.UpdateRedPoint();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning)
		{
			return;
		}
		m_tickCounter -= Time.unscaledDeltaTime;
		if (m_tickCounter < 0f)
		{
			m_tickCounter = 1f;
			if (IsUIInputEnable && !Singleton<GuideManager>.Instance.isGuiding && !BotGameAssistUIUtil.IsFuncOpen())
			{
				UIManager.Instance.FindUITaskWithName(typeof(FunctionDescUITask).Name)?.Pause();
				UIManager.Instance.FindUITaskWithName(typeof(BotGameAssistCharacterInfoUITask).Name)?.Pause();
				EnableUIInput(p1: false, p2: true);
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					EnableUIInput(p1: true, p2: true);
					ReturnPrevUITask();
					Stop();
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
				return;
			}
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
	}

	private void OnCharacterDrag(Vector3 p1)
	{
		m_sceneCtrl.UpdateRaoation(p1);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask(() =>
				{
					Stop();
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
			});
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnDescButtonClick");
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityInfo._0024eke());
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
		else
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameAssistance);
		}
	}

	private void OnPreButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnPreButtonClick");
		if (m_selectUserInfo != null && m_selectUserHeroIndex > 0)
		{
			m_selectUserHeroIndex--;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			StartUpdatePipeLine();
		}
	}

	private void OnNextButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnNextButtonClick");
		if (m_selectUserInfo != null && m_selectUserHeroIndex < m_charList.Count - 1)
		{
			m_selectUserHeroIndex++;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			StartUpdatePipeLine();
		}
	}

	private void OnCharDetailButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnCharDetailButtonClick");
		CharSimplestInfo valueSafely = m_charList.GetValueSafely(m_selectUserHeroIndex);
		if (valueSafely != null)
		{
			BotGameAssistCharacterInfoUITask.StartUITask(m_entryId, m_selectUserInfo, valueSafely.CharId);
		}
	}

	private void OnBubbleBtnClick(UIControllerBase p1)
	{
		BotGameAssistLogUITask.StartTask();
	}

	private void OnUserItemClick(string p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnUserItemClick");
		BotGameAssistUserInfo botGameAssistUserInfo = m_userList.Find((BotGameAssistUserInfo botGameAssistUserInfo2) => botGameAssistUserInfo2._0024egb() == p1);
		if (botGameAssistUserInfo != null)
		{
			m_selectUserInfo = botGameAssistUserInfo;
			m_selectUserHeroIndex = 0;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectUser);
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
			m_userList = uIIntentCustom.GetClassParam<List<BotGameAssistUserInfo>>(ParamKey_UserList);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
