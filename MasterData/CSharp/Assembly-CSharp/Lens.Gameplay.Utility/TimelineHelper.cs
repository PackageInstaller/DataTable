using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.Gameplay.Utility;

public class TimelineHelper : MonoBehaviour
{
	[SerializeField]
	public Vector3 originPosition = Vector3.zero;

	[SerializeField]
	public bool isSelfMoved;

	[NonSerialized]
	public bool isSceneMoved;

	[NonSerialized]
	public float fogShiftY;

	private const string moveTag = "SceneMoveTag:";

	private const string isSceneMovedTag = "IsSceneMoved";

	private const string fogShiftYTag = "FogShiftY";

	private void Init()
	{
		isSceneMoved = false;
		fogShiftY = 0f;
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!sceneAt.isLoaded)
			{
				continue;
			}
			GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (!gameObject.name.Contains("SceneMoveTag:"))
				{
					continue;
				}
				string[] array = gameObject.name.Replace("SceneMoveTag:", "").Split(';');
				for (int k = 0; k < array.Length; k++)
				{
					string[] array2 = array[k].Split(':');
					if (array2[0] == "IsSceneMoved")
					{
						if (array2[1] == "true")
						{
							isSceneMoved = true;
						}
						else
						{
							isSceneMoved = false;
						}
					}
					else if (array2[0] == "FogShiftY")
					{
						fogShiftY = float.Parse(array2[1]);
					}
				}
			}
		}
	}

	public void SaveTag()
	{
		string text = "SceneMoveTag:";
		text += "IsSceneMoved";
		text += ":";
		text += (isSceneMoved ? "true" : "false");
		text += ";";
		text += "FogShiftY";
		text += ":";
		text += fogShiftY;
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!sceneAt.isLoaded)
			{
				continue;
			}
			GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject.name.Contains("SceneMoveTag:"))
				{
					gameObject.name = text;
					return;
				}
			}
		}
		new GameObject().name = text;
	}
}
