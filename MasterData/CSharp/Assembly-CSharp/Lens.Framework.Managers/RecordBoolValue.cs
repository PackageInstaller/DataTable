using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Framework.Managers;

[Serializable]
public class RecordBoolValue : IRecordValue, IInputActionRecord
{
	[SerializeField]
	private float m_frameTime;

	[FormerlySerializedAs("m_keyType")]
	[SerializeField]
	[HideInInspector]
	private int m_legacyKeyType = -1;

	[SerializeField]
	private string m_actionName;

	[SerializeField]
	private bool m_value;

	public float frameTime => m_frameTime;

	public string actionName => m_actionName;

	public bool value => m_value;

	public bool isLegacyNoOp
	{
		get
		{
			if (string.IsNullOrEmpty(m_actionName) && m_legacyKeyType == 0)
			{
				return !m_value;
			}
			return false;
		}
	}

	public int legacyKeyType => m_legacyKeyType;

	public RecordBoolValue(float frameTime, string actionName, bool value)
	{
		m_frameTime = frameTime;
		m_legacyKeyType = -1;
		m_actionName = actionName;
		m_value = value;
	}

	public bool TryGetKeyType(out EInputKeyType keyType)
	{
		if (InputManager.TryGetKeyType(m_actionName, out keyType))
		{
			return true;
		}
		if (Enum.IsDefined(typeof(EInputKeyType), m_legacyKeyType))
		{
			keyType = (EInputKeyType)m_legacyKeyType;
			string text;
			return InputManager.TryGetActionName(keyType, out text);
		}
		keyType = EInputKeyType.None;
		return false;
	}

	public void MigrateActionName(string actionName)
	{
		m_actionName = actionName;
		m_legacyKeyType = -1;
	}

	public bool Validate()
	{
		if (!TryGetKeyType(out var keyType))
		{
			return false;
		}
		if (InputManager.TryGetActionName(keyType, out var text))
		{
			return text == m_actionName;
		}
		return false;
	}

	public void Playback(InputManager inputManager)
	{
		if (!TryGetKeyType(out var keyType))
		{
			Debug.LogError("Skip invalid recorded input action '" + m_actionName + "'.");
		}
		else
		{
			inputManager.OnKeyEvent(keyType, value);
		}
	}
}
