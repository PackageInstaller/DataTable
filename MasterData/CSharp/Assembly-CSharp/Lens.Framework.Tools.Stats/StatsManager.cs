using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Tools.RuntimeDebug;
using UnityEngine;
using UnityEngine.Profiling;

namespace Lens.Framework.Tools.Stats;

public static class StatsManager
{
	public struct Counts
	{
		public int groupCount;

		public int objectCount;

		public int vertCount;

		public static Counts operator +(Counts a, Counts b)
		{
			return new Counts
			{
				groupCount = a.groupCount + b.groupCount,
				objectCount = a.objectCount + b.objectCount,
				vertCount = a.vertCount + b.vertCount
			};
		}
	}

	public struct Group
	{
		public string name;

		public int vertCount;

		public int subMesh;

		public int count;

		public bool instanced;
	}

	public struct MeshData
	{
		public int vertCount;

		public string name;
	}

	private const string PREFAB_PATH = "Program/Other/pre_statsViewer.prefab";

	private static Dictionary<StatsType, Counts> NormalCountsMap = new Dictionary<StatsType, Counts>
	{
		{
			StatsType.VisibleMesh,
			default
		},
		{
			StatsType.VisibleShadow,
			default
		},
		{
			StatsType.VisibleTerrain,
			default
		},
		{
			StatsType.Plant,
			default
		}
	};

	private static Dictionary<StatsType, Counts> InstancedCountsMap = new Dictionary<StatsType, Counts>
	{
		{
			StatsType.VisibleMesh,
			default
		},
		{
			StatsType.VisibleShadow,
			default
		},
		{
			StatsType.VisibleTerrain,
			default
		},
		{
			StatsType.Plant,
			default
		}
	};

	private static Dictionary<StatsType, Counts> MemoryCountsMap = new Dictionary<StatsType, Counts>
	{
		{
			StatsType.MemoryTexture,
			default
		},
		{
			StatsType.MemoryMesh,
			default
		},
		{
			StatsType.MemoryMaterial,
			default
		}
	};

	private static Dictionary<StatsType, Dictionary<string, Group>> NormalGroupMap = new Dictionary<StatsType, Dictionary<string, Group>>
	{
		{
			StatsType.VisibleMesh,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.VisibleShadow,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.VisibleTerrain,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.Plant,
			new Dictionary<string, Group>(100)
		}
	};

	private static Dictionary<StatsType, Dictionary<string, Group>> InstancedGroupMap = new Dictionary<StatsType, Dictionary<string, Group>>
	{
		{
			StatsType.VisibleMesh,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.VisibleShadow,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.VisibleTerrain,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.Plant,
			new Dictionary<string, Group>(100)
		}
	};

	private static Dictionary<StatsType, Dictionary<string, Group>> MemoryGroupMap = new Dictionary<StatsType, Dictionary<string, Group>>
	{
		{
			StatsType.MemoryTexture,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.MemoryMesh,
			new Dictionary<string, Group>(100)
		},
		{
			StatsType.MemoryMaterial,
			new Dictionary<string, Group>(100)
		}
	};

	private static Dictionary<Mesh, MeshData> MeshDataCache = new Dictionary<Mesh, MeshData>(100);

	private static List<Group> List = new List<Group>(100);

	private static float Timer;

	private static int FrameCount;

	private static Counts TotalNormalCounts;

	private static Counts TotalInstancedCounts;

	private static Counts TotalMemoryCounts;

	private static Vector3 CameraPosition;

	private static Quaternion CameraRotation;

	private static bool Changed;

	private static int TickProcess;

	private static StatsType OldViewType;

	private static GameObject Viewer;

	private static bool HasRegister;

	public static int FPS;

	public static float FrameTime;

	public static int LightCount;

	public static StatsType ViewType;

	public static bool Enable;

	public static bool IsTick
	{
		get
		{
			if (Enable)
			{
				return Changed;
			}
			return false;
		}
	}

	public static event Action TickEvent;

