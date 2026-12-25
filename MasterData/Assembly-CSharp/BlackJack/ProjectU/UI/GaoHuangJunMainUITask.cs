using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GaoHuangJunMainUITask : UITask
{
	public static int activityID = 243910;

	private bool m_needPlayShow;

	private bool m_isBattleBack;

	private int m_lastChapter;

	private int m_chapter;

	private int m_initSeaInfoId;

	private GaoHuangJunMainUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GaoHuangJunUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanHaiMiChengNewPrefab_ABS/HHMCMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GaoHuangJunUILayer",
			m_attachPath = "./",
			m_ctrlName = "GaoHuangJunMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GaoHuangJunMainUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GaoHuangJunMainUITask StartUITask(UIIntent p1, int p2, Action p3 = null, bool p4 = false, int p5 = 0, int p6 = 0)
	{
		activityID = p2;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GaoHuangJunMainUITask).Name);
		uIIntentReturnable.SetParam("isBattleBack", p4);
		uIIntentReturnable.SetParam("chapterIndex", p5);
		uIIntentReturnable.SetParam("SeaInfoID", p6);
		GaoHuangJunMainUITask gaoHuangJunMainUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as GaoHuangJunMainUITask;
		if (gaoHuangJunMainUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(GaoHuangJunMainUITask).Name);
		}
		return gaoHuangJunMainUITask;
	}

	public GaoHuangJunMainUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_needPlayShow = true;
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_isBattleBack = uIIntentCustom.GetStructParam<bool>("isBattleBack");
			m_lastChapter = uIIntentCustom.GetStructParam<int>("chapterIndex");
			m_initSeaInfoId = uIIntentCustom.GetStructParam<int>("SeaInfoID");
			uIIntentCustom.RemoveParam("isBattleBack");
		}
		else
		{
			m_isBattleBack = false;
			m_lastChapter = -1;
			m_initSeaInfoId = 0;
		}
	}

	private void HandleUIAudio()
	{
		string bGM = GetBGM();
		if (!string.IsNullOrEmpty(bGM))
		{
			AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
			AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic(bGM);
		}
		else
		{
			AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
			AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LuShaoYi");
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as GaoHuangJunMainUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnClose);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.SetButtonClickListener("m_wanLiHanBtn", OnWanLiHanBtnClick);
			m_mainCtrl.SetButtonClickListener("m_summonBtn", OnSummonBtnClick);
			m_mainCtrl.SetButtonClickListener("m_storeBtn", OnStoreBtnClick);
			m_mainCtrl.SetButtonClickListener("m_startBtn", OnStartBtnClick);
			GaoHuangJunMainUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnPlayAnimEndShowUI = (Action)Delegate.Combine(mainCtrl.EventOnPlayAnimEndShowUI, new Action(OnEventPlaySceneAnimEnd));
			if (m_isBattleBack)
			{
				m_mainCtrl.HideUI(p1: true);
			}
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			GaoHuangJunMainUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnPlayAnimEndShowUI = (Action)Delegate.Remove(mainCtrl.EventOnPlayAnimEndShowUI, new Action(OnEventPlaySceneAnimEnd));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_isBattleBack)
			{
				m_mainCtrl.PlayShowOnBattleBack(m_lastChapter + 1, m_chapter);
			}
			else if (m_needPlayShow)
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
				m_mainCtrl.PlayShowOnOpen(m_chapter);
			}
			else
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
				m_mainCtrl.PlayShowIdle(m_chapter);
			}
		}
		else
		{
			m_mainCtrl.HideUI(p1: false);
			m_mainCtrl.PlayShowIdle(m_chapter);
		}
		m_isBattleBack = false;
		m_needPlayShow = false;
		GaoHuangJunUtils.UpdateRedPoint();
		ShowOrHideMiniGameBtn();
	}

	private void OnClose(UIControllerBase p1)
	{
		m_needPlayShow = true;
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FuYunZhaoLu);
	}

	private void OnWanLiHanBtnClick(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_ShiLiPoGame) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShilipoMiniGame))
		{
			return;
		}
		if (!MiniGameShiLiPoHelper.IsMiniGameOpen())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen));
			return;
		}
		Debug.Log("OnWanLiHanBtnClick " + UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShilipoMiniGame));
		UnRealSeaMiniGameEntryUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnSummonBtnClick(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterSelect))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(activityID);
			if (activityInfo != null && OperateActivityUIUtil.IsActivityOpen(activityInfo) && activityInfo._0024Fke() != null && activityInfo._0024Fke().OperationalActivityParms.Count > 0)
			{
				SelectCardUITask.StartTask(CurrentIntent, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
				}, activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2);
			}
			else
			{
				SelectCardUITask.StartTask(CurrentIntent, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
				});
			}
		});
	}

	private void OnStoreBtnClick(UIControllerBase p1)
	{
		int p2 = activityID;
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p2);
		if (!storeId.HasValue)
		{
			Debug.LogError("GaoHuangJunActivity storeId is null ! ActivityId=" + p2);
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
		});
	}

	private void OnStartBtnClick(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			UnRealSeaManualUITask_OB39.StartUITask(CurrentIntent, activityID, m_initSeaInfoId, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(UnRealSeaManualUITask_OB39));
			});
			m_initSeaInfoId = 0;
		});
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
		}
	}

	private void OnEventPlaySceneAnimEnd()
	{
		OnStartBtnClick(null);
	}

	private void ShowOrHideMiniGameBtn()
	{
		m_mainCtrl.m_wanLiHanBtn.SetActiveSafely(MiniGameShiLiPoHelper.IsMiniGameOpen());
	}

	private void UpdateData()
	{
		ConfigDataUnrealSeaSetting value = null;
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityID, out value);
		if (value == null)
		{
			return;
		}
		if (m_isBattleBack)
		{
			m_chapter = m_lastChapter + 1;
			int num = value.StartID + m_chapter;
			while (num <= value.EndID && m_playerContext.GamePlayer._0024Qae(num))
			{
				num++;
				m_chapter++;
			}
			return;
		}
		m_lastChapter = -1;
		m_chapter = 0;
		int num2 = value.StartID + m_chapter;
		while (num2 <= value.EndID && m_playerContext.GamePlayer._0024Qae(num2))
		{
			m_lastChapter = m_chapter;
			num2++;
			m_chapter++;
		}
	}

	private string GetBGM()
	{
		ConfigDataUnrealSeaSetting value = null;
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityID, out value);
		if (value == null)
		{
			return string.Empty;
		}
		return value.BGM;
	}

	private void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1, p2);
	}

	private void UITask_OnLoadAllResCompleted(Type p1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UIUtility.FindUITaskWithType(p1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}
}
