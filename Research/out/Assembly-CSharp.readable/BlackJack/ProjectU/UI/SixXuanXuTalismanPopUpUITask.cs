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

	public static SixXuanXuTalismanPopUpUITask ShowUnlockTalismanList(UIIntent p1, List<int> p2, Action<bool> p3 = null, Action p4 = null)
	{
		return StartUITask(p1, p2, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoUnlockJiFuUIPrefab.prefab", p3, p4);
	}

	public static SixXuanXuTalismanPopUpUITask ShowCarryTalismanList(UIIntent p1, List<int> p2, Action<bool> p3 = null, Action p4 = null)
	{
		return StartUITask(p1, p2, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoPopUpUIPrefab.prefab", p3, p4);
	}

	private static SixXuanXuTalismanPopUpUITask StartUITask(UIIntent p1, List<int> p2, string p3, Action<bool> p4, Action p5)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuTalismanPopUpUITask).Name);
		uIIntentReturnable.SetParam("talismanIds", (p2 == null) ? new List<int>() : new List<int>(p2));
		uIIntentReturnable.SetParam("prefabPath", p3);
		uIIntentReturnable.SetParam("onClose", p5);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as SixXuanXuTalismanPopUpUITask;
	}

	public SixXuanXuTalismanPopUpUITask(string p1)
		: base(p1)
	{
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnNewIntent(p1, p2);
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_showTalismanIds = uIIntentCustom.GetClassParam<List<int>>("talismanIds");
			string classParam = uIIntentCustom.GetClassParam<string>("prefabPath");
			if (!string.IsNullOrEmpty(classParam))
			{
				m_layerDescArray[0].m_layerResPath = classParam;
			}
			if (uIIntentCustom.TryGetParam("onClose", out var p2))
			{
				m_actionOnClose = p2 as Action;
				uIIntentCustom.RemoveParam("onClose");
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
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
