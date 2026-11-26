using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.RenderPipeline.PrefabBrush;

public static class PrefabBrushUtility
{
	public static Vector2Int ILLEGAL_INDEX = new Vector2Int(-25536, -25536);

	public static Vector2Int PositionToIndex(Vector3 position)
	{
		int x = Mathf.FloorToInt(position.x / (float)Const.GRID_SIZE);
		int y = Mathf.FloorToInt(position.z / (float)Const.GRID_SIZE);
		return new Vector2Int(x, y);
	}

	public static float GetDensityStep(float density)
	{
		return (float)Const.GRID_SIZE / (density * (float)Const.GRID_SIZE);
	}

	public static Vector2Int GetDensityIndex(Vector3 position, float density)
	{
		float densityStep = GetDensityStep(density);
		int x = Mathf.FloorToInt(position.x / densityStep);
		int y = Mathf.FloorToInt(position.z / densityStep);
		return new Vector2Int(x, y);
	}

	public static RaycastHit DensityIndexRayCast(Vector2Int index, float y, float density, LayerMask layerMask)
	{
		float densityStep = GetDensityStep(density);
		if (!ObjectCast(new Vector3((float)index.x * densityStep + densityStep * Random.value, y + 10f, (float)index.y * densityStep + densityStep * Random.value), layerMask, out var hit))
		{
			Vector3 point = new Vector3(hit.point.x, y, hit.point.z);
			hit.point = point;
		}
		return hit;
	}

	public static List<float> FilterYValues(IObjects objects, List<int> indexs, float range)
	{
		List<float> list = new List<float>();
		foreach (int index in indexs)
		{
			Vector3 position = objects.GetPosition(index);
			bool flag = true;
			foreach (float item in list)
			{
				if (Mathf.Abs(item - position.y) <= range)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(position.y);
			}
		}
		return list;
	}

	public static bool DensityHasBeen(IObjects objects, Vector3 position, float density)
	{
		if (objects is PatchObjects patchObjects)
		{
			return patchObjects.DensityHasBeen(position, density);
		}
		Vector2Int originIndex = GetDensityIndex(position, density);
		bool ret = false;
		float step = GetDensityStep(density);
		float originY = position.y;
		objects.ForEachUntil((int i) =>
		{
			Vector3 position2 = objects.GetPosition(i);
			if (Mathf.Abs(position2.y - originY) > 3f)
			{
				return true;
			}
			if (Mathf.FloorToInt(position2.x / step) != originIndex.x)
			{
				return true;
			}
			if (Mathf.FloorToInt(position2.z / step) != originIndex.y)
			{
				return true;
			}
			ret = true;
			return false;
		});
		return ret;
	}

	public static Dictionary<Vector2Int, List<int>> CollectDensityMap(IObjects objects, float density)
	{
		Dictionary<Vector2Int, List<int>> densityMap = new Dictionary<Vector2Int, List<int>>();
		GetDensityStep(density);
		objects.ForEach((int i) =>
		{
			Vector2Int densityIndex = GetDensityIndex(objects.GetPosition(i), density);
			if (!densityMap.ContainsKey(densityIndex))
			{
				densityMap.Add(densityIndex, new List<int>());
			}
			densityMap.get_Item(densityIndex).Add(i);
			return true;
		});
		return densityMap;
	}

	public static Vector3 HandleMinMax(Vector3 min, Vector3 max)
	{
		for (int i = 0; i < 3; i++)
		{
			min.set_Item(i, (min.get_Item(i) > max.get_Item(i)) ? max.get_Item(i) : min.get_Item(i));
		}
		return min;
	}

	public static float GetPrefabSize(GameObject prefab)
	{
		float num = 1f;
		Renderer component = prefab.GetComponent<Renderer>();
		if ((bool)component)
		{
			num *= component.bounds.size.magnitude;
		}
		return num;
	}

