using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
public class MontageSubPlayer
{
	private EventAdapter<EWorldItemPlayerEventType> m_EventAdapter;

	public string playerName;

	public bool isLoop;

	public bool isAutoStop;

	public bool defaultPlay;

	public double duration;

	public MontageAsset montageAsset;

	public List<UnityEngine.Object> bindings = new List<UnityEngine.Object>();

	public SerializedDictionary<PropertyName, UnityEngine.Object> references = new SerializedDictionary<PropertyName, UnityEngine.Object>();

	private List<MontageTrack> m_tracks = new List<MontageTrack>();

	private MontagePlayer m_player;

	private MontageUpdateContext m_updateContext;

	private float m_Speed = 1f;

	public EMontagePlayerState State { get; private set; }

	public double LastTime { get; private set; }

	public double CurTime { get; set; }

	public MontagePlayer MainPlayer => m_player;

	public MontageUpdateContext UpdateContext
	{
		get
		{
			if (m_updateContext == null)
			{
				m_updateContext = new MontageUpdateContext();
			}
			return m_updateContext;
		}
	}

	public float Speed => m_Speed;

	public void Init(MontagePlayer player)
	{
		if (m_EventAdapter == null)
		{
			m_EventAdapter = EventAdapter<EWorldItemPlayerEventType>.CreateNew();
		}
		m_player = player;
		Recycle();
		montageAsset.LoadAssets();
		MontageManager instance = MontageManager.Instance;
		for (int i = 0; i < montageAsset.data.tracks.Count; i++)
		{
			MontageTrackData montageTrackData = montageAsset.data.tracks.get_Item(i);
			MontageTrack track = instance.GetTrack(montageTrackData.GetType());
			if (track != null)
			{
				track.SetMontageSubPlayer(this);
				if (i < bindings.Count)
				{
					UnityEngine.Object binding = bindings.get_Item(i);
					track.SetBinding(binding);
				}
				track.SetTrackData(montageTrackData);
				track.SetMontageMixer(player.GenMixer(track));
				m_tracks.Add(track);
			}
		}
		State = EMontagePlayerState.Init;
		m_Speed = 1f;
	}

	public void Start()
	{
		switch (State)
		{
		case EMontagePlayerState.Init:
		case EMontagePlayerState.Stop:
		case EMontagePlayerState.End:
			ResetTime();
			State = EMontagePlayerState.Playing;
			break;
		case EMontagePlayerState.Paused:
			Resume();
			break;
		case EMontagePlayerState.Playing:
			break;
		}
	}

	public void Pause()
	{
		if (State == EMontagePlayerState.Playing)
		{
			State = EMontagePlayerState.Paused;
		}
	}

	public void Resume()
	{
		if (State == EMontagePlayerState.Paused)
		{
			State = EMontagePlayerState.Playing;
		}
	}

	public void Stop()
	{
		State = EMontagePlayerState.Stop;
		UpdateContext.StopExecute();
		ResetTime();
	}

	public void End()
	{
		State = EMontagePlayerState.End;
		CurTime = duration;
	}

	public void Update(float deltaTime)
	{
		if (State == EMontagePlayerState.Playing)
		{
			LastTime = CurTime;
			CurTime += deltaTime;
		}
		else
		{
			if (State != EMontagePlayerState.End && State != EMontagePlayerState.Paused)
			{
				return;
			}
			deltaTime = 0f;
			LastTime = CurTime;
		}
		UpdateContext.Reset();
		if (isLoop && CurTime > duration)
		{
			CurTime %= duration;
		}
		UpdateContext.frameData.deltaTime = deltaTime;
		UpdateContext.frameData.curTime = CurTime;
		UpdateContext.frameData.lastTime = LastTime;
		for (int i = 0; i < m_tracks.Count; i++)
		{
			MontageTrack montageTrack = m_tracks.get_Item(i);
			montageTrack.UpdateContext(UpdateContext);
			if (montageTrack.HasRunningClip)
			{
				montageTrack.Add2Mixer();
			}
		}
		if (CurTime > duration)
		{
			if (isLoop)
			{
				CurTime = 0.0;
			}
			else if (isAutoStop)
			{
				CurTime = 0.0;
				Stop();
				TriggerItemPlayerEvent(EWorldItemPlayerEventType.PlayEnd, null);
			}
			else
			{
				End();
				MainPlayer.SetForceTickDirty();
				TriggerItemPlayerEvent(EWorldItemPlayerEventType.PlayEnd, null);
			}
		}
	}

	public void Recycle()
	{
		ResetTime();
		UpdateContext.Reset();
		foreach (MontageTrack track in m_tracks)
		{
			ClassManager.Free(track);
		}
		m_tracks.Clear();
		m_EventAdapter?.Clear();
		m_Speed = 1f;
	}

	public void ResetTime()
	{
		LastTime = 0.0;
		CurTime = 0.0;
	}

	public void SetSpeed(float speed)
	{
		m_Speed = speed;
		if (State == EMontagePlayerState.Paused)
		{
			return;
		}
		for (int i = 0; i < bindings.Count; i++)
		{
			if (bindings.get_Item(i) is Animator animator)
			{
				animator.speed = speed;
			}
		}
	}

	public void SetTimeByRatio(double ratio)
	{
		ratio = Math.Clamp(ratio, 0.0, 1.0);
		CurTime = duration * ratio;
	}

	public void RegisterItemPlayerEvent(EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback)
	{
		m_EventAdapter?.RegisterEvent(eventType, callback);
	}

	public void UnRegisterItemPlayerEvent(EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback)
	{
		m_EventAdapter?.UnregisterEvent(eventType, callback);
	}

	public void ClearItemPlayerEvent(string stateName)
	{
		m_EventAdapter?.Clear();
	}

	public void TriggerItemPlayerEvent(EWorldItemPlayerEventType eventType, VarList varList)
	{
		m_EventAdapter?.DispatchEvent(eventType, varList);
	}
}
