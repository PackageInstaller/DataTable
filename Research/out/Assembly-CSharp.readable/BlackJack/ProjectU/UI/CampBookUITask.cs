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

public sealed class CampBookUITask(string p1) : UITask(typeof(CampBookUITask).Name)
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

	public static CampBookUITask StartUITask(UIIntent p1, GameFunctionType p2 = GameFunctionType.GameFunctionType_None, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CampBookUITask).Name);
		uIIntentReturnable.SetParam("GameFunctionType", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is CampBookUITask result))
		{
			Debug.LogError("start CampBookUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_instance = this;
		InitFromIntent(p1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(p1, p2);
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
			m_mainCtrl.SetButtonClickListener("m_book1Button", (UIControllerBase p1) =>
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_Diary);
			});
			m_mainCtrl.SetButtonClickListener("m_book2Button", (UIControllerBase p1) =>
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_BambooRoom);
			});
			m_mainCtrl.SetButtonClickListener("m_book3Button", (UIControllerBase p1) =>
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_ShareBook);
			});
			m_mainCtrl.SetButtonClickListener("m_book4Button", (UIControllerBase p1) =>
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_YiJianLu);
			});
			m_mainCtrl.SetButtonClickListener("m_book5Button", (UIControllerBase p1) =>
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_Atlas);
			});
		}
		m_bottomCtrl = m_uiCtrlArray[1] as CampBookBottomUIController;
		if (m_bottomCtrl != null)
		{
			m_bottomCtrl.EventGoToFunc += OnBottomUIController_EventGoToFunc;
			m_bottomCtrl.SetButtonClickListener("m_collectionButton", (UIControllerBase p1) =>
			{
				BottomBtnCb(GameFunctionType.GameFunctionType_ULRBox);
			});
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Cam_Diary_Exp_Add, OnCampDiaryExpAddCb);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_bottomCtrl != null)
		{
			m_bottomCtrl.EventGoToFunc -= OnBottomUIController_EventGoToFunc;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Cam_Diary_Exp_Add, OnCampDiaryExpAddCb);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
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
			SetBottomCtrlActive(p1: false);
			return;
		}
		SetBottomCtrlActive(p1: true);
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

	public void SetBottomCtrlActive(bool p1)
	{
		m_bottomCtrl.SetActiveSafely(p1);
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

	private void OnCloseCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void BottomBtnCb(GameFunctionType p1)
	{
		OnBottomUIController_EventGoToFunc(p1);
	}

	private void OnBottomUIController_EventGoToFunc(GameFunctionType p1)
	{
		ClientFuncEntry p2 = ClientFuncEntry.ClientFuncEntry_Memory;
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_Diary:
			p2 = ClientFuncEntry.ClientFuncEntry_Memory;
			break;
		case GameFunctionType.GameFunctionType_BambooRoom:
			p2 = ClientFuncEntry.ClientFuncEntry_CliqueManual;
			break;
		case GameFunctionType.GameFunctionType_ShareBook:
			p2 = ClientFuncEntry.ClientFuncEntry_LifeRecord;
			break;
		case GameFunctionType.GameFunctionType_YiJianLu:
			p2 = ClientFuncEntry.ClientFuncEntry_YiJianLu;
			break;
		case GameFunctionType.GameFunctionType_Atlas:
			p2 = ClientFuncEntry.ClientFuncEntry_Atlas;
			break;
		}
		if (!UIUtility.CheckFunctionGMTClose(p2) && UIUtility.CheckFunctionOpen(p1))
		{
			SetFuncType(p1, "Click");
			UpdateView();
			switch (p1)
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
		SetBottomCtrlActive(p1: false);
		PlayUIProcess(m_mainCtrl.GetYiJianLuOpenEffectUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			YiJianLuMainUITask.StartTask(m_currIntent);
			if (m_funcTypeFrom == "Click")
			{
				PopCampBookUILayer();
			}
		});
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			GameFunctionType structParam = uIIntentCustom.GetStructParam<GameFunctionType>("GameFunctionType");
			SetFuncType(structParam, "Intent");
			Debug.Log($"[CampBookUITask] intent funcType {m_funcType}");
		}
	}

	private void SetFuncType(GameFunctionType p1, string p2)
	{
		m_funcType = p1;
		m_funcTypeFrom = p2;
	}
}
