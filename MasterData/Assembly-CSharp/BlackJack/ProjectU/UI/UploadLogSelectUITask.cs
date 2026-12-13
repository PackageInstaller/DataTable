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

	public static UploadLogSelectUITask StartUITask(Action<int> _1, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(UploadLogSelectUITask).Name);
		uIIntentCustom.SetParam("OnConfirmDays", _1);
		UploadLogSelectUITask obj = UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, null, _1) as UploadLogSelectUITask;
		if (obj == null)
		{
			Debug.LogError("start UploadLogSelectUITask failed.");
		}
		return obj;
	}

	public UploadLogSelectUITask(string _1)
		: base(typeof(UploadLogSelectUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnNewIntent(_1, _1);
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		m_onConfirmDays = null;
		base.ClearAllContextAndRes();
	}

	private void InitDataFromUIIntent(UIIntentCustom _1)
	{
		m_selectedDays = 3;
		m_isClosing = false;
		m_onConfirmDays = null;
		if (_1 != null)
		{
			m_onConfirmDays = _1.GetClassParam<Action<int>>("OnConfirmDays");
			_1.SetParam("OnConfirmDays", null);
		}
	}

	private void OnThreeDaysClick(UIControllerBase _1)
	{
		SelectDays(3);
	}

	private void OnTenDaysClick(UIControllerBase _1)
	{
		SelectDays(10);
	}

	private void SelectDays(int _1)
	{
		if (!m_isClosing && m_selectedDays != _1)
		{
			m_selectedDays = _1;
			m_mainCtrl?.RefreshSelectedDays(m_selectedDays);
		}
	}

	private void OnConfirmClick(UIControllerBase _1)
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

	private void OnCancelClick(UIControllerBase _1)
	{
		if (!m_isClosing)
		{
			m_onConfirmDays = null;
			CloseAndPause(null);
		}
	}

	private void CloseAndPause(Action _1)
	{
		m_isClosing = true;
		UIProcess uIProcess = ((m_mainCtrl != null) ? m_mainCtrl.GetShowOrCloseUIProcess(_1: false) : null);
		if (uIProcess == null)
		{
			Pause();
			_1?.Invoke();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Pause();
			_1?.Invoke();
		});
	}

	private bool IsValidUploadDays(int _1)
	{
		if (_1 != 3)
		{
			return _1 == 10;
		}
		return true;
	}
}
