using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class AFKCheckComp
{
	private float m_CheckInterval = 1f;

	private CSProtoIDType m_HeartBeatMsgId;

	private float m_CurTime;

	private bool m_StartFlag;

	private bool m_OperatedFlag;

	private HashSet<EInputKeyType> m_RegistKeys = new HashSet<EInputKeyType>();

	private List<EInputKeyType> m_DefInput = new List<EInputKeyType>
	{
		EInputKeyType.EMainBack,
		EInputKeyType.EMainAttack,
		EInputKeyType.EMainSkill,
		EInputKeyType.EMainEvade,
		EInputKeyType.EMainJump
	};

	public void Init(CSProtoIDType hbMsgId, float checkInterval = 1f)
	{
		m_HeartBeatMsgId = hbMsgId;
		m_CheckInterval = checkInterval;
		if (checkInterval < 0.1f)
		{
			MJLog.LogError("AFKCheckComp checkInterval is too small [{0}]", checkInterval);
		}
	}

	private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
	{
		if (eventPtr.IsA<StateEvent>() || eventPtr.IsA<DeltaStateEvent>())
		{
			SetOperated();
		}
	}

	private void RegistAxis()
	{
		InputManager.AddAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnInputMove);
	}

	private void OnInputMove(Vector2 axis)
	{
		SetOperated();
	}

	private void SetInputListener(List<EInputKeyType> inputKeys)
	{
		if (inputKeys == null)
		{
			return;
		}
		foreach (EInputKeyType registKey in m_RegistKeys)
		{
			InputManager.RemoveKeyListener(registKey, OnInputKey);
		}
		m_RegistKeys.Clear();
		foreach (EInputKeyType inputKey in inputKeys)
		{
			if (m_RegistKeys.Add(inputKey))
			{
				InputManager.AddKeyListener(inputKey, OnInputKey);
			}
		}
	}

	private void OnInputKey(bool ispress)
	{
		SetOperated();
	}

	public void StartCheck()
	{
		if (!m_StartFlag)
		{
			InputSystem.onEvent -= new Action<InputEventPtr, InputDevice>(OnInputEvent);
			InputSystem.onEvent += new Action<InputEventPtr, InputDevice>(OnInputEvent);
			m_StartFlag = true;
			m_OperatedFlag = false;
			m_CurTime = GetCurrentTime();
		}
	}

	public void ManualOperation()
	{
		SetOperated();
	}

	public void Update()
	{
		if (!m_StartFlag)
		{
			return;
		}
		float currentTime = GetCurrentTime();
		if (currentTime - m_CurTime > m_CheckInterval)
		{
			m_CurTime = currentTime;
			if (m_OperatedFlag)
			{
				m_OperatedFlag = false;
				SendMsg();
			}
		}
	}

	public void Dispose()
	{
		m_StartFlag = false;
		foreach (EInputKeyType registKey in m_RegistKeys)
		{
			InputManager.RemoveKeyListener(registKey, OnInputKey);
		}
		m_RegistKeys.Clear();
		InputSystem.onEvent -= new Action<InputEventPtr, InputDevice>(OnInputEvent);
	}

	private void SetOperated()
	{
		m_OperatedFlag = true;
	}

	private float GetCurrentTime()
	{
		return Time.realtimeSinceStartup;
	}

	private void SendMsg()
	{
		NetManager.SendMessage(m_HeartBeatMsgId);
	}
}
