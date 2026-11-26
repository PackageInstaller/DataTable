using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightWPDebugAdaptor : ITileModuleDebugInterface
{
	private LightCellModuleRuntime lightCellModuleRuntime;

	private LightStreaming lightStreaming;

	public override string Name => "LightWP";

	public override bool Enabled => true;

	public override int LoadMode
	{
		get
		{
			if (lightCellModuleRuntime.CurrentLayer() != StreamingLightRenderer.HiddenLayer)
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

	public LightWPDebugAdaptor(LightStreaming _lightStreaming, LightCellModuleRuntime _lightCellModuleRuntime)
	{
		lightStreaming = _lightStreaming;
		lightCellModuleRuntime = _lightCellModuleRuntime;
	}

	public override bool HasTileGrid()
	{
		return false;
	}

	public override Transform GetTraceTransform()
	{
		return lightCellModuleRuntime.TraceTransform;
	}

	public override List<(string name, bool visible)> GetLevels()
	{
		return new List<(string, bool)> { ("All", true) };
	}

	public override void SetLevelVisible(int idx, bool visible)
	{
	}

	public override List<string> GetLoadModeOptions()
	{
		return new List<string> { "Enabled", "Disabled" };
	}

	public override List<TileDebugItem> GetDebugItemsInRange(int levelIdx, float range)
	{
		List<TileDebugItem> list = new List<TileDebugItem>();
		foreach (KeyValuePair<ushort, int> item in lightCellModuleRuntime.GetActiveLightDict())
		{
			LightBakingInfo lightBakingInfo = lightCellModuleRuntime.GetLightBakingInfo(item.Key);
			list.Add(new TileDebugItem
			{
				Id = item.Key,
				Position = lightBakingInfo.position,
				Name = "Streaming Light_" + item.Key,
				Status = DebugItemStatus.Loaded
			});
		}
		return list;
	}

	public override void DrawHoveredItem(TileDebugItem item, Func<Vector3, Vector2> worldPos2PixelFunc)
	{
		Bounds bounds = lightCellModuleRuntime.GetLightBakingInfo(item.Id).bounds;
		PrefabStreamingDebugUI.DrawBounds(bounds.min, bounds.max, Color.yellow, worldPos2PixelFunc);
	}
}
