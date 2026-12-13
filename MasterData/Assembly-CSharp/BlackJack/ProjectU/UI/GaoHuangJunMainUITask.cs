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

	public static GaoHuangJunMainUITask StartUITask(UIIntent _1, int _1, Action _1 = null, bool _1 = false, int _1 = 0, int _1 = 0)
	{
		activityID = _1;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GaoHuangJunMainUITask).Name);
		uIIntentReturnable.SetParam("isBattleBack", _1);
		uIIntentReturnable.SetParam("chapterIndex", _1);
		uIIntentReturnable.SetParam("SeaInfoID", _1);
		GaoHuangJunMainUITask gaoHuangJunMainUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as GaoHuangJunMainUITask;
		if (gaoHuangJunMainUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(GaoHuangJunMainUITask).Name);
		}
		return gaoHuangJunMainUITask;
	}

	public GaoHuangJunMainUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_needPlayShow = true;
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
				m_mainCtrl.HideUI(_1: true);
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
				PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
				m_mainCtrl.PlayShowOnOpen(m_chapter);
			}
			else
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
				m_mainCtrl.PlayShowIdle(m_chapter);
			}
		}
		else
		{
			m_mainCtrl.HideUI(_1: false);
			m_mainCtrl.PlayShowIdle(m_chapter);
		}
		m_isBattleBack = false;
		m_needPlayShow = false;
		GaoHuangJunUtils.UpdateRedPoint();
		ShowOrHideMiniGameBtn();
	}

	private void OnClose(UIControllerBase _1)
	{
		m_needPlayShow = true;
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FuYunZhaoLu);
	}

	private void OnWanLiHanBtnClick(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_ShiLiPoGame) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShilipoMiniGame))
		{
			return;
		}
		if (!MiniGameShiLiPoHelper.IsMiniGameOpen())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityNotOpen));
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

	private void OnSummonBtnClick(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterSelect))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(activityID);
			if (activityInfo != null && OperateActivityUIUtil.IsActivityOpen(activityInfo) && activityInfo._0024QIe() != null && activityInfo._0024QIe().OperationalActivityParms.Count > 0)
			{
				SelectCardUITask.StartTask(CurrentIntent, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
				}, activityInfo._0024QIe().OperationalActivityParms.get_Item(0).P2);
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

	private void OnStoreBtnClick(UIControllerBase _1)
	{
		int num = activityID;
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(num);
		if (!storeId.HasValue)
		{
			Debug.LogError("GaoHuangJunActivity storeId is null ! ActivityId=" + num);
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

	private void OnStartBtnClick(UIControllerBase _1)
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
			while (num <= value.EndID && m_playerContext.GamePlayer._0024OzD(num))
			{
				num++;
				m_chapter++;
			}
			return;
		}
		m_lastChapter = -1;
		m_chapter = 0;
		int num2 = value.StartID + m_chapter;
		while (num2 <= value.EndID && m_playerContext.GamePlayer._0024OzD(num2))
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

	private void StartShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1 = FadeStyle.Black)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1, _1);
	}

	private void UITask_OnLoadAllResCompleted(Type _1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UIUtility.FindUITaskWithType(_1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}
}
