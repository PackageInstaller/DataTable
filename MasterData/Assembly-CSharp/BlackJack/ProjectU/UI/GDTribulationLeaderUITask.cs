using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLeaderUITask : UITask
{
	private static readonly string ParamKey_EntryId = "EntryId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationLeaderLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5LeaderListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationLeaderLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationLeaderUIController"),
			m_ctrlName = "GDTribulationLeaderUIController"
		}
	};

	private readonly List<int> m_leaderIds = new List<int>();

	private GDTribulationLeaderUIController m_mainCtrl;

	private ConfigDataGDTribulationEntryInfo m_entryConfig;

	private int m_entryId;

	private int m_currentLeaderId;

	private int m_selectedLeaderId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationLeaderUITask StartUITask(UIIntent p1, int p2, Action<bool> p3 = null)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsSupportLeader())
		{
			return null;
		}
		if (!GDTribulationMainUtil.IsFuncOpen(p2, p2: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationLeaderUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as GDTribulationLeaderUITask;
	}

	public GDTribulationLeaderUITask(string p1)
		: base(typeof(GDTribulationLeaderUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnLeaderClick -= OnLeaderClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationLeaderUIController;
		}
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", (UIControllerBase p1) =>
			{
				OnBackClick();
			});
			m_mainCtrl.SetButtonClickListener("m_changeButton", (UIControllerBase p1) =>
			{
				OnChangeClick();
			});
			m_mainCtrl.EventOnLeaderClick += OnLeaderClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		m_leaderIds.Clear();
		if (m_entryConfig != null && m_entryConfig.LeaderIds != null)
		{
			m_leaderIds.AddRange(m_entryConfig.LeaderIds);
		}
		m_currentLeaderId = GetCurrentLeaderId();
		if (m_selectedLeaderId <= 0 || !m_leaderIds.Contains(m_selectedLeaderId))
		{
			m_selectedLeaderId = m_currentLeaderId;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl?.UpdatePanel(m_entryId, m_leaderIds, m_currentLeaderId, m_selectedLeaderId);
		if (m_mainCtrl != null && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(p1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_entryId = p1.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void OnLeaderClick(int p1)
	{
		m_selectedLeaderId = p1;
		GDTribulationLeaderUtil.SetNewUnlockSkillMarkRead(m_entryId, p1);
		m_mainCtrl?.UpdatePanel(m_entryId, m_leaderIds, m_currentLeaderId, m_selectedLeaderId);
	}

	private void OnChangeClick()
	{
		if (!GameStaticVar.gamePlayer._0024GVD(m_entryId, m_selectedLeaderId, out var p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		new GDTribulationLeaderChangeNetTask(m_entryId, m_selectedLeaderId).Send((GDTribulationLeaderChangeNetTask gDTribulationLeaderChangeNetTask) =>
		{
			if (gDTribulationLeaderChangeNetTask == null || gDTribulationLeaderChangeNetTask.Result != 0)
			{
				if (gDTribulationLeaderChangeNetTask != null)
				{
					TipWindowUITask.ShowTipWindow(gDTribulationLeaderChangeNetTask.Result, TipWindowUITask.TipType.Normal);
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SuccessfulReplacement);
				m_currentLeaderId = m_selectedLeaderId;
				StartUpdatePipeLine();
			}
		});
	}

	private void OnBackClick()
	{
		UIProcess p = m_mainCtrl?.CreateShowPanelState(p1: false);
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private int GetCurrentLeaderId()
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.LeaderCharId > 0)
		{
			return gDTribulationEntryInfo.LeaderCharId;
		}
		if (m_entryConfig != null && m_entryConfig.DefaultLeaderId > 0)
		{
			return m_entryConfig.DefaultLeaderId;
		}
		if (m_leaderIds.Count <= 0)
		{
			return 0;
		}
		return m_leaderIds.get_Item(0);
	}
}
