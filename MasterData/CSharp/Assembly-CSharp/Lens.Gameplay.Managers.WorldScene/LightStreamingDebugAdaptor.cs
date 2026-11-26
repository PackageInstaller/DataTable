using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Azur.Internal;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightStreamingDebugAdaptor : ITileModuleDebugInterface
{
	[Serializable]
	public class LightInstanceDump
	{
		public int lightId;

		public string status;

		public Vector3 position;

		public Vector3 eulerAngles;

		public Vector3 lossyScale;

		public LightType type;

		public float range;

		public Color color;

		public float bakedIntensity;

		public LightShadows shadows;

		public int layer;

		public int cullingMask;

		public int weight;

		public float cullDistance;

		public int controlId;

		public int lightGroupId;

		public int extraLightInfoIndex;

		public Bounds bounds;

		public float runtimeBakedIntensity;

		public float adjustedIntensity;

		public float runtimeIntensity;

		public bool isCulled;

		public float spotAngle;

		public float innerSpotAngle;

		public float nearDistance;

		public float farDistance;

		public float subLightShowDistance;

		public Color nearColor;

		public Color farColor;

		public int cookieLightId;

		public bool isSubLight;

		public bool isBatchedLight;
	}

	[Serializable]
	public class LightDumpWrapper
	{
		public int totalCount;

		public int loadedCount;

		public int cachedCount;

		public int unloadedCount;

		public List<LightInstanceDump> lights = new List<LightInstanceDump>();
	}

	private BlockLightStreamer blockLightStreamer;

	private LightStreaming lightStreaming;

	public override string Name => "Light";

	public override bool Enabled => true;

	public override int LoadMode
	{
		get
		{
			if (blockLightStreamer.CurrentLayer() != StreamingLightRenderer.HiddenLayer)
			{
				return 0;
			}
			return 1;
		}
		set
		{
			if (value == 1)
			{
				lightStreaming.SetLayer(StreamingLightRenderer.HiddenLayer);
			}
			else
			{
				lightStreaming.ResetLayer();
			}
		}
	}

	public LightStreamingDebugAdaptor(LightStreaming _lightStreaming, BlockLightStreamer _blockStreamer)
	{
		lightStreaming = _lightStreaming;
		blockLightStreamer = _blockStreamer;
	}

	public override bool HasTileGrid()
	{
		return true;
	}

	public override Transform GetTraceTransform()
	{
		return blockLightStreamer?.TraceTransform;
	}

	public override List<(string name, bool visible)> GetLevels()
	{
		List<(string, bool)> list = new List<(string, bool)>();
		bool[] levelVisibleArray = blockLightStreamer.GetControlGroupCondition().GetLevelVisibleArray();
		for (int i = 1; i < levelVisibleArray.Length; i++)
		{
			list.Add((i.ToString(), blockLightStreamer.GetControlGroupEnabled(i)));
		}
		return list;
	}

	public override void SetLevelVisible(int idx, bool visible)
	{
		idx++;
		blockLightStreamer.SetControlGroupEnabled(idx, visible);
	}

	public override List<string> GetLoadModeOptions()
	{
		return new List<string> { "Enabled", "Disabled" };
	}

	public override void RetileByRatio(float tileSizeRatio, int rangeBias)
	{
		blockLightStreamer.RetileByRatio(tileSizeRatio, rangeBias);
	}

	public override int GetRuntimeTileSize(int levelIdx)
	{
		return blockLightStreamer.GetTileSize();
	}

	public override int GetRuntimeLoadingRange(int levelIdx)
	{
		return blockLightStreamer.GetLoadRange();
	}

	public override List<TileDebugItem> GetDebugItemsPerTile(int levelIdx, Vector2Int tileCoord)
	{
		lightStreaming.CompleteAllRenderers();
		IReadOnlyDictionary<int, BlockLightData> blockLightDatas = blockLightStreamer.GetBlockLightDatas();
		if (blockLightDatas != null)
		{
			int sceneBlockId = LightCoordinateSystem.GetSceneBlockId(tileCoord);
			if (blockLightDatas.TryGetValue(sceneBlockId, out var value))
			{
				List<TileDebugItem> list = new List<TileDebugItem>(value.blockAllLightIds.Count);
				{
					foreach (ushort blockAllLightId in value.blockAllLightIds)
					{
						LightBakingInfo lightBakingInfo = blockLightStreamer.GetLightBakingInfo(blockAllLightId);
						list.Add(new TileDebugItem
						{
							Id = blockAllLightId,
							Position = lightBakingInfo.position,
							Name = "Streaming Light_" + blockAllLightId,
							Status = blockLightStreamer.DebugGetLightLoadedStatus(blockAllLightId)
						});
					}
					return list;
				}
			}
		}
		return new List<TileDebugItem>();
	}

	public override void DrawHoveredItem(TileDebugItem item, Func<Vector3, Vector2> worldPos2PixelFunc)
	{
		Bounds bounds = blockLightStreamer.GetLightBakingInfo(item.Id).bounds;
		PrefabStreamingDebugUI.DrawBounds(bounds.min, bounds.max, Color.yellow, worldPos2PixelFunc);
	}

	public override void DrawModuleStats(Vector3 cameraPos)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("当前场景名：" + lightStreaming.SceneName);
		GUILayout.EndHorizontal();
	}

	public override string Dump()
	{
		if (!Enabled)
		{
			return "Light streaming is disabled";
		}
		lightStreaming.CompleteAllRenderers();
		LightDumpWrapper lightDumpWrapper = new LightDumpWrapper();
		IReadOnlyDictionary<int, BlockLightData> blockLightDatas = blockLightStreamer.GetBlockLightDatas();
		if (blockLightDatas == null)
		{
			return JsonUtility.ToJson(lightDumpWrapper, prettyPrint: true);
		}
		MultiLightManager instance = MultiLightManager.GetInstance();
		StreamingLightRenderer lightRenderer = blockLightStreamer.LightRenderer;
		HashSet<int> hashSet = new HashSet<int>();
		LightCollectorData lightCollectorData = null;
		if (blockLightStreamer.ConfigData != null && blockLightStreamer.ConfigData.lightCollectorDatas.Count > 0)
		{
			lightCollectorData = blockLightStreamer.ConfigData.lightCollectorDatas.get_Item(0);
		}
		foreach (KeyValuePair<int, BlockLightData> item in blockLightDatas)
		{
			foreach (ushort blockAllLightId in item.Value.blockAllLightIds)
			{
				if (!hashSet.Add(blockAllLightId))
				{
					continue;
				}
				LightBakingInfo lightBakingInfo = blockLightStreamer.GetLightBakingInfo(blockAllLightId);
				DebugItemStatus debugItemStatus = blockLightStreamer.DebugGetLightLoadedStatus(blockAllLightId);
				LightInstanceDump lightInstanceDump = new LightInstanceDump
				{
					lightId = blockAllLightId,
					status = debugItemStatus.ToString(),
					position = lightBakingInfo.position,
					eulerAngles = lightBakingInfo.eulerAngles,
					lossyScale = lightBakingInfo.lossyScale,
					type = lightBakingInfo.type,
					range = lightBakingInfo.range,
					color = lightBakingInfo.color,
					bakedIntensity = lightBakingInfo.intensity,
					shadows = lightBakingInfo.shadows,
					layer = lightBakingInfo.layer,
					cullingMask = lightBakingInfo.cullingMask,
					weight = lightBakingInfo.weight,
					cullDistance = lightBakingInfo.cullDistance,
					controlId = lightBakingInfo.controlId,
					lightGroupId = lightBakingInfo.lightGroupId,
					extraLightInfoIndex = lightBakingInfo.extraLightInfoIndex,
					bounds = lightBakingInfo.bounds
				};
				if (lightRenderer.TryGetLightEntry(blockAllLightId, out var lightEntry))
				{
					ref MultiLightInfo lightInfo = ref lightRenderer.GetLightInfo(instance, ref lightEntry, out var valid);
					if (valid)
					{
						lightInstanceDump.runtimeBakedIntensity = lightInfo.bakedIntensity;
						lightInstanceDump.adjustedIntensity = lightInfo.adjustedIntensity;
						lightInstanceDump.runtimeIntensity = lightInfo.intensity;
						lightInstanceDump.isCulled = lightInfo.IsCulled;
					}
				}
				if (lightCollectorData != null && lightBakingInfo.extraLightInfoIndex >= 0 && lightBakingInfo.extraLightInfoIndex < lightCollectorData.extraLightBakingInfos.Count)
				{
					ExtraLightBakingInfo extraLightBakingInfo = lightCollectorData.extraLightBakingInfos.get_Item(lightBakingInfo.extraLightInfoIndex);
					lightInstanceDump.spotAngle = extraLightBakingInfo.spotAngle;
					lightInstanceDump.innerSpotAngle = extraLightBakingInfo.innerSpotAngle;
					lightInstanceDump.nearDistance = extraLightBakingInfo.nearDistance;
					lightInstanceDump.farDistance = extraLightBakingInfo.farDistance;
					lightInstanceDump.subLightShowDistance = extraLightBakingInfo.subLightShowDistance;
					lightInstanceDump.nearColor = extraLightBakingInfo.nearColor;
					lightInstanceDump.farColor = extraLightBakingInfo.farColor;
					lightInstanceDump.cookieLightId = extraLightBakingInfo.cookieLightId;
					lightInstanceDump.isSubLight = extraLightBakingInfo.isSubLight;
					lightInstanceDump.isBatchedLight = extraLightBakingInfo.isBatchedLight;
				}
				lightDumpWrapper.lights.Add(lightInstanceDump);
				switch (debugItemStatus)
				{
				case DebugItemStatus.Loaded:
					lightDumpWrapper.loadedCount++;
					break;
				case DebugItemStatus.Cached:
					lightDumpWrapper.cachedCount++;
					break;
				case DebugItemStatus.Unload:
					lightDumpWrapper.unloadedCount++;
					break;
				}
			}
		}
		lightDumpWrapper.totalCount = lightDumpWrapper.lights.Count;
		return JsonUtility.ToJson(lightDumpWrapper, prettyPrint: true);
	}
}
