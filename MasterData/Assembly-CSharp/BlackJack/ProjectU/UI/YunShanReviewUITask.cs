using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class YunShanReviewUITask(string p1) : UITask(typeof(YunShanReviewUITask).Name)
{
	private static string ParamKey_AreaId = "AreaId";

	private int m_curAreaId;

	private int m_curAreaIndex;

	private List<int> m_areaList = new List<int>();

	private List<int> m_levelList = new List<int>();

	private YunShanReviewUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YunShanReviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XuanYuanJianChapterPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanReviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanReviewUIController"),
			m_ctrlName = "YunShanReviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static YunShanReviewUITask StartUITask(UIIntent p1, int p2 = 0)
	{
		List<int> curActivityAreaList = YunShanBigMapUIUtil.GetCurActivityAreaList(p1: true);
		if (!YunShanBigMapUIUtil.HasAreaAnyEventPass(YunShanBigMapUIUtil.GetCurActivityEntryId(), curActivityAreaList.get_Item(0)))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(YunShanReviewUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_AreaId, p2);
		YunShanReviewUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as YunShanReviewUITask;
		if (obj == null)
		{
			Debug.LogError("start YunShanReviewUITask failed.");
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
			m_mainCtrl = m_uiCtrlArray[0] as YunShanReviewUIController;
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
			m_areaList = YunShanBigMapUIUtil.GetCurActivityAreaList(p1: true);
			if (!m_areaList.Contains(m_curAreaId))
			{
				m_curAreaId = m_areaList.get_Item(0);
			}
		}
		int entryId = GetEntryId();
		m_levelList.Clear();
		foreach (ConfigDataYunShanEventInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo().Values)
		{
			if (value.Area == m_curAreaId && value.IsMaster && GameStaticVar.gamePlayer._0024FGD(entryId, value.ID))
			{
				m_levelList.Add(value.ID);
			}
		}
		m_levelList.Sort();
		m_curAreaIndex = m_areaList.IndexOf(m_curAreaId);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_curAreaId, m_curAreaIndex, m_levelList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanReviewUITask.OnBackButtonClick");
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
		Debug.Log("YunShanReviewUITask.OnAreaButtonClick");
		if (m_curAreaId != p1 && YunShanBigMapUIUtil.HasAreaAnyEventPass(GetEntryId(), p1))
		{
			m_curAreaId = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnReviewButtonClick(int p1)
	{
		Debug.Log("YunShanReviewUITask.OnReviewButtonClick");
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(p1);
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(configDataYunShanEventInfo.Area);
		if (configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
		{
			Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_YunShanReview, configDataYunShanEventInfo.Param, ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataYunShanEventInfo.DialogBeforeId));
			GameStaticVar.gamePlayer._0024LKd(BattleType.BattleType_YunShanReview, configDataYunShanAreaInfo.EntryId, p1, configDataYunShanEventInfo.Param);
		}
		else if (configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Dialogue)
		{
			DialogUITask.StartDialogUITask(configDataYunShanEventInfo.Param);
		}
		else if (configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Puzzle)
		{
			YunShanPuzzleUITask.StartUITask(configDataYunShanEventInfo.Param, null);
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
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curAreaId = uIIntentCustom.GetStructParam<int>(ParamKey_AreaId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	private int GetEntryId()
	{
		return ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_curAreaId)?.EntryId ?? 0;
	}
}
