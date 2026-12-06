using System;
using System.Collections;
using Framework.Helper;
using Framework.Signal;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Framework.Resource;

public class GameSceneManager : IDisposable
{
	private class Task
	{
		public int taskID;

		public string[] scenes;

		public LoadSceneMode mode;

		public float phase;

		public float totalPhase;

		public AsyncOperation async;
	}

	private Task _current;

	private int _currentID;

	private bool _blankLoading;

	private bool _taskFence;

	public bool InLoading
	{
		get
		{
			if (_current == null)
			{
				return _blankLoading;
			}
			return true;
		}
	}

	public float Progress
	{
		get
		{
			if (_current == null)
			{
				return 1f;
			}
			float num = 0f;
			if (_current.async != null)
			{
				num = _current.async.progress;
			}
			return (_current.phase - 1f + num) / _current.totalPhase;
		}
	}

	public void Dispose()
	{
		GameMain.StopTask("LoadAsync");
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskSetFence>(Callback_SceneTaskSetFence);
	}

	public int Load(string[] sceneStacks, LoadSceneMode loadMode)
	{
		if (_current != null)
		{
			return -1;
		}
		_current = new Task
		{
			taskID = ++_currentID,
			scenes = sceneStacks,
			mode = loadMode,
			phase = 0f,
			totalPhase = 1f,
			async = null
		};
		GameMain.RunTask(LoadAsync());
		return _current.taskID;
	}

	public void UnloadAll()
	{
		_blankLoading = true;
		SceneManager.LoadScene(Singleton<AssetsManager>.Get().LoadResBundleForScene("blank"), LoadSceneMode.Single);
		_blankLoading = false;
	}

	public void UnloadScene(string sceneName, Action<string> cb)
	{
		GameMain.RunTask(Task_UnloadSceneAsync(sceneName, cb));
	}

	public void LoadScene(string sceneName, LoadSceneMode loadMode, bool sync, Action<Scene> activateFinish)
	{
		if (sync)
		{
			SceneManager.LoadScene(Singleton<AssetsManager>.Get().LoadResBundleForScene(sceneName), loadMode);
			activateFinish?.Invoke(SceneManager.GetSceneByName(sceneName));
		}
		else
		{
			GameMain.RunTask(Task_LoadSceneAsync(sceneName, loadMode, activateFinish));
		}
	}

	private GameSceneManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskSetFence>(Callback_SceneTaskSetFence);
	}

	private IEnumerator LoadAsync()
	{
		_taskFence = false;
		yield return new WaitForEndOfFrame();
		Singleton<SignalManager>.Get().Find<Signal_SceneTaskLoadBegin>()?.Invoke(_current.taskID);
		yield return new WaitUntil(() => !_taskFence);
		_current.totalPhase = _current.scenes?.Length ?? 0;
		if (_current.scenes != null && _current.scenes.Length != 0)
		{
			if (_current.mode == LoadSceneMode.Single)
			{
				_current.phase++;
				if (!string.IsNullOrEmpty(_current.scenes[0]))
				{
					Singleton<SignalManager>.Get().Find<Signal_SceneLoadBegin>()?.Invoke(_current.scenes[0], LoadSceneMode.Single);
					string sceneName = Singleton<AssetsManager>.Get().LoadResBundleForScene(_current.scenes[0]);
					_current.async = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
					yield return _current.async;
					Singleton<SignalManager>.Get().Find<Signal_SceneLoadEnd>()?.Invoke(_current.scenes[0]);
				}
				int i = 1;
				while (i < _current.scenes.Length)
				{
					_current.phase++;
					if (!string.IsNullOrEmpty(_current.scenes[i]))
					{
						Singleton<SignalManager>.Get().Find<Signal_SceneLoadBegin>()?.Invoke(_current.scenes[i], LoadSceneMode.Additive);
						string sceneName2 = Singleton<AssetsManager>.Get().LoadResBundleForScene(_current.scenes[i]);
						_current.async = SceneManager.LoadSceneAsync(sceneName2, LoadSceneMode.Additive);
						yield return _current.async;
						Singleton<SignalManager>.Get().Find<Signal_SceneLoadEnd>()?.Invoke(_current.scenes[i]);
					}
					int num = i + 1;
					i = num;
				}
			}
			else
			{
				int i = 0;
				while (i < _current.scenes.Length)
				{
					_current.phase++;
					if (!string.IsNullOrEmpty(_current.scenes[i]))
					{
						Singleton<SignalManager>.Get().Find<Signal_SceneLoadBegin>()?.Invoke(_current.scenes[i], LoadSceneMode.Additive);
						string sceneName3 = Singleton<AssetsManager>.Get().LoadResBundleForScene(_current.scenes[i]);
						_current.async = SceneManager.LoadSceneAsync(sceneName3, LoadSceneMode.Additive);
						yield return _current.async;
						Singleton<SignalManager>.Get().Find<Signal_SceneLoadEnd>()?.Invoke(_current.scenes[i]);
					}
					int num = i + 1;
					i = num;
				}
			}
			for (int num2 = 0; num2 < _current.scenes.Length; num2++)
			{
				Singleton<AssetsManager>.Get().UnloadResBundleForScene(_current.scenes[num2]);
			}
		}
		_current.async = null;
		_current.phase++;
		Singleton<SignalManager>.Get().Find<Signal_SceneTaskLoadEnd>()?.Invoke(_current.taskID);
		_current = null;
	}

	private void Callback_SceneTaskSetFence(bool value)
	{
		_taskFence = value;
	}

	private IEnumerator Task_UnloadSceneAsync(string sceneName, Action<string> cb)
	{
		yield return SceneManager.UnloadSceneAsync(sceneName);
		cb?.Invoke(sceneName);
	}

	private IEnumerator Task_LoadSceneAsync(string sceneName, LoadSceneMode loadMode, Action<Scene> activateFinish)
	{
		string sceneName2 = Singleton<AssetsManager>.Get().LoadResBundleForScene(sceneName);
		yield return SceneManager.LoadSceneAsync(sceneName2, loadMode);
		activateFinish?.Invoke(SceneManager.GetSceneByName(sceneName));
	}
}
