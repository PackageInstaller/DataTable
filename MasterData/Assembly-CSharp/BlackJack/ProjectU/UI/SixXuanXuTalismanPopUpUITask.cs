using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanPopUpUITask : UITask
{
	public const string ParamKey_TalismanIds = "talismanIds";

	public const string ParamKey_PrefabPath = "prefabPath";

	public const string ParamKey_OnClose = "onClose";

	private const string UnlockTalismanListPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoUnlockJiFuUIPrefab.prefab";

	private const string CarryTalismanListPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoPopUpUIPrefab.prefab";

	private SixXuanXuTalismanPopUpUIController m_mainCtrl;

	private List<int> m_showTalismanIds = new List<int>();

	private readonly List<int> m_talismanIds = new List<int>();

	private Action m_actionOnClose;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuTalismanPopUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoUnlockJiFuUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuTalismanPopUpUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuTalismanPopUpUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuTalismanPopUpUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuTalismanPopUpUITask ShowUnlockTalismanList(UIIntent _1, List<int> _1, Action<bool> _1 = null, Action _1 = null)
	{
		return StartUITask(_1, _1, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoUnlockJiFuUIPrefab.prefab", _1, _1);
	}

	public static SixXuanXuTalismanPopUpUITask ShowCarryTalismanList(UIIntent _1, List<int> _1, Action<bool> _1 = null, Action _1 = null)
	{
		return StartUITask(_1, _1, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoPopUpUIPrefab.prefab", _1, _1);
	}

	private static SixXuanXuTalismanPopUpUITask StartUITask(UIIntent _1, List<int> _1, string _1, Action<bool> _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuTalismanPopUpUITask).Name);
		uIIntentReturnable.SetParam("talismanIds", (_1 == null) ? new List<int>() : new List<int>(_1));
		uIIntentReturnable.SetParam("prefabPath", _1);
		uIIntentReturnable.SetParam("onClose", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SixXuanXuTalismanPopUpUITask;
	}

	public SixXuanXuTalismanPopUpUITask(string _1)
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuTalismanPopUpUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
		}
		m_actionOnClose = null;
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_talismanIds.Clear();
		if (m_showTalismanIds == null)
		{
			return;
		}
		for (int i = 0; i < m_showTalismanIds.Count; i++)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(m_showTalismanIds.get_Item(i));
			if (configDataSixXuanXuTalismanInfo != null)
			{
				m_talismanIds.Add(configDataSixXuanXuTalismanInfo.ID);
			}
		}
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
			m_showTalismanIds = uIIntentCustom.GetClassParam<List<int>>("talismanIds");
			string classParam = uIIntentCustom.GetClassParam<string>("prefabPath");
			if (!string.IsNullOrEmpty(classParam))
			{
				m_layerDescArray[0].m_layerResPath = classParam;
			}
			if (uIIntentCustom.TryGetParam("onClose", out var _2))
			{
				m_actionOnClose = _2 as Action;
				uIIntentCustom.RemoveParam("onClose");
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Action actionOnClose = m_actionOnClose;
				m_actionOnClose = null;
				Stop();
				actionOnClose?.Invoke();
			}
		});
	}
}
