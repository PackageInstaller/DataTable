using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Framework.Managers;

[Serializable]
public class RecordSingleAxisValue : IRecordValue, IInputActionRecord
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
	private float m_value;

	public float frameTime => m_frameTime;

	public string actionName => m_actionName;

	public float value => m_value;

	public int legacyKeyType => m_legacyKeyType;

	public RecordSingleAxisValue(float frameTime, string actionName, float value)
	{
		m_frameTime = frameTime;
		m_legacyKeyType = -1;
		m_actionName = actionName;
		m_value = value;
	}

	public bool TryGetKeyType(out InputManager.EInputSingleAxisType keyType)
	{
		if (InputManager.TryGetSingleAxisType(m_actionName, out keyType))
		{
			return true;
		}
		if (Enum.IsDefined(typeof(InputManager.EInputSingleAxisType), m_legacyKeyType))
		{
			keyType = (InputManager.EInputSingleAxisType)m_legacyKeyType;
			string text;
			return InputManager.TryGetActionName(keyType, out text);
		}
		keyType = InputManager.EInputSingleAxisType.None;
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
			Debug.LogError("Skip invalid recorded single-axis action '" + m_actionName + "'.");
		}
		else
		{
			inputManager.OnSingleAxisEvent(keyType, value);
		}
	}
}
