using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.Gameplay.Managers.WorldScene;

public static class SceneUtility
{
	public static Transform FindInChildrenTransform(this Transform root, string name, bool includeHidden)
	{
		if (root == null || string.IsNullOrEmpty(name))
		{
			return root;
		}
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeHidden);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name.ToUpper() == name.ToUpper())
			{
				return transform;
			}
		}
		return null;
	}

	public static void FindGameObjects(Transform transform, string name, List<GameObject> rets)
	{
		if (transform.name == name)
		{
			rets.Add(transform.gameObject);
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			FindGameObjects(transform.GetChild(i), name, rets);
		}
	}

	public static void DrawBox(Vector3 min, Vector3 max, float time, Color color = default(Color))
	{
		if (color == default(Color))
		{
			color = Color.red;
		}
		Vector3 vector = min;
		Vector3 vector2 = new Vector3(min.x, min.y, max.z);
		Vector3 vector3 = new Vector3(min.x, max.y, min.z);
		Vector3 vector4 = new Vector3(min.x, max.y, max.z);
		Vector3 vector5 = new Vector3(max.x, min.y, min.z);
		Vector3 vector6 = new Vector3(max.x, min.y, max.z);
		Vector3 vector7 = new Vector3(max.x, max.y, min.z);
		Vector3 vector8 = max;
		Debug.DrawLine(vector, vector3, color, time);
		Debug.DrawLine(vector3, vector4, color, time);
		Debug.DrawLine(vector4, vector2, color, time);
		Debug.DrawLine(vector2, vector, color, time);
		Debug.DrawLine(vector5, vector7, color, time);
		Debug.DrawLine(vector7, vector8, color, time);
		Debug.DrawLine(vector8, vector6, color, time);
		Debug.DrawLine(vector6, vector5, color, time);
		Debug.DrawLine(vector, vector5, color, time);
		Debug.DrawLine(vector2, vector6, color, time);
		Debug.DrawLine(vector3, vector7, color, time);
		Debug.DrawLine(vector4, vector8, color, time);
	}

	public static int GetReflectionProbeIndex(Renderer renderer, ReflectionProbe[] reflectionProbes)
	{
		float num = 100000f;
		int result = -1;
		for (int i = 0; i < reflectionProbes.Length; i++)
		{
			if (reflectionProbes[i].bounds.Intersects(renderer.bounds))
			{
				float magnitude = (reflectionProbes[i].bounds.center - renderer.bounds.center).magnitude;
				if (magnitude < num)
				{
					result = i;
					num = magnitude;
				}
			}
		}
		return result;
	}

	public static int GetAllGameObjectCount_NoHidden_NoInactive(List<Scene> loadedScenes)
	{
		int num = 0;
		Stack<Transform> val = new Stack<Transform>(256);
		foreach (Scene loadedScene in loadedScenes)
		{
			if (!loadedScene.isLoaded)
			{
				continue;
			}
			GameObject[] rootGameObjects = loadedScene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject.hideFlags != HideFlags.None || !gameObject.activeInHierarchy)
				{
					continue;
				}
				val.Push(gameObject.transform);
				while (val.Count > 0)
				{
					Transform transform = val.Pop();
					GameObject gameObject2 = transform.gameObject;
					if (gameObject2.hideFlags != HideFlags.None || !gameObject2.activeInHierarchy)
					{
						continue;
					}
					num++;
					for (int j = 0; j < transform.childCount; j++)
					{
						Transform child = transform.GetChild(j);
						if (child.gameObject.hideFlags == HideFlags.None)
						{
							val.Push(child);
						}
					}
				}
			}
		}
		return num;
	}
}
