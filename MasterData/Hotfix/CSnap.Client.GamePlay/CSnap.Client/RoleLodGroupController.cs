#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class RoleLodGroupController : MonoBehaviour
{
	public bool needSwitchLod;

	public LODGroup lodGroup;

	public SerializableDictionary<ELODType, LODContainer> serializableLodsMap;

	private SerializableDictionary<ELODType, LOD[]> lodsMap;

	public ELODType currentLODType;

	private void Awake()
	{
		if (lodGroup == null)
		{
			lodGroup = GetComponent<LODGroup>();
		}
		if (!needSwitchLod)
		{
			return;
		}
		if (serializableLodsMap != null)
		{
			lodsMap = new SerializableDictionary<ELODType, LOD[]>();
			TryFixLODContainerRenderers(this);
			{
				foreach (KeyValuePair<ELODType, LODContainer> item in serializableLodsMap)
				{
					lodsMap.AddKeyAndValue(item.Key, item.Value.GetLods());
				}
				return;
			}
		}
		needSwitchLod = false;
	}

	public void SwitchLOD(ELODType targetLodType)
	{
		if (!needSwitchLod || !(lodGroup != null) || lodsMap == null || !lodsMap.TryGetValue(targetLodType, out var value))
		{
			return;
		}
		LOD[] value2;
		foreach (KeyValuePair<ELODType, LOD[]> item in lodsMap)
		{
			if (item.Key == targetLodType)
			{
				continue;
			}
			value2 = item.Value;
			for (int i = 0; i < value2.Length; i++)
			{
				Renderer[] renderers = value2[i].renderers;
				for (int j = 0; j < renderers.Length; j++)
				{
					renderers[j].gameObject.SetActive(value: false);
				}
			}
		}
		value2 = value;
		for (int i = 0; i < value2.Length; i++)
		{
			Renderer[] renderers = value2[i].renderers;
			for (int j = 0; j < renderers.Length; j++)
			{
				renderers[j].gameObject.SetActive(value: true);
			}
		}
		lodGroup.SetLODs(value);
		currentLODType = targetLodType;
	}

	public static bool TryFixLODContainerRenderers(RoleLodGroupController lodGroup)
	{
		bool result = false;
		List<(ELODType, int, int)> list = CollectionPool<List<(ELODType, int, int)>, (ELODType, int, int)>.Get();
		Dictionary<ELODType, HashSet<Renderer>> dictionary = new Dictionary<ELODType, HashSet<Renderer>>();
		List<Renderer> list2 = CollectionPool<List<Renderer>, Renderer>.Get();
		try
		{
			foreach (KeyValuePair<ELODType, LODContainer> item4 in lodGroup.serializableLodsMap)
			{
				ELODType key = item4.Key;
				LODContainer value = item4.Value;
				if (value == null || value.SerializableLods == null)
				{
					Debug.LogError("传入的 LODContainer 或其内部LOD数组为空。");
					return false;
				}
				SerializableLOD[] serializableLods = value.SerializableLods;
				for (int i = 0; i < serializableLods.Length; i++)
				{
					SerializableLOD serializableLOD = serializableLods[i];
					for (int j = 0; j < serializableLOD.renderers.Length; j++)
					{
						GameObject gameObject = serializableLOD.renderers[j];
						if (gameObject != null)
						{
							Renderer component = gameObject.GetComponent<Renderer>();
							if (component != null)
							{
								if (!dictionary.ContainsKey(key))
								{
									dictionary.Add(key, new HashSet<Renderer>());
								}
								dictionary.get_Item(key).Add(component);
							}
						}
						else
						{
							list.Add((key, i, j));
						}
					}
				}
			}
			if (list.Count == 0)
			{
				return false;
			}
			foreach (object item5 in lodGroup.transform)
			{
				if (item5 is Transform transform)
				{
					SkinnedMeshRenderer component2 = transform.GetComponent<SkinnedMeshRenderer>();
					if (component2 != null)
					{
						list2.Add(component2);
					}
				}
			}
			int num = (lodGroup.gameObject.name.Contains(UnityUtil.tpSuffix) ? 1 : 0);
			foreach (var item6 in list)
			{
				ELODType item = item6.Item1;
				int item2 = item6.Item2;
				int item3 = item6.Item3;
				Dictionary<int, List<string>> dictionary2 = ((item == ELODType.Normal) ? UnityUtil.battleRoleLodName : UnityUtil.battleClothBrokenLodName);
				if (dictionary2.ContainsKey(item2))
				{
					List<string> list3 = dictionary2.get_Item(item2 + num);
					HashSet<Renderer> hashSet = dictionary.get_Item(item);
					Renderer renderer = UnityUtil.FindMatchingRendererInChildren(list2, list3, hashSet);
					if (renderer != null)
					{
						((Dictionary<ELODType, LODContainer>)lodGroup.serializableLodsMap).get_Item(item).SerializableLods[item2].renderers[item3] = renderer.gameObject;
						result = true;
						hashSet.Add(renderer);
						continue;
					}
					CSnapLogInstance.ErrorAdditional($"[Mesh]LOD{item2} 有一个空Renderer槽位，但在子对象中找不到任何【未被使用的】、名称以 " + "'" + string.Join("' 或 '", list3) + "' 结尾的Renderer。" + lodGroup.gameObject);
				}
			}
			return result;
		}
		finally
		{
			CollectionPool<List<(ELODType, int, int)>, (ELODType, int, int)>.Release(list);
			CollectionPool<List<Renderer>, Renderer>.Release(list2);
		}
	}
}
