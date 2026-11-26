using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.Gameplay.World.Tools;

public static class WorldExtension
{
	public static T PickComponent<T>(this GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (!val)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}

	public static T PickComponent<T>(this Transform trans) where T : Component
	{
		T val = trans.GetComponent<T>();
		if (!val)
		{
			val = trans.gameObject.AddComponent<T>();
		}
		return val;
	}

	public static GameObject GetGameObject(this Scene scene, string name, bool isCreate = true)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		GameObject gameObject = null;
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (rootGameObjects[i].name.Equals(name))
			{
				gameObject = rootGameObjects[i];
			}
		}
		if (!gameObject & isCreate)
		{
			gameObject = new GameObject(name);
		}
		return gameObject;
	}

	public static void ClearChildren(this Transform trans, bool isImmediate = true)
	{
		for (int num = trans.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = trans.GetChild(num).gameObject;
			if (isImmediate)
			{
				Object.DestroyImmediate(gameObject);
			}
			else
			{
				Object.Destroy(gameObject);
			}
		}
	}

	public static string ToDot3String(this Vector3 v3, char sign = '|')
	{
		float num = Mathf.Round(v3.x * 1000f) / 1000f;
		float num2 = Mathf.Round(v3.y * 1000f) / 1000f;
		float num3 = Mathf.Round(v3.z * 1000f) / 1000f;
		return $"{num}{sign}{num2}{sign}{num3}";
	}

	public static string ToDot2String(this Vector2 v3, bool isList = true)
	{
		float num = Mathf.Round(v3.x * 1000f) / 1000f;
		float num2 = Mathf.Round(v3.y * 1000f) / 1000f;
		if (!isList)
		{
			return $"{num},{num2}";
		}
		return $"{num}|{num2}";
	}

	public static bool ToVector3(this List<float> list, out Vector3 pos, out Vector3 rot)
	{
		pos = new Vector3(list.SafeGetDataSlient(0, 0f), list.SafeGetDataSlient(1, 0f), list.SafeGetDataSlient(2, 0f));
		rot = new Vector3(list.SafeGetDataSlient(3, 0f), list.SafeGetDataSlient(4, 0f), list.SafeGetDataSlient(5, 0f));
		return list.Count >= 6;
	}

	public static Vector3 ToVector3(this string str, char splitSign = '|')
	{
		if (string.IsNullOrEmpty(str))
		{
			return Vector3.zero;
		}
		string[] array = str.Split(splitSign);
		return array.Length switch
		{
			3 => new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2])), 
			2 => (Vector3)new Vector2(float.Parse(array[0]), float.Parse(array[1])), 
			_ => Vector3.zero, 
		};
	}

	public static bool ToVector3(this string str, out Vector3 pos, out Vector3 rot, char splitSign = '|')
	{
		pos = Vector3.zero;
		rot = Vector3.zero;
		string[] array = str.Split(splitSign);
		if (array.Length < 6)
		{
			return false;
		}
		pos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
		rot = new Vector3(float.Parse(array[3]), float.Parse(array[4]), float.Parse(array[5]));
		return true;
	}

	public static Vector3Int ToVector3Int(this string str, char splitSign = '|')
	{
		Vector3 vector = str.ToVector3(splitSign);
		return new Vector3Int((int)vector.x, (int)vector.y, (int)vector.z);
	}

	public static int ToIntX3(this float val)
	{
		return (int)(val * 1000f);
	}

	public static T Clone<T>(this T obj) where T : new()
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, obj);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return (T)binaryFormatter.Deserialize(memoryStream);
	}
}
