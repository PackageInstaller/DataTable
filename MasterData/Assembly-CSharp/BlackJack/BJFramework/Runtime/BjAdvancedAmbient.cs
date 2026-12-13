using System;
using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackJack.BJFramework.Runtime;

public class BjAdvancedAmbient : MonoBehaviour
{
	public enum AmbientPositionTypeLabel
	{
		SimpleMode,
		MultiMode
	}

	public enum AmbientTriggerMode
	{
		EnableDisable,
		TriggerEnterExit
	}

	public enum DrawAmbientAttenuationMode
	{
		None,
		ActiveOnly,
		Always
	}

	[FormerlySerializedAs("soundEvent")]
	public AK.Wwise.Event m_soundEvent = new BjWwiseEvent();

	[FormerlySerializedAs("ambientTriggerMode")]
	public AmbientTriggerMode m_ambientTriggerMode;

	[FormerlySerializedAs("ambientPositionTypeLabel")]
	public AmbientPositionTypeLabel m_ambientPositionTypeLabel;

	[FormerlySerializedAs("multiPositionType")]
	public AkMultiPositionType m_multiPositionType = AkMultiPositionType.MultiPositionType_MultiDirections;

	[FormerlySerializedAs("playOnRandomPosition")]
	public bool m_playOnRandomPosition;

	[FormerlySerializedAs("fadeInTime")]
	public uint m_fadeInTime = 500u;

	[FormerlySerializedAs("fadeOutTime")]
	public uint m_fadeOutTime = 1000u;

	public List<GameObject> m_positionGameObjects = new List<GameObject>();

	[FormerlySerializedAs("eventMaxAttenuation")]
	public float m_eventMaxAttenuation = -1f;

	public Color m_attenuationColor = new Color(1f, 0f, 0f);

	[NonSerialized]
	public DrawAmbientAttenuationMode m_drawAmbientMode;

	private uint m_playingID;

	private bool m_needUpdatePositionArray;

	public void PlaySound()
	{
		if (!IsWwiseInit())
		{
			return;
		}
		if (m_playingID == 0 && m_soundEvent != null && m_soundEvent.IsValid())
		{
			m_playingID = m_soundEvent.Post(gameObject);
			AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Pause, m_playingID, 0);
			if (m_playOnRandomPosition)
			{
				float in_fPercent = new System.Random().Next(0, 90);
				AkSoundEngine.SeekOnEvent(m_soundEvent.Id, gameObject, in_fPercent, in_bSeekToNearestMarker: false, m_playingID);
			}
			AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Resume, m_playingID, (int)m_fadeInTime);
		}
		AmbientPositionTypeLabel ambientPositionTypeLabel = m_ambientPositionTypeLabel;
		if (ambientPositionTypeLabel != AmbientPositionTypeLabel.SimpleMode && ambientPositionTypeLabel == AmbientPositionTypeLabel.MultiMode)
		{
			m_needUpdatePositionArray = true;
		}
	}

	public void StopSound()
	{
		if (IsWwiseInit() && m_playingID != 0)
		{
			AkSoundEngine.ExecuteActionOnPlayingID(AkActionOnEventType.AkActionOnEventType_Stop, m_playingID, (int)m_fadeOutTime);
			m_playingID = 0u;
		}
	}

	public bool IsPlaying()
	{
		return m_playingID != 0;
	}

	private void OnEnable()
	{
		if (IsWwiseInit() && m_ambientTriggerMode == AmbientTriggerMode.EnableDisable)
		{
			PlaySound();
		}
	}

	private void OnDisable()
	{
		if (IsWwiseInit())
		{
			StopSound();
		}
	}

	private void LateUpdate()
	{
		BuildPositionArray();
	}

	private void OnTriggerEnter(Collider _1)
	{
		if (IsWwiseInit() && m_ambientTriggerMode == AmbientTriggerMode.TriggerEnterExit && !(_1.gameObject != BjWwiseHelper.GetDefaultAudioListenerGo()))
		{
			PlaySound();
		}
	}

	private void OnTriggerExit(Collider _1)
	{
		if (IsWwiseInit() && m_ambientTriggerMode == AmbientTriggerMode.TriggerEnterExit && !(_1.gameObject != BjWwiseHelper.GetDefaultAudioListenerGo()))
		{
			StopSound();
		}
	}

	private void BuildPositionArray()
	{
		if (!IsWwiseInit() || !m_needUpdatePositionArray || m_positionGameObjects.Count <= 0)
		{
			return;
		}
		AkPositionArray akPositionArray = AkPositionArray.CreateBjPositionArray((uint)m_positionGameObjects.Count);
		foreach (GameObject positionGameObject in m_positionGameObjects)
		{
			akPositionArray.Add(positionGameObject.transform.position, positionGameObject.transform.forward, positionGameObject.transform.up);
		}
		AkSoundEngine.SetMultiplePositions(gameObject, akPositionArray, (ushort)m_positionGameObjects.Count, m_multiPositionType);
		m_needUpdatePositionArray = false;
	}

	private bool IsWwiseInit()
	{
		return AudioManager4Wwise.Instance != null;
	}
}
