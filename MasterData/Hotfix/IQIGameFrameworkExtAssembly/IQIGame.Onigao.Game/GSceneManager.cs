using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.Game;

public class GSceneManager : FrameMonoModule
{
	public class GSceneUnit
	{
		public string sceneName { get; internal set; }

		public Scene scene { get; internal set; }

		public LoadSceneMode loadSceneMode { get; internal set; }

		internal GSceneUnit(Scene scene, LoadSceneMode loadSceneMode)
		{
			sceneName = scene.name;
			this.scene = scene;
			this.loadSceneMode = loadSceneMode;
		}
	}

	protected class GSceneLoadProgress : IReusableClass
	{
		public uint MaxStore => 10u;

		public float totalProgress { get; set; }

		public void OnReset()
		{
			totalProgress = 0f;
		}
	}

	public const float SceneLoaderRatio = 0.6f;

	protected Dictionary<Scene, GSceneUnit> _allSceneUnits { get; } = new Dictionary<Scene, GSceneUnit>();

	protected Dictionary<string, int> _sceneNameCount { get; } = new Dictionary<string, int>();

	protected Dictionary<string, ResLoader> _sceneResloaders { get; } = new Dictionary<string, ResLoader>();

	public static ISceneLoaderProcess defaultLoaderProcess { get; set; } = new SceneLoaderProcessDefault();

	public event Action<GSceneUnit> onSceneLoaded;

	public event Action<GSceneUnit> onSceneUnLoaded;

	protected override void OnEnterGame()
	{
	}

	protected override void OnInit()
	{
		SceneManager.sceneLoaded += SceneLoaded;
		SceneManager.sceneUnloaded += SceneUnLoaded;
		GSceneUnit gSceneUnit = new GSceneUnit(SceneManager.GetActiveScene(), LoadSceneMode.Single);
		_allSceneUnits.Add(gSceneUnit.scene, gSceneUnit);
	}

	protected override void OnShutdown()
	{
	}

	protected ResLoader AddSceneWithResloader(string sceneName)
	{
		if (_sceneNameCount.TryGetValue(sceneName, out var _))
		{
			_sceneNameCount.get_Item(sceneName)++;
		}
		else
		{
			_sceneNameCount.set_Item(sceneName, 1);
		}
		if (_sceneResloaders.TryGetValue(sceneName, out var value2))
		{
			return value2;
		}
		value2 = ResLoader.Create();
		_sceneResloaders.set_Item(sceneName, value2);
		return value2;
	}

	protected void AddSceneOnly(string sceneName)
	{
		if (_sceneNameCount.TryGetValue(sceneName, out var value))
		{
			_sceneNameCount.set_Item(sceneName, value + 1);
		}
		else
		{
			_sceneNameCount.set_Item(sceneName, 1);
		}
	}

	protected void RemoveSceneAndResloader(string sceneName)
	{
		if (!_sceneNameCount.TryGetValue(sceneName, out var value))
		{
			return;
		}
		if (value <= 1)
		{
			_sceneNameCount.Remove(sceneName);
			if (_sceneResloaders.TryGetValue(sceneName, out var value2))
			{
				_sceneResloaders.Remove(sceneName);
				value2.Put2Pool();
			}
		}
		else
		{
			value--;
			_sceneNameCount.set_Item(sceneName, value);
		}
	}

