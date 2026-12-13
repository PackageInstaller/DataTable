using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectActivityUITask : UITask
{
	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private static string ParamKey_SettingId = "SettingId";

	private static string ParamKey_BoxId = "BoxId";

	private ILBOperationalActivityBase m_activityInfo;

	private int m_settingId;

	private int m_boxId;

	private int m_curUnrealSeaId;

	private int m_compCharCount;

	private int m_charCount;

	private string m_efxPath;

	private ULRCollectActivityUIController m_mainCtrl;

	private ULRCollectActivitySceneUIController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectActivityUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/Mid2024AutumnMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ULRCollectActivitySceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Maps/DianCang01_YueDu_ABS/DianCang01_YueDu.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectActivityUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectActivityUIController"),
			m_ctrlName = "ULRCollectActivityUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void UpdateRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024Lpb(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_ULRACTIVITY), 0);
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_UnrealSea, out var _))
		{
			return;
		}
		int curActivityId = GetCurActivityId();
		if (curActivityId == 0)
		{
			return;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(curActivityId);
		if (unrealSeaSettingIdByActivityId == 0)
		{
			return;
		}
		bool flag = false;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ULRCollectLevelUtils.HasRedPoint(curActivityId, i, _1: false))
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Lpb(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_ULRACTIVITY), flag ? 1 : 0);
	}

	public static int GetCurActivityId()
	{
		foreach (ConfigDataULRBoxInfo value in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo().Values)
		{
			int relatedUnrealSeaSetting = value.GetRelatedUnrealSeaSetting();
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(relatedUnrealSeaSetting);
			if (configDataUnrealSeaSetting != null)
			{
				int activityID = configDataUnrealSeaSetting.ActivityID;
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(activityID);
				if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
				{
					return activityID;
				}
			}
		}
		return 0;
	}

	public ULRCollectActivityUITask(string _1)
		: base(typeof(ULRCollectActivityUITask).Name)
	{
	}

	public static ULRCollectActivityUITask StartUITaskByActivityId(int _1, UIIntent _1, Action _1 = null, Action<bool> _1 = null)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		int boxIdByUnrealSeaSettingId = ULRCollectLevelUtils.GetBoxIdByUnrealSeaSettingId(unrealSeaSettingIdByActivityId);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()) && unrealSeaSettingIdByActivityId != 0 && boxIdByUnrealSeaSettingId != 0)
		{
			return StartUITask(boxIdByUnrealSeaSettingId, unrealSeaSettingIdByActivityId, iLBOperationalActivityBase, _1, _1, _1);
		}
		return null;
	}

	private static ULRCollectActivityUITask StartUITask(int _1, int _1, ILBOperationalActivityBase _1, UIIntent _1, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ULRCollectActivityUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_BoxId, _1);
		uIIntentReturnable.SetParam(ParamKey_SettingId, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as ULRCollectActivityUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_selectCardButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
			m_mainCtrl.SetButtonClickListener("m_bossChallengeButton", null);
			m_mainCtrl.SetButtonClickListener("m_readButton", null);
			m_mainCtrl.SetButtonClickListener("m_pvButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
		Stop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ULRCollectActivityUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_selectCardButton", OnSelectCardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnShopButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bossChallengeButton", OnBossChallengeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_readButton", OnReadButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pvButton", OnPvButtonClick);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "Environment");
			if (!(gameObject == null))
			{
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<ULRCollectActivitySceneUIController>(gameObject);
			}
		}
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
		m_compCharCount = 0;
		m_charCount = 0;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		m_curUnrealSeaId = configDataUnrealSeaSetting.StartID;
		for (ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaSetting.StartID); configDataUnrealSeaInfo != null; configDataUnrealSeaInfo = configDataUnrealSeaInfo.Next)
		{
			m_charCount++;
			if (GameStaticVar.gamePlayer._0024xTD(configDataUnrealSeaInfo.ID))
			{
				m_compCharCount++;
				if (configDataUnrealSeaInfo.Next != null)
				{
					m_curUnrealSeaId = configDataUnrealSeaInfo.Next.ID;
				}
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		if (m_compCharCount == m_charCount)
		{
			if (!LocalUserConfig.Instance.Data.ULRActivityComp)
			{
				m_efxPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX47_ABS/DianCang/Prefab/DianCang01_FX_open.prefab";
				list.Add(m_efxPath);
			}
			else
			{
				m_efxPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX47_ABS/DianCang/Prefab/DianCang01_FX_loop.prefab";
				list.Add(m_efxPath);
			}
		}
		return base.CollectAllDynamicResForLoad();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			WorldMapUtil.HideScene();
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.InitScene(m_efxPath);
				m_sceneCtrl.UpdateView(m_curUnrealSeaId);
			}
			if (LocalUserConfig.Instance.Data.ULRActivityPVPlayId != m_activityInfo._0024dCe())
			{
				PlayPv(() =>
				{
					LocalUserConfig.Instance.Data.ULRActivityPVPlayId = m_activityInfo._0024dCe();
					LocalUserConfig.Instance.Save();
					PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
					if (m_sceneCtrl != null)
					{
						m_sceneCtrl.PlayTreeEfx(m_charCount, m_compCharCount);
					}
				});
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
				if (m_sceneCtrl != null)
				{
					m_sceneCtrl.PlayTreeEfx(m_charCount, m_compCharCount);
				}
			}
		}
		m_mainCtrl.UpdatePanel(m_settingId);
		m_mainCtrl.UpdateRedPoint(m_activityInfo._0024dCe(), m_settingId, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		UpdateRedPoint();
		if (m_charCount == m_compCharCount)
		{
			LocalUserConfig.Instance.Data.ULRActivityComp = true;
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectActivityUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					Stop();
				});
			});
		});
	}

	private void OnShopButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectActivityUITask.OnShopButtonClick");
		if (!CheckActivityCanShow())
		{
			return;
		}
		List<ILBOperationalActivityBase> list = m_playerContext.GamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_DianCang).ToList();
		if (list.Count == 0)
		{
			Debug.LogError("in OnShopCb,, OperationalActivityType_BaoQingTian isnull ");
			return;
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(list.get_Item(0)._0024dCe());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		ActivityStoreExchangeUITask.StartTask(recycleStoreInstanceId.Value, m_currIntent, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			Pause();
		});
	}

	private void OnBossChallengeButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectActivityUITask.OnBossChallengeButtonClick");
		if (CheckActivityCanShow())
		{
			if (!XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
			{
				AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
				return;
			}
			Pause();
			XianJianChallengeUITask.StartUITask(m_currIntent);
		}
	}

	private void OnReadButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectActivityUITask.OnReadButtonClick");
		if (CheckActivityCanShow())
		{
			ULRCollectLevelUITask.StartUITaskByActivityId(m_activityInfo._0024dCe(), m_currIntent);
		}
	}

	private void OnSelectCardButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectActivityUITask.OnSelectCardButtonClick");
		if (CheckActivityCanShow())
		{
			OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_DianCang, m_currIntent, Stop);
		}
	}

	private void OnPvButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectActivityUITask.OnPvButtonClick");
		PlayPv();
	}

	private void PlayPv(Action _1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private bool CheckActivityCanShow()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityInfo._0024dCe());
		int num;
		if (activityInfo != null)
		{
			num = (activityInfo._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0035;
			}
		}
		else
		{
			num = 0;
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		goto IL_0035;
		IL_0035:
		return (byte)num != 0;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
			m_boxId = uIIntentCustom.GetStructParam<int>(ParamKey_BoxId);
			m_settingId = uIIntentCustom.GetStructParam<int>(ParamKey_SettingId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_DianCang");
	}

	private void UnRegisterNetEvent()
	{
	}
}
