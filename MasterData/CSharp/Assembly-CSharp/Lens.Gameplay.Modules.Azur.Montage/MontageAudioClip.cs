using AK.Wwise;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageAudioClip : MontageClip
{
	private AudioSourceWrap m_SourceWrap;

	private AkTimelineEventData m_AkEvent;

	private MontagePlayer m_Player;

	private PropertyName m_ExposedName;

	private Transform m_ExposedGameObject;

	private bool m_IsInitialized;

	private bool m_IsOver;

	private const uint CallbackFlags = 1u;

	public override void OnEnter()
	{
		base.OnEnter();
		m_IsInitialized = false;
		m_IsOver = false;
		m_ExposedGameObject = null;
		if (!(ClipData is MontageAudioClipData montageAudioClipData))
		{
			return;
		}
		m_AkEvent = montageAudioClipData.akTimelineEventData;
		m_ExposedName = montageAudioClipData.exposedName;
		m_SourceWrap = AudioManager.CreateSource(m_AkEvent.eventName);
		m_SourceWrap.SetStopTransitionDuration(m_AkEvent.stopTransitionDuration);
		m_Player = GetPlayer();
		if ((bool)m_Player)
		{
			m_SourceWrap.SetAudioGameObject(m_Player.gameObject);
			if (Application.isPlaying)
			{
				m_SourceWrap.SetPositionTransform(m_Player.transform);
			}
			Object obj = null;
			foreach (MontageSubPlayer subPlayer in m_Player.subPlayers)
			{
				subPlayer.references.TryGetValue(m_ExposedName, out var value);
				if ((object)value != null)
				{
					obj = value;
					break;
				}
			}
			if (obj != null)
			{
				m_ExposedGameObject = obj as Transform;
			}
		}
		m_SourceWrap.SetPostFlag(1u);
		m_SourceWrap.SetOutSideCallback(CallbackHandler);
		if (!m_IsInitialized)
		{
			if (m_ExposedGameObject != null)
			{
				m_SourceWrap.SetPositionTransform(m_ExposedGameObject);
			}
			m_SourceWrap.Play();
			m_IsInitialized = true;
		}
	}

	public override void OnUpdate(MontageFrameData frameData)
	{
		base.OnUpdate(frameData);
		if (!m_SourceWrap.IsValid())
		{
			return;
		}
		if (!m_SourceWrap.SourceEntity.EventName.Equals(m_AkEvent.eventName))
		{
			AudioManager.FreeSource(m_SourceWrap);
			m_SourceWrap = default;
			return;
		}
		if (m_AkEvent.seekType == AkTimelineEventSeekType.OnceSeek && !m_SourceWrap.IsSeek())
		{
			m_SourceWrap.SeekOnEvent((float)frameData.curTime);
		}
		if (m_AkEvent.seekType == AkTimelineEventSeekType.UpdateSeek)
		{
			m_SourceWrap.SeekOnEvent((float)frameData.curTime);
		}
	}

	public override void OnLeave()
	{
		base.OnLeave();
		m_IsInitialized = false;
		m_IsOver = false;
		if (m_SourceWrap.IsValid())
		{
			AudioManager.FreeSource(m_SourceWrap);
			m_SourceWrap = default;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_ExposedGameObject = null;
		if (m_SourceWrap.IsValid())
		{
			AudioManager.FreeSource(m_SourceWrap);
			m_SourceWrap = default;
		}
	}

	private void CallbackHandler(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
	{
		if (in_type == AkCallbackType.AK_EndOfEvent)
		{
			m_IsOver = true;
		}
	}
}
