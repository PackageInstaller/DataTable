using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenReviewUITask(string _1) : UITask(typeof(SouShenReviewUITask).Name)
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

	public static bool IsReviewOpen(bool _1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_SouShenReveiw, out var _))
		{
			if (_1)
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

	public static SouShenReviewUITask StartUITask(UIIntent _1)
	{
		if (!IsReviewOpen(_1: true))
		{
			Debug.LogWarning("start SouShenReviewUITask failed.not event ");
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenReviewUITask).Name);
		SouShenReviewUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as SouShenReviewUITask;
		if (obj == null)
		{
			Debug.LogError("start SouShenReviewUITask failed.");
		}
		return obj;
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
			bool flag = GameStaticVar.gamePlayer._0024MEe(value.ID);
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

	private int SortLevelId(int _1, int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		return configDataSouShenExploreEventInfo.SortId - configDataSouShenExploreEventInfo2.SortId;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_levelList, m_allLevelList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SouShenReviewUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnAreaButtonClick(int _1)
	{
		Debug.Log("SouShenReviewUITask.OnAreaButtonClick");
	}

	private void OnReviewButtonClick(int _1)
	{
		Debug.Log("SouShenReviewUITask.OnReviewButtonClick");
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo != null && configDataSouShenExploreEventInfo.Param1 > 0)
		{
			if (configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal || configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss || configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ((configDataSouShenExploreEventInfo.DialogBeforeId > 0) ? ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataSouShenExploreEventInfo.DialogBeforeId) : null);
				BattleType _2 = BattleType.BattleType_None;
				int _3 = 0;
				int num = 2;
				int num2 = 0;
				int _4 = 0;
				int _5 = 0;
				GameStaticVar.gamePlayer._0024NEe(_1, out _2, out _3, out _4, out _5);
				GameStaticVar.gamePlayer._0024JJd(_2, _3, num, _1, num2, _4, _5);
				Random random = new Random();
				GameStaticVar.gamePlayer._0024KJd(random.Next());
				BattleStaticVar.SetReviewBattle();
				BattleCardGameHelper.StartSouShenBattleHappening(_2, _3, configDataDialogueInfo);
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

	private void OnPvButtonClick(int _1)
	{
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(_1);
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataYunShanAreaInfo.CutInVideoID);
		ConfigDataCutInVideo configDataCutInVideo2 = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataYunShanAreaInfo.OutVideoID);
		if (configDataCutInVideo != null || configDataCutInVideo2 != null)
		{
			YunShanBigMapUIUtil.PlayPv(configDataCutInVideo?.ID ?? configDataCutInVideo2.ID);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
