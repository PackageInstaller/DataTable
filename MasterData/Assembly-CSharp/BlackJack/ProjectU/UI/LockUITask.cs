using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LockUITask(string _1) : UITask(typeof(LockUITask).Name)
{
	private static LockUITask m_instance;

	private LockUIController m_mainCtrl;

	private LockUIType m_lockType;

	private float m_delayTime;

	private float m_delayShowNetTime;

	private DateTime m_delayOutTime = DateTime.MinValue;

	private const float MTotalTime = 10f;

	private const float MTotalNetTime = 1.9f;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LockUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/LockUI.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LockUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LockUIController"),
			m_ctrlName = "LockUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LockUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("LockUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is LockUITask result))
		{
			Debug.LogError("start LockUITask error! ");
			return null;
		}
		return result;
	}

	public static void ShowLockUI(LockUIType _1 = LockUIType.NetLock, float? _1 = null, float? _1 = null)
	{
		if (m_instance == null)
		{
			Debug.LogError("LockUITask ,instane is Error, can not show !");
			return;
		}
		Debug.Log("LockUITask ShowLockUI!");
		int num = 86400;
		if (_1.HasValue && _1.Value > (float)num)
		{
			_1 = num;
		}
		if (_1.HasValue && _1.Value > (float)num)
		{
			_1 = num;
		}
		m_instance.ShowLockType(_1);
		if (_1.HasValue)
		{
			m_instance.m_delayShowNetTime = _1.Value;
		}
		if (_1.HasValue)
		{
			m_instance.m_delayTime = _1.Value;
			m_instance.m_delayOutTime = DateTime.Now.AddSeconds(_1.Value);
		}
	}

	public static void HideLockUI()
	{
		if (m_instance == null)
		{
			Debug.LogError("LockUITask ,instane is Error, can not Hide !");
			return;
		}
		m_instance.Hide();
		Debug.Log("LockUITask HideLockUI!");
	}

	public static bool IsLockUI()
	{
		if (m_instance != null)
		{
			return m_instance.m_lockType != LockUIType.None;
		}
		return false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_isInTaskPool = false;
		m_instance = this;
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1 = null)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		m_instance = null;
		base.OnStop();
	}

	protected override void OnTick()
	{
		if (m_lockType != LockUIType.None)
		{
			m_delayTime -= Time.deltaTime;
			m_delayShowNetTime -= Time.deltaTime;
			if (DateTime.Now > m_delayOutTime)
			{
				Hide();
			}
			if (m_mainCtrl != null && m_lockType == LockUIType.NetLock && m_delayShowNetTime <= 0f)
			{
				m_mainCtrl.SetNetLockBgActive(_1: true);
			}
			base.OnTick();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UpdateView()
	{
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as LockUIController;
			UIUtility.SetLayerProperty(m_layerArray[0], 150);
			UpdateLockUI();
		}
	}

	private void ShowLockType(LockUIType _1)
	{
		m_lockType = _1;
		UpdateLockUI();
		m_delayTime = ((_1 == LockUIType.None) ? 0f : 10f);
		m_delayShowNetTime = ((_1 == LockUIType.None) ? 0f : 1.9f);
		m_delayOutTime = DateTime.Now.AddSeconds(m_delayTime);
	}

	public void Hide()
	{
		m_lockType = LockUIType.None;
		UpdateLockUI();
		m_delayTime = 0f;
	}

	private void UpdateLockUI()
	{
		if (!(m_mainCtrl == null))
		{
			if (m_lockType != LockUIType.None)
			{
				m_mainCtrl.ShowDisableInput(m_lockType);
			}
			else
			{
				m_mainCtrl.HideDisableInPut();
			}
		}
	}
}
