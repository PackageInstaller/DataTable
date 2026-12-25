using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoBagUITask(string p1) : UITask(typeof(FaBaoBagUITask).Name)
{
	private FaBaoBagUIController m_mainCtrl;

	private List<FaBaoLinbaoHandBookInfo> m_items = new List<FaBaoLinbaoHandBookInfo>();

	public FaBaoLinbaoType m_linbaoType;

	private List<ConfigDataFaBaoLinbaoHBInfo> m_confLst = new List<ConfigDataFaBaoLinbaoHBInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoBagUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicWeaponTreasurePrefab.Prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoBagUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoBagUIController"),
			m_ctrlName = "FaBaoBagUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoBagUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(FaBaoBagUITask).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as FaBaoBagUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
			m_mainCtrl.EventOnItemClick -= OnEventOnItemClick;
			m_mainCtrl.EventOnToggleCb -= OnEventToggleClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoBagUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCoveredButtonClick);
			m_mainCtrl.EventOnItemClick += OnEventOnItemClick;
			m_mainCtrl.EventOnToggleCb += OnEventToggleClick;
		}
	}

	private void OnEventOnItemClick(BagItem p1)
	{
	}

	private void OnEventToggleClick(FaBaoLinbaoType p1)
	{
		m_linbaoType = p1;
		StartUpdatePipeLine();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_items.Clear();
		m_confLst.Clear();
		List<FaBaoLinbaoHandBookInfo> list = GameStaticVar.gamePlayer._0024DTD().ToList();
		if (list.Count > 0)
		{
			foreach (FaBaoLinbaoHandBookInfo item in list)
			{
				if (m_linbaoType == FaBaoLinbaoType.FaBaoLinbaoType_None)
				{
					m_items.Add(item);
				}
				else if (m_linbaoType == ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.LinbaoId).LinbaoType)
				{
					m_items.Add(item);
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataFaBaoLinbaoHBInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataFaBaoLinbaoHBInfo())
		{
			if (m_linbaoType == FaBaoLinbaoType.FaBaoLinbaoType_None)
			{
				m_confLst.Add(item2.Value);
			}
			else if (m_linbaoType == item2.Value.LinbaoType)
			{
				m_confLst.Add(item2.Value);
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_items, m_confLst, m_linbaoType);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.CleanCache();
		FaBaoUtility.m_newLinBaoIds.Clear();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
