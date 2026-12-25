using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapGridComponent : TaiWuMapComponentBase
{
	public bool TryGetGridWorldPosition(int p1, int p2, out Vector3 p3)
	{
		p3 = Vector3.zero;
		TaiWuMapLoadedRuntime currentRuntime = GetCurrentRuntime(p1, p2);
		if (currentRuntime == null || currentRuntime.GeneratedRoot == null)
		{
			return false;
		}
		Vector2 vector = CalculateVisualCenterLocalInGeneratedRoot(currentRuntime, p1, p2);
		p3 = currentRuntime.GeneratedRoot.TransformPoint(vector);
		return true;
	}

	public bool TryGetGridLocalPosition(int p1, int p2, RectTransform p3, out Vector3 p4)
	{
		p4 = Vector3.zero;
		if (p3 == null)
		{
			return false;
		}
		if (!TryGetGridWorldPosition(p1, p2, out var p5))
		{
			return false;
		}
		p4 = p3.InverseTransformPoint(p5);
		return true;
	}

	public bool TryGetGridWorldPosition(int p1, int p2, int p3, out Vector3 p4)
	{
		p4 = Vector3.zero;
		TaiWuMapLoadedRuntime runtime = GetRuntime(p1, p2, p3);
		if (runtime == null || runtime.GeneratedRoot == null)
		{
			return false;
		}
		Vector2 vector = CalculateVisualCenterLocalInGeneratedRoot(runtime, p2, p3);
		p4 = runtime.GeneratedRoot.TransformPoint(vector);
		return true;
	}

	public bool TryGetGridLocalPosition(int p1, int p2, int p3, RectTransform p4, out Vector3 p5)
	{
		p5 = Vector3.zero;
		if (p4 == null)
		{
			return false;
		}
		if (!TryGetGridWorldPosition(p1, p2, p3, out var p6))
		{
			return false;
		}
		p5 = p4.InverseTransformPoint(p6);
		return true;
	}

	private TaiWuMapLoadedRuntime GetCurrentRuntime(int p1, int p2)
	{
		return GetRuntime((Owner != null) ? Owner.CurrentMapId : 0, p1, p2);
	}

	private TaiWuMapLoadedRuntime GetRuntime(int p1, int p2, int p3)
	{
		if (Owner == null || p1 <= 0)
		{
			return null;
		}
		TaiWuMapLoaderComponent mapComponent = Owner.GetMapComponent<TaiWuMapLoaderComponent>();
		if (mapComponent == null || !mapComponent.EnsureMapLoaded(p1))
		{
			return null;
		}
		TaiWuMapLoadedRuntime loadedRuntime = mapComponent.GetLoadedRuntime(p1);
		if (loadedRuntime == null || loadedRuntime.MapEditor == null)
		{
			return null;
		}
		if (loadedRuntime.GeneratedRoot == null && !loadedRuntime.MapEditor.TryGetGeneratedRoot(out loadedRuntime.GeneratedRoot))
		{
			return null;
		}
		if (p2 < 0 || p3 < 0 || p2 >= loadedRuntime.MapEditor.Columns || p3 >= loadedRuntime.MapEditor.Rows)
		{
			return null;
		}
		return loadedRuntime;
	}

	private static Vector2 CalculateVisualCenterLocalInGeneratedRoot(TaiWuMapLoadedRuntime p1, int p2, int p3)
	{
		if (p1 == null || p1.MapEditor == null)
		{
			return Vector2.zero;
		}
		Vector2 result = CalculateLogicCenterLocalInGeneratedRoot(p1.MapEditor, p2, p3);
		if (p1.MapConfig != null)
		{
			result += new Vector2(p1.MapConfig.GridCenterOffX, p1.MapConfig.GridCenterOffY);
		}
		return result;
	}

	private static Vector2 CalculateLogicCenterLocalInGeneratedRoot(TaiWuMapRuntimeEditor p1, int p2, int p3)
	{
		Vector2 vector = new Vector2((float)(p2 - p3) * p1.StepX, (float)(-(p2 + p3)) * p1.StepY);
		Vector2 vector2 = new Vector2((float)(p1.OriginGridX - p1.OriginGridY) * p1.StepX, (float)(-(p1.OriginGridX + p1.OriginGridY)) * p1.StepY);
		return new Vector2(vector.x - vector2.x, vector.y - vector2.y);
	}
}