	public static bool ObjectCast(Vector3 position, LayerMask layerMask, out RaycastHit hit)
	{
		return Physics.Raycast(position + Vector3.up * 50f, Vector3.down, out hit, 100f, layerMask);
	}

	public static int UnitSort(Unit a, Unit b)
	{
		string text = (a.prefab ? a.prefab.name : "");
		string strB = (b.prefab ? b.prefab.name : "");
		return text.CompareTo(strB);
	}

	public static string GetAssetPath(string dataPath = "")
	{
		string text = dataPath;
		if (text.Length == 0)
		{
			text = SceneManager.GetActiveScene().path;
			text = Path.GetDirectoryName(text);
			text = Path.GetDirectoryName(text);
			text = text.Replace("\\", "/");
			text = text + "/" + Const.ASSET_FOLDER;
		}
		return text;
	}

	public static PatchObject NewPatchObject(Vector3 position, Vector3 scale, Quaternion rotation, Vector3 normal)
	{
		Vector3 eulerAngles = rotation.eulerAngles;
		return new PatchObject
		{
			a = position.x,
			b = position.y,
			c = position.z,
			d = scale.x,
			e = scale.y,
			f = eulerAngles.x,
			g = eulerAngles.y,
			h = eulerAngles.z,
			i = normal.x,
			j = normal.y,
			k = normal.z
		};
	}

