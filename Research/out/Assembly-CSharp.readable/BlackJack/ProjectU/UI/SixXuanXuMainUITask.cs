using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuMainUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	private const string ParamKey_IsFromPeriodList = "IsFromPeriodList";

	private readonly RankingListType m_rankType = RankingListType.RankingListType_SixXueXuScore;

	private SixXuanXuMainUIController m_mainCtrl;

	private ConfigDataSixXuanXuEntryInfo m_entryConfig;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanXuTaWaiUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuMainUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuMainUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuMainUITask StartUITask(UIIntent p1, int p2, Action<bool> p3 = null, bool p4 = false)
	{
		UnityEngine.Debug.Log($"SixXuanXuMainUITask.StartUITask entryId={p2}, isFromPeriodList={p4}");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuMainUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p2);
		uIIntentReturnable.SetParam("IsFromPeriodList", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as SixXuanXuMainUITask;
	}

	public SixXuanXuMainUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_helpButton", OnHelpButtonClick);
			m_mainCtrl.SetButtonClickListener("m_talismanButton", OnTalismanButtonClick);
			m_mainCtrl.SetButtonClickListener("m_taskButton", OnTaskButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_enterButton", OnEnterButtonClick);
			m_mainCtrl.SetButtonClickListener("m_entryButton", OnEntryButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_helpButton", null);
			m_mainCtrl.SetButtonClickListener("m_talismanButton", null);
			m_mainCtrl.SetButtonClickListener("m_taskButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankButton", null);
			m_mainCtrl.SetButtonClickListener("m_enterButton", null);
			m_mainCtrl.SetButtonClickListener("m_entryButton", null);
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(m_entryId);
		if (m_entryConfig != null)
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(m_entryConfig.ESType);
		}
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateEntryView(m_entryConfig);
			UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
			m_mainCtrl.UpdateEntryButton(uIIntentCustom == null || !uIIntentCustom.GetStructParam<bool>("IsFromPeriodList"));
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				m_mainCtrl.UpdateRankSummary(null);
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(m_entryId, p2: true));
			}
			RefreshRankSummaryAsync();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private void RefreshRankSummaryAsync()
	{
		if (m_entryId <= 0 || !SixXuanXuUtil.IsChallengeLevelTimeUnlock(m_entryId))
		{
			return;
		}
		CommonActivityRankUITask.SendRankingListReq(m_rankType, m_entryId, (bool p1) =>
		{
			if (p1 && !(m_mainCtrl == null) && GameStaticVar.gamePlayer != null)
			{
				string p2 = RankingListHelper._0024Elb(m_rankType, m_entryId);
				RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p2);
				m_mainCtrl.UpdateRankSummary(rankingListInfo?.PlayerList);
			}
		}, p4: false, p5: true);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(m_entryId, p2: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask((bool flag2) =>
				{
					if (flag2)
					{
						Pause();
					}
				});
			}
		});
	}

	private void OnEntryButtonClick(UIControllerBase p1)
	{
		SixXuanXuPeriodListUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnTalismanButtonClick(UIControllerBase p1)
	{
		SixXuanXuTalismanListUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnTaskButtonClick(UIControllerBase p1)
	{
		SixXuanXuTaskUITask.StartUITask(m_currIntent, m_entryId, null, RefreshTaskRedPoint);
	}

	private void RefreshTaskRedPoint()
	{
		if (!(m_mainCtrl == null))
		{
			if (m_entryConfig == null)
			{
				m_entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(m_entryId);
			}
			m_mainCtrl.UpdateTaskRedPoint(m_entryConfig);
		}
	}

	private void OnRankButtonClick(UIControllerBase p1)
	{
		SixXuanXuRankUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnEnterButtonClick(UIControllerBase p1)
	{
		SixXuanXuLevelUITask.StartUITask(m_currIntent, m_entryId, 0, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_PuDi_YuanChuangQu");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
