using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class PrefabStreamingDumper
{
	public static DumpWrapper GenerateDump(PrefabTileGridContainer container, List<PrefabInfo> prefabInfos, List<string> prefabNames, HashSet<int> visiblePrefabIndices = null, List<string> instancePaths = null, List<float> effectCullingDistances = null, List<EffectSpecifiedLevel> effectFixedLevels = null, List<bool> effectPrefabFlags = null)
	{
		DumpWrapper dumpWrapper = new DumpWrapper();
		for (int i = 0; i < container.prefabLevelInfos.Count; i++)
		{
			PrefabTileGridContainer.PrefabLevelInfo prefabLevelInfo = container.prefabLevelInfos.get_Item(i);
			PrefabTileGridContainer.TileMap valueOrDefault = container.tileMapByLevel.GetValueOrDefault(i, new PrefabTileGridContainer.TileMap());
			LevelDump levelDump = new LevelDump
			{
				levelName = prefabLevelInfo.levelName,
				levelTileSize = prefabLevelInfo.levelTileSize,
				retileRange = prefabLevelInfo.loadingRange,
				loadingDistance = prefabLevelInfo.levelTileSize * prefabLevelInfo.loadingRange
			};
			Dictionary<string, PrefabDump> dictionary = new Dictionary<string, PrefabDump>();
			HashSet<int> addedPidxes = new HashSet<int>();
			foreach (KeyValuePair<Vector2Int, int> smallTile in valueOrDefault.smallTiles)
			{
				Vector2Int key = smallTile.Key;
				ProcessPrefabIndices(container.tiles.get_Item(smallTile.Value).prefabIndices, prefabInfos, prefabNames, instancePaths, effectCullingDistances, effectFixedLevels, effectPrefabFlags, dictionary, addedPidxes, visiblePrefabIndices, key, Vector2Int.zero);
			}
			if (valueOrDefault.largeTileQuadtree != null)
			{
				foreach (PrefabTileGridContainer.RangeTileQuadNode node in valueOrDefault.largeTileQuadtree.nodes)
				{
					foreach (int tileIndex in node.tileIndices)
					{
						PrefabTileGridContainer.Tile tile = container.rangeTiles.get_Item(tileIndex);
						ProcessPrefabIndices(tile.prefabIndices, prefabInfos, prefabNames, instancePaths, effectCullingDistances, effectFixedLevels, effectPrefabFlags, dictionary, addedPidxes, visiblePrefabIndices, tile.coordRange.coord, tile.coordRange.extent);
					}
				}
			}
			int num = 0;
			foreach (PrefabDump value in dictionary.Values)
			{
				value.assignedLevel = prefabLevelInfo.levelName;
				levelDump.prefabs.Add(value);
				num += value.count;
			}
			levelDump.prefabCount = levelDump.prefabs.Count;
			levelDump.instanceCount = num;
			dumpWrapper.levels.Add(levelDump);
		}
		return dumpWrapper;
	}

	private static void ProcessPrefabIndices(List<int> prefabIndices, List<PrefabInfo> prefabInfos, List<string> prefabNames, List<string> instancePaths, List<float> effectCullingDistances, List<EffectSpecifiedLevel> effectFixedLevels, List<bool> effectPrefabFlags, Dictionary<string, PrefabDump> prefabMap, HashSet<int> addedPidxes, HashSet<int> visiblePrefabIndices, Vector2Int tileCoord, Vector2Int tileCoordExtent)
	{
		HomeVisibilityCondition homeVisibilityCondition = new HomeVisibilityCondition(PrefabControlBitOffset.Home);
		HomeVisibilityCondition homeVisibilityCondition2 = new HomeVisibilityCondition(PrefabControlBitOffset.HomeTree);
		foreach (int prefabIndex in prefabIndices)
		{
			if (!addedPidxes.Add(prefabIndex) || prefabIndex < 0 || prefabIndex >= prefabInfos.Count)
			{
				continue;
			}
			PrefabInfo prefabInfo = prefabInfos.get_Item(prefabIndex);
			if (prefabInfo.prefabNameIndex >= 0 && prefabInfo.prefabNameIndex < prefabNames.Count)
			{
				string text = prefabNames.get_Item((int)prefabInfo.prefabNameIndex);
				bool visible = visiblePrefabIndices?.Contains(prefabIndex) ?? false;
				bool flag = effectPrefabFlags != null && prefabIndex < effectPrefabFlags.Count && effectPrefabFlags.get_Item(prefabIndex);
				if (!prefabMap.TryGetValue(text, out var value))
				{
					value = new PrefabDump
					{
						prefabName = text,
						count = 0
					};
					prefabMap.set_Item(text, value);
				}
				value.count++;
				value.isEffectPrefab |= flag;
				value.instances.Add(new PrefabInstanceDump
				{
					prefabInfo = prefabInfo,
					tileCoord = tileCoord,
					tileCoordExtent = tileCoordExtent,
					visible = visible,
					isEffectPrefab = flag,
					xzMagnitude = prefabInfo.size.magnitude,
					instancePath = instancePaths?.get_Item(prefabIndex),
					effectCullingDistance = ((effectCullingDistances != null && prefabIndex < effectCullingDistances.Count) ? effectCullingDistances.get_Item(prefabIndex) : (-1f)),
					effectFixedLevel = ((effectFixedLevels != null && prefabIndex < effectFixedLevels.Count) ? effectFixedLevels.get_Item(prefabIndex).ToString() : null),
					homeLevel = homeVisibilityCondition.GetLevelId(prefabInfo.controlId),
					homeTreeLevel = homeVisibilityCondition2.GetLevelId(prefabInfo.controlId)
				});
			}
		}
	}

	public static string DumpToJson(DumpWrapper dumpWrapper, bool prettyPrint = true)
	{
		return JsonUtility.ToJson(dumpWrapper, prettyPrint);
	}

	public static void SaveDumpFile(DumpWrapper dumpWrapper, string filePath)
	{
		string contents = DumpToJson(dumpWrapper);
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (File.Exists(filePath))
		{
			FileAttributes attributes = File.GetAttributes(filePath);
			if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
			{
				File.SetAttributes(filePath, attributes & ~FileAttributes.ReadOnly);
			}
		}
		File.WriteAllText(filePath, contents);
	}
}
