using System.Collections.Generic;
using BlackJack.ProjectU;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAddTest : MonoSingleton<SceneAddTest>
{
	public string msSceneName = "";

	private List<GameObject> roots = new List<GameObject>();

	private List<GameObject> additives = new List<GameObject>();

	private bool bOpen = true;

	public void StartLoad(string _1)
	{
		roots.Clear();
		additives.Clear();
		msSceneName = _1;
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject.activeSelf)
			{
				roots.Add(gameObject);
			}
		}
		SceneManager.sceneLoaded += OnFinishLoaded;
		SceneManager.LoadScene(msSceneName, LoadSceneMode.Additive);
	}

	private void OnFinishLoaded(Scene _1, LoadSceneMode _1)
	{
		if (!_1.isLoaded || !_1.name.Equals(msSceneName) || _1 != LoadSceneMode.Additive)
		{
			return;
		}
		GameObject[] rootGameObjects = _1.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject.activeSelf)
			{
				additives.Add(gameObject);
				gameObject.SetActive(value: false);
			}
		}
		SceneManager.sceneLoaded -= OnFinishLoaded;
	}

	public void Toggle(bool _1)
	{
		foreach (GameObject root in roots)
		{
			root.SetActive(_1);
		}
		foreach (GameObject additive in additives)
		{
			additive.SetActive(!_1);
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(100f, 100f, 100f, 60f), "Load"))
		{
			StartLoad("1003_Battle01");
		}
		if (GUI.Button(new Rect(100f, 200f, 100f, 60f), "Switch"))
		{
			bOpen = !bOpen;
			Toggle(bOpen);
		}
	}
}
