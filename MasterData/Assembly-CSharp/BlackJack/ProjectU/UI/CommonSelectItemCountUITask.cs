using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CommonSelectItemCountUITask(string _1) : UITask(_1)
{
	private CommonSelectItemCountUIController m_mainCtrl;

	private int m_curCount;

	private int m_maxCount;

	private const string ParamKey_MaxCount = "MaxCount";

	private const string ParamKey_SelectCount = "SelectCount";

	private const string ParamKey_EventOnUseReturn = "EventOnUseReturn";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonSelectItemCountUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/UseItemUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonSelectItemCountUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonSelectItemCountUIController"),
			m_ctrlName = "CommonSelectItemCountUIController"
		}
	};

	public static string TaskName = "CommonSelectItemCountUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action<int> EventOnUseReturn;

	public static CommonSelectItemCountUITask StartUITask(int _1, Action<int> _1, int _1 = 1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, TaskName);
		uIIntentReturnable.SetParam("MaxCount", _1);
		uIIntentReturnable.SetParam("EventOnUseReturn", _1);
		uIIntentReturnable.SetParam("SelectCount", _1);
		CommonSelectItemCountUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as CommonSelectItemCountUITask;
		if (obj == null)
		{
			Debug.LogError("CommonSelectItemCountUITask.StartUITask start fail");
		}
		return obj;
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
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_addButton", null);
			m_mainCtrl.SetButtonClickListener("m_reduceButton", null);
			m_mainCtrl.SetButtonClickListener("m_maxButton", null);
			m_mainCtrl.SetButtonClickListener("m_useButton", null);
			m_mainCtrl.EventOnFieldTextChange -= OnFieldTextChanged;
			EventOnUseReturn = null;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CommonSelectItemCountUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_addButton", OnAddButtonClick);
			m_mainCtrl.SetButtonClickListener("m_reduceButton", OnReduceButtonClick);
			m_mainCtrl.SetButtonClickListener("m_maxButton", OnMaxButtonClick);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnUseButtonClick);
			m_mainCtrl.EventOnFieldTextChange += OnFieldTextChanged;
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
		if (m_curCount <= 0)
		{
			m_curCount = 1;
		}
		else if (m_curCount > m_maxCount)
		{
			m_curCount = m_maxCount;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdateCountText(m_curCount, m_maxCount);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnAddButtonClick(UIControllerBase _1)
	{
		m_curCount++;
		EnsureCount();
		m_mainCtrl.UpdateCountText(m_curCount, m_maxCount);
	}

	private void OnReduceButtonClick(UIControllerBase _1)
	{
		m_curCount--;
		EnsureCount();
		m_mainCtrl.UpdateCountText(m_curCount, m_maxCount);
	}

	private void OnMaxButtonClick(UIControllerBase _1)
	{
		m_curCount = m_maxCount;
		m_mainCtrl.UpdateCountText(m_maxCount, m_maxCount);
	}

	private void OnUseButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			EnsureCount();
			if (EventOnUseReturn != null)
			{
				EventOnUseReturn(m_curCount);
			}
		});
	}

	private void OnFieldTextChanged(int _1)
	{
		m_curCount = _1;
		EnsureCount();
		m_mainCtrl.UpdateCountText(m_curCount, m_maxCount);
	}

	private void EnsureCount()
	{
		if (m_curCount > m_maxCount)
		{
			m_curCount = m_maxCount;
		}
		if (m_curCount <= 0)
		{
			m_curCount = 1;
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_maxCount = uIIntentCustom.GetStructParam<int>("MaxCount");
			m_curCount = uIIntentCustom.GetStructParam<int>("SelectCount");
			EventOnUseReturn = null;
			EventOnUseReturn += uIIntentCustom.GetClassParam<Action<int>>("EventOnUseReturn");
		}
	}
}
