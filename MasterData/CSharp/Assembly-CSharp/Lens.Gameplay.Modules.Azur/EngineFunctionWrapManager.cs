using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.Azur;

public class EngineFunctionWrapManager : BasePlay
{
	private class EEngineFunctionBooleanData
	{
		private int m_Count;

		private Action m_OnTurnOn;

		private Action m_OnTurnOff;

		public int count => m_Count;

		public EEngineFunctionBooleanData(Action onTurnOn, Action onTurnOff)
		{
			m_OnTurnOn = onTurnOn;
			m_OnTurnOff = onTurnOff;
		}

		public void Increase()
		{
			bool flag = m_Count == 0;
			m_Count++;
			if (flag)
			{
				m_OnTurnOn?.Invoke();
			}
		}

		public void Decrease()
		{
			if (m_Count > 0)
			{
				m_Count--;
				if (m_Count == 0)
				{
					m_OnTurnOff?.Invoke();
				}
			}
		}

		public void OnClear()
		{
			if (m_Count > 0)
			{
				m_OnTurnOff?.Invoke();
			}
			m_Count = 0;
			m_OnTurnOn = null;
			m_OnTurnOff = null;
		}
	}

	private Dictionary<EEngineFunctionBoolean, EEngineFunctionBooleanData> m_BooleanDataMap;

	private bool m_CameraNoDampingTransitioning;

	private bool m_CameraNoDampingOverrideApplied;

	private Vector3 m_CameraNoDampingFrom = Vector3.zero;

	private const float C_CAMERA_NO_DAMPING_FROM = 0.5f;

	private const float C_CAMERA_NO_DAMPING_TRANSITION_TIME = 1.5f;

	private float m_CameraNoDampingTransitionTimer;

	protected override void OnCreate()
	{
		m_BooleanDataMap = new Dictionary<EEngineFunctionBoolean, EEngineFunctionBooleanData>(2);
		InitBooleanDataMap();
	}

	protected override void OnDispose()
	{
		if (m_BooleanDataMap == null)
		{
			return;
		}
		foreach (KeyValuePair<EEngineFunctionBoolean, EEngineFunctionBooleanData> item in m_BooleanDataMap)
		{
			item.Value.OnClear();
		}
		m_BooleanDataMap.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		UpdateForCameraNoDamping(deltaTime);
	}

	public void EnableEngineFunction(EEngineFunctionBoolean function)
	{
		if (m_BooleanDataMap.TryGetValue(function, out var value))
		{
			value.Increase();
		}
	}

	public void DisableEngineFunction(EEngineFunctionBoolean function)
	{
		if (m_BooleanDataMap.TryGetValue(function, out var value))
		{
			value.Decrease();
		}
	}

	private void InitBooleanDataMap()
	{
		m_BooleanDataMap.set_Item(EEngineFunctionBoolean.ShadowForceUpdate, new EEngineFunctionBooleanData(EnableShadowForceUpdate, DisableShadowForceUpdate));
		m_BooleanDataMap.set_Item(EEngineFunctionBoolean.CameraNoDamping, new EEngineFunctionBooleanData(EnableCameraNoDamping, DisableCameraNoDamping));
	}

	private void EnableShadowForceUpdate()
	{
		UniversalRenderPipeline.SetCsmRuntimeDynamicObjectsShadow(enable: true);
	}

	private void DisableShadowForceUpdate()
	{
		UniversalRenderPipeline.SetCsmRuntimeDynamicObjectsShadow(enable: false);
	}

	private void UpdateForCameraNoDamping(float dt)
	{
		if (m_CameraNoDampingTransitioning)
		{
			m_CameraNoDampingTransitionTimer -= dt;
			m_CameraNoDampingTransitionTimer = Mathf.Max(0f, m_CameraNoDampingTransitionTimer);
			float t = 1f - m_CameraNoDampingTransitionTimer / 1.5f;
			Vector3 dampingOverride = Vector3.Lerp(m_CameraNoDampingFrom, Vector3.zero, t);
			if (m_CameraNoDampingOverrideApplied && CameraManager.IsDampingOverridden)
			{
				CameraManager.CancelDampingOverride();
				m_CameraNoDampingOverrideApplied = false;
			}
			CameraManager.SetDampingOverride(dampingOverride);
			m_CameraNoDampingOverrideApplied = true;
			if (m_CameraNoDampingTransitionTimer <= 0f)
			{
				m_CameraNoDampingTransitioning = false;
			}
		}
	}

	private void EnableCameraNoDamping()
	{
		m_CameraNoDampingTransitioning = true;
		m_CameraNoDampingFrom = new Vector3(0.5f, 0.5f, 0.5f);
		m_CameraNoDampingTransitionTimer = 1.5f;
		if (m_CameraNoDampingOverrideApplied && CameraManager.IsDampingOverridden)
		{
			CameraManager.CancelDampingOverride();
			m_CameraNoDampingOverrideApplied = false;
		}
		CameraManager.SetDampingOverride(m_CameraNoDampingFrom);
		m_CameraNoDampingOverrideApplied = true;
	}

	private void DisableCameraNoDamping()
	{
		m_CameraNoDampingTransitioning = false;
		m_CameraNoDampingTransitionTimer = 0f;
		if (m_CameraNoDampingOverrideApplied)
		{
			CameraManager.CancelDampingOverride();
		}
		m_CameraNoDampingOverrideApplied = false;
	}
}