	public static void RegisterAction()
	{
		if (HasRegister)
		{
			return;
		}
		RuntimeDebugActionHelper.RegisterToggle("GM Tools", "性能预览器", () => Enable, (bool enable) =>
		{
			Enable = enable;
			if ((bool)Viewer)
			{
				Viewer.SetActive(enable);
			}
			else
			{
				InitViewer().Forget();
			}
		});
		HasRegister = true;
	}

	public static void ClearInstanced()
	{
		TotalInstancedCounts = default;
		List.Clear();
		InstancedCountsMap.set_Item(StatsType.VisibleMesh, default(Counts));
		InstancedCountsMap.set_Item(StatsType.VisibleShadow, default(Counts));
		InstancedCountsMap.set_Item(StatsType.VisibleTerrain, default(Counts));
		InstancedCountsMap.set_Item(StatsType.Plant, default(Counts));
		foreach (KeyValuePair<StatsType, Dictionary<string, Group>> item in InstancedGroupMap)
		{
			item.Value.Clear();
		}
	}

	public static void Clear()
	{
		ClearInstanced();
		TotalNormalCounts = default;
		NormalCountsMap.set_Item(StatsType.VisibleMesh, default(Counts));
		NormalCountsMap.set_Item(StatsType.VisibleShadow, default(Counts));
		NormalCountsMap.set_Item(StatsType.VisibleTerrain, default(Counts));
		NormalCountsMap.set_Item(StatsType.Plant, default(Counts));
		TotalMemoryCounts = default;
		MemoryCountsMap.set_Item(StatsType.MemoryTexture, default(Counts));
		MemoryCountsMap.set_Item(StatsType.MemoryMesh, default(Counts));
		MemoryCountsMap.set_Item(StatsType.MemoryMaterial, default(Counts));
		MeshDataCache.Clear();
		foreach (KeyValuePair<StatsType, Dictionary<string, Group>> item in NormalGroupMap)
		{
			item.Value.Clear();
		}
		foreach (KeyValuePair<StatsType, Dictionary<string, Group>> item2 in MemoryGroupMap)
		{
			item2.Value.Clear();
		}
	}

	public static void Update(Camera camera)
	{
		Timer += Time.deltaTime;
		FrameCount++;
		if (Timer >= 1f)
		{
			FPS = FrameCount;
			FrameTime = Timer / (float)FrameCount;
			Timer--;
			FrameCount = 0;
		}
		Vector3 position = camera.transform.position;
		Quaternion rotation = camera.transform.rotation;
		Changed = TickProcess > 0 || !Equal(position, CameraPosition) || !Equal(rotation, CameraRotation);
		CameraPosition = position;
		CameraRotation = rotation;
		if (TickProcess > 0)
		{
			TickProcess--;
		}
	}

	public static void Collect(StatsType statsType, Mesh mesh, int subMesh, int count, bool instanced)
	{
		MeshData meshData = GetMeshData(mesh);
		if (meshData.vertCount != 0)
		{
			Collect(statsType, meshData.name, meshData.vertCount, subMesh, count, instanced);
		}
	}

	public static void Collect(StatsType statsType, string name, int vertCount, int subMesh, int count, bool instanced)
	{
		Counts counts = (instanced ? TotalInstancedCounts : TotalNormalCounts);
		Counts value = (instanced ? InstancedCountsMap.get_Item(statsType) : NormalCountsMap.get_Item(statsType));
		Dictionary<string, Group> dictionary = (instanced ? InstancedGroupMap.get_Item(statsType) : NormalGroupMap.get_Item(statsType));
		if (!dictionary.ContainsKey(name) || instanced)
		{
			if (!dictionary.ContainsKey(name))
			{
				Group value2 = new Group
				{
					name = name,
					vertCount = vertCount,
					subMesh = subMesh,
					count = count,
					instanced = instanced
				};
				dictionary.Add(name, value2);
				counts.groupCount++;
				value.groupCount++;
			}
			else
			{
				Group value3 = dictionary.get_Item(name);
				value3.count += count;
				dictionary.set_Item(name, value3);
			}
			value.objectCount += count;
			value.vertCount += vertCount * count;
			counts.objectCount += count;
			counts.vertCount += vertCount * count;
			if (instanced)
			{
				InstancedCountsMap.set_Item(statsType, value);
				TotalInstancedCounts = counts;
			}
			else
			{
				NormalCountsMap.set_Item(statsType, value);
				TotalNormalCounts = counts;
			}
			if (!instanced)
			{
				TickProcess = 1;
			}
		}
	}

