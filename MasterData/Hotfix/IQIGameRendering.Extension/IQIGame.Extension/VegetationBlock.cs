using System;
using System.Collections.Generic;
using IQIGame.Collections;
using IQIGame.Rendering;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Extension;

public class VegetationBlock : ScriptableObject, IDisposable
{
	public enum ColorAction
	{
		Overlay,
		Multiply,
		GradientOverlay,
		GradientMultiply
	}

	public struct FilterData
	{
		public int type;

		public int index;

		public float distance;

		public float3 posWS;

		public float4 srcMainColor;

		public float4 srcGroundColor;
	}

	public struct RecolorData
	{
		public int type;

		public int index;

		public Vector3 posWS;
	}

	[Serializable]
	public struct DrawingData
	{
		public Mesh DrawingMesh;

		public Material DrawingMaterial;

		public bool UseLOD;

		public Mesh LOD1Mesh;

		public Material LOD1Material;

		public Mesh LOD2Mesh;

		public Material LOD2Material;

		[HideInInspector]
		public int LODMask;

		[HideInInspector]
		public float LOD0MaxDistance;

		[HideInInspector]
		public float LOD1MaxDistance;

		[HideInInspector]
		public float LOD2MaxDistance;
	}

	[Serializable]
	public struct VegetationGrid
	{
		public int Row;

		public int Col;

		public float3x3[] points;
	}

	public struct VegetationGridBounds(float3 min, float3 max)
	{
		public float3 Min = min;

		public float3 Max = max;
	}

	[Serializable]
	public class VegetationData : IDisposable
	{
		[SerializeField]
		private List<VegetationGrid> gridsSerialized;

		private List<int> removedList = new List<int>();

		private NativeHashMap<VegetationGridKey, UnsafeList<float3x3>> nativeGrids;

		private NativeHashMap<VegetationGridKey, VegetationGridBounds> nativeGridBounds;

		private NativeList<float3x3> nativePointsData;

		private Dictionary<(int, int), int> editorGridsCounter;

		internal NativeHashMap<VegetationGridKey, UnsafeList<float3x3>> NativeGrids
		{
			get
			{
				if (!nativeGrids.IsCreated)
				{
					GetNativeGrids();
				}
				return nativeGrids;
			}
		}

		internal NativeHashMap<VegetationGridKey, VegetationGridBounds> NativeGridBounds
		{
			get
			{
				if (!nativeGridBounds.IsCreated)
				{
					GetNativeGrids();
				}
				return nativeGridBounds;
			}
		}

		public NativeList<float3x3> NativePointsData
		{
			get
			{
				if (!nativePointsData.IsCreated)
				{
					GetNativePoints();
				}
				return nativePointsData;
			}
		}

		public int Length => NativePointsData.Length;

		public bool Empty => Length < 1;

		public Dictionary<(int, int), int> EditorGridCounter
		{
			get
			{
				if (editorGridsCounter == null)
				{
					PointListConvertToGrid();
				}
				return editorGridsCounter;
			}
		}

		public void GetNativeGrids()
		{
			if ((nativeGrids.IsCreated && nativeGridBounds.IsCreated) || gridsSerialized == null)
			{
				return;
			}
			nativeGrids = new NativeHashMap<VegetationGridKey, UnsafeList<float3x3>>(gridsSerialized.Count, Allocator.Persistent);
			nativeGridBounds = new NativeHashMap<VegetationGridKey, VegetationGridBounds>(gridsSerialized.Count, Allocator.Persistent);
			for (int i = 0; i < gridsSerialized.Count; i++)
			{
				VegetationGrid vegetationGrid = gridsSerialized.get_Item(i);
				VegetationGridKey vegetationGridKey = new VegetationGridKey(vegetationGrid.Row, vegetationGrid.Col);
				if (nativeGrids.ContainsKey(vegetationGridKey))
				{
					Debug.LogError($"Native ID已存在 ：{vegetationGridKey}");
					continue;
				}
				UnsafeList<float3x3> item = NativeContainerEx.Array2UnsafeList(vegetationGrid.points, Allocator.Persistent);
				nativeGrids.Add(vegetationGridKey, item);
				nativeGridBounds.Add(vegetationGridKey, CalculateGridBounds(vegetationGridKey, vegetationGrid.points));
			}
		}

