using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldSceneController : MonoBehaviour
{
	private string _sceneName;

	private Dictionary<GameObject, bool> _gameObjectState = new Dictionary<GameObject, bool>();

	private bool _disableActiveMainCamera;

	private void Event_DisableActiveMainCamera()
	{
		if (!_disableActiveMainCamera)
		{
			_disableActiveMainCamera = true;
			MonoSingleton<WorldSceneMgr>.Get()?.ToggleMainCamera(value: false, this);
		}
	}

	private void Event_EnableActiveMainCamera()
	{
		if (_disableActiveMainCamera)
		{
			_disableActiveMainCamera = false;
			MonoSingleton<WorldSceneMgr>.Get()?.ToggleMainCamera(value: true, this);
		}
	}

	private void Event_PreloadScene(string sceneName)
	{
		Singleton<GameSceneManager>.Get().LoadScene(sceneName, LoadSceneMode.Additive, sync: false, (Scene scene) =>
		{
			_sceneName = sceneName;
			_gameObjectState.Clear();
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				_gameObjectState.Add(gameObject, gameObject.activeSelf);
				gameObject.SetActive(value: false);
			}
		});
	}

	private void Event_DeactivateActiveArtScene()
	{
		MonoSingleton<WorldSceneMgr>.Get()?.DeactivateActiveArtScene();
	}

	private void Event_ReplaceActiveArtScene()
	{
		if (_gameObjectState.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, bool> item in _gameObjectState)
		{
			if (item.Key != null)
			{
				item.Key.SetActive(item.Value);
			}
		}
		MonoSingleton<WorldSceneMgr>.Get()?.ReplaceActiveArtScene(_sceneName);
		MonoSingleton<WorldCameraCradle>.Get()?.InitMainCameras();
	}
}
