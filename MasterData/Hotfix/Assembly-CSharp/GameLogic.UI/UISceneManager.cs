using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using UnityEngine.SceneManagement;

namespace GameLogic.UI;

public class UISceneManager : IDisposable
{
	private List<string> _loadingScenes = new List<string>();

	private List<string> _loadedScenes = new List<string>();

	public void Dispose()
	{
	}

	public void LoadUIScene(string in_name, Action finishAction)
	{
		if (!_loadingScenes.Contains(in_name) && !_loadedScenes.Contains(in_name))
		{
			_loadingScenes.Add(in_name);
			Singleton<GameSceneManager>.Get().LoadScene(in_name, LoadSceneMode.Additive, sync: false, (Scene scene) =>
			{
				_loadingScenes.Remove(in_name);
				_loadedScenes.Add(in_name);
				finishAction?.Invoke();
			});
		}
	}

	public void UnloadUIScene(string in_name, Action finishAction)
	{
		if (_loadedScenes.Contains(in_name))
		{
			Singleton<GameSceneManager>.Get().UnloadScene(in_name, (string _) =>
			{
				_loadedScenes.Remove(in_name);
				finishAction?.Invoke();
			});
		}
	}

	private UISceneManager()
	{
	}
}