		private VegetationGridBounds CalculateGridBounds(VegetationGridKey cell, float3x3[] points)
		{
			float3 min = new float3((float)cell.Col * VegetationUtility.CellSize, 0f, (float)cell.Row * VegetationUtility.CellSize);
			float3 max = new float3(min.x + VegetationUtility.CellSize, 0f, min.z + VegetationUtility.CellSize);
			if (points == null || points.Length < 1)
			{
				return new VegetationGridBounds(min, max);
			}
			min.y = float.MaxValue;
			max.y = float.MinValue;
			for (int i = 0; i < points.Length; i++)
			{
				float3 c = points[i].c0;
				min.y = Mathf.Min(min.y, c.y);
				max.y = Mathf.Max(max.y, c.y);
			}
			return new VegetationGridBounds(min, max);
		}

		public void Dispose()
		{
			if (nativeGrids.IsCreated)
			{
				foreach (KeyValue<VegetationGridKey, UnsafeList<float3x3>> nativeGrid in nativeGrids)
				{
					nativeGrid.Value.Dispose();
				}
				nativeGrids.Dispose();
			}
			if (nativeGridBounds.IsCreated)
			{
				nativeGridBounds.Dispose();
			}
			if (nativePointsData.IsCreated)
			{
				nativePointsData.Dispose();
			}
		}

		private void PointListConvertToGrid()
		{
			editorGridsCounter = new Dictionary<(int, int), int>();
			if (NativePointsData.IsCreated)
			{
				for (int i = 0; i < Length; i++)
				{
					float3x3 point = NativePointsData.get_Item(i);
					AddPointInGrid(point);
				}
			}
		}

		private void GetNativePoints()
		{
			if (nativePointsData.IsCreated)
			{
				nativePointsData.Dispose();
			}
			nativePointsData = new NativeList<float3x3>(Allocator.Persistent);
			if (gridsSerialized != null)
			{
				for (int i = 0; i < gridsSerialized.Count; i++)
				{
					NativeContainerEx.AddRange(gridsSerialized.get_Item(i).points, ref nativePointsData);
				}
			}
		}

		private void CopyToSerializedGrids()
		{
			if (!NativePointsData.IsCreated)
			{
				return;
			}
			Dictionary<(int, int), List<float3x3>> dictionary = new Dictionary<(int, int), List<float3x3>>();
			for (int i = 0; i < Length; i++)
			{
				(int, int) pointCell = VegetationUtility.GetPointCell(GetPoint(i).pos);
				if (!dictionary.ContainsKey(pointCell))
				{
					dictionary.set_Item(pointCell, new List<float3x3>());
				}
				dictionary.get_Item(pointCell).Add(nativePointsData.get_Item(i));
			}
			gridsSerialized = new List<VegetationGrid>();
			foreach (KeyValuePair<(int, int), List<float3x3>> item2 in dictionary)
			{
				VegetationGrid item = new VegetationGrid
				{
					Row = item2.Key.Item1,
					Col = item2.Key.Item2,
					points = item2.Value.ToArray()
				};
				gridsSerialized.Add(item);
			}
		}

		private void TryCreateEditorGrid((int, int) cell)
		{
			if (!EditorGridCounter.ContainsKey(cell))
			{
				EditorGridCounter.Add(cell, 0);
			}
		}

		private void AddPointInGrid(float3x3 point)
		{
			(int, int) pointCell = VegetationUtility.GetPointCell(point.c0);
			TryCreateEditorGrid(pointCell);
			EditorGridCounter.get_Item(pointCell)++;
		}

		private void RemovePointInGrid(float3x3 point)
		{
			(int, int) pointCell = VegetationUtility.GetPointCell(point.c0);
			if (EditorGridCounter.ContainsKey(pointCell))
			{
				EditorGridCounter.get_Item(pointCell)--;
			}
		}

		public (float3 pos, float3 color, float3 ground) GetPoint(int index)
		{
			if (NativePointsData.Length <= index)
			{
				return default;
			}
			float3x3 float3x5 = nativePointsData.get_Item(index);
			return (pos: float3x5.c0, color: float3x5.c1, ground: float3x5.c2);
		}

		private void SetPoint(int index, float3x3 point)
		{
			if (!nativePointsData.IsCreated)
			{
				GetNativePoints();
			}
			nativePointsData.set_Item(index, point);
		}

		public void AddData(float3 p, float3 c, float3 g, int index)
		{
			float3x3 value = new float3x3(p, c, g);
			NativePointsData.Add(in value);
			AddPointInGrid(value);
		}

