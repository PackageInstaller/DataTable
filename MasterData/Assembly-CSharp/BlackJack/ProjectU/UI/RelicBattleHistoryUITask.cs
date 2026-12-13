using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RelicBattleHistoryUITask(string _1) : UITask(typeof(RelicBattleHistoryUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private int m_entryId;

	private List<RelicBattleEntryInfo> m_historyEntryInfoList = new List<RelicBattleEntryInfo>();

	private RelicBattleHistoryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RelicBattleHistoryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiZhanHistoryRecordUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleHistoryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleHistoryUIController"),
			m_ctrlName = "RelicBattleHistoryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RelicBattleHistoryUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RelicBattleHistoryUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EntryId, _1);
		RelicBattleHistoryUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleHistoryUITask;
		if (obj == null)
		{
			Debug.LogError("start RelicBattleHistoryUITask failed.");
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
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RelicBattleHistoryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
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
		m_historyEntryInfoList.Clear();
		List<RelicBattleEntryInfo> list = new List<RelicBattleEntryInfo>();
		list.AddRange(GameStaticVar.gamePlayer._0024UUd());
		foreach (ConfigDataRelicBattleEntryInfo entryConfig in ConfigDataLoader.Instance.GetAllConfigDataRelicBattleEntryInfo().Values)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = list.Find((RelicBattleEntryInfo relicBattleEntryInfo2) => relicBattleEntryInfo2.Id == entryConfig.ID);
			m_historyEntryInfoList.Add((relicBattleEntryInfo != null) ? relicBattleEntryInfo : new RelicBattleEntryInfo(entryConfig.ID));
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_historyEntryInfoList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleHistoryUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
