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

public class BotGameAssistMainUITask(string _1) : UITask(typeof(BotGameAssistMainUITask).Name)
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

	public static void StartUITask(UIIntent _1, Action _1 = null)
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
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameAssistMainUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, activityInfo);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, _1: true, null, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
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
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				customIntent.SetParam(ParamKey_UserList, botGameAssistGetUserListNetTask2.UserList);
				if (_1 != null)
				{
					_1(obj: true);
				}
			}
		};
		botGameAssistGetUserListNetTask.Start();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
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
			m_userList.Sort((BotGameAssistUserInfo botGameAssistUserInfo, BotGameAssistUserInfo botGameAssistUserInfo2) => botGameAssistUserInfo.Rank - botGameAssistUserInfo2.Rank);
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
			m_charList.Sort((CharSimplestInfo charSimplestInfo2, CharSimplestInfo charSimplestInfo) => charSimplestInfo.BattlePower - charSimplestInfo2.BattlePower);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_BotGameAssistance, 0);
		ILBOperationalActivityBase activityInfo = BotGameAssistUIUtil.GetActivityInfo();
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BotGameAssistance, 0, activityInfo?._0024pIe() ?? 0);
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
				EnableUIInput(false, true);
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					EnableUIInput(true, true);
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

	private void OnCharacterDrag(Vector3 _1)
	{
		m_sceneCtrl.UpdateRaoation(_1);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnDescButtonClick");
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityInfo._0024pIe());
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
		else
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameAssistance);
		}
	}

	private void OnPreButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnPreButtonClick");
		if (m_selectUserInfo != null && m_selectUserHeroIndex > 0)
		{
			m_selectUserHeroIndex--;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			StartUpdatePipeLine();
		}
	}

	private void OnNextButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnNextButtonClick");
		if (m_selectUserInfo != null && m_selectUserHeroIndex < m_charList.Count - 1)
		{
			m_selectUserHeroIndex++;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			StartUpdatePipeLine();
		}
	}

	private void OnCharDetailButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnCharDetailButtonClick");
		CharSimplestInfo valueSafely = m_charList.GetValueSafely(m_selectUserHeroIndex);
		if (valueSafely != null)
		{
			BotGameAssistCharacterInfoUITask.StartUITask(m_entryId, m_selectUserInfo, valueSafely.CharId);
		}
	}

	private void OnBubbleBtnClick(UIControllerBase _1)
	{
		BotGameAssistLogUITask.StartTask();
	}

	private void OnUserItemClick(string _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnUserItemClick");
		BotGameAssistUserInfo botGameAssistUserInfo = m_userList.Find((BotGameAssistUserInfo botGameAssistUserInfo2) => botGameAssistUserInfo2._0024yfb() == _1);
		if (botGameAssistUserInfo != null)
		{
			m_selectUserInfo = botGameAssistUserInfo;
			m_selectUserHeroIndex = 0;
			EnablePipelineStateMask(PipeLineStateMaskType.SelectUser);
			EnablePipelineStateMask(PipeLineStateMaskType.SelectChar);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