		public void RemoveData(List<int> indics)
		{
			for (int i = 0; i < indics.Count; i++)
			{
				int num = indics.get_Item(i);
				(float3, float3, float3) point = GetPoint(num);
				if (NativePointsData.Length > num)
				{
					RemovePointInGrid(NativePointsData.get_Item(num));
				}
				float3x3 point2 = new float3x3(new float3(float.MaxValue, float.MaxValue, float.MaxValue), point.Item2, point.Item3);
				SetPoint(num, point2);
				if (!removedList.Contains(num))
				{
					removedList.Add(num);
				}
			}
		}

		public void SetMainColor(float3 color, int index)
		{
			(float3, float3, float3) point = GetPoint(index);
			float3x3 point2 = new float3x3(point.Item1, color, point.Item3);
			SetPoint(index, point2);
		}

		public void SetGroundColor(float3 ground, int index)
		{
			(float3, float3, float3) point = GetPoint(index);
			float3x3 point2 = new float3x3(point.Item1, point.Item2, ground);
			SetPoint(index, point2);
		}

		public void Save()
		{
			if (removedList.Count > 0)
			{
				removedList.Sort();
				for (int num = removedList.Count - 1; num >= 0; num--)
				{
					int num2 = removedList.get_Item(num);
					if (NativePointsData.Length > num2)
					{
						NativePointsData.RemoveAt(num2);
					}
				}
				removedList.Clear();
			}
			CopyToSerializedGrids();
			Dispose();
		}

		public void Fix(int index)
		{
			if (NativePointsData.IsCreated)
			{
				for (int i = 0; i < NativePointsData.Length; i++)
				{
					(float3, float3, float3) point = GetPoint(i);
					if (point.Item1.x * point.Item1.x + point.Item1.y * point.Item1.y + point.Item1.z * point.Item1.z == 0f)
					{
						removedList.Add(i);
					}
				}
			}
			Save();
		}

		public void FixedCenter(Matrix4x4 mat)
		{
			for (int i = 0; i < NativePointsData.Length; i++)
			{
				Vector4 row = mat.GetRow(0);
				Vector4 row2 = mat.GetRow(1);
				Vector4 row3 = mat.GetRow(2);
				(float3, float3, float3) point = GetPoint(i);
				float x = Vector3.Dot(new Vector3(row.x, row.y, row.z), point.Item1);
				float y = Vector3.Dot(new Vector3(row2.x, row2.y, row2.z), point.Item1);
				float z = Vector3.Dot(new Vector3(row3.x, row3.y, row3.z), point.Item1);
				Vector3 vector = new Vector3(x, y, z) + new Vector3(row.w, row2.w, row3.w);
				SetPoint(i, new float3x3(vector, point.Item2, point.Item3));
			}
		}

		public (int min, int max) GetGridBound()
		{
			int num = int.MaxValue;
			int num2 = int.MinValue;
			bool flag = true;
			foreach (KeyValuePair<(int, int), int> item in EditorGridCounter)
			{
				flag = false;
				int num3 = ((item.Key.Item1 < item.Key.Item2) ? item.Key.Item1 : item.Key.Item2);
				int num4 = ((item.Key.Item1 > item.Key.Item2) ? item.Key.Item1 : item.Key.Item2);
				if (num3 < num)
				{
					num = num3;
				}
				if (num4 > num2)
				{
					num2 = num4;
				}
			}
			if (flag)
			{
				return (min: 0, max: 0);
			}
			if (num == num2)
			{
				num2++;
			}
			return (min: num, max: num2);
		}

