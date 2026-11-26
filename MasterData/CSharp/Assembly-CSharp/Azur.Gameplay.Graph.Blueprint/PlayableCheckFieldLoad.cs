using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FarmOneStroke;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Unity.Mathematics;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("播种农田一笔画 检查田地加载完毕", 0)]
[Category("世界/玩法")]
[Description("检查 cellCfgStr 中普通农田、装饰田、起点、终点对应 Spawner 是否全部加载完成")]
public class PlayableCheckFieldLoad : BasePlayableFlowNode
{
	[Name("格子配置串", 0)]
	[Description("与主模块共用黑板值 cellCfgStr")]
	public BBParameter<string> cellCfgStr;

	private FlowOutput m_OutLoaded;

	private Flow m_Flow;

	private bool m_Waiting;

	private int m_RequestVersion;

	private readonly List<int> m_AllIds = new List<int>();

	private readonly HashSet<int> m_PendingIds = new HashSet<int>();

	private readonly Dictionary<int, Action<AzurUnitInstanceComponentBase>> m_CbMap = new Dictionary<int, Action<AzurUnitInstanceComponentBase>>();

	private readonly Dictionary<int, PlayableObjectBase> m_ObjMap = new Dictionary<int, PlayableObjectBase>();

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_OutLoaded = AddFlowOutput("已加载完毕");
	}

	private void OnFlowInput(Flow f)
	{
		CleanupCallbacks();
		m_Flow = f;
		m_Waiting = false;
		m_RequestVersion++;
		m_AllIds.Clear();
		m_PendingIds.Clear();
		m_ObjMap.Clear();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("[播种一笔画] 检查田地加载失败: PlayableUnit为空", ELogModule.Playable);
			return;
		}
		List<string> list = CollectFieldLoadTags(cellCfgStr?.value);
		if (list.Count == 0)
		{
			m_OutLoaded.Call(f);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string item in list)
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}
			List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
			if (!playable.TryGetPlayableObjects(item, ref resultList))
			{
				continue;
			}
			foreach (PlayableObjectBase item2 in resultList)
			{
				if (item2 == null || !hashSet.Add(item2.id))
				{
					continue;
				}
				m_AllIds.Add(item2.id);
				m_ObjMap.set_Item(item2.id, item2);
				if (item2.TryGetWorldEntity(out var entityHandle) && entityHandle != null && entityHandle.IsValid())
				{
					continue;
				}
				m_PendingIds.Add(item2.id);
				int localVersion = m_RequestVersion;
				Action<AzurUnitInstanceComponentBase> cb = null;
				cb = (AzurUnitInstanceComponentBase comp) =>
				{
					if (m_Waiting && localVersion == m_RequestVersion && comp?.belongObject != null)
					{
						int id = comp.belongObject.id;
						if (m_PendingIds.Remove(id))
						{
							if (m_ObjMap.TryGetValue(id, out var value))
							{
								value.UnregisterInstanceCreateCallback(cb);
							}
							if (m_PendingIds.Count == 0)
							{
								FinishLoaded();
							}
						}
					}
				};
				m_CbMap.set_Item(item2.id, cb);
				item2.RegisterInstanceCreateCallback(cb, invokeCallbackIfCreated: true);
			}
		}
		if (m_AllIds.Count == 0 || m_PendingIds.Count == 0)
		{
			m_OutLoaded.Call(f);
		}
		else
		{
			m_Waiting = true;
		}
	}

	protected override void OnStop()
	{
		m_Waiting = false;
		CleanupCallbacks();
	}

	private void FinishLoaded()
	{
		if (m_Waiting)
		{
			m_Waiting = false;
			CleanupCallbacks();
			m_OutLoaded.Call(default);
		}
	}

	private void CleanupCallbacks()
	{
		foreach (KeyValuePair<int, Action<AzurUnitInstanceComponentBase>> item in m_CbMap)
		{
			if (m_ObjMap.TryGetValue(item.Key, out var value))
			{
				value?.UnregisterInstanceCreateCallback(item.Value);
			}
		}
		m_CbMap.Clear();
		m_PendingIds.Clear();
	}

	private static List<string> CollectFieldLoadTags(string cfg)
	{
		List<string> list = new List<string>();
		HashSet<string> dedup = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<FarmOneStrokeCellInit> list2 = ParseCells(cfg);
		if (list2.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			FarmOneStrokeCellInit farmOneStrokeCellInit = list2.get_Item(i);
			if (!string.IsNullOrEmpty(farmOneStrokeCellInit.tag) && (farmOneStrokeCellInit.fieldType == EFarmFieldType.NormalField || farmOneStrokeCellInit.fieldType == EFarmFieldType.DecorateField))
			{
				TryAddTag(list, dedup, farmOneStrokeCellInit.tag);
			}
		}
		if (TryFindKeyPoint(list2, "start", out var grid))
		{
			TryAddTagFromGrid(list2, list, dedup, grid);
		}
		if (TryFindKeyPoint(list2, "end", out var grid2))
		{
			TryAddTagFromGrid(list2, list, dedup, grid2);
		}
		return list;
	}

	private static void TryAddTagFromGrid(List<FarmOneStrokeCellInit> cells, List<string> tags, HashSet<string> dedup, int2 grid)
	{
		for (int i = 0; i < cells.Count; i++)
		{
			if (cells.get_Item(i).grid.Equals(grid))
			{
				TryAddTag(tags, dedup, cells.get_Item(i).tag);
				break;
			}
		}
	}

	private static void TryAddTag(List<string> tags, HashSet<string> dedup, string tag)
	{
		if (!string.IsNullOrEmpty(tag) && dedup.Add(tag))
		{
			tags.Add(tag);
		}
	}

	private static List<FarmOneStrokeCellInit> ParseCells(string cfg)
	{
		List<FarmOneStrokeCellInit> list = new List<FarmOneStrokeCellInit>();
		if (string.IsNullOrEmpty(cfg))
		{
			return list;
		}
		string[] array = cfg.Split(';');
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				string[] array2 = text.Split(',');
				if (array2.Length >= 5 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					string text2 = array2[2];
					bool flag = array2.Length >= 6;
					EFarmFieldType fieldType = ((!flag) ? EFarmFieldType.NormalField : ParseFieldType(array2[3]));
					bool blocked = ParseBool01(flag ? array2[4] : array2[3]);
					bool sowable = ParseBool01(flag ? array2[5] : array2[4]);
					list.Add(new FarmOneStrokeCellInit
					{
						grid = new int2(result, result2),
						tag = text2,
						fieldType = fieldType,
						blocked = blocked,
						sowable = sowable
					});
				}
			}
		}
		return list;
	}

	private static bool ParseBool01(string s)
	{
		if (!(s == "1"))
		{
			if (!string.IsNullOrEmpty(s))
			{
				return s.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	private static EFarmFieldType ParseFieldType(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return EFarmFieldType.NormalField;
		}
		if (s.Equals("DecorateField", StringComparison.OrdinalIgnoreCase))
		{
			return EFarmFieldType.DecorateField;
		}
		if (s.Equals("NormalField", StringComparison.OrdinalIgnoreCase))
		{
			return EFarmFieldType.NormalField;
		}
		if (s.Equals("KeyPoint", StringComparison.OrdinalIgnoreCase))
		{
			return EFarmFieldType.KeyPoint;
		}
		if (int.TryParse(s, out var result))
		{
			return result switch
			{
				0 => EFarmFieldType.DecorateField, 
				2 => EFarmFieldType.KeyPoint, 
				_ => EFarmFieldType.NormalField, 
			};
		}
		return EFarmFieldType.NormalField;
	}

	private static bool TryFindKeyPoint(List<FarmOneStrokeCellInit> cells, string marker, out int2 grid)
	{
		grid = int2.zero;
		if (cells == null || string.IsNullOrEmpty(marker))
		{
			return false;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			FarmOneStrokeCellInit farmOneStrokeCellInit = cells.get_Item(i);
			if (farmOneStrokeCellInit.fieldType == EFarmFieldType.KeyPoint && !string.IsNullOrEmpty(farmOneStrokeCellInit.tag) && farmOneStrokeCellInit.tag.Equals(marker, StringComparison.OrdinalIgnoreCase))
			{
				grid = farmOneStrokeCellInit.grid;
				return true;
			}
		}
		return false;
	}
}
