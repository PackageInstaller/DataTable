using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiIdentifyEffectUITask(string _1) : UITask(_1)
{
	private const string ParamCricket = "Cricket";

	private const string ParamOnClosed = "OnClosed";

	private const string ParamCatchPointId = "CatchPointId";

	private const string EffectPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuXiShuaiEffectUIPrefab.prefab";

	private bool m_isClosing;

	private Action m_onClosed;

	private TaiWuXiShuaiCricketInfo m_cricket;

	private string m_catchPointPrefabPath;

	private TaiWuXiShuaiIdentifyEffectUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiIdentifyEffectLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuXiShuaiEffectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiIdentifyEffectLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiIdentifyEffectUIController"),
			m_ctrlName = "TaiWuXiShuaiIdentifyEffectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiIdentifyEffectUITask StartUITask(TaiWuXiShuaiCricketInfo _1, Action _1 = null, int _1 = 0, Action<bool> _1 = null)
	{
		if (_1 == null)
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TaiWuXiShuaiIdentifyEffectUITask).Name);
		uIIntentCustom.SetParam("Cricket", _1);
		uIIntentCustom.SetParam("OnClosed", _1);
		uIIntentCustom.SetParam("CatchPointId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1) as TaiWuXiShuaiIdentifyEffectUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			m_cricket = uIIntentCustom.GetClassParam<TaiWuXiShuaiCricketInfo>("Cricket");
			m_onClosed = uIIntentCustom.GetClassParam<Action>("OnClosed");
			int structParam = uIIntentCustom.GetStructParam<int>("CatchPointId");
			m_catchPointPrefabPath = null;
			if (structParam > 0)
			{
				m_catchPointPrefabPath = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(structParam)?.CatchPointPrefab;
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return !string.IsNullOrEmpty(m_catchPointPrefabPath);
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		if (!string.IsNullOrEmpty(m_catchPointPrefabPath))
		{
			m_assets.Add(m_catchPointPrefabPath);
		}
		return m_assets;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = ((m_uiCtrlArray.Length != 0) ? (m_uiCtrlArray[0] as TaiWuXiShuaiIdentifyEffectUIController) : null);
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_clickButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_infoButton", OnInfoClick);
		}
	}

	protected override void UpdateView()
	{
		m_isClosing = false;
		m_mainCtrl?.Show(m_cricket, m_catchPointPrefabPath);
		bool flag = string.IsNullOrEmpty(m_catchPointPrefabPath);
		UIProcess uIProcess = m_mainCtrl?.CreateUIProcess(_1: true, flag);
		if (uIProcess != null)
		{
			PlayUIProcess(uIProcess);
		}
		m_mainCtrl?.PlayCallingSoundAfterShow(m_cricket, flag);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.StopCallingSound(_1: true);
			m_mainCtrl.SetButtonClickListener("m_clickButton", null);
			m_mainCtrl.SetButtonClickListener("m_infoButton", null);
		}
		m_cricket = null;
		m_onClosed = null;
		m_catchPointPrefabPath = null;
		m_isClosing = false;
		base.ClearAllContextAndRes();
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		Close();
	}

	private void OnInfoClick(UIControllerBase _1)
	{
		TaiWuXiShuaiDescUITask.StartUITask(m_cricket, m_mainCtrl.m_infoButton.gameObject);
	}

	private void Close()
	{
		if (m_isClosing)
		{
			return;
		}
		m_isClosing = true;
		m_mainCtrl?.StopCallingSound();
		UIProcess uIProcess = m_mainCtrl?.CreateUIProcess(false, false);
		if (uIProcess != null)
		{
			PlayUIProcess(uIProcess, _1: true, delegate
			{
				OnCloseFinished();
			});
		}
		else
		{
			OnCloseFinished();
		}
	}

	private void OnCloseFinished()
	{
		Action onClosed = m_onClosed;
		m_onClosed = null;
		Stop();
		onClosed?.Invoke();
	}
}
