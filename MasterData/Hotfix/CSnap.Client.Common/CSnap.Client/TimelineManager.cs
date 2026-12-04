#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CSnap.Client;

public class TimelineManager : MonoSingleton<TimelineManager>
{
	public bool bIsGM;

	private Dictionary<string, PlayableDirector> _directorPools = new Dictionary<string, PlayableDirector>();

	private bool hasRoleAnim;

	private string roleAnimName = "RoleAnim";

	private AnimationTrack animTrackGM;

	private List<GameObject> lightList;

	public DirectorData GetDirectorData(string prefabName, bool bBindAsset = false, Action onCompleted = null, Transform parentTransform = null, bool autoPlay = true)
	{
		if (string.IsNullOrEmpty(prefabName))
		{
			CSnapLogInstance.Error("Invalid prefab name!");
			return null;
		}
		if (!TryGetFromPool(prefabName, out var data) && !CreateNewData(prefabName, bBindAsset, out data))
		{
			return null;
		}
		DirectorData directorData = new DirectorData(prefabName, data);
		if (parentTransform != null)
		{
			directorData.m_director.gameObject.transform.SetParent(parentTransform, worldPositionStays: false);
			GMAddTrack(directorData.m_director, parentTransform.gameObject);
		}
		directorData.m_completionCallback = onCompleted;
		directorData.m_director.gameObject.SetActive(value: true);
		directorData.m_director.enabled = true;
		directorData.m_director.RebuildGraph();
		if (autoPlay)
		{
			directorData.Play();
		}
		return directorData;
	}

	public void ClearDirectorData(DirectorData directorData)
	{
		directorData.Stop();
	}

	internal void HandleDirectorStop(DirectorData data)
	{
		ReleaseDirectorData(data);
	}

	private bool TryGetFromPool(string prefabName, out PlayableDirector data)
	{
		if (_directorPools.ContainsKey(prefabName))
		{
			data = _directorPools.get_Item(prefabName);
			return true;
		}
		data = null;
		return false;
	}

	private bool CreateNewData(string prefabName, bool bBindAsset, out PlayableDirector data)
	{
		CreateTLPrefab(prefabName, out data);
		if (data == null)
		{
			return false;
		}
		if (bBindAsset)
		{
			BindTLAsset(prefabName, data);
		}
		else
		{
			TimelineAsset timelineAsset = data.playableAsset as TimelineAsset;
			LobbyTimelineBindingsComponent component = data.gameObject.GetComponent<LobbyTimelineBindingsComponent>();
			if (component != null && component.trackBindings != null)
			{
				timelineAsset.GetOutputTracks().ToList();
				Dictionary<string, TrackAsset> dictionary = new Dictionary<string, TrackAsset>();
				foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
				{
					string text = outputTrack.name;
					if (!string.IsNullOrEmpty(text))
					{
						dictionary.set_Item(text, outputTrack);
					}
				}
				foreach (LobbyTimelineBindingsComponent.TrackBinding trackBinding in component.trackBindings)
				{
					if (!string.IsNullOrEmpty(trackBinding.trackName) && !(trackBinding.boundObject == null) && dictionary.TryGetValue(trackBinding.trackName, out var value) && !trackBinding.isControlTrack)
					{
						data.SetGenericBinding(value, trackBinding.boundObject);
					}
				}
			}
		}
		return true;
	}

	private void CreateTLPrefab(string prefabName, out PlayableDirector data)
	{
		data = null;
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(prefabName);
		if (!(gameObject == null) && !gameObject.TryGetComponent<PlayableDirector>(out data))
		{
			data = gameObject.AddComponent<PlayableDirector>();
			data.playOnAwake = false;
		}
	}

	private void BindTLAsset(string prefabName, PlayableDirector director)
	{
		TimelineAsset timelineAsset = AssetFacade4Lobby.LoadAsset<PlayableAsset>(prefabName + "_TL") as TimelineAsset;
		if (!(timelineAsset == null))
		{
			BindTLAsset(director, timelineAsset);
		}
	}