	protected void SceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		GSceneUnit gSceneUnit = new GSceneUnit(scene, loadSceneMode);
		_allSceneUnits.Add(gSceneUnit.scene, gSceneUnit);
		onSceneLoaded?.Invoke(gSceneUnit);
	}

	protected void SceneUnLoaded(Scene scene)
	{
		if (_allSceneUnits.TryGetValue(scene, out var value))
		{
			RemoveSceneAndResloader(scene.name);
			_allSceneUnits.Remove(scene);
			onSceneUnLoaded?.Invoke(value);
		}
		else
		{
			LogGame.LogWarning("SceneUnload not find scene:" + scene);
		}
	}

	protected async UniTask LoadSceneAsyncInternal(string sceneName, LoadSceneMode mode, ISceneLoaderProcess process, bool loadByAb)
	{
		GSceneLoadProgress progress = ClassPool.Get<GSceneLoadProgress>();
		List<UniTask> taskList = ListPool<UniTask>.Get();
		try
		{
			process.ShowSceneLoadingWindow();
			taskList.Add(UniTask.Defer(() => LoadNextScene(sceneName, mode, process, loadByAb, progress)));
			List<UniTask> asyncPreloads = process.GetAsyncPreloads();
			if (asyncPreloads != null)
			{
				taskList.AddRange(asyncPreloads);
			}
			float asyncUnit = 0.39999998f / (float)taskList.Count;
			for (int i = 0; i < taskList.Count; i++)
			{
				progress.totalProgress += asyncUnit;
				process.OnAsyncLoadProgress(progress.totalProgress);
				await taskList.get_Item(i);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ListPool<UniTask>.Put(taskList);
			ClassPool.Put(progress);
			process.CloseSceneLoadingWindow();
			process.ClearAsyncPreloads();
		}
	}

	protected async UniTask LoadNextScene(string sceneName, LoadSceneMode mode, ISceneLoaderProcess process, bool loadByAb, GSceneLoadProgress progress)
	{
		AsyncOperation _sceneAsync;
		if (loadByAb)
		{
			ResLoader resLoader = AddSceneWithResloader(sceneName);
			string aBScenePath = process.GetABScenePath(sceneName);
			await resLoader.LoadAssetBundleAwait(aBScenePath);
			_sceneAsync = SceneManager.LoadSceneAsync(sceneName, mode);
		}
		else
		{
			AddSceneOnly(sceneName);
			_sceneAsync = SceneManager.LoadSceneAsync(sceneName, mode);
		}
		_sceneAsync.allowSceneActivation = false;
		float lastProgress = 0f;
		while (!_sceneAsync.isDone)
		{
			while (_sceneAsync.progress < 0.9f)
			{
				float progress2 = _sceneAsync.progress;
				if (progress2 > lastProgress)
				{
					float num = 0.6f * (progress2 - lastProgress);
					progress.totalProgress += num;
					process.OnAsyncLoadProgress(progress.totalProgress);
				}
				lastProgress = progress2;
				await UniTask.Yield();
			}
			_sceneAsync.allowSceneActivation = true;
			await UniTask.Yield();
		}
		progress.totalProgress += (1f - lastProgress) * 0.6f;
		process.OnAsyncLoadProgress(progress.totalProgress);
		if (process.isAddUICamera2Stack)
		{
			Camera camera = null;
			Scene sceneByName = SceneManager.GetSceneByName(sceneName);
			if (sceneByName.IsValid())
			{
				GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					Camera[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<Camera>(includeInactive: true);
					foreach (Camera camera2 in componentsInChildren)
					{
						if (camera2.CompareTag("MainCamera"))
						{
							camera = camera2;
							break;
						}
					}
					if (camera != null)
					{
						break;
					}
				}
			}
			if (!camera)
			{
				camera = Camera.main;
			}
			if (camera != null)
			{
				UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
				universalAdditionalCameraData.cameraStack.Add(ManagerCenter.UI.UICamera);
				universalAdditionalCameraData.cameraStack.Add(ManagerCenter.UI.topMaskCamera);
			}
		}
		await UniTask.Yield();
	}

	public bool ContainScene(string sceneName)
	{
		if (_sceneNameCount.TryGetValue(sceneName, out var value))
		{
			return value > 0;
		}
		return false;
	}

	public void LoadBuildinScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single, ISceneLoaderProcess process = null)
	{
		process = process ?? defaultLoaderProcess;
		if (mode == LoadSceneMode.Additive)
		{
			AddSceneOnly(sceneName);
			SceneManager.LoadScene(sceneName, mode);
		}
		else if (process.isSingleForceLoadSame || !ContainScene(sceneName))
		{
			AddSceneOnly(sceneName);
			SceneManager.LoadScene(sceneName, mode);
		}
	}

	public async UniTask LoadBuildinSceneAsync(string sceneName, LoadSceneMode mode = LoadSceneMode.Single, ISceneLoaderProcess process = null)
	{
		process = process ?? defaultLoaderProcess;
		if (mode == LoadSceneMode.Additive)
		{
			await LoadSceneAsyncInternal(sceneName, mode, process, loadByAb: false);
		}
		else if (process.isSingleForceLoadSame || !ContainScene(sceneName))
		{
			await LoadSceneAsyncInternal(sceneName, mode, process, loadByAb: false);
		}
	}

	public void LoadAbScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single, ISceneLoaderProcess process = null)
	{
		process = process ?? defaultLoaderProcess;
		ResLoader resLoader = AddSceneWithResloader(sceneName);
		string aBScenePath = process.GetABScenePath(sceneName);
		resLoader.LoadAssetBundle(aBScenePath);
		SceneManager.LoadScene(sceneName, mode);
	}

	public async UniTask LoadAbSceneAsync(string sceneName, LoadSceneMode mode = LoadSceneMode.Single, ISceneLoaderProcess process = null)
	{
		process = process ?? defaultLoaderProcess;
		if (mode == LoadSceneMode.Additive)
		{
			await LoadSceneAsyncInternal(sceneName, mode, process, loadByAb: true);
		}
		else if (process.isSingleForceLoadSame || !ContainScene(sceneName))
		{
			await LoadSceneAsyncInternal(sceneName, mode, process, loadByAb: true);
		}
	}

	public AsyncOperation UnloadSceneAsync(string sceneName)
	{
		return SceneManager.UnloadSceneAsync(sceneName);
	}

	[Obsolete("Use GSceneManager.UnloadSceneAsync. This function is not safe to use during triggers and under other circumstances. See Scripting reference for more details.")]
	public bool UnloadScene(string sceneName)
	{
		return SceneManager.UnloadScene(sceneName);
	}
}
