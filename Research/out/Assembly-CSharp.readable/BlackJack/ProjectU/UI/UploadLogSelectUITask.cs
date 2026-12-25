using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class UploadLogSelectUITask : UITask
{
	private const int DefaultUploadDays = 3;

	private const int ThreeDays = 3;

	private const int TenDays = 10;

	private const string ParamKey_OnConfirmDays = "OnConfirmDays";

	private int m_selectedDays = 3;

	private bool m_isClosing;

	private Action<int> m_onConfirmDays;

	private UploadLogSelectUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UploadLogSelectUILayer",
			m_layerResPath = ConstDefine.m_uploadLogSelectUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UploadLogSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UploadLogSelectUIController"),
			m_ctrlName = "UploadLogSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UploadLogSelectUITask StartUITask(Action<int> p1, Action<bool> p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(UploadLogSelectUITask).Name);
		uIIntentCustom.SetParam("OnConfirmDays", p1);
		UploadLogSelectUITask obj = UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, null, p2) as UploadLogSelectUITask;
		if (obj == null)
		{
			Debug.LogError("start UploadLogSelectUITask failed.");
		}
		return obj;
	}

	public UploadLogSelectUITask(string p1)
		: base(typeof(UploadLogSelectUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnNewIntent(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UploadLogSelectUIController;
		}
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_threeToggleButton", OnThreeDaysClick);
			m_mainCtrl.SetButtonClickListener("m_tenToggleButton", OnTenDaysClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCancelClick);
		}
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.RefreshSelectedDays(m_selectedDays);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		m_onConfirmDays = null;
		base.ClearAllContextAndRes();
	}

	private void InitDataFromUIIntent(UIIntentCustom p1)
	{
		m_selectedDays = 3;
		m_isClosing = false;
		m_onConfirmDays = null;
		if (p1 != null)
		{
			m_onConfirmDays = p1.GetClassParam<Action<int>>("OnConfirmDays");
			p1.SetParam("OnConfirmDays", null);
		}
	}

	private void OnThreeDaysClick(UIControllerBase p1)
	{
		SelectDays(3);
	}

	private void OnTenDaysClick(UIControllerBase p1)
	{
		SelectDays(10);
	}

	private void SelectDays(int p1)
	{
		if (!m_isClosing && m_selectedDays != p1)
		{
			m_selectedDays = p1;
			m_mainCtrl?.RefreshSelectedDays(m_selectedDays);
		}
	}

	private void OnConfirmClick(UIControllerBase p1)
	{
		if (m_isClosing)
		{
			return;
		}
		if (!IsValidUploadDays(m_selectedDays))
		{
			Debug.LogError($"UploadLogSelectUITask invalid selectedDays: {m_selectedDays}");
			return;
		}
		int selectedDays = m_selectedDays;
		Action<int> onConfirmDays = m_onConfirmDays;
		m_onConfirmDays = null;
		CloseAndPause(() =>
		{
			if (onConfirmDays != null)
			{
				onConfirmDays(selectedDays);
			}
		});
	}

	private void OnCancelClick(UIControllerBase p1)
	{
		if (!m_isClosing)
		{
			m_onConfirmDays = null;
			CloseAndPause(null);
		}
	}

	private void CloseAndPause(Action p1)
	{
		m_isClosing = true;
		UIProcess uIProcess = ((m_mainCtrl != null) ? m_mainCtrl.GetShowOrCloseUIProcess(p1: false) : null);
		if (uIProcess == null)
		{
			Pause();
			p1?.Invoke();
			return;
		}
		PlayUIProcess(uIProcess, p2: true, (UIProcess uIProcess2, bool flag) =>
		{
			Pause();
			p1?.Invoke();
		});
	}

	private bool IsValidUploadDays(int p1)
	{
		if (p1 != 3)
		{
			return p1 == 10;
		}
		return true;
	}
}
