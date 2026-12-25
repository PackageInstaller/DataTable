using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenReviewUITask(string p1) : UITask(typeof(SouShenReviewUITask).Name)
{
	private List<int> m_areaList = new List<int>();

	private List<int> m_levelList = new List<int>();

	private List<int> m_allLevelList = new List<int>();

	private SouShenReviewUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenReviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodReviewChapterPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenReviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenReviewUIController"),
			m_ctrlName = "SouShenReviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsReviewOpen(bool p1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShenReveiw, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenReveiw);
			}
			return false;
		}
		bool flag = false;
		foreach (ConfigDataSouShenExploreAreaInfo value in ConfigDataLoader.Instance.GetAllConfigDataSouShenExploreAreaInfo().Values)
		{
			if (SouShenUIUtility.HasAreaAnyEventPass(value.ID))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	public static SouShenReviewUITask StartUITask(UIIntent p1)
	{
		if (!IsReviewOpen(p1: true))
		{
			Debug.LogWarning("start SouShenReviewUITask failed.not event ");
			return null;
		}
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(SouShenReviewUITask).Name);
		SouShenReviewUITask obj = UIManager.Instance.StartUITask(p2, p2: true) as SouShenReviewUITask;
		if (obj == null)
		{
			Debug.LogError("start SouShenReviewUITask failed.");
		}
		return obj;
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
			m_mainCtrl.EventOnAreaButtonClick -= OnAreaButtonClick;
			m_mainCtrl.EventOnReviewButtonClick -= OnReviewButtonClick;
			m_mainCtrl.EventOnPVButtonClick -= OnPvButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenReviewUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnAreaButtonClick += OnAreaButtonClick;
			m_mainCtrl.EventOnReviewButtonClick += OnReviewButtonClick;
			m_mainCtrl.EventOnPVButtonClick += OnPvButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_areaList.Clear();
			m_areaList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataSouShenExploreAreaInfo().Keys);
		}
		m_levelList.Clear();
		m_allLevelList.Clear();
		foreach (ConfigDataSouShenExploreEventInfo value in ConfigDataLoader.Instance.GetAllConfigDataSouShenExploreEventInfo().Values)
		{
			bool flag = GameStaticVar.gamePlayer._0024vFe(value.ID);
			if (value.IsMaster)
			{
				m_allLevelList.Add(value.ID);
				if (flag)
				{
					m_levelList.Add(value.ID);
				}
			}
		}
		m_levelList.Sort(SortLevelId);
		m_allLevelList.Sort(SortLevelId);
	}

	private int SortLevelId(int p1, int p2)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p2);
		return configDataSouShenExploreEventInfo.SortId - configDataSouShenExploreEventInfo2.SortId;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_levelList, m_allLevelList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenReviewUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAreaButtonClick(int p1)
	{
		Debug.Log("SouShenReviewUITask.OnAreaButtonClick");
	}

	private void OnReviewButtonClick(int p1)
	{
		Debug.Log("SouShenReviewUITask.OnReviewButtonClick");
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		if (configDataSouShenExploreEventInfo != null && configDataSouShenExploreEventInfo.Param1 > 0)
		{
			if (configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal || configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss || configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner)
			{
				ConfigDataDialogueInfo p2 = ((configDataSouShenExploreEventInfo.DialogBeforeId > 0) ? ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataSouShenExploreEventInfo.DialogBeforeId) : null);
				BattleType p3 = BattleType.BattleType_None;
				int p4 = 0;
				int num = 2;
				int num2 = 0;
				int p5 = 0;
				int p6 = 0;
				GameStaticVar.gamePlayer._0024wFe(p1, out p3, out p4, out p5, out p6);
				GameStaticVar.gamePlayer._0024LKd(p3, p4, num, p1, num2, p5, p6);
				Random random = new Random();
				GameStaticVar.gamePlayer._0024MKd(random.Next());
				BattleStaticVar.SetReviewBattle();
				BattleCardGameHelper.StartSouShenBattleHappening(p3, p4, p2);
			}
			else if (configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Dialogue)
			{
				DialogUITask.StartDialogUITask(configDataSouShenExploreEventInfo.Param1);
			}
			else if (configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Puzzle)
			{
				YunShanPuzzleUITask.StartUITask(configDataSouShenExploreEventInfo.Param1, null);
			}
		}
	}

	private void OnPvButtonClick(int p1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p1);
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataYunShanAreaInfo.CutInVideoID);
		ConfigDataCutInVideo configDataCutInVideo2 = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataYunShanAreaInfo.OutVideoID);
		if (configDataCutInVideo != null || configDataCutInVideo2 != null)
		{
			YunShanBigMapUIUtil.PlayPv(configDataCutInVideo?.ID ?? configDataCutInVideo2.ID);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
