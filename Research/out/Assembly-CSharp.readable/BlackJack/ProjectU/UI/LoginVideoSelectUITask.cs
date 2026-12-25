using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class LoginVideoSelectUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LoginVideoSelectUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LoginPrefab_ABS/ToggleVideoUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LoginVideoSelectUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LoginVideoSelectUICtrl"),
			m_ctrlName = ""
		}
	};

	private LoginVideoSelectUICtrl m_mainCtrl;

	private int[] m_configs;

	private int m_selectIndex;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LoginVideoSelectUITask StartTask(UIIntent p1 = null)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(LoginVideoSelectUITask).Name);
		return UIManager.Instance.StartUITask(p2) as LoginVideoSelectUITask;
	}

	public LoginVideoSelectUITask(string p1)
		: base(typeof(LoginVideoSelectUITask).Name)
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as LoginVideoSelectUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnToggleClick = OnIndexSelect;
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseClick);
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
		m_configs = new int[2] { 9999997, 9999999 };
		m_selectIndex = ((LocalConfig.Instance.Data.LoginVideoId != 9999997) ? 1 : 0);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_configs, m_selectIndex);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
	}

	private void OnIndexSelect(int p1)
	{
		if (m_configs.IsNullOrEmpty())
		{
			Debug.LogError("video data error");
			return;
		}
		if (p1 >= m_configs.Length)
		{
			Debug.LogError($"index error data:{p1}");
			return;
		}
		LocalConfig.Instance.Data.LoginVideoId = m_configs[p1];
		LocalConfig.Instance.Apply();
		LocalConfig.Instance.Save();
		m_selectIndex = p1;
		StartUpdatePipeLine();
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
