using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapGridComponent : TaiWuMapComponentBase
{
	public bool TryGetGridWorldPosition(int _1, int _1, out Vector3 _1)
	{
		_1 = Vector3.zero;
		TaiWuMapLoadedRuntime currentRuntime = GetCurrentRuntime(_1, _1);
		if (currentRuntime == null || currentRuntime.GeneratedRoot == null)
		{
			return false;
		}
		Vector2 vector = CalculateVisualCenterLocalInGeneratedRoot(currentRuntime, _1, _1);
		_1 = currentRuntime.GeneratedRoot.TransformPoint(vector);
		return true;
	}

	public bool TryGetGridLocalPosition(int _1, int _1, RectTransform _1, out Vector3 _1)
	{
		_1 = Vector3.zero;
		if (_1 == null)
		{
			return false;
		}
		if (!TryGetGridWorldPosition(_1, _1, out var _2))
		{
			return false;
		}
		_1 = _1.InverseTransformPoint(_2);
		return true;
	}

	public bool TryGetGridWorldPosition(int _1, int _1, int _1, out Vector3 _1)
	{
		_1 = Vector3.zero;
		TaiWuMapLoadedRuntime runtime = GetRuntime(_1, _1, _1);
		if (runtime == null || runtime.GeneratedRoot == null)
		{
			return false;
		}
		Vector2 vector = CalculateVisualCenterLocalInGeneratedRoot(runtime, _1, _1);
		_1 = runtime.GeneratedRoot.TransformPoint(vector);
		return true;
	}

	public bool TryGetGridLocalPosition(int _1, int _1, int _1, RectTransform _1, out Vector3 _1)
	{
		_1 = Vector3.zero;
		if (_1 == null)
		{
			return false;
		}
		if (!TryGetGridWorldPosition(_1, _1, _1, out var _2))
		{
			return false;
		}
		_1 = _1.InverseTransformPoint(_2);
		return true;
	}

	private TaiWuMapLoadedRuntime GetCurrentRuntime(int _1, int _1)
	{
		return GetRuntime((Owner != null) ? Owner.CurrentMapId : 0, _1, _1);
	}

	private TaiWuMapLoadedRuntime GetRuntime(int _1, int _1, int _1)
	{
		if (Owner == null || _1 <= 0)
		{
			return null;
		}
		TaiWuMapLoaderComponent mapComponent = Owner.GetMapComponent<TaiWuMapLoaderComponent>();
		if (mapComponent == null || !mapComponent.EnsureMapLoaded(_1))
		{
			return null;
		}
		TaiWuMapLoadedRuntime loadedRuntime = mapComponent.GetLoadedRuntime(_1);
		if (loadedRuntime == null || loadedRuntime.MapEditor == null)
		{
			return null;
		}
		if (loadedRuntime.GeneratedRoot == null && !loadedRuntime.MapEditor.TryGetGeneratedRoot(out loadedRuntime.GeneratedRoot))
		{
			return null;
		}
		if (_1 < 0 || _1 < 0 || _1 >= loadedRuntime.MapEditor.Columns || _1 >= loadedRuntime.MapEditor.Rows)
		{
			return null;
		}
		return loadedRuntime;
	}

	private static Vector2 CalculateVisualCenterLocalInGeneratedRoot(TaiWuMapLoadedRuntime _1, int _1, int _1)
	{
		if (_1 == null || _1.MapEditor == null)
		{
			return Vector2.zero;
		}
		Vector2 result = CalculateLogicCenterLocalInGeneratedRoot(_1.MapEditor, _1, _1);
		if (_1.MapConfig != null)
		{
			result += new Vector2(_1.MapConfig.GridCenterOffX, _1.MapConfig.GridCenterOffY);
		}
		return result;
	}

	private static Vector2 CalculateLogicCenterLocalInGeneratedRoot(TaiWuMapRuntimeEditor _1, int _1, int _1)
	{
		Vector2 vector = new Vector2((float)(_1 - _1) * _1.StepX, (float)(-(_1 + _1)) * _1.StepY);
		Vector2 vector2 = new Vector2((float)(_1.OriginGridX - _1.OriginGridY) * _1.StepX, (float)(-(_1.OriginGridX + _1.OriginGridY)) * _1.StepY);
		return new Vector2(vector.x - vector2.x, vector.y - vector2.y);
	}
}
