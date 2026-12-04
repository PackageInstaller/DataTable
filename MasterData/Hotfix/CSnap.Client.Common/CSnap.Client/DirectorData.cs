using System;
using System.Collections.Generic;
using CSnap.Core;
using Cinemachine;
using MagicaCloth;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CSnap.Client;

public class DirectorData
{
	private Dictionary<UnityEngine.Object, UnityEngine.Object> _initialBindings;

	private bool _isPlaying;

	private bool _isPausing;

	private List<CinemachineVirtualCamera> cineCameraList;

	private float cameraNearClip;

	private float cameraFarClip = 40f;

	public string m_prefabName { get; private set; }

	public PlayableDirector m_director { get; private set; }

	public Action m_completionCallback { get; set; }

	public DirectorData(string prefabName, PlayableDirector director)
	{
		m_prefabName = prefabName;
		m_director = director;
		RecordInitialBindings();
		m_director.stopped += HandleStoppedEvent;
		m_director.paused += HandlePausedEvent;
		_isPlaying = false;
		_isPausing = false;
		InitCamera();
	}

	private void RecordInitialBindings()
	{
		_initialBindings = new Dictionary<UnityEngine.Object, UnityEngine.Object>();
		foreach (PlayableBinding output in m_director.playableAsset.outputs)
		{
			UnityEngine.Object sourceObject = output.sourceObject;
			_ = sourceObject != null;
			_initialBindings.set_Item(sourceObject, m_director.GetGenericBinding(sourceObject));
		}
		CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdate);
	}

	public void ResetBindings()
	{
		if (!(m_director == null))
		{
			m_director.time = 0.0;
		}
	}

	public void ClearBindings()
	{
		m_director.stopped -= HandleStoppedEvent;
		CinemachineCore.CameraUpdatedEvent.RemoveAllListeners();
		ResetBindings();
	}

	public void Play()
	{
		if (m_director != null)
		{
			m_director.Play();
			_isPlaying = true;
			_isPausing = false;
			Signals.Get<SceneLightBackLightShow>().Dispatch(arg1: false);
			Signals.Get<TimelinePlayStart>().Dispatch();
			if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = false;
			}
			cameraNearClip = Camera.main.nearClipPlane;
			cameraFarClip = Camera.main.farClipPlane;
		}
	}

	public float CalculateFOV(float originalFOV)
	{
		float num = (float)(1920 * Screen.height) / (float)(1080 * Screen.width);
		if (num < 1f)
		{
			return originalFOV;
		}
		return Mathf.Atan(Mathf.Tan(originalFOV * (MathF.PI / 180f) * 0.5f) * num) * 2f * 57.29578f;
	}

	private void OnCameraUpdate(CinemachineBrain brain)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = brain.ActiveVirtualCamera as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera == null)
		{
			return;
		}
		for (int i = 0; i < cineCameraList.Count; i++)
		{
			if (cineCameraList.get_Item(i) != null && cineCameraList.get_Item(i).name == cinemachineVirtualCamera.name)
			{
				float fieldOfView = CalculateFOV(cinemachineVirtualCamera.gameObject.GetComponent<Camera>().fieldOfView);
				cinemachineVirtualCamera.m_Lens.FieldOfView = fieldOfView;
				break;
			}
		}
	}

	public void Stop()
	{
		if (m_director != null && (_isPlaying || _isPausing))
		{
			_isPlaying = false;
			_isPausing = false;
		}
		if (m_director != null)
		{
			Signals.Get<TimelinePlayInterrupt>().Dispatch();
			StopWwiseAudio();
			m_director.Stop();
		}
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdate);
	}

	private void StopWwiseAudio()
	{
		foreach (PlayableBinding output in m_director.playableAsset.outputs)
		{
			if (!(output.sourceObject is WwiseEventTrack wwiseEventTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in wwiseEventTrack.GetClips())
			{
				(clip.asset as WwiseEventAsset).GetBehaviour().StopPlayingAudio();
			}
		}
	}

	public void Pause()
	{
		if (m_director != null && !_isPausing)
		{
			m_director.Pause();
		}
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdate);
	}

	public void Resume()
	{
		if (m_director != null)
		{
			m_director.Resume();
		}
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdate);
	}

	public UnityEngine.Object GetBinding(string trackName)
	{
		if (m_director != null)
		{
			foreach (PlayableBinding output in m_director.playableAsset.outputs)
			{
				if (output.streamName == trackName)
				{
					return m_director.GetGenericBinding(output.sourceObject);
				}
			}
		}
		return null;
	}

	public void SetBinding(string trackName, UnityEngine.Object obj)
	{
		if (!(m_director != null))
		{
			return;
		}
		foreach (PlayableBinding output in m_director.playableAsset.outputs)
		{
			if (output.streamName == trackName)
			{
				m_director.SetGenericBinding(output.sourceObject, obj);
				break;
			}
		}
	}

	private void InitCamera()
	{
		if (cineCameraList == null)
		{
			cineCameraList = CollectionPool<List<CinemachineVirtualCamera>, CinemachineVirtualCamera>.Get();
		}
		else
		{
			cineCameraList.Clear();
		}
		Camera[] componentsInChildren = m_director.transform.GetComponentsInChildren<Camera>(includeInactive: true);
		foreach (Camera camera in componentsInChildren)
		{
			camera.enabled = false;
			CinemachineVirtualCamera cinemachineVirtualCamera = camera.gameObject.GetComponent<CinemachineVirtualCamera>();
			if (cinemachineVirtualCamera == null)
			{
				cinemachineVirtualCamera = camera.gameObject.AddComponent<CinemachineVirtualCamera>();
			}
			cinemachineVirtualCamera.m_Lens.FieldOfView = camera.fieldOfView;
			cinemachineVirtualCamera.m_Lens.NearClipPlane = 0.01f;
			cinemachineVirtualCamera.m_Lens.FarClipPlane = 200f;
			cineCameraList.Add(cinemachineVirtualCamera);
		}
	}

	public void ClearData()
	{
		m_completionCallback = null;
		ClearBindings();
	}

	public bool IsPlaying()
	{
		return _isPlaying;
	}

	private void HandleStoppedEvent(PlayableDirector director)
	{
		_isPlaying = false;
		_isPausing = false;
		m_completionCallback?.Invoke();
		MonoSingleton<TimelineManager>.Instance.HandleDirectorStop(this);
		Signals.Get<TimelinePlayStop>().Dispatch();
		Signals.Get<SceneLightBackLightShow>().Dispatch(arg1: true);
	}

	private void HandlePausedEvent(PlayableDirector director)
	{
		_isPlaying = false;
		_isPausing = true;
	}

	public void Dispose()
	{
		ClearData();
		ClearBindings();
		if (m_director != null)
		{
			m_director.playableAsset = null;
			m_director = null;
		}
		m_prefabName = null;
	}
}