		public int GetCountInGrid(int row, int col)
		{
			(int, int) key = (row, col);
			if (EditorGridCounter.TryGetValue(key, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public List<DrawingData> vegetation = new List<DrawingData>();

	public List<VegetationData> datasInfo = new List<VegetationData>();

	public NativeHashMap<VegetationGridKey, UnsafeList<float3x3>> GetAllVegetationGrids(int type)
	{
		return datasInfo.get_Item(type).NativeGrids;
	}

	public NativeHashMap<VegetationGridKey, VegetationGridBounds> GetAllVegetationGridBounds(int type)
	{
		return datasInfo.get_Item(type).NativeGridBounds;
	}

	public NativeList<float3x3> GetAllVegetationPoints(int type)
	{
		return datasInfo.get_Item(type).NativePointsData;
	}

	public VegetationData GetVegetation(int type)
	{
		return datasInfo.get_Item(type);
	}

	public (int min, int max) GetGridBound()
	{
		if (datasInfo.Count < 1)
		{
			return (min: 0, max: 0);
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		for (int i = 0; i < datasInfo.Count; i++)
		{
			(int, int) gridBound = datasInfo.get_Item(i).GetGridBound();
			if (gridBound.Item1 < num)
			{
				(num, _) = gridBound;
			}
			if (gridBound.Item2 > num2)
			{
				num2 = gridBound.Item2;
			}
		}
		return (min: num, max: num2);
	}

	public (int, int) GetVertexCountInGrid(int row, int col)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < vegetation.Count; i++)
		{
			Mesh drawingMesh = vegetation.get_Item(i).DrawingMesh;
			if (!(drawingMesh == null))
			{
				int vertexCount = drawingMesh.vertexCount;
				int countInGrid = datasInfo.get_Item(i).GetCountInGrid(row, col);
				num += vertexCount * countInGrid;
				int num3 = drawingMesh.triangles.Length;
				num2 += num3 * countInGrid;
			}
		}
		return (num, num2);
	}

	private int GetIndexByMeshAndMat(Mesh mesh, Material mat)
	{
		int result = -1;
		if (vegetation != null)
		{
			for (int i = 0; i < vegetation.Count; i++)
			{
				if (vegetation.get_Item(i).DrawingMesh == mesh && vegetation.get_Item(i).DrawingMaterial == mat)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	public List<FilterData> GetDatasInRange(Mesh mesh, Material mat, Vector3 center, float radius)
	{
		int indexByMeshAndMat = GetIndexByMeshAndMat(mesh, mat);
		if (indexByMeshAndMat < 0 || datasInfo.Count <= indexByMeshAndMat)
		{
			return null;
		}
		List<FilterData> list = new List<FilterData>();
		float num = radius * radius;
		for (int i = 0; i < datasInfo.get_Item(indexByMeshAndMat).Length; i++)
		{
			(float3, float3, float3) point = datasInfo.get_Item(indexByMeshAndMat).GetPoint(i);
			Vector3 vector = center - new Vector3(point.Item1.x, point.Item1.y, point.Item1.z);
			if (vector.sqrMagnitude <= num)
			{
				FilterData item = new FilterData
				{
					type = indexByMeshAndMat,
					index = i,
					distance = vector.sqrMagnitude / num,
					posWS = point.Item1,
					srcMainColor = new float4(point.Item2, 1f),
					srcGroundColor = new float4(point.Item3, 1f)
				};
				list.Add(item);
			}
		}
		return list;
	}

	public List<(Mesh mesh, Material mat, List<FilterData> datas)> GetDatasInBound(Vector3 center, Vector3 ext)
	{
		List<(Mesh, Material, List<FilterData>)> list = new List<(Mesh, Material, List<FilterData>)>();
		List<(DrawingData, List<FilterData>)> drawingDatasInBound = GetDrawingDatasInBound(center, ext);
		for (int i = 0; i < drawingDatasInBound.Count; i++)
		{
			DrawingData item = drawingDatasInBound.get_Item(i).Item1;
			list.Add((item.DrawingMesh, item.DrawingMaterial, drawingDatasInBound.get_Item(i).Item2));
		}
		return list;
	}

	public List<(DrawingData drawingData, List<FilterData> datas)> GetDrawingDatasInBound(Vector3 center, Vector3 ext)
	{
		List<(DrawingData, List<FilterData>)> list = new List<(DrawingData, List<FilterData>)>();
		for (int i = 0; i < datasInfo.Count; i++)
		{
			List<FilterData> list2 = new List<FilterData>();
			VegetationData vegetationData = datasInfo.get_Item(i);
			for (int j = 0; j < vegetationData.Length; j++)
			{
				(float3, float3, float3) point = vegetationData.GetPoint(j);
				Vector3 vector = center - new Vector3(point.Item1.x, point.Item1.y, point.Item1.z);
				Vector3 vector2 = new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
				if (vector2.x <= ext.x && vector2.y <= ext.y && vector2.z <= ext.z)
				{
					FilterData item = new FilterData
					{
						type = i,
						index = j,
						distance = 0f,
						posWS = point.Item1,
						srcMainColor = new float4(point.Item2, 1f),
						srcGroundColor = new float4(point.Item3, 1f)
					};
					list2.Add(item);
				}
			}
			if (list2.Count > 0)
			{
				list.Add((vegetation.get_Item(i), list2));
			}
		}
		return list;
	}

	public List<(Mesh mesh, Material mat, List<FilterData> datas)> GetDatasInCollider(MeshCollider c)
	{
		List<(Mesh, Material, List<FilterData>)> list = new List<(Mesh, Material, List<FilterData>)>();
		List<(DrawingData, List<FilterData>)> drawingDatasInCollider = GetDrawingDatasInCollider(c);
		for (int i = 0; i < drawingDatasInCollider.Count; i++)
		{
			DrawingData item = drawingDatasInCollider.get_Item(i).Item1;
			list.Add((item.DrawingMesh, item.DrawingMaterial, drawingDatasInCollider.get_Item(i).Item2));
		}
		return list;
	}

	public List<(DrawingData drawingData, List<FilterData> datas)> GetDrawingDatasInCollider(MeshCollider c)
	{
		List<(DrawingData, List<FilterData>)> list = new List<(DrawingData, List<FilterData>)>();
		if (c == null)
		{
			return list;
		}
		for (int i = 0; i < datasInfo.Count; i++)
		{
			List<FilterData> list2 = new List<FilterData>();
			VegetationData vegetationData = datasInfo.get_Item(i);
			for (int j = 0; j < vegetationData.Length; j++)
			{
				(float3, float3, float3) point = vegetationData.GetPoint(j);
				Vector3 vector = new Vector3(point.Item1.x, point.Item1.y, point.Item1.z);
				Vector3 vector2 = c.ClosestPointOnBounds(vector) - vector;
				float num = 0.01f;
				if (vector2.magnitude <= num)
				{
					FilterData item = new FilterData
					{
						type = i,
						index = j,
						distance = 0f,
						posWS = point.Item1,
						srcMainColor = new float4(point.Item2, 1f),
						srcGroundColor = new float4(point.Item3, 1f)
					};
					list2.Add(item);
				}
			}
			if (list2.Count > 0)
			{
				list.Add((vegetation.get_Item(i), list2));
			}
		}
		return list;
	}

	public void AddVegetation(Mesh mesh, Material mat, Vector3 pos, Vector3 color, Vector3 groundColor)
	{
		AddVegetation(new DrawingData
		{
			DrawingMesh = mesh,
			DrawingMaterial = mat
		}, pos, color, groundColor);
	}

	public void AddVegetation(DrawingData drawingData, Vector3 pos, Vector3 color, Vector3 groundColor)
	{
		int num = GetIndexByMeshAndMat(drawingData.DrawingMesh, drawingData.DrawingMaterial);
		if (num < 0)
		{
			vegetation.Add(drawingData);
			num = vegetation.Count - 1;
		}
		else if (drawingData.UseLOD)
		{
			vegetation.set_Item(num, drawingData);
		}
		if (datasInfo.Count <= num)
		{
			datasInfo.Add(new VegetationData());
		}
		datasInfo.get_Item(num).AddData(pos, color, groundColor, num);
	}

	public void RemoveVegetation(int type, List<int> index)
	{
		if (datasInfo.Count > type)
		{
			datasInfo.get_Item(type).RemoveData(index);
		}
	}

	public void SetMainColor(int type, int index, float3 col)
	{
		datasInfo.get_Item(type).SetMainColor(col, index);
	}

	public void SetGroundColor(int type, int index, float3 ground)
	{
		datasInfo.get_Item(type).SetGroundColor(ground, index);
	}

	public List<RecolorData> GetRecolorDatas(Mesh mesh, Material mat)
	{
		int indexByMeshAndMat = GetIndexByMeshAndMat(mesh, mat);
		if (indexByMeshAndMat < 0)
		{
			return null;
		}
		List<RecolorData> list = new List<RecolorData>();
		for (int i = 0; i < datasInfo.get_Item(indexByMeshAndMat).Length; i++)
		{
			(float3, float3, float3) point = datasInfo.get_Item(indexByMeshAndMat).GetPoint(i);
			if (point.Item1.x != float.MaxValue || point.Item1.y != float.MaxValue || point.Item1.z != float.MaxValue)
			{
				list.Add(new RecolorData
				{
					type = indexByMeshAndMat,
					index = i,
					posWS = new Vector3(point.Item1.x, point.Item1.y, point.Item1.z)
				});
			}
		}
		return list;
	}

	public void SetColors(int type, int index, Vector3 color, Vector3 ground)
	{
		datasInfo.get_Item(type).SetMainColor(new float3(color.x, color.y, color.z), index);
		datasInfo.get_Item(type).SetGroundColor(new float3(ground.x, ground.y, ground.z), index);
	}

	public float4 BlendColor(float4 src, float4 dist, float factor, ColorAction action)
	{
		switch (action)
		{
		case ColorAction.Overlay:
		case ColorAction.GradientOverlay:
			return GameRenderUtility.ColorBlendToVector(src, dist, factor, GameRender.BlendMode.Blend);
		case ColorAction.Multiply:
		case ColorAction.GradientMultiply:
			return GameRenderUtility.ColorBlendToVector(src, dist, factor, GameRender.BlendMode.Multiply);
		default:
			return default;
		}
	}

	private void EmptyFilter()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < datasInfo.Count; i++)
		{
			if (datasInfo.get_Item(i).Empty)
			{
				list.Add(i);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			datasInfo.RemoveAt(list.get_Item(num));
			vegetation.RemoveAt(list.get_Item(num));
		}
	}

	public void SaveVegetation()
	{
		EmptyFilter();
		for (int i = 0; i < datasInfo.Count; i++)
		{
			datasInfo.get_Item(i).Save();
		}
	}

	public void Fixed()
	{
		for (int i = 0; i < datasInfo.Count; i++)
		{
			datasInfo.get_Item(i).Fix(i);
		}
	}

	public void Reset()
	{
		Dispose();
		vegetation.Clear();
		datasInfo.Clear();
	}

	public void Dispose()
	{
		for (int i = 0; i < datasInfo.Count; i++)
		{
			datasInfo.get_Item(i).Dispose();
		}
	}

	public void FixTransform()
	{
		Dictionary<Material, Matrix4x4> dictionary = new Dictionary<Material, Matrix4x4>();
		for (int i = 0; i < datasInfo.Count; i++)
		{
			Material drawingMaterial = vegetation.get_Item(i).DrawingMaterial;
			Matrix4x4 matrix4x = default;
			if (dictionary.ContainsKey(drawingMaterial))
			{
				matrix4x = dictionary.get_Item(drawingMaterial);
			}
			else
			{
				Vector4 vector = vegetation.get_Item(i).DrawingMaterial.GetVector("_AdjustTransformMat1");
				Vector4 vector2 = vegetation.get_Item(i).DrawingMaterial.GetVector("_AdjustTransformMat2");
				Vector4 vector3 = vegetation.get_Item(i).DrawingMaterial.GetVector("_AdjustTransformMat3");
				matrix4x = new Matrix4x4(vector, vector2, vector3, new Vector4(0f, 0f, 0f, 1f)).transpose;
				dictionary.set_Item(drawingMaterial, matrix4x);
			}
			datasInfo.get_Item(i).FixedCenter(matrix4x);
			vegetation.get_Item(i).DrawingMaterial.SetVector("_AdjustTransformMat1", new Vector4(1f, 0f, 0f, 0f));
			vegetation.get_Item(i).DrawingMaterial.SetVector("_AdjustTransformMat2", new Vector4(0f, 1f, 0f, 0f));
			vegetation.get_Item(i).DrawingMaterial.SetVector("_AdjustTransformMat3", new Vector4(0f, 0f, 1f, 0f));
			vegetation.get_Item(i).DrawingMaterial.DisableKeyword(GameRender.VegetationAdjustEditor);
		}
	}

	public void PreviewFixedTrans(Vector3 offset, Vector3 angle)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(offset, Quaternion.Euler(angle), Vector3.one);
		for (int i = 0; i < vegetation.Count; i++)
		{
			vegetation.get_Item(i).DrawingMaterial.EnableKeyword(GameRender.VegetationAdjustEditor);
			vegetation.get_Item(i).DrawingMaterial.SetVector("_AdjustTransformMat1", matrix4x.GetRow(0));
			vegetation.get_Item(i).DrawingMaterial.SetVector("_AdjustTransformMat2", matrix4x.GetRow(1));
			vegetation.get_Item(i).DrawingMaterial.SetVector("_AdjustTransformMat3", matrix4x.GetRow(2));
		}
	}
}
