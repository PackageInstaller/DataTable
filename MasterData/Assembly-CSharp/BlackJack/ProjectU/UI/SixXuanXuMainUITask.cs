using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuMainUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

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

	public static SixXuanXuMainUITask StartUITask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuMainUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SixXuanXuMainUITask;
	}

	public SixXuanXuMainUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				m_mainCtrl.UpdateRankSummary(null);
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(m_entryId, _1: true));
			}
			RefreshRankSummaryAsync();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
		CommonActivityRankUITask.SendRankingListReq(m_rankType, m_entryId, (bool flag) =>
		{
			if (flag && !(m_mainCtrl == null) && GameStaticVar.gamePlayer != null)
			{
				string text = RankingListHelper._0024vkb(m_rankType, m_entryId);
				RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
				m_mainCtrl.UpdateRankSummary(rankingListInfo?.PlayerList);
			}
		}, false, true);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(m_entryId, _1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnTalismanButtonClick(UIControllerBase _1)
	{
		SixXuanXuTalismanListUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnTaskButtonClick(UIControllerBase _1)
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

	private void OnRankButtonClick(UIControllerBase _1)
	{
		SixXuanXuRankUITask.StartUITask(m_currIntent, m_entryId);
	}

	private void OnEnterButtonClick(UIControllerBase _1)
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
