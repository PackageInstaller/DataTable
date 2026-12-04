#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class UnityUtil
{
	private static Dictionary<string, int> _TriggerNameHashDic = new Dictionary<string, int>();

	public static readonly Dictionary<int, List<string>> lobbyClothBrokenLodName = new Dictionary<int, List<string>>
	{
		{
			0,
			new List<string> { "_F_lodbreakLobby", "_lodbreakLobby" }
		},
		{
			1,
			new List<string> { "_F_lodbreakLobby", "_lodbreakLobby" }
		}
	};

	public static readonly Dictionary<int, List<string>> battleClothBrokenLodName = new Dictionary<int, List<string>>
	{
		{
			0,
			new List<string> { "_F_lodbreakHall_lod2", "_F_lod2", "_lodbreakHall_lod2" }
		},
		{
			1,
			new List<string> { "_F_lodbreakHall_lod3", "_F_lod3", "_lodbreakHall_lod3" }
		},
		{
			2,
			new List<string> { "_F_lodbreakHall_lod4", "_F_lod4", "_lodbreakHall_lod4" }
		}
	};

	public static string clothBrokenLodName = "_lodbreak";

	public static readonly Dictionary<int, List<string>> battleRoleLodName = new Dictionary<int, List<string>>
	{
		{
			0,
			new List<string> { "_F_lod2", "_lod2" }
		},
		{
			1,
			new List<string> { "_F_lod3", "_lod3" }
		},
		{
			2,
			new List<string> { "_F_lod4", "_lod4" }
		}
	};

	public static string tpSuffix = "_3P";

	public static bool TryFixLodGroupRenderers(LODGroup lodGroup)
	{
		if (lodGroup == null)
		{
			return false;
		}
		List<(int, int)> list = CollectionPool<List<(int, int)>, (int, int)>.Get();
		List<Renderer> list2 = CollectionPool<List<Renderer>, Renderer>.Get();
		try
		{
			LOD[] lODs = lodGroup.GetLODs();
			HashSet<Renderer> hashSet = new HashSet<Renderer>();
			for (int i = 0; i < lODs.Length; i++)
			{
				LOD lOD = lODs[i];
				for (int j = 0; j < lOD.renderers.Length; j++)
				{
					Renderer renderer = lOD.renderers[j];
					if (renderer != null)
					{
						hashSet.Add(renderer);
					}
					else
					{
						list.Add((i, j));
					}
				}
			}
			if (list.Count == 0)
			{
				return false;
			}
			bool flag = false;
			foreach (object item in lodGroup.transform)
			{
				if (item is Transform transform)
				{
					SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
					if (component != null)
					{
						list2.Add(component);
					}
				}
			}
			int num = (lodGroup.gameObject.name.Contains(tpSuffix) ? 1 : 0);
			foreach (var (num2, num3) in list)
			{
				if (battleRoleLodName.ContainsKey(num2))
				{
					List<string> list3 = battleRoleLodName.get_Item(num2 + num);
					Renderer renderer2 = FindMatchingRendererInChildren(list2, list3, hashSet);
					if (renderer2 != null)
					{
						lODs[num2].renderers[num3] = renderer2;
						flag = true;
						hashSet.Add(renderer2);
						continue;
					}
					CSnapLogInstance.ErrorAdditional($"[Mesh]LOD{num2} 有一个空Renderer槽位，但在子对象中找不到任何【未被使用的】、名称以 " + "'" + string.Join("' 或 '", list3) + "' 结尾的Renderer。" + lodGroup.gameObject);
				}
			}
			if (flag)
			{
				lodGroup.SetLODs(lODs);
				CSnapLogInstance.ErrorAdditional("[Mesh]" + lodGroup.gameObject.name + "LODGroup 需要检查，兜底修复完成。");
			}
			return flag;
		}
		finally
		{
			CollectionPool<List<(int, int)>, (int, int)>.Release(list);
			CollectionPool<List<Renderer>, Renderer>.Release(list2);
		}
	}

	public static Renderer FindMatchingRendererInChildren(List<Renderer> childRenderers, List<string> nameSuffixes, HashSet<Renderer> usedRenderers)
	{
		foreach (Renderer childRenderer in childRenderers)
		{
			if (usedRenderers.Contains(childRenderer))
			{
				continue;
			}
			for (int i = 0; i < nameSuffixes.Count; i++)
			{
				string value = nameSuffixes.get_Item(i);
				if (childRenderer.name.EndsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					if (childRenderer.name.Contains(clothBrokenLodName))
					{
						childRenderer.gameObject.SetActive(value: false);
					}
					return childRenderer;
				}
			}
		}
		return null;
	}

	public static int TranslateAnimateNameToHash(string animName)
	{
		int value = 0;
		if (!_TriggerNameHashDic.TryGetValue(animName, out value))
		{
			value = Animator.StringToHash(animName);
			_TriggerNameHashDic.Add(animName, value);
		}
		return value;
	}

	public static void CleanupAnimateHashData()
	{
		_TriggerNameHashDic.Clear();
	}

	public static Transform FindSocketTsFromTarget(string socketName, Transform parent, bool isActiveOnly = false)
	{
		if (string.IsNullOrEmpty(socketName) || parent == null)
		{
			return null;
		}
		Transform result = null;
		Transform[] componentsInChildren = parent.GetComponentsInChildren<Transform>(!isActiveOnly);
		foreach (Transform transform in componentsInChildren)
		{
			if (!(transform.name != socketName))
			{
				result = transform;
				break;
			}
		}
		return result;
	}

	public static Transform[] FindSocketTsListFromTarget(string socketName, Transform parent, bool isActiveOnly = false)
	{
		if (string.IsNullOrEmpty(socketName) || parent == null)
		{
			return null;
		}
		List<Transform> list = new List<Transform>();
		Transform[] componentsInChildren = parent.GetComponentsInChildren<Transform>(!isActiveOnly);
		foreach (Transform transform in componentsInChildren)
		{
			if (!(transform.name != socketName))
			{
				list.Add(transform);
			}
		}
		return list.ToArray();
	}

	public static bool CompareName(string comparedName, Transform transform)
	{
		if (string.IsNullOrEmpty(comparedName) || transform == null)
		{
			return false;
		}
		return transform.name == comparedName;
	}

	public static bool CompareName(string comparedName, GameObject gameObject)
	{
		if (string.IsNullOrEmpty(comparedName) || gameObject == null)
		{
			return false;
		}
		return gameObject.name == comparedName;
	}

	public static string GetDataPath()
	{
		return Application.persistentDataPath;
	}

	public static string LoadTextFromResource(string path)
	{
		TextAsset textAsset = Resources.Load<TextAsset>(path);
		if (textAsset != null)
		{
			return textAsset.text;
		}
		return null;
	}

	public static Texture2D LoadTextureFromJson(string jsonStr)
	{
		byte[] data = Convert.FromBase64String(jsonStr);
		Texture2D texture2D = new Texture2D(2, 2)
		{
			name = "jsonStr"
		};
		texture2D.LoadImage(data);
		return texture2D;
	}

	public static string GetDeviceUUID()
	{
		return SystemInfo.deviceUniqueIdentifier;
	}

	public static int GetMaterialCount(Renderer renderer)
	{
		return renderer.sharedMaterials.Length;
	}
}
