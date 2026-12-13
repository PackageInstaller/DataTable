using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class CampBookUITask(string _1) : UITask(typeof(CampBookUITask).Name)
{
	private static CampBookUITask m_instance;

	private CampDiaryUITask m_dialytask;

	private CampCliqueManualUITask m_cliquemanualtask;

	private CampLifeRecordUITask m_lifeRecordTask;

	private CampBookUIController m_mainCtrl;

	private CampBookBottomUIController m_bottomCtrl;

	private GameFunctionType m_funcType;

	private string m_funcTypeFrom = string.Empty;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CampBookUILayer",
			m_layerResPath = ConstDefine.m_campBookUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CampBookBottomUILayer",
			m_layerResPath = ConstDefine.m_campBookBottomUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampBookUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampBookUIController"),
			m_ctrlName = "CampBookUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampBookBottomUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampBookBottomUIController"),
			m_ctrlName = "CampBookBottomUIController"
		}
	};

	public static CampBookUITask Instance => m_instance;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampBookUITask StartUITask(UIIntent _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CampBookUITask).Name);
		uIIntentReturnable.SetParam("GameFunctionType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CampBookUITask result))
		{
			Debug.LogError("start CampBookUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_instance = this;
		InitFromIntent(_1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		m_instance = null;
		base.OnStop();
	}

	protected override void OnPause()
	{
		CleanCache();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_campBookBottomUIResPath);
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as CampBookUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_book1Button", delegate
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_Diary);
			});
			m_mainCtrl.SetButtonClickListener("m_book2Button", delegate
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_BambooRoom);
			});
			m_mainCtrl.SetButtonClickListener("m_book3Button", delegate
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_ShareBook);
			});
			m_mainCtrl.SetButtonClickListener("m_book4Button", delegate
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_YiJianLu);
			});
			m_mainCtrl.SetButtonClickListener("m_book5Button", delegate
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_Atlas);
			});
		}
		m_bottomCtrl = m_uiCtrlArray[1] as CampBookBottomUIController;
		if (m_bottomCtrl != null)
		{
			m_bottomCtrl.EventGoToFunc += OnBottomUIController_EventGoToFunc;
			m_bottomCtrl.SetButtonClickListener("m_collectionButton", delegate
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_ULRBox);
			});
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.Cam_Diary_Exp_Add, OnCampDiaryExpAddCb);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_bottomCtrl != null)
		{
			m_bottomCtrl.EventGoToFunc -= OnBottomUIController_EventGoToFunc;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Cam_Diary_Exp_Add, OnCampDiaryExpAddCb);
		base.ClearAllContextAndRes();
	}

	private void CleanCache()
	{
		if (m_currIntent is UIIntentReturnable uIIntentReturnable)
		{
			uIIntentReturnable.SetParam("GameFunctionType", GameFunctionType.GameFunctionType_None);
		}
		m_funcType = GameFunctionType.GameFunctionType_None;
	}

	private void OnCampDiaryExpAddCb()
	{
		if (m_bottomCtrl != null)
		{
			m_bottomCtrl.UpdateInfo();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		Debug.Log($"[CampBookUITask] UpdateView funcType {m_funcType}");
		CampDiaryUtils.UpdateRedPoint();
		m_mainCtrl.UpdateRedPoint();
		if (m_funcType == GameFunctionType.GameFunctionType_None)
		{
			PushCampBookUILayer();
			m_mainCtrl.UpdateView();
		}
		else if (m_funcType == GameFunctionType.GameFunctionType_YiJianLu)
		{
			if (m_funcTypeFrom == "Intent")
			{
				PopCampBookUILayer();
			}
		}
		else
		{
			PopCampBookUILayer();
		}
		PushCampBookBottomUILayer();
		if (m_funcType == GameFunctionType.GameFunctionType_YiJianLu)
		{
			SetBottomCtrlActive(_1: false);
			return;
		}
		SetBottomCtrlActive(_1: true);
		m_bottomCtrl.UpdateView(m_funcType, m_funcType != GameFunctionType.GameFunctionType_None);
	}

	private void PushCampBookUILayer()
	{
		if (m_layerArray[0].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[0]);
		}
	}

	private void PopCampBookUILayer()
	{
		if (m_layerArray[0].State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_layerArray[0]);
		}
	}

	private void PushCampBookBottomUILayer()
	{
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	public void SetBottomCtrlActive(bool _1)
	{
		m_bottomCtrl.SetActiveSafely(_1);
	}

	public void UpdateBottomState()
	{
		if (m_bottomCtrl != null)
		{
			m_bottomCtrl.UpdateInfo();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void BottomBtnCb(GameFunctionType _1)
	{
		OnBottomUIController_EventGoToFunc(_1);
	}

	private void OnBottomUIController_EventGoToFunc(GameFunctionType _1)
	{
		ClientFuncEntry clientFuncEntry = ClientFuncEntry.ClientFuncEntry_Memory;
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_Diary:
			clientFuncEntry = ClientFuncEntry.ClientFuncEntry_Memory;
			break;
		case GameFunctionType.GameFunctionType_BambooRoom:
			clientFuncEntry = ClientFuncEntry.ClientFuncEntry_CliqueManual;
			break;
		case GameFunctionType.GameFunctionType_ShareBook:
			clientFuncEntry = ClientFuncEntry.ClientFuncEntry_LifeRecord;
			break;
		case GameFunctionType.GameFunctionType_YiJianLu:
			clientFuncEntry = ClientFuncEntry.ClientFuncEntry_YiJianLu;
			break;
		case GameFunctionType.GameFunctionType_Atlas:
			clientFuncEntry = ClientFuncEntry.ClientFuncEntry_Atlas;
			break;
		}
		if (!UIUtility.CheckFunctionGMTClose(clientFuncEntry) && UIUtility.CheckFunctionOpen(_1))
		{
			SetFuncType(_1, "Click");
			UpdateView();
			switch (_1)
			{
			case GameFunctionType.GameFunctionType_Diary:
				CloseAllTask();
				m_dialytask = CampDiaryUITask.StartUITask(m_currIntent);
				break;
			case GameFunctionType.GameFunctionType_BambooRoom:
				CloseAllTask();
				m_cliquemanualtask = CampCliqueManualUITask.StartUITask(m_currIntent);
				break;
			case GameFunctionType.GameFunctionType_ShareBook:
				CloseAllTask();
				CampLifeRecordUITask.StartUITask(m_currIntent);
				break;
			case GameFunctionType.GameFunctionType_YiJianLu:
				OpenYiJianLu();
				break;
			case GameFunctionType.GameFunctionType_Atlas:
				CloseAllTask();
				AtlasUITask.ShowAtlasUITask(m_currIntent);
				break;
			case GameFunctionType.GameFunctionType_ULRBox:
				JumpToULR();
				break;
			}
		}
	}

	private void JumpToULR()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ULRCollectMainUITask.StartUITask(null, m_currIntent, () =>
			{
				Pause();
				CloseAllTask();
				UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectMainUITask));
			});
		});
	}

	private void CloseAllTask()
	{
		if (m_cliquemanualtask != null && m_cliquemanualtask.State == TaskState.Running)
		{
			m_cliquemanualtask.Pause();
		}
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CampDiaryUITask).Name);
		if (uITaskBase != null && uITaskBase.State == TaskState.Running)
		{
			uITaskBase.Pause();
		}
		UITaskBase uITaskBase2 = UIManager.Instance.FindUITaskWithName(typeof(CampLifeRecordUITask).Name);
		if (uITaskBase2 != null && uITaskBase2.State == TaskState.Running)
		{
			uITaskBase2.Pause();
		}
		UITaskBase uITaskBase3 = UIManager.Instance.FindUITaskWithName(typeof(YiJianLuMainUITask).Name);
		if (uITaskBase3 != null && uITaskBase3.State == TaskState.Running)
		{
			uITaskBase3.Pause();
		}
		UITaskBase uITaskBase4 = UIManager.Instance.FindUITaskWithName(typeof(AtlasUITask).Name);
		if (uITaskBase4 != null && uITaskBase4.State == TaskState.Running)
		{
			uITaskBase4.Pause();
		}
	}

	private void OpenYiJianLu()
	{
		CloseAllTask();
		SetBottomCtrlActive(_1: false);
		PlayUIProcess(m_mainCtrl.GetYiJianLuOpenEffectUIProcess(), _1: true, delegate
		{
			YiJianLuMainUITask.StartTask(m_currIntent);
			if (m_funcTypeFrom == "Click")
			{
				PopCampBookUILayer();
			}
		});
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			GameFunctionType structParam = uIIntentCustom.GetStructParam<GameFunctionType>("GameFunctionType");
			SetFuncType(structParam, "Intent");
			Debug.Log($"[CampBookUITask] intent funcType {m_funcType}");
		}
	}

	private void SetFuncType(GameFunctionType _1, string _1)
	{
		m_funcType = _1;
		m_funcTypeFrom = _1;
	}
}
