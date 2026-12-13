using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryMainUITask(string _1) : UITask(typeof(CelebrifyStoryMainUITask).Name)
{
	private CelebrifyStoryMainUICtrl m_mainCtrl;

	private CelebrityStoryEntryInfo m_entryInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CelebrifyStoryMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/LiBai_ABS/LibaiMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CelebrifyStoryMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CelebrifyStoryMainUICtrl"),
			m_ctrlName = "CelebrifyStoryMainUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CelebrifyStoryMainUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CelebrifyStoryMainUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CelebrifyStoryMainUITask result))
		{
			Debug.LogError("start CelebrifyStoryMainUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(CelebrifyStoryMainUITask).Name, _1: false) is CelebrifyStoryMainUITask celebrifyStoryMainUITask)
		{
			celebrifyStoryMainUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_entryInfo = GameStaticVar.gamePlayer._0024MGD();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
			m_mainCtrl.EventOnGameStartBtnClick -= OnGameStartBtnClick;
			m_mainCtrl.EventOnHallOfFameBtnClick -= OnHallOfFameBtnClick;
			m_mainCtrl.EventOnExplanationBtnBtnClick -= OnExplanationBtnBtnClick;
			m_mainCtrl.EventOnEndingCollectionBtnClick -= OnEndingsCollectionBtnClick;
			m_mainCtrl.EventOnAchievementBtnClick -= OnAchievementBtnBtnClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		base.OnTick();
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
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CelebrifyStoryMainUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_mainCtrl.EventOnGameStartBtnClick += OnGameStartBtnClick;
			m_mainCtrl.EventOnHallOfFameBtnClick += OnHallOfFameBtnClick;
			m_mainCtrl.EventOnExplanationBtnBtnClick += OnExplanationBtnBtnClick;
			m_mainCtrl.EventOnEndingCollectionBtnClick += OnEndingsCollectionBtnClick;
			m_mainCtrl.EventOnAchievementBtnClick += OnAchievementBtnBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("CelebrifyStoryMainUITask UpdateView m_mainCtrl = null");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
		if (m_entryInfo == null)
		{
			Debug.LogError("CelebrityStoryEntryInfo is null");
			return;
		}
		m_mainCtrl.UpdateView(m_entryInfo);
		CelebrifyStoryUtility.UpdateRedPoint();
	}

	protected override void PostUpdateView()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnGameStartBtnClick()
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024MGD();
		if (m_entryInfo == null || m_entryInfo._0024dFb())
		{
			CelebrifyStoryStartUITask.StartUITask(m_currIntent);
		}
		else
		{
			CelebrifyStoryStartUITask.StartUITask(m_currIntent, CelebrifyStoryGameStage.Playing);
		}
		Pause();
	}

	private void OnHallOfFameBtnClick()
	{
		CelebrifyStoryHallOfFameUITask.StartUITask(m_currIntent);
		Pause();
	}

	private void OnEndingsCollectionBtnClick()
	{
		CelebrifyStoryEndingsCollectionUITask.StartUITask(m_currIntent);
		Pause();
	}

	private void OnAchievementBtnBtnClick()
	{
		CommonActivityAchievementUITask.StartUITask(m_currIntent, MissionType.MissionType_CelebrityStory, () =>
		{
			CelebrifyStoryUtility.UpdateRedPoint();
		}, () =>
		{
			CelebrifyStoryUtility.UpdateRedPoint();
		});
	}

	private void OnExplanationBtnBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CelebrityStory);
	}
}
