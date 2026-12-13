using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanListUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	private SixXuanXuTalismanListUIController m_mainCtrl;

	private readonly List<int> m_talismanIds = new List<int>();

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuTalismanListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuTalismanListUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuTalismanListUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuTalismanListUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuTalismanListUITask StartUITask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuTalismanListUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SixXuanXuTalismanListUITask;
	}

	public SixXuanXuTalismanListUITask(string _1)
		: base(_1)
	{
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuTalismanListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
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
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_talismanIds.Clear();
			foreach (ConfigDataSixXuanXuTalismanInfo talismanConfig in SixXuanXuUtil.GetTalismanConfigs(m_entryId))
			{
				m_talismanIds.Add(talismanConfig.ID);
			}
		}
		m_talismanIds.Sort(CompareTalismanIds);
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateList(m_talismanIds);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private int CompareTalismanIds(int _1, int _1)
	{
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo2 = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		if (configDataSixXuanXuTalismanInfo == null && configDataSixXuanXuTalismanInfo2 == null)
		{
			return _1.CompareTo(_1);
		}
		if (configDataSixXuanXuTalismanInfo == null)
		{
			return 1;
		}
		if (configDataSixXuanXuTalismanInfo2 == null)
		{
			return -1;
		}
		int num = configDataSixXuanXuTalismanInfo2.Weight.CompareTo(configDataSixXuanXuTalismanInfo.Weight);
		if (num == 0)
		{
			return configDataSixXuanXuTalismanInfo2.ID.CompareTo(configDataSixXuanXuTalismanInfo.ID);
		}
		return num;
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl == null)
		{
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}
}
