using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Framework.Managers;

public class FrameRateManager : SingletonMono<FrameRateManager>
{
	private Dictionary<EDynamicFrameRateType, int> m_Type2FrameRateDict = new Dictionary<EDynamicFrameRateType, int>();

	private Dictionary<EDynamicFrameRateType, bool> m_Type2EnableDict = new Dictionary<EDynamicFrameRateType, bool>();

	private List<EDynamicFrameRateType> m_DynamicFrameRateTypes = new List<EDynamicFrameRateType>();

	private Dictionary<EFrameRateControlMode, BaseFrameRateController> m_Mode2ControllerDict = new Dictionary<EFrameRateControlMode, BaseFrameRateController>();

	private BaseFrameRateController m_CurrentController;

	public EFrameRateControlMode FrameRateControlMode { get; private set; }

	public int TargetFrameRate { get; private set; }

	public double TargetFrameTime { get; private set; }

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_Type2FrameRateDict.set_Item(EDynamicFrameRateType.Story, 30);
		m_Type2FrameRateDict.set_Item(EDynamicFrameRateType.WebView, 30);
		m_Type2FrameRateDict.set_Item(EDynamicFrameRateType.Default, 60);
		m_Type2EnableDict.set_Item(EDynamicFrameRateType.Default, true);
		foreach (object value in Enum.GetValues(typeof(EDynamicFrameRateType)))
		{
			m_DynamicFrameRateTypes.Add((EDynamicFrameRateType)value);
		}
		m_Mode2ControllerDict.set_Item(EFrameRateControlMode.SetTargetFrameRate, (BaseFrameRateController)new SetTargetFrameRateController());
		m_Mode2ControllerDict.set_Item(EFrameRateControlMode.SleepWait, (BaseFrameRateController)new SleepWaitController());
		RefreshFrameRate();
	}

	public override void Dispose()
	{
		for (int num = m_DynamicFrameRateTypes.Count - 1; num >= 0; num--)
		{
			EDynamicFrameRateType eDynamicFrameRateType = m_DynamicFrameRateTypes.get_Item(num);
			if (eDynamicFrameRateType != EDynamicFrameRateType.Default)
			{
				m_Type2EnableDict.set_Item(eDynamicFrameRateType, false);
			}
		}
		if (m_CurrentController != null)
		{
			m_CurrentController.SetEnable(enable: false);
			m_CurrentController = null;
		}
		base.Dispose();
	}

	public void ChangeMode(EFrameRateControlMode mode)
	{
		if (FrameRateControlMode != mode && m_Mode2ControllerDict.ContainsKey(mode))
		{
			FrameRateControlMode = mode;
			if (m_CurrentController != null)
			{
				m_CurrentController.SetEnable(enable: false);
				m_CurrentController = null;
			}
			m_CurrentController = m_Mode2ControllerDict.GetValueOrDefault(mode);
			m_CurrentController.SetTargetFrameRate(TargetFrameRate, TargetFrameTime);
			m_CurrentController.SetEnable(enable: true);
		}
	}

	public void SetTargetFrameRate(int targetFrameRate)
	{
		m_Type2FrameRateDict.set_Item(EDynamicFrameRateType.Default, targetFrameRate);
		RefreshFrameRate();
	}

	public void SetDynamicFrameRateEnable(EDynamicFrameRateType rateType, bool enable)
	{
		if (CheckDynamicFrameRateValid(rateType))
		{
			m_Type2EnableDict.set_Item(rateType, enable);
			RefreshFrameRate();
		}
	}

	public void RefreshFrameRate()
	{
		for (int num = m_DynamicFrameRateTypes.Count - 1; num >= 0; num--)
		{
			EDynamicFrameRateType key = m_DynamicFrameRateTypes.get_Item(num);
			if (m_Type2EnableDict.GetValueOrDefault(key, defaultValue: false) && m_Type2FrameRateDict.TryGetValue(key, out var value))
			{
				ApplyTargetFrameRate(value);
				break;
			}
		}
	}

	private void ApplyTargetFrameRate(int targetFrameRate)
	{
		if (targetFrameRate == 0)
		{
			targetFrameRate = -1;
		}
		TargetFrameRate = targetFrameRate;
		TargetFrameTime = 1.0 / (double)targetFrameRate;
		if (m_CurrentController != null)
		{
			m_CurrentController.SetTargetFrameRate(TargetFrameRate, TargetFrameTime);
		}
		ChangeMode(GetTargetFrameMode());
	}

	private EFrameRateControlMode GetTargetFrameMode()
	{
		if (TargetFrameRate < 0 || TargetFrameRate > 60)
		{
			return EFrameRateControlMode.SetTargetFrameRate;
		}
		if (TargetFrameRate == 30 || TargetFrameRate == 60)
		{
			return EFrameRateControlMode.SetTargetFrameRate;
		}
		return EFrameRateControlMode.SleepWait;
	}

	private bool CheckDynamicFrameRateValid(EDynamicFrameRateType rateType)
	{
		if (rateType == EDynamicFrameRateType.Story)
		{
			_ = Macro.OPEN_BLOCK_SET_STORY_FRAMERATE;
			return false;
		}
		return true;
	}
}