	public void BindTLAsset(PlayableDirector director, TimelineAsset tlAsset)
	{
		director.playableAsset = tlAsset;
		hasRoleAnim = false;
		foreach (TrackAsset outputTrack in tlAsset.GetOutputTracks())
		{
			if (outputTrack is AnimationTrack track)
			{
				if (!outputTrack.name.Equals(roleAnimName))
				{
					if (IsLightAnim(outputTrack.name, out var animGO))
					{
						BindAnimationTrack(track, animGO, director);
						continue;
					}
					GameObject animGO2 = director.transform.GetChild(0).gameObject;
					BindAnimationTrack(track, animGO2, director);
				}
				else
				{
					hasRoleAnim = true;
				}
			}
			else if (outputTrack is CinemachineTrack track2)
			{
				BindCinemachineTrack(track2, director);
			}
			else if (outputTrack is AudioTrack audioTrack)
			{
				BindAudioTrack(audioTrack, director);
			}
			else if (outputTrack is ControlTrack track3)
			{
				BindControlTrack(track3, director);
			}
		}
		if (bIsGM && !hasRoleAnim)
		{
			animTrackGM = tlAsset.CreateTrack<AnimationTrack>(roleAnimName);
			Transform parent = director.transform.parent;
			director.SetGenericBinding(animTrackGM, parent);
		}
	}

	public void GMAddTrack(PlayableDirector director, GameObject roleGO)
	{
		if (!bIsGM)
		{
			return;
		}
		if (!hasRoleAnim)
		{
			AnimationClip[] array = roleGO.GetComponent<Animator>()?.runtimeAnimatorController.animationClips;
			foreach (AnimationClip animationClip in array)
			{
				if (animationClip.name.Equals("Lobby_Timeline"))
				{
					TimelineClip timelineClip = animTrackGM.CreateClip(animationClip);
					timelineClip.start = 0.0;
					timelineClip.duration = animationClip.length;
				}
			}
		}
		director.SetGenericBinding(animTrackGM, roleGO);
	}

	public void TryAddLightTrack(PlayableDirector director, TimelineAsset tlAsset)
	{
		if (lightList == null || lightList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < lightList.Count; i++)
		{
			GameObject gameObject = lightList.get_Item(i);
			bool flag = false;
			foreach (TrackAsset outputTrack in tlAsset.GetOutputTracks())
			{
				if (outputTrack is AnimationTrack track && outputTrack.name.Equals(gameObject.name))
				{
					flag = true;
					if (IsLightAnim(outputTrack.name, out var animGO))
					{
						BindAnimationTrack(track, animGO, director);
					}
				}
			}
			if (!flag)
			{
				AnimationTrack animationTrack = tlAsset.CreateTrack<AnimationTrack>(gameObject.name);
				if (IsLightAnim(animationTrack.name, out var animGO2))
				{
					BindAnimationTrack(animationTrack, animGO2, director);
				}
			}
		}
	}

	public void SetLightSettings(Light mainLight, Light[] backLights)
	{
		if (lightList == null)
		{
			lightList = CollectionPool<List<GameObject>, GameObject>.Get();
		}
		lightList.Clear();
		if (mainLight != null)
		{
			lightList.Add(mainLight.gameObject);
		}
		if (backLights != null)
		{
			for (int i = 0; i < backLights.Length; i++)
			{
				lightList.Add(backLights[i].gameObject);
			}
		}
	}

	public void ClearLightSettings()
	{
		if (lightList != null)
		{
			lightList.Clear();
			CollectionPool<List<GameObject>, GameObject>.Release(lightList);
			lightList = null;
		}
	}

