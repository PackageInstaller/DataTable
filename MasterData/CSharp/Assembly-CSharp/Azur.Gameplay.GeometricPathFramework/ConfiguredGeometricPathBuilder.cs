using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public static class ConfiguredGeometricPathBuilder
{
	public const float CoincidentPointSqrDistance = 1E-06f;

	public const float EndpointSqrTolerance = 0.0001f;

	public static string GetGameConfigKey(int pathId)
	{
		return "WORLD_PATH_GEOMETRIC_" + pathId.ToString(CultureInfo.InvariantCulture);
	}

	public static bool IsFinite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	public static bool IsFinite(Vector3 value)
	{
		if (IsFinite(value.x) && IsFinite(value.y))
		{
			return IsFinite(value.z);
		}
		return false;
	}

	public static bool TryParseSettings(string value, int pointCount, List<GeometricPathPointSetting> settings, out string error, ISet<int> configuredIndices = null)
	{
		settings.Clear();
		configuredIndices?.Clear();
		for (int i = 0; i < pointCount; i++)
		{
			settings.Add(default);
		}
		error = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		HashSet<int> hashSet = new HashSet<int>();
		string[] array = value.Split('|');
		foreach (string text in array)
		{
			string[] array2 = text.Split('#');
			float[] array3 = new float[5];
			if (array2.Length != array3.Length)
			{
				error = "几何配置必须有 5 个参数：" + text;
				return false;
			}
			for (int k = 0; k < array3.Length; k++)
			{
				if (!float.TryParse(array2[k], NumberStyles.Float, CultureInfo.InvariantCulture, out array3[k]) || !IsFinite(array3[k]))
				{
					error = "几何配置参数必须是有限数值：" + text;
					return false;
				}
			}
			if (array3[0] < 0f || array3[0] >= (float)pointCount || array3[0] != Mathf.Floor(array3[0]))
			{
				error = $"几何点序号越界或不是整数：{array3[0]}";
				return false;
			}
			int num = (int)array3[0];
			if (!hashSet.Add(num))
			{
				error = $"几何点 {num} 重复配置";
				return false;
			}
			if (array3[1] < 0f || array3[1] > 4f || array3[1] != Mathf.Floor(array3[1]))
			{
				error = $"几何点 {num} 的段类型无效：{array3[1]}";
				return false;
			}
			settings.set_Item(num, new GeometricPathPointSetting
			{
				IncomingSegmentType = (PathSegmentType)array3[1],
				Forward = new Vector3(array3[2], array3[3], array3[4])
			});
			configuredIndices?.Add(num);
		}
		return true;
	}

	public static bool TryBuildRoute(IReadOnlyList<Vector3> sourcePositions, IReadOnlyList<GeometricPathPointSetting> settings, List<Vector3> positions, List<Vector3> forwardDirs, List<PathSegmentType> incomingSegmentTypes, out string error, Vector3? entryPosition = null, Vector3 entryForward = default(Vector3))
	{
		positions.Clear();
		forwardDirs.Clear();
		incomingSegmentTypes.Clear();
		error = null;
		if (sourcePositions == null || sourcePositions.Count < 2)
		{
			error = "几何路线至少需要两个不同位置的配置点";
			return false;
		}
		if (settings != null && settings.Count != sourcePositions.Count)
		{
			error = "路径点与几何配置数量不一致";
			return false;
		}
		for (int i = 0; i < sourcePositions.Count; i++)
		{
			if (!IsFinite(sourcePositions.get_Item(i)))
			{
				error = $"点 {i} 的位置不是有限数值";
				return false;
			}
			if (i > 0 && (sourcePositions.get_Item(i) - sourcePositions.get_Item(i - 1)).sqrMagnitude <= 1E-06f)
			{
				error = $"点 {i - 1} 与点 {i} 重合";
				return false;
			}
			GeometricPathPointSetting geometricPathPointSetting = settings?.get_Item(i) ?? default(GeometricPathPointSetting);
			if (!IsFinite(geometricPathPointSetting.Forward) || !Enum.IsDefined(typeof(PathSegmentType), geometricPathPointSetting.IncomingSegmentType))
			{
				error = $"点 {i} 的几何类型或朝向无效";
				return false;
			}
			positions.Add(sourcePositions.get_Item(i));
			incomingSegmentTypes.Add(geometricPathPointSetting.IncomingSegmentType);
		}
		List<Vector3> list = new List<Vector3>(positions.Count - 1);
		GeometricPath.DetermineRawPathDirections(positions, (positions.get_Item(1) - positions.get_Item(0)).normalized, list);
		for (int j = 0; j < positions.Count; j++)
		{
			Vector3 vector;
			if (j == 0)
			{
				vector = list.get_Item(0);
			}
			else if (j == positions.Count - 1)
			{
				vector = list.get_Item(list.Count - 1);
			}
			else
			{
				vector = list.get_Item(j - 1) + list.get_Item(j);
				vector = ((vector.sqrMagnitude > 1E-06f) ? vector.normalized : list.get_Item(j - 1));
			}
			Vector3 vector2 = settings?.get_Item(j).Forward ?? Vector3.zero;
			forwardDirs.Add((vector2 == Vector3.zero) ? vector : vector2.normalized);
			if (!IsFinite(forwardDirs.get_Item(j)) || forwardDirs.get_Item(j).sqrMagnitude < 1E-06f)
			{
				error = $"点 {j} 的朝向无法归一化";
				return false;
			}
		}
		if (!TryValidateRoute(positions, forwardDirs, incomingSegmentTypes, out error))
		{
			return false;
		}
		if (entryPosition.HasValue)
		{
			if (!IsFinite(entryPosition.Value) || !IsFinite(entryForward))
			{
				error = "NPC 起点或朝向不是有限数值";
				return false;
			}
			if ((entryPosition.Value - positions.get_Item(0)).sqrMagnitude > 1E-06f)
			{
				Vector3 item = ((entryForward.sqrMagnitude > 1E-06f) ? entryForward.normalized : forwardDirs.get_Item(0));
				positions.Insert(0, entryPosition.Value);
				forwardDirs.Insert(0, item);
				incomingSegmentTypes.set_Item(0, PathSegmentType.Linear);
				incomingSegmentTypes.Insert(0, PathSegmentType.StandardLinear);
			}
		}
		return true;
	}

	public static bool TryValidateRoute(List<Vector3> positions, List<Vector3> forwardDirs, List<PathSegmentType> incomingSegmentTypes, out string error)
	{
		error = null;
		if (positions == null || positions.Count < 2 || forwardDirs == null || forwardDirs.Count != positions.Count || incomingSegmentTypes == null || incomingSegmentTypes.Count != positions.Count)
		{
			error = "几何路线位置、朝向和段类型列表数量无效";
			return false;
		}
		GeometricPath geometricPath = new GeometricPath();
		try
		{
			geometricPath.Initialize(positions, forwardDirs, incomingSegmentTypes);
			for (int i = 0; i < geometricPath.segments.Count; i++)
			{
				BasePathSegment basePathSegment = geometricPath.segments.get_Item(i);
				if (!IsFinite(basePathSegment.length) || basePathSegment.length <= 0f)
				{
					error = $"点 {i + 1} 的进入段长度无效，请检查圆弧朝向";
					return false;
				}
				for (int j = 0; j <= 2; j++)
				{
					basePathSegment.ComputePositionAndRotation(Mathf.Lerp(basePathSegment.startPathCoverage, basePathSegment.endPathCoverage, (float)j * 0.5f), out var position, out var direction);
					if (!IsFinite(position) || !IsFinite(direction) || direction.sqrMagnitude < 1E-06f || (j == 0 && (position - positions.get_Item(i)).sqrMagnitude > 0.0001f) || (j == 2 && (position - positions.get_Item(i + 1)).sqrMagnitude > 0.0001f))
					{
						error = $"点 {i + 1} 的进入段无法正确衔接端点，请检查圆弧类型与朝向";
						return false;
					}
				}
			}
			if (!IsFinite(geometricPath.pathLength))
			{
				error = "几何路线总长度无效";
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			error = "几何路线建段失败：" + ex.Message;
			return false;
		}
	}
}