	public static void ConvertToPatchObjects(Transform root, List<PatchObject> objects)
	{
		objects.Clear();
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			PatchObject item = NewPatchObject(child.position, child.localScale, child.rotation, Vector3.up);
			objects.Add(item);
		}
	}

	public static int MergePatchGroups(PatchData data, GameObject srcPrefab, GameObject dstPrefab, bool dstUsingOffset, Vector3 dstOffset)
	{
		if (data == null || srcPrefab == null || dstPrefab == null)
		{
			return 0;
		}
		if (srcPrefab == dstPrefab)
		{
			return 0;
		}
		PatchGroup patchGroup = data.GetGroup(srcPrefab, createIfMissing: false);
		if (patchGroup == null || patchGroup.objects == null || patchGroup.objects.Count == 0)
		{
			return 0;
		}
		PatchGroup patchGroup2 = data.GetGroup(dstPrefab, createIfMissing: true);
		if (patchGroup2.objects == null)
		{
			patchGroup2.objects = new List<PatchObject>();
		}
		patchGroup2.usingOffset = dstUsingOffset;
		if (dstUsingOffset)
		{
			patchGroup2.offset = dstOffset;
		}
		Vector3 vector = (dstUsingOffset ? dstOffset : Vector3.zero);
		Vector3 vector2 = (patchGroup.usingOffset ? patchGroup.offset : Vector3.zero);
		int num = 0;
		foreach (PatchObject @object in patchGroup.objects)
		{
			PatchObject item = @object;
			item.Position = @object.Position + vector2 - vector;
			patchGroup2.objects.Add(item);
			num++;
		}
		patchGroup.objects.Clear();
		patchGroup.dirty = true;
		patchGroup2.dirty = true;
		return num;
	}

	public static int NormalizeGroups(PatchData data)
	{
		if (data == null || data.groups == null)
		{
			return 0;
		}
		Dictionary<GameObject, PatchGroup> dictionary = new Dictionary<GameObject, PatchGroup>();
		List<int> list = new List<int>();
		for (int i = 0; i < data.groups.Count; i++)
		{
			PatchGroup patchGroup = data.groups.get_Item(i);
			if (patchGroup == null || patchGroup.prefab == null)
			{
				list.Add(i);
			}
			else if (dictionary.ContainsKey(patchGroup.prefab))
			{
				PatchGroup patchGroup2 = dictionary.get_Item(patchGroup.prefab);
				if (patchGroup2.objects == null)
				{
					patchGroup2.objects = new List<PatchObject>();
				}
				if (patchGroup.objects != null && patchGroup.objects.Count > 0)
				{
					Vector3 vector = (patchGroup2.usingOffset ? patchGroup2.offset : Vector3.zero);
					Vector3 vector2 = (patchGroup.usingOffset ? patchGroup.offset : Vector3.zero);
					foreach (PatchObject @object in patchGroup.objects)
					{
						PatchObject item = @object;
						item.Position = @object.Position + vector2 - vector;
						patchGroup2.objects.Add(item);
					}
					patchGroup2.dirty = true;
				}
				list.Add(i);
			}
			else
			{
				dictionary.set_Item(patchGroup.prefab, patchGroup);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			data.groups.RemoveAt(list.get_Item(num));
		}
		return list.Count;
	}

	public static bool IsMainScene(Scene scene)
	{
		return !scene.name.Contains("-");
	}

	public static Vector2Int GetSceneIndex(string name)
	{
		string pattern = "(.*)_([0-9N]+)-([0-9N]+).*";
		Match match = Regex.Match(name, pattern);
		if (!match.Success || match.Groups.Count != 4)
		{
			return ILLEGAL_INDEX;
		}
		int y = IndexToNumber(match.Groups.get_Item(2).Value);
		int x = IndexToNumber(match.Groups.get_Item(3).Value);
		return new Vector2Int
		{
			x = x,
			y = y
		};
	}

	private static int IndexToNumber(string indexStr)
	{
		if (indexStr.Length == 0)
		{
			return 0;
		}
		if (indexStr.get_Chars(0) != 'N')
		{
			return int.Parse(indexStr);
		}
		return -int.Parse(indexStr.Substring(1));
	}

	public static Vector2Int GetSceneIndex(Scene scene)
	{
		return GetSceneIndex(scene.name);
	}

	public static Scene GetSceneWithPosition(Vector3 position)
	{
		Vector2Int vector2Int = PositionToIndex(position);
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (GetSceneIndex(sceneAt) == vector2Int)
			{
				return sceneAt;
			}
		}
		return SceneManager.GetSceneAt(0);
	}

	public static bool IsLegalScene(Scene scene)
	{
		return IsLegalScene(GetSceneIndex(scene));
	}

	public static bool IsLegalScene(Vector2Int index)
	{
		return index != ILLEGAL_INDEX;
	}

	public static Vector3 GetSceneOrigin(Scene scene)
	{
		Vector2Int sceneIndex = GetSceneIndex(scene);
		return new Vector3(sceneIndex.x * Const.GRID_SIZE, 0f, sceneIndex.y * Const.GRID_SIZE);
	}

	public static bool InSceneRange(Scene scene, Vector3 position)
	{
		return GetSceneIndex(scene) == PositionToIndex(position);
	}

	public static Transform[] FindRoots()
	{
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (IsLegalScene(GetSceneIndex(sceneAt)))
			{
				Transform[] array = FindRoots(sceneAt);
				foreach (Transform item in array)
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	public static Transform[] FindRoots(Scene scene)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			string name = rootGameObjects[i].name;
			if (name == "[Model]" || name == "[Plants]")
			{
				Transform transform = rootGameObjects[i].transform.Find("Prefab Brush");
				if ((bool)transform)
				{
					list.Add(transform);
				}
			}
		}
		return list.ToArray();
	}

	public static bool HasRoot(Scene scene, Unit unit)
	{
		GameObject gameObject = FindTypeGoInModel(scene, unit.prefabType);
		if (!gameObject)
		{
			return false;
		}
		Transform transform = gameObject.transform.Find("Prefab Brush");
		if (!transform)
		{
			return false;
		}
		string n = ToRootName(unit.prefab.name);
		if (!transform.Find(n))
		{
			return false;
		}
		return true;
	}

	public static Transform FindRoot(Scene scene, Unit unit)
	{
		Scene activeScene = SceneManager.GetActiveScene();
		GameObject gameObject = FindTypeGoInModel(scene, unit.prefabType);
		SceneManager.SetActiveScene(scene);
		if (gameObject == null)
		{
			gameObject = createTypeGo(scene, unit.prefabType);
		}
		Transform transform = gameObject.transform.Find("Prefab Brush");
		if (!transform)
		{
			GameObject gameObject2 = new GameObject("Prefab Brush");
			gameObject2.transform.SetParent(gameObject.transform);
			transform = gameObject2.transform;
		}
		string text = ToRootName(unit.prefab.name);
		Transform transform2 = transform.Find(text);
		if (!transform2)
		{
			GameObject gameObject3 = new GameObject(text);
			gameObject3.transform.SetParent(transform);
			transform2 = gameObject3.transform;
		}
		transform = transform2;
		SceneManager.SetActiveScene(activeScene);
		return transform;
	}

	private static string PrefabTypeToTypeName(PrefabType type)
	{
		return "[" + type.ToString() + "]";
	}

	private static GameObject FindTypeGo(Scene scene, string typeName)
	{
		GameObject result = null;
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (rootGameObjects[i].name == typeName)
			{
				result = rootGameObjects[i];
				break;
			}
		}
		return result;
	}

	private static GameObject FindTypeGoInModel(Scene scene, PrefabType type)
	{
		string text = PrefabTypeToTypeName(type);
		GameObject modelGoInScene = GetModelGoInScene(scene);
		if (modelGoInScene == null)
		{
			return null;
		}
		foreach (Transform item in modelGoInScene.transform)
		{
			if (item.name == text)
			{
				return item.gameObject;
			}
		}
		return null;
	}

	private static GameObject GetModelGoInScene(Scene scene)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		GameObject result = null;
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (rootGameObjects[i].name == "[Model]")
			{
				result = rootGameObjects[i];
				break;
			}
		}
		return result;
	}

	private static GameObject createTypeGo(Scene scene, PrefabType type)
	{
		string name = PrefabTypeToTypeName(type);
		GameObject gameObject = GetModelGoInScene(scene);
		if (!gameObject)
		{
			gameObject = new GameObject("[Model]");
		}
		GameObject gameObject2 = FindTypeGoInModel(scene, type);
		if (!gameObject2)
		{
			gameObject2 = new GameObject(name);
			gameObject2.transform.SetParent(gameObject.transform);
		}
		return gameObject2;
	}

	public static void RandomTransform(Unit unit, RaycastHit hit, out Vector3 position, out Vector3 scale, out Quaternion rotation)
	{
		Vector3 vector = hit.normal * Mathf.Lerp(unit.heightShift.x, unit.heightShift.y, Random.value);
		Quaternion quaternion = Quaternion.LookRotation(unit.slopAngle ? hit.normal : Vector3.up, Vector3.down) * Quaternion.Euler(90f, 0f, 0f);
		position = hit.point + vector;
		scale = Vector3.Lerp(unit.scaleA, unit.scaleB, Random.value);
		rotation = quaternion * Quaternion.Euler(Vector3.Lerp(unit.rotationA, unit.rotationB, Random.value));
	}

	public static void RandomTransform(Unit unit, RaycastHit hit, out Vector3 scale, out Quaternion rotation)
	{
		_ = hit.normal * Mathf.Lerp(unit.heightShift.x, unit.heightShift.y, Random.value);
		Quaternion quaternion = Quaternion.LookRotation(unit.slopAngle ? hit.normal : Vector3.up, Vector3.down) * Quaternion.Euler(90f, 0f, 0f);
		scale = Vector3.Lerp(unit.scaleA, unit.scaleB, Random.value);
		rotation = quaternion * Quaternion.Euler(Vector3.Lerp(unit.rotationA, unit.rotationB, Random.value));
	}

	public static string ToRootName(string name)
	{
		if (name.IndexOf("pre_") == 0 || name.IndexOf("fbx_") == 0)
		{
			name = name.Substring(4);
		}
		return name;
	}

	public static void ClearRoot(Transform root)
	{
		for (int num = root.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(root.GetChild(num).gameObject);
		}
	}
}
