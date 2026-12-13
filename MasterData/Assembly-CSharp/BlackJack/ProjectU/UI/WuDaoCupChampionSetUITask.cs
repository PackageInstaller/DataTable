using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChampionSetUITask(string _1) : UITask("WuDaoCupChampionSetUITask")
{
	private const string ParamKey_EntryId = "EntryId";

	private const string ParamKey_SectId = "SectId";

	private const string ParamKey_OnConfirm = "OnConfirm";

	private int m_entryId;

	private int m_sectId;

	private Action m_onConfirm;

	private WuDaoCupChampionSetViewData m_viewData;

	private WuDaoCupChampionSetUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WuDaoCupChampionSetUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiLeiTaiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WuDaoCupChampionSetUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WuDaoCupChampionSetUIController"),
			m_ctrlName = "WuDaoCupChampionSetUIController"
		}
	};

	private const string LayerName = "WuDaoCupChampionSetUILayer";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WuDaoCupChampionSetUITask StartUITask(int _1, int _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupChampionSetUITask");
		uIIntentCustom.SetParam("EntryId", _1);
		uIIntentCustom.SetParam("SectId", _1);
		uIIntentCustom.SetParam("OnConfirm", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupChampionSetUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
			m_mainCtrl.EventOnCandidateClick -= OnCandidateClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WuDaoCupChampionSetUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
			m_mainCtrl.EventOnCandidateClick += OnCandidateClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_viewData = BuildChampionSetViewData(m_entryId, m_sectId);
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdatePanel(m_viewData);
			PlayShowProcessIfNeeded();
		}
	}

	private WuDaoCupChampionSetViewData BuildChampionSetViewData(int _1, int _1)
	{
		WuDaoCupChampionSetViewData wuDaoCupChampionSetViewData = new WuDaoCupChampionSetViewData();
		wuDaoCupChampionSetViewData.EntryId = _1;
		wuDaoCupChampionSetViewData.SectId = _1;
		wuDaoCupChampionSetViewData.SectConfig = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(_1);
		if (wuDaoCupChampionSetViewData.SectConfig == null)
		{
			return wuDaoCupChampionSetViewData;
		}
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return wuDaoCupChampionSetViewData;
		}
		wuDaoCupChampionSetViewData.ChampionCharId = gamePlayer._0024BKB(_1, _1);
		wuDaoCupChampionSetViewData.ChampionBuffDesc = GetChampionBuffDesc(wuDaoCupChampionSetViewData.SectConfig, wuDaoCupChampionSetViewData.ChampionCharId);
		IEnumerable<IStaticActor> enumerable = gamePlayer._0024QmD();
		if (enumerable == null)
		{
			return wuDaoCupChampionSetViewData;
		}
		foreach (IStaticActor item in enumerable)
		{
			if (item != null)
			{
				int num = item._0024MIC();
				if (num == wuDaoCupChampionSetViewData.ChampionCharId || gamePlayer._0024JXB(_1, _1, num, out var _))
				{
					WuDaoCupChampionCandidateData wuDaoCupChampionCandidateData = new WuDaoCupChampionCandidateData();
					wuDaoCupChampionCandidateData.CharId = num;
					wuDaoCupChampionCandidateData.IsCurrent = num == wuDaoCupChampionSetViewData.ChampionCharId;
					wuDaoCupChampionSetViewData.Candidates.Add(wuDaoCupChampionCandidateData);
				}
			}
		}
		wuDaoCupChampionSetViewData.Candidates.Sort(SortChampionCandidate);
		return wuDaoCupChampionSetViewData;
	}

	private string GetChampionBuffDesc(ConfigDataWuDaoCupSectInfo _1, int _1)
	{
		if (_1 == null || _1.ChampionBuffIds == null || _1.ChampionBuffIds.Count == 0)
		{
			return string.Empty;
		}
		IStaticActor staticActor = ((_1 > 0 && GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024qmD(_1) : null);
		foreach (int championBuffId in _1.ChampionBuffIds)
		{
			ConfigDataWuDaoCupChampionBuffInfo configDataWuDaoCupChampionBuffInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupChampionBuffInfo(championBuffId);
			if (configDataWuDaoCupChampionBuffInfo != null && (staticActor == null || configDataWuDaoCupChampionBuffInfo.Career == staticActor._0024eFC()))
			{
				return configDataWuDaoCupChampionBuffInfo.Desc;
			}
		}
		ConfigDataWuDaoCupChampionBuffInfo configDataWuDaoCupChampionBuffInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupChampionBuffInfo(_1.ChampionBuffIds.get_Item(0));
		if (configDataWuDaoCupChampionBuffInfo2 == null)
		{
			return string.Empty;
		}
		return configDataWuDaoCupChampionBuffInfo2.Desc;
	}

	private int SortChampionCandidate(WuDaoCupChampionCandidateData _1, WuDaoCupChampionCandidateData _1)
	{
		if (_1 == null && _1 == null)
		{
			return 0;
		}
		if (_1 == null)
		{
			return 1;
		}
		if (_1 == null)
		{
			return -1;
		}
		if (_1.IsCurrent != _1.IsCurrent)
		{
			if (!_1.IsCurrent)
			{
				return 1;
			}
			return -1;
		}
		GamePlayer obj = GameStaticVar.gamePlayer as GamePlayer;
		IStaticActor staticActor = obj._0024qmD(_1.CharId);
		IStaticActor staticActor2 = obj._0024qmD(_1.CharId);
		int num = staticActor?._0024dJC() ?? 0;
		int num2 = staticActor2?._0024dJC() ?? 0;
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		return _1.CharId.CompareTo(_1.CharId);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_sectId = uIIntentCustom.GetStructParam<int>("SectId");
			m_onConfirm = uIIntentCustom.GetClassParam<Action>("OnConfirm");
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayCloseProcess();
	}

	private void OnCandidateClick(int _1)
	{
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return;
		}
		int num = ((gamePlayer._0024BKB(m_entryId, m_sectId) != _1) ? _1 : 0);
		if (num != 0 && !gamePlayer._0024JXB(m_entryId, m_sectId, num, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		new WuDaoCupSetChampionNetTask(m_entryId, m_sectId, num).Send((WuDaoCupSetChampionNetTask wuDaoCupSetChampionNetTask) =>
		{
			if (wuDaoCupSetChampionNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(wuDaoCupSetChampionNetTask.Result);
			}
			else
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void PlayShowProcessIfNeeded()
	{
		if (!(m_mainCtrl == null) && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}

	private void PlayCloseProcess()
	{
		if (m_mainCtrl == null)
		{
			Pause();
			return;
		}
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: false);
		if (uIProcess == null)
		{
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
