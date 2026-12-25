using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LockUITask(string p1) : UITask(typeof(LockUITask).Name)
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
		UIIntentCustom p = new UIIntentCustom("LockUITask");
		if (!(UIManager.Instance.StartUITask(p) is LockUITask result))
		{
			Debug.LogError("start LockUITask error! ");
			return null;
		}
		return result;
	}

	public static void ShowLockUI(LockUIType p1 = LockUIType.NetLock, float? p2 = null, float? p3 = null)
	{
		if (m_instance == null)
		{
			Debug.LogError("LockUITask ,instane is Error, can not show !");
			return;
		}
		Debug.Log("LockUITask ShowLockUI!");
		int num = 86400;
		if (p3.HasValue && p3.Value > (float)num)
		{
			p3 = num;
		}
		if (p2.HasValue && p2.Value > (float)num)
		{
			p2 = num;
		}
		m_instance.ShowLockType(p1);
		if (p2.HasValue)
		{
			m_instance.m_delayShowNetTime = p2.Value;
		}
		if (p3.HasValue)
		{
			m_instance.m_delayTime = p3.Value;
			m_instance.m_delayOutTime = DateTime.Now.AddSeconds(p3.Value);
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

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_isInTaskPool = false;
		m_instance = this;
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2 = null)
	{
		return base.OnResume(p1, p2);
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
				m_mainCtrl.SetNetLockBgActive(p1: true);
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

	private void ShowLockType(LockUIType p1)
	{
		m_lockType = p1;
		UpdateLockUI();
		m_delayTime = ((p1 == LockUIType.None) ? 0f : 10f);
		m_delayShowNetTime = ((p1 == LockUIType.None) ? 0f : 1.9f);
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