	public static void UnRegister(StatsType statsType, Mesh mesh, bool instanced)
	{
		MeshData meshData = GetMeshData(mesh);
		if (meshData.vertCount == 0)
		{
			return;
		}
		Dictionary<string, Group> dictionary = (instanced ? InstancedGroupMap.get_Item(statsType) : NormalGroupMap.get_Item(statsType));
		if (dictionary.ContainsKey(meshData.name))
		{
			string name = meshData.name;
			int vertCount = meshData.vertCount;
			Counts counts = (instanced ? TotalInstancedCounts : TotalNormalCounts);
			Counts value = (instanced ? InstancedCountsMap.get_Item(statsType) : NormalCountsMap.get_Item(statsType));
			int count = dictionary.get_Item(name).count;
			value.groupCount--;
			value.objectCount -= count;
			value.vertCount -= vertCount * count;
			counts.groupCount--;
			counts.objectCount -= count;
			counts.vertCount -= vertCount * count;
			if (instanced)
			{
				InstancedCountsMap.set_Item(statsType, value);
				TotalInstancedCounts = counts;
			}
			else
			{
				NormalCountsMap.set_Item(statsType, value);
				TotalNormalCounts = counts;
			}
			dictionary.Remove(meshData.name);
			if (!instanced)
			{
				TickProcess = 1;
			}
		}
	}

	public static void Collect(UnityEngine.Object obj)
	{
		if (!obj)
		{
			return;
		}
		StatsType statsType = StatsType.None;
		if (obj is Texture)
		{
			statsType = StatsType.MemoryTexture;
		}
		else if (obj is Mesh)
		{
			statsType = StatsType.MemoryMesh;
		}
		else
		{
			if (!(obj is Material))
			{
				return;
			}
			statsType = StatsType.MemoryMaterial;
		}
		string name = obj.name;
		if (!MemoryGroupMap.get_Item(statsType).ContainsKey(name))
		{
			int num = (int)Profiler.GetRuntimeMemorySizeLong(obj);
			Counts value = MemoryCountsMap.get_Item(statsType);
			value.groupCount++;
			value.vertCount += num;
			TotalMemoryCounts.vertCount += num;
			MemoryGroupMap.get_Item(statsType).Add(name, new Group
			{
				name = name,
				vertCount = num,
				count = 1
			});
			MemoryCountsMap.set_Item(statsType, value);
			if (obj is Material)
			{
				Material material = obj as Material;
				int[] texturePropertyNameIDs = material.GetTexturePropertyNameIDs();
				foreach (int nameID in texturePropertyNameIDs)
				{
					Collect(material.GetTexture(nameID));
				}
			}
		}
		else
		{
			Group value2 = MemoryGroupMap.get_Item(statsType).get_Item(name);
			value2.count++;
			MemoryGroupMap.get_Item(statsType).set_Item(name, value2);
		}
	}