	private bool IsLightAnim(string trackName, out GameObject gameObject)
	{
		gameObject = null;
		if (lightList == null)
		{
			return false;
		}
		for (int i = 0; i < lightList.Count; i++)
		{
			if (trackName.Equals(lightList.get_Item(i).name))
			{
				gameObject = lightList.get_Item(i);
				return true;
			}
		}
		return false;
	}

	private void BindAnimationTrack(AnimationTrack track, GameObject animGO, PlayableDirector director)
	{
		if (!animGO.TryGetComponent<Animator>(out var component))
		{
			component = animGO.AddComponent<Animator>();
		}
		director.SetGenericBinding(track, component);
	}

	private void BindAudioTrack(AudioTrack audioTrack, PlayableDirector director)
	{
		GameObject gameObject = director.transform.gameObject;
		if (!gameObject.TryGetComponent<AudioSource>(out var component))
		{
			component = gameObject.AddComponent<AudioSource>();
		}
		director.SetGenericBinding(audioTrack, component);
	}

	private void BindCinemachineTrack(CinemachineTrack track, PlayableDirector director)
	{
		if (!Camera.main.gameObject.TryGetComponent<CinemachineBrain>(out var component))
		{
			Camera.main.gameObject.AddComponent<CinemachineBrain>();
		}
		director.SetGenericBinding(track, component);
		foreach (TimelineClip clip in track.GetClips())
		{
			if (clip.asset is CinemachineShot shot)
			{
				BindCinemachineShot(shot, clip.displayName, director);
			}
		}
	}

	private void BindControlTrack(ControlTrack track, PlayableDirector director)
	{
		Transform transform = Enumerable.FirstOrDefault(director.GetComponentsInChildren<Transform>(includeInactive: true), (Transform t) => t.name == track.name && t != base.transform);
		if (!(transform != null))
		{
			return;
		}
		foreach (TimelineClip clip in track.GetClips())
		{
			if (clip.asset is ControlPlayableAsset controlPlayableAsset)
			{
				director.SetReferenceValue(controlPlayableAsset.sourceGameObject.exposedName, transform.gameObject);
			}
		}
	}

	private void BindCinemachineShot(CinemachineShot shot, string virtualCameraName, PlayableDirector director)
	{
		Transform transform = director.transform.GetChild(0).Find(virtualCameraName);
		if (!(transform == null))
		{
			if (!transform.TryGetComponent<CinemachineVirtualCamera>(out var component))
			{
				component = transform.gameObject.AddComponent<CinemachineVirtualCamera>();
			}
			director.SetReferenceValue(shot.VirtualCamera.exposedName, component);
		}
	}

	private void ReturnToPool(DirectorData data)
	{
		data.m_director.Stop();
		data.ClearData();
		data.m_director.gameObject.SetActive(value: false);
		string prefabName = data.m_prefabName;
		if (!_directorPools.ContainsKey(prefabName))
		{
			_directorPools.set_Item(prefabName, new PlayableDirector());
		}
		_directorPools.set_Item(prefabName, data.m_director);
	}

	private void ReleaseDirectorData(DirectorData data)
	{
		data.m_director.Stop();
		if (!bIsGM)
		{
			data.ClearData();
			AssetFacade4Lobby.DestroyGameObject(data.m_director.gameObject);
		}
	}

	public void ClearAll()
	{
		if (_directorPools == null)
		{
			return;
		}
		foreach (string key in _directorPools.Keys)
		{
			ClearPool(key);
		}
		_directorPools.Clear();
	}

	public void ClearPool(string prefabName)
	{
		if (_directorPools.TryGetValue(prefabName, out var value))
		{
			if (value != null)
			{
				SafeDestroy(value.gameObject);
			}
			_directorPools.Remove(prefabName);
		}
	}

	private void SafeDestroy(GameObject obj)
	{
		if (obj != null)
		{
			AssetFacade4Lobby.DestroyGameObject(obj);
		}
	}

	protected override void Dispose()
	{
		ClearAll();
	}
}
