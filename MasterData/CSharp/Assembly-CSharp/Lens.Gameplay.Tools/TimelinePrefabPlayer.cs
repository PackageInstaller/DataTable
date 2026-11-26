using System;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Playables;
using YooAsset;

namespace Lens.Gameplay.Tools;

public static class TimelinePrefabPlayer
{
	private static InstantiateHandle m_prefabHandle;

	public static string TimelinePrefabPath { get; private set; }

	public static PlayableDirector MainDirector { get; private set; }

	public static void LoadAndPlay(string assetPath, Action onEnd, bool dontRelease = false)
	{
		Load(assetPath, (GameObject obj) =>
		{
			AddStoppedListener((PlayableDirector director) =>
			{
				onEnd?.Invoke();
				Unload();
			});
			Replay();
		});
	}

	public static void Load(string assetPath, Action<GameObject> onLoaded = null)
	{
		if (m_prefabHandle.IsValid)
		{
			if (assetPath == TimelinePrefabPath)
			{
				_OnLoad(m_prefabHandle, onLoaded);
				return;
			}
			Unload();
		}
		TimelinePrefabPath = assetPath;
		m_prefabHandle = AzurAssets.InstantiateAsync(assetPath);
		m_prefabHandle.Completed += (InstantiateHandle handle) =>
		{
			_OnLoad(handle, onLoaded);
		};
	}

	public static void Unload()
	{
		m_prefabHandle?.Release();
		TimelinePrefabPath = null;
	}

	private static void _OnLoad(InstantiateHandle handle, Action<GameObject> callback = null)
	{
		if (handle.Status == EOperationStatus.Succeed)
		{
			MainDirector = handle.Result.GetComponentInChildren<PlayableDirector>();
			callback?.Invoke(handle.Result);
		}
		else
		{
			Debug.LogError("Failed to load " + TimelinePrefabPath);
		}
	}

	public static void Replay()
	{
		if ((bool)MainDirector)
		{
			MainDirector.time = 0.0;
			MainDirector.Play();
		}
	}

	public static void Pause()
	{
		if ((bool)MainDirector)
		{
			MainDirector.Pause();
		}
	}

	public static void Resume()
	{
		if ((bool)MainDirector)
		{
			MainDirector.Resume();
		}
	}

	public static void Stop()
	{
		if ((bool)MainDirector)
		{
			MainDirector.Stop();
		}
	}

	public static void AddStoppedListener(Action<PlayableDirector> action)
	{
		if ((bool)MainDirector)
		{
			MainDirector.stopped += action;
		}
	}

	public static void RemoveStoppedListener(Action<PlayableDirector> action)
	{
		if ((bool)MainDirector)
		{
			MainDirector.stopped -= action;
		}
	}
}
