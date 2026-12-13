using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoBagUITask(string _1) : UITask(typeof(FaBaoBagUITask).Name)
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

	public static FaBaoBagUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoBagUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as FaBaoBagUITask;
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

	private void OnEventOnItemClick(BagItem _1)
	{
	}

	private void OnEventToggleClick(FaBaoLinbaoType _1)
	{
		m_linbaoType = _1;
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
		List<FaBaoLinbaoHandBookInfo> list = GameStaticVar.gamePlayer._0024BSD().ToList();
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

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.CleanCache();
		FaBaoUtility.m_newLinBaoIds.Clear();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
