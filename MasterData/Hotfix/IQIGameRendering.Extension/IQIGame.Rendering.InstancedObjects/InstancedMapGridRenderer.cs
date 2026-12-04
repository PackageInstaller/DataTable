using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstancedMapGridRenderer
{
	internal const int MaxMatricesPerBatch = 1023;

	private const int ShaderLookupRetryFrames = 60;

	private readonly List<InstancedMapGridMatrixBatch> _validBatches = new List<InstancedMapGridMatrixBatch>();

	private readonly List<InstancedMapGridMatrixBatch> _invalidBatches = new List<InstancedMapGridMatrixBatch>();

	private readonly List<InstancedMapGridMatrixBatch> _wallValidBatches = new List<InstancedMapGridMatrixBatch>();

	private readonly List<InstancedMapGridMatrixBatch> _wallInvalidBatches = new List<InstancedMapGridMatrixBatch>();

	private int _validBatchCount;

	private int _invalidBatchCount;

	private int _validMatrixCount;

	private int _invalidMatrixCount;

	private int _wallValidBatchCount;

	private int _wallInvalidBatchCount;

	private int _wallValidMatrixCount;

	private int _wallInvalidMatrixCount;

	private int _cellFillPassIndex = -1;

	private int _gridLinesPassIndex = -1;

	private int _guideLinesPassIndex = -1;

	private int _wallCellFillPassIndex = -1;

	private int _wallGuideLinesPassIndex = -1;

	private int _nextShaderLookupFrame;

	private int _cellSizeId;

	private int _gridFadeParamsId;

	private int _gridColorId;

	private int _guideFootprintBoundsId;

	private int _gridSurfaceOriginId;

	private int _gridSurfaceAxisXId;

	private int _gridSurfaceAxisYId;

	private Mesh _unitQuad;

	private Material _material;

	private MaterialPropertyBlock _validPropertyBlock;

	private MaterialPropertyBlock _invalidPropertyBlock;

	private MaterialPropertyBlock _gridPropertyBlock;

	private MaterialPropertyBlock _guidePropertyBlock;

	private MaterialPropertyBlock _wallGuidePropertyBlock;

	private Matrix4x4 _guideMatrix;

	private Vector4 _guideFootprintBounds;

	private Matrix4x4 _wallGuideMatrix;

	private Vector4 _wallGuideFootprintBounds;

	private InstancedMapGridSurface _wallSurface;

	private bool _hasGuideRange;

	private bool _hasWallGuideRange;

	private bool _isBaseGridVisible = true;

	private Matrix4x4? _baseGridMatrix;

	private bool _isGroundEditModeEnabled;

	private bool _isWallEditModeEnabled;

	private Color _guideColor;

	private Color _wallGuideColor;

	private bool _disposed;

	internal Color LineColor { get; }

	internal Color ValidColor { get; }

	internal Color InvalidColor { get; }

	internal IReadOnlyList<InstancedMapGridMatrixBatch> ValidBatches => _validBatches;

	internal IReadOnlyList<InstancedMapGridMatrixBatch> InvalidBatches => _invalidBatches;

	internal int ValidBatchCount => _validBatchCount;

	internal int InvalidBatchCount => _invalidBatchCount;

	internal int ValidMatrixCount => _validMatrixCount;

	internal int InvalidMatrixCount => _invalidMatrixCount;

	internal IReadOnlyList<InstancedMapGridMatrixBatch> WallValidBatches => _wallValidBatches;

	internal IReadOnlyList<InstancedMapGridMatrixBatch> WallInvalidBatches => _wallInvalidBatches;

	internal int WallValidBatchCount => _wallValidBatchCount;

	internal int WallInvalidBatchCount => _wallInvalidBatchCount;

	internal int WallValidMatrixCount => _wallValidMatrixCount;

	internal int WallInvalidMatrixCount => _wallInvalidMatrixCount;

	internal bool HasGuideRange => _hasGuideRange;

	internal Matrix4x4 GuideMatrix => _guideMatrix;

	internal bool IsBaseGridVisible => _isBaseGridVisible;

	internal Color GuideColor => _guideColor;

	internal Vector4 GuideFootprintBounds => _guideFootprintBounds;

	internal bool HasWallGuideRange => _hasWallGuideRange;

	internal Matrix4x4 WallGuideMatrix => _wallGuideMatrix;

	internal Vector4 WallGuideFootprintBounds => _wallGuideFootprintBounds;

	internal Color WallGuideColor => _wallGuideColor;

	internal InstancedMapGridRenderer(Color lineColor, Color validColor, Color invalidColor)
	{
		LineColor = lineColor;
		ValidColor = validColor;
		InvalidColor = invalidColor;
		_guideColor = validColor;
		_wallGuideColor = validColor;
	}

	internal void SetGroundEditMode(bool enabled)
	{
		_isGroundEditModeEnabled = enabled;
	}

	internal void SetWallEditMode(bool enabled)
	{
		_isWallEditModeEnabled = enabled;
	}

	internal void SetWallFootprintState(NativeArray<int2> coordinates, bool isValid, float cellSize, in InstancedMapGridSurface surface)
	{
		ClearWall();
		for (int i = 0; i < coordinates.Length; i++)
		{
			AddWallCoordinate(coordinates.get_Item(i), isValid, cellSize, in surface);
		}
	}

	internal void SetWallCellState(int2 coordinate, bool isValid, float cellSize, in InstancedMapGridSurface surface)
	{
		ClearWall();
		AddWallCoordinate(coordinate, isValid, cellSize, in surface);
	}

	internal void SetWallGuideRange(in InstancedMapGridGuideRange range, bool isValid, float cellSize, in InstancedMapGridSurface surface)
	{
		ValidateGuideRange(in range, out var minX, out var minY, out var maxX, out var maxY, out var footprintMaxX, out var footprintMaxY, out var widthCells, out var heightCells);
		float num = Mathf.Max(0.001f, cellSize * 0.001f);
		Matrix4x4 matrix = Matrix4x4.identity;
		SetMatrixColumn(ref matrix, 0, surface.AxisX * ((float)widthCells * cellSize));
		SetMatrixColumn(ref matrix, 1, surface.Normal);
		SetMatrixColumn(ref matrix, 2, surface.AxisY * ((float)heightCells * cellSize));
		float3 value = surface.Origin + surface.AxisX * ((float)((long)minX + (long)maxX) * 0.5f * cellSize) + surface.AxisY * ((float)((long)minY + (long)maxY) * 0.5f * cellSize) + surface.Normal * num;
		SetMatrixTranslation(ref matrix, value);
		_wallGuideMatrix = matrix;
		_wallGuideFootprintBounds = new Vector4((float)range.Coordinate.x * cellSize, (float)range.Coordinate.y * cellSize, (float)footprintMaxX * cellSize, (float)footprintMaxY * cellSize);
		_wallSurface = surface;
		_hasWallGuideRange = true;
		_wallGuideColor = (isValid ? ValidColor : InvalidColor);
		if (_wallGuidePropertyBlock != null)
		{
			_wallGuidePropertyBlock.SetColor(_gridColorId, _wallGuideColor);
			SetWallSurfaceProperties(_wallGuidePropertyBlock, in surface);
		}
	}

	internal void ClearWall()
	{
		ClearBatchCounts(_wallValidBatches);
		ClearBatchCounts(_wallInvalidBatches);
		_wallValidBatchCount = 0;
		_wallInvalidBatchCount = 0;
		_wallValidMatrixCount = 0;
		_wallInvalidMatrixCount = 0;
	}

	internal void ClearWallGuideRange()
	{
		_hasWallGuideRange = false;
		_wallGuideMatrix = Matrix4x4.identity;
		_wallGuideFootprintBounds = Vector4.zero;
		_wallSurface = default;
	}

	internal void SetCellStates(NativeArray<InstancedMapGridCell> cells, float cellSize)
	{
		Clear();
		for (int i = 0; i < cells.Length; i++)
		{
			AddCell(cells.get_Item(i), cellSize);
		}
	}

	internal void SetCellStates(InstancedMapGridCell[] cells, float cellSize)
	{
		if (cells == null)
		{
			throw new ArgumentNullException("cells");
		}
		Clear();
		for (int i = 0; i < cells.Length; i++)
		{
			AddCell(in cells[i], cellSize);
		}
	}

	internal void SetFootprintState(NativeArray<int2> coordinates, bool isValid, float cellSize)
	{
		Clear();
		for (int i = 0; i < coordinates.Length; i++)
		{
			AddCoordinate(coordinates.get_Item(i), isValid, cellSize);
		}
	}

	internal void SetFootprintState(int2[] coordinates, bool isValid, float cellSize)
	{
		if (coordinates == null)
		{
			throw new ArgumentNullException("coordinates");
		}
		Clear();
		for (int i = 0; i < coordinates.Length; i++)
		{
			AddCoordinate(coordinates[i], isValid, cellSize);
		}
	}

	internal void Clear()
	{
		ClearBatchCounts(_validBatches);
		ClearBatchCounts(_invalidBatches);
		_validBatchCount = 0;
		_invalidBatchCount = 0;
		_validMatrixCount = 0;
		_invalidMatrixCount = 0;
	}

	internal void SetGuideRange(in InstancedMapGridGuideRange range, float cellSize)
	{
		SetGuideRange(in range, isValid: true, cellSize);
	}

	internal void SetGuideRange(in InstancedMapGridGuideRange range, bool isValid, float cellSize)
	{
		ValidateGuideRange(in range, out var minX, out var minY, out var maxX, out var maxY, out var footprintMaxX, out var footprintMaxY, out var widthCells, out var heightCells);
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = (float)widthCells * cellSize;
		identity.m11 = 1f;
		identity.m22 = (float)heightCells * cellSize;
		identity.m03 = (float)((long)minX + (long)maxX) * 0.5f * cellSize;
		identity.m13 = 0f;
		identity.m23 = (float)((long)minY + (long)maxY) * 0.5f * cellSize;
		_guideMatrix = identity;
		_guideFootprintBounds = new Vector4((float)range.Coordinate.x * cellSize, (float)range.Coordinate.y * cellSize, (float)footprintMaxX * cellSize, (float)footprintMaxY * cellSize);
		_hasGuideRange = true;
		_guideColor = (isValid ? ValidColor : InvalidColor);
		if (_guidePropertyBlock != null)
		{
			_guidePropertyBlock.SetColor(_gridColorId, _guideColor);
		}
	}

	internal void ClearGuideRange()
	{
		_hasGuideRange = false;
		_guideMatrix = Matrix4x4.identity;
		_guideFootprintBounds = Vector4.zero;
	}

	internal void SetBaseGridVisible(bool visible)
	{
		_isBaseGridVisible = visible;
	}

	internal void SetBaseGridBounds(Rect? bounds)
	{
		_baseGridMatrix = (bounds.HasValue ? new Matrix4x4?(Matrix4x4.TRS(new Vector3(bounds.Value.center.x, 0f, bounds.Value.center.y), Quaternion.identity, new Vector3(bounds.Value.width, 1f, bounds.Value.height))) : ((Matrix4x4?)null));
	}

	internal void Execute(CommandBuffer commandBuffer, Camera camera, float cellSize)
	{
		if (_disposed || commandBuffer == null || camera == null || !TryCreateResources())
		{
			return;
		}
		if (_isGroundEditModeEnabled)
		{
			for (int i = 0; i < _validBatchCount; i++)
			{
				InstancedMapGridMatrixBatch instancedMapGridMatrixBatch = _validBatches.get_Item(i);
				commandBuffer.DrawMeshInstanced(_unitQuad, 0, _material, _cellFillPassIndex, instancedMapGridMatrixBatch.Matrices, instancedMapGridMatrixBatch.Count, _validPropertyBlock);
			}
			for (int j = 0; j < _invalidBatchCount; j++)
			{
				InstancedMapGridMatrixBatch instancedMapGridMatrixBatch2 = _invalidBatches.get_Item(j);
				commandBuffer.DrawMeshInstanced(_unitQuad, 0, _material, _cellFillPassIndex, instancedMapGridMatrixBatch2.Matrices, instancedMapGridMatrixBatch2.Count, _invalidPropertyBlock);
			}
		}
		if (_isWallEditModeEnabled)
		{
			DrawBatches(commandBuffer, _wallValidBatches, _wallValidBatchCount, _validPropertyBlock, _wallCellFillPassIndex);
			DrawBatches(commandBuffer, _wallInvalidBatches, _wallInvalidBatchCount, _invalidPropertyBlock, _wallCellFillPassIndex);
		}
		float num = Mathf.Max(camera.farClipPlane, 0.01f);
		float num4;
		if (camera.orthographic)
		{
			float orthographicSize = camera.orthographicSize;
			float num2 = orthographicSize * Mathf.Max(camera.aspect, 0f);
			float num3 = Mathf.Sqrt(num2 * num2 + orthographicSize * orthographicSize);
			num4 = num + num3;
		}
		else
		{
			float f = camera.fieldOfView * 0.5f * ((float)Math.PI / 180f);
			float num5 = num * Mathf.Tan(f);
			float num6 = num5 * Mathf.Max(camera.aspect, 0f);
			num4 = Mathf.Sqrt(num * num + num6 * num6 + num5 * num5);
		}
		float num7 = (num4 + cellSize) * 2f;
		Vector3 position = camera.transform.position;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = num7;
		identity.m11 = 1f;
		identity.m22 = num7;
		identity.m03 = position.x;
		identity.m13 = 0f;
		identity.m23 = position.z;
		float num8 = num * 0.85f;
		float num9 = Mathf.Max(num - num8, 0.001f);
		if (_isGroundEditModeEnabled && _isBaseGridVisible)
		{
			_gridPropertyBlock.SetFloat(_cellSizeId, cellSize);
			_gridPropertyBlock.SetVector(_gridFadeParamsId, new Vector4(num8, 1f / num9, 0f, 0f));
			commandBuffer.DrawMesh(_unitQuad, _baseGridMatrix ?? identity, _material, 0, _gridLinesPassIndex, _gridPropertyBlock);
		}
		if (_isGroundEditModeEnabled && _hasGuideRange)
		{
			_guidePropertyBlock.SetFloat(_cellSizeId, cellSize * 0.5f);
			_guidePropertyBlock.SetVector(_gridFadeParamsId, new Vector4(num8, 1f / num9, 0f, 0f));
			_guidePropertyBlock.SetVector(_guideFootprintBoundsId, _guideFootprintBounds);
			commandBuffer.DrawMesh(_unitQuad, _guideMatrix, _material, 0, _guideLinesPassIndex, _guidePropertyBlock);
		}
		if (_isWallEditModeEnabled && _hasWallGuideRange)
		{
			_wallGuidePropertyBlock.SetFloat(_cellSizeId, cellSize * 0.5f);
			_wallGuidePropertyBlock.SetVector(_guideFootprintBoundsId, _wallGuideFootprintBounds);
			SetWallSurfaceProperties(_wallGuidePropertyBlock, in _wallSurface);
			commandBuffer.DrawMesh(_unitQuad, _wallGuideMatrix, _material, 0, _wallGuideLinesPassIndex, _wallGuidePropertyBlock);
		}
	}

	internal void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Clear();
			ClearGuideRange();
			ClearWall();
			ClearWallGuideRange();
			if ((object)_material != null && !GameRender.IsUnityNull(_material))
			{
				GameRender.DestroyUnityObject(_material);
			}
			if ((object)_unitQuad != null && !GameRender.IsUnityNull(_unitQuad))
			{
				GameRender.DestroyUnityObject(_unitQuad);
			}
			_material = null;
			_unitQuad = null;
			_validPropertyBlock = null;
			_invalidPropertyBlock = null;
			_gridPropertyBlock = null;
			_guidePropertyBlock = null;
			_wallGuidePropertyBlock = null;
			_cellFillPassIndex = -1;
			_gridLinesPassIndex = -1;
			_guideLinesPassIndex = -1;
			_wallCellFillPassIndex = -1;
			_wallGuideLinesPassIndex = -1;
		}
	}

	private bool TryCreateResources()
	{
		bool flag = !GameRender.IsUnityNull(_material);
		bool flag2 = !GameRender.IsUnityNull(_unitQuad);
		if (flag & flag2)
		{
			return true;
		}
		if (flag)
		{
			GameRender.DestroyUnityObject(_material);
		}
		if (flag2)
		{
			GameRender.DestroyUnityObject(_unitQuad);
		}
		_material = null;
		_unitQuad = null;
		_validPropertyBlock = null;
		_invalidPropertyBlock = null;
		_gridPropertyBlock = null;
		_guidePropertyBlock = null;
		_wallGuidePropertyBlock = null;
		_cellFillPassIndex = -1;
		_gridLinesPassIndex = -1;
		_guideLinesPassIndex = -1;
		_wallCellFillPassIndex = -1;
		_wallGuideLinesPassIndex = -1;
		int frameCount = Time.frameCount;
		if (frameCount < _nextShaderLookupFrame)
		{
			return false;
		}
		Shader shader = GameRender.Instance.FindShader(GameRender.InstancedMapGridShader);
		if (shader == null)
		{
			_nextShaderLookupFrame = frameCount + 60;
			return false;
		}
		Material material = new Material(shader)
		{
			name = "InstancedMapGrid (Runtime)",
			hideFlags = HideFlags.HideAndDontSave,
			enableInstancing = true
		};
		int num = material.FindPass("CellFill");
		int num2 = material.FindPass("GridLines");
		int num3 = material.FindPass("GuideLines");
		int num4 = material.FindPass("WallCellFill");
		int num5 = material.FindPass("WallGuideLines");
		if (num < 0 || num2 < 0 || num3 < 0 || num4 < 0 || num5 < 0)
		{
			Debug.LogError("InstancedMapGrid shader 缺少地面或墙面所需 Pass，已跳过绘制。");
			GameRender.DestroyUnityObject(material);
			_nextShaderLookupFrame = frameCount + 60;
			return false;
		}
		_material = material;
		_unitQuad = CreateUnitQuad();
		int nameID = Shader.PropertyToID("_FillColor");
		_gridColorId = Shader.PropertyToID("_GridColor");
		_cellSizeId = Shader.PropertyToID("_CellSize");
		_gridFadeParamsId = Shader.PropertyToID("_GridFadeParams");
		_guideFootprintBoundsId = Shader.PropertyToID("_GuideFootprintBounds");
		_gridSurfaceOriginId = Shader.PropertyToID("_GridSurfaceOrigin");
		_gridSurfaceAxisXId = Shader.PropertyToID("_GridSurfaceAxisX");
		_gridSurfaceAxisYId = Shader.PropertyToID("_GridSurfaceAxisY");
		_validPropertyBlock = new MaterialPropertyBlock();
		_validPropertyBlock.SetColor(nameID, ValidColor);
		_invalidPropertyBlock = new MaterialPropertyBlock();
		_invalidPropertyBlock.SetColor(nameID, InvalidColor);
		_gridPropertyBlock = new MaterialPropertyBlock();
		_gridPropertyBlock.SetColor(_gridColorId, LineColor);
		_guidePropertyBlock = new MaterialPropertyBlock();
		_guidePropertyBlock.SetColor(_gridColorId, _guideColor);
		_wallGuidePropertyBlock = new MaterialPropertyBlock();
		_wallGuidePropertyBlock.SetColor(_gridColorId, _wallGuideColor);
		_cellFillPassIndex = num;
		_gridLinesPassIndex = num2;
		_guideLinesPassIndex = num3;
		_wallCellFillPassIndex = num4;
		_wallGuideLinesPassIndex = num5;
		return true;
	}

	private static Mesh CreateUnitQuad()
	{
		Mesh mesh = new Mesh
		{
			name = "InstancedMapGrid Unit Quad",
			hideFlags = HideFlags.HideAndDontSave
		};
		mesh.vertices = new Vector3[4]
		{
			new Vector3(-0.5f, 0f, -0.5f),
			new Vector3(-0.5f, 0f, 0.5f),
			new Vector3(0.5f, 0f, 0.5f),
			new Vector3(0.5f, 0f, -0.5f)
		};
		mesh.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		mesh.bounds = new Bounds(Vector3.zero, new Vector3(1f, 0.01f, 1f));
		mesh.UploadMeshData(markNoLongerReadable: true);
		return mesh;
	}

	private static void AddMatrix(List<InstancedMapGridMatrixBatch> batches, ref int usedBatchCount, ref int matrixCount, int x, int y, float cellSize)
	{
		int num = matrixCount / 1023;
		if (num == usedBatchCount)
		{
			if (num == batches.Count)
			{
				batches.Add(new InstancedMapGridMatrixBatch());
			}
			usedBatchCount++;
		}
		InstancedMapGridMatrixBatch instancedMapGridMatrixBatch = batches.get_Item(num);
		int num2 = matrixCount - num * 1023;
		instancedMapGridMatrixBatch.Matrices[num2] = CreateCellMatrix(x, y, cellSize);
		instancedMapGridMatrixBatch.Count = num2 + 1;
		matrixCount++;
	}

	private static void AddSurfaceMatrix(List<InstancedMapGridMatrixBatch> batches, ref int usedBatchCount, ref int matrixCount, int x, int y, float cellSize, in InstancedMapGridSurface surface)
	{
		int num = matrixCount / 1023;
		if (num == usedBatchCount)
		{
			if (num == batches.Count)
			{
				batches.Add(new InstancedMapGridMatrixBatch());
			}
			usedBatchCount++;
		}
		InstancedMapGridMatrixBatch instancedMapGridMatrixBatch = batches.get_Item(num);
		int num2 = matrixCount - num * 1023;
		instancedMapGridMatrixBatch.Matrices[num2] = CreateSurfaceCellMatrix(x, y, cellSize, in surface, Mathf.Max(0.001f, cellSize * 0.001f));
		instancedMapGridMatrixBatch.Count = num2 + 1;
		matrixCount++;
	}

	private void AddWallCoordinate(int2 coordinate, bool isValid, float cellSize, in InstancedMapGridSurface surface)
	{
		if (isValid)
		{
			AddSurfaceMatrix(_wallValidBatches, ref _wallValidBatchCount, ref _wallValidMatrixCount, coordinate.x, coordinate.y, cellSize, in surface);
		}
		else
		{
			AddSurfaceMatrix(_wallInvalidBatches, ref _wallInvalidBatchCount, ref _wallInvalidMatrixCount, coordinate.x, coordinate.y, cellSize, in surface);
		}
	}

	private void AddCell(in InstancedMapGridCell cell, float cellSize)
	{
		if (cell.State == InstancedMapGridCellState.Valid)
		{
			AddMatrix(_validBatches, ref _validBatchCount, ref _validMatrixCount, cell.Coordinate.x, cell.Coordinate.y, cellSize);
		}
		else
		{
			AddMatrix(_invalidBatches, ref _invalidBatchCount, ref _invalidMatrixCount, cell.Coordinate.x, cell.Coordinate.y, cellSize);
		}
	}

	private void AddCoordinate(int2 coordinate, bool isValid, float cellSize)
	{
		if (isValid)
		{
			AddMatrix(_validBatches, ref _validBatchCount, ref _validMatrixCount, coordinate.x, coordinate.y, cellSize);
		}
		else
		{
			AddMatrix(_invalidBatches, ref _invalidBatchCount, ref _invalidMatrixCount, coordinate.x, coordinate.y, cellSize);
		}
	}

	private static Matrix4x4 CreateCellMatrix(int x, int y, float cellSize)
	{
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = cellSize;
		identity.m11 = 1f;
		identity.m22 = cellSize;
		identity.m03 = ((float)x + 0.5f) * cellSize;
		identity.m13 = 0f;
		identity.m23 = ((float)y + 0.5f) * cellSize;
		return identity;
	}

	private static Matrix4x4 CreateSurfaceCellMatrix(int x, int y, float cellSize, in InstancedMapGridSurface surface, float normalOffset)
	{
		Matrix4x4 matrix = Matrix4x4.identity;
		SetMatrixColumn(ref matrix, 0, surface.AxisX * cellSize);
		SetMatrixColumn(ref matrix, 1, surface.Normal);
		SetMatrixColumn(ref matrix, 2, surface.AxisY * cellSize);
		float3 value = surface.Origin + surface.AxisX * (((float)x + 0.5f) * cellSize) + surface.AxisY * (((float)y + 0.5f) * cellSize) + surface.Normal * normalOffset;
		SetMatrixTranslation(ref matrix, value);
		return matrix;
	}

	private void DrawBatches(CommandBuffer commandBuffer, List<InstancedMapGridMatrixBatch> batches, int batchCount, MaterialPropertyBlock propertyBlock, int passIndex)
	{
		for (int i = 0; i < batchCount; i++)
		{
			InstancedMapGridMatrixBatch instancedMapGridMatrixBatch = batches.get_Item(i);
			commandBuffer.DrawMeshInstanced(_unitQuad, 0, _material, passIndex, instancedMapGridMatrixBatch.Matrices, instancedMapGridMatrixBatch.Count, propertyBlock);
		}
	}

	private void SetWallSurfaceProperties(MaterialPropertyBlock propertyBlock, in InstancedMapGridSurface surface)
	{
		propertyBlock.SetVector(_gridSurfaceOriginId, new Vector4(surface.Origin.x, surface.Origin.y, surface.Origin.z, 0f));
		propertyBlock.SetVector(_gridSurfaceAxisXId, new Vector4(surface.AxisX.x, surface.AxisX.y, surface.AxisX.z, 0f));
		propertyBlock.SetVector(_gridSurfaceAxisYId, new Vector4(surface.AxisY.x, surface.AxisY.y, surface.AxisY.z, 0f));
	}

	private static void ValidateGuideRange(in InstancedMapGridGuideRange range, out int minX, out int minY, out int maxX, out int maxY, out int footprintMaxX, out int footprintMaxY, out int widthCells, out int heightCells)
	{
		if (range.GridSize.x <= 0 || range.GridSize.y <= 0)
		{
			throw new ArgumentOutOfRangeException("range", "Guide GridSize must be greater than zero on both axes.");
		}
		if (range.Left < 0 || range.Right < 0 || range.Down < 0 || range.Up < 0)
		{
			throw new ArgumentOutOfRangeException("range", "Guide extensions must not be negative.");
		}
		checked
		{
			try
			{
				minX = range.Coordinate.x - range.Left;
				minY = range.Coordinate.y - range.Down;
				footprintMaxX = range.Coordinate.x + range.GridSize.x;
				footprintMaxY = range.Coordinate.y + range.GridSize.y;
				maxX = footprintMaxX + range.Right;
				maxY = footprintMaxY + range.Up;
				widthCells = maxX - minX;
				heightCells = maxY - minY;
			}
			catch (OverflowException)
			{
				throw new ArgumentOutOfRangeException("range", "The expanded guide range exceeds Int32 coordinates.");
			}
		}
	}

	private static void SetMatrixColumn(ref Matrix4x4 matrix, int column, float3 value)
	{
		matrix.set_Item(0, column, value.x);
		matrix.set_Item(1, column, value.y);
		matrix.set_Item(2, column, value.z);
		matrix.set_Item(3, column, 0f);
	}

	private static void SetMatrixTranslation(ref Matrix4x4 matrix, float3 value)
	{
		matrix.m03 = value.x;
		matrix.m13 = value.y;
		matrix.m23 = value.z;
		matrix.m33 = 1f;
	}

	private static void ClearBatchCounts(List<InstancedMapGridMatrixBatch> batches)
	{
		for (int i = 0; i < batches.Count; i++)
		{
			batches.get_Item(i).Count = 0;
		}
	}
}