	public static void UnRegister(UnityEngine.Object obj)
	{
		if (!obj)
		{
			return;
		}
		StatsType statsType = StatsType.None;
		if (obj is Texture)
		{
			statsType = StatsType.MemoryTexture;
		}
		else if (obj is Mesh)
		{
			statsType = StatsType.MemoryMesh;
		}
		else
		{
			if (!(obj is Material))
			{
				return;
			}
			statsType = StatsType.MemoryMaterial;
		}
		string name = obj.name;
		if (!MemoryGroupMap.get_Item(statsType).ContainsKey(name))
		{
			return;
		}
		Group value = MemoryGroupMap.get_Item(statsType).get_Item(name);
		value.count--;
		MemoryGroupMap.get_Item(statsType).set_Item(name, value);
		if (value.count > 0)
		{
			return;
		}
		long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong(obj);
		Counts value2 = MemoryCountsMap.get_Item(statsType);
		value2.groupCount--;
		value2.vertCount -= (int)runtimeMemorySizeLong;
		TotalMemoryCounts.vertCount -= (int)runtimeMemorySizeLong;
		MemoryGroupMap.get_Item(statsType).Remove(name);
		MemoryCountsMap.set_Item(statsType, value2);
		if (obj is Material)
		{
			Material material = obj as Material;
			int[] texturePropertyNameIDs = material.GetTexturePropertyNameIDs();
			foreach (int nameID in texturePropertyNameIDs)
			{
				UnRegister(material.GetTexture(nameID));
			}
		}
	}

	public static void Submit()
	{
		if ((IsTick || ViewType != OldViewType) && ViewType > StatsType.None)
		{
			List.Clear();
			if (ViewType > StatsType.Memory)
			{
				foreach (KeyValuePair<string, Group> item in MemoryGroupMap.get_Item(ViewType))
				{
					List.Add(item.Value);
				}
			}
			else
			{
				foreach (KeyValuePair<string, Group> item2 in NormalGroupMap.get_Item(ViewType))
				{
					List.Add(item2.Value);
				}
				foreach (KeyValuePair<string, Group> item3 in InstancedGroupMap.get_Item(ViewType))
				{
					List.Add(item3.Value);
				}
			}
			List.Sort(SortGroup);
		}
		OldViewType = ViewType;
		TickEvent?.Invoke();
	}

	public static List<Group>.Enumerator GetEnumerator()
	{
		if (ViewType == StatsType.None)
		{
			return default;
		}
		return List.GetEnumerator();
	}

	public static Counts GetCounts(StatsType statsType, bool instanced)
	{
		if (statsType == StatsType.None)
		{
			if (!instanced)
			{
				return TotalNormalCounts;
			}
			return TotalInstancedCounts;
		}
		if (!instanced)
		{
			return NormalCountsMap.get_Item(statsType);
		}
		return InstancedCountsMap.get_Item(statsType);
	}

	public static Counts GetCounts(StatsType statsType)
	{
		if (statsType == StatsType.None)
		{
			return TotalMemoryCounts;
		}
		return MemoryCountsMap.get_Item(statsType);
	}

	private static MeshData GetMeshData(Mesh mesh)
	{
		if (!mesh)
		{
			return default;
		}
		if (MeshDataCache.ContainsKey(mesh))
		{
			return MeshDataCache.get_Item(mesh);
		}
		MeshData meshData = new MeshData
		{
			vertCount = mesh.vertexCount,
			name = mesh.name
		};
		MeshDataCache.Add(mesh, meshData);
		return meshData;
	}

	private static int SortGroup(Group a, Group b)
	{
		int num = a.vertCount * a.count;
		int num2 = b.vertCount * b.count;
		if (num <= num2)
		{
			return 1;
		}
		return -1;
	}

	private static bool Equal(Vector3 a, Vector3 b)
	{
		if (Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y))
		{
			return Mathf.Approximately(a.z, b.z);
		}
		return false;
	}

	private static bool Equal(Quaternion a, Quaternion b)
	{
		if (Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y) && Mathf.Approximately(a.z, b.z))
		{
			return Mathf.Approximately(a.w, b.w);
		}
		return false;
	}

	private static async UniTaskVoid InitViewer()
	{
		if ((bool)Viewer)
		{
			return;
		}
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<GameObject>("Program/Other/pre_statsViewer.prefab", EAssetOperationModule.UI);
		while (!handle.IsDone)
		{
			await Task.Yield();
		}
		if (!Viewer)
		{
			GameObject asset = handle.GetAsset<GameObject>();
			if (asset != null)
			{
				Viewer = UnityEngine.Object.Instantiate(asset);
				Viewer.SetActive(Enable);
			}
		}
	}
}
