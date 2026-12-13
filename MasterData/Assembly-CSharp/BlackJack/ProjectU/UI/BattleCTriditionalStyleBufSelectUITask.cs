using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufSelectUITask(string _1) : UITask(typeof(BattleCTriditionalStyleBufSelectUITask).Name)
{
	private BattleCTriditionalStyleBufSelectUIController m_mainCtrl;

	private List<int> m_bufIds = new List<int>();

	private int m_newLv;

	public Action<int> EndAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleCTriditionalStyleBufSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoPrefab_ABS/SanGuoDengJiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleCTriditionalStyleBufSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCTriditionalStyleBufSelectUIController"),
			m_ctrlName = "BattleCTriditionalStyleBufSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(UIIntent _1, bool _1, int _1, List<int> _1, Action<int> _1)
	{
		UIManager.Instance.PauseUITask(typeof(BattleCTriditionalStyleBufBagUITask).Name);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BattleCTriditionalStyleBufSelectUITask).Name);
		uIIntentReturnable.SetParam("bufIds", _1);
		uIIntentReturnable.SetParam("Lv", _1);
		uIIntentReturnable.SetParam("isUp", _1);
		(UIManager.Instance.StartUITask(uIIntentReturnable, true) as BattleCTriditionalStyleBufSelectUITask).EndAction = _1;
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
		EndAction = null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		MainLayer.SetLayerPriority(100);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattleCTriditionalStyleBufSelectUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bagBtn", OnBagBtnClick);
			m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
			m_mainCtrl.OnSelectBufAction = OnSelectBufClick;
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
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			bool structParam = (m_currIntent as UIIntentCustom).GetStructParam<bool>("isUp");
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true, structParam));
		}
		m_mainCtrl.UpdatePanel(m_newLv, m_bufIds);
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		CloseWithProcess(null);
	}

	private void CloseWithProcess(Action _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				_1?.Invoke();
			}
		});
	}

	private void OnBagBtnClick(UIControllerBase _1)
	{
		BattleCTriditionalStyleBufBagUITask.StartTask(m_currIntent);
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		OnSelectBufClick(m_mainCtrl.SelectBufId);
	}

	private void OnSelectBufClick(int _1)
	{
		int num = m_bufIds.IndexOf(_1);
		if (num < 0)
		{
			Debug.LogError("bufId not in bufIds:" + _1);
			return;
		}
		if (EndAction != null)
		{
			EndAction(num);
		}
		OnBackBtnClick(null);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_bufIds.Clear();
			List<int> classParam = uIIntentCustom.GetClassParam<List<int>>("bufIds");
			if (classParam != null && classParam.Count > 0)
			{
				m_bufIds.AddRange(classParam);
			}
			m_newLv = uIIntentCustom.GetStructParam<int>("Lv");
		}
	}
}
