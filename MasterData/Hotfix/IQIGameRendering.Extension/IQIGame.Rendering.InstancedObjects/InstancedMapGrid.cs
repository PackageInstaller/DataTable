using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

public sealed class InstancedMapGrid : IDisposable
{
	private static readonly InstancedMapGrid _instance = new InstancedMapGrid();

	private static readonly Color DefaultLineColor = new Color(0.5f, 0.5f, 0.5f, 0.55f);

	private static readonly Color DefaultValidColor = new Color(0.1f, 0.8f, 0.2f, 0.32f);

	private static readonly Color DefaultInvalidColor = new Color(0.9f, 0.1f, 0.1f, 0.32f);

	private InstancedMapGridRenderer _renderer;

	private float _cellSize;

	private bool _isEditModeEnabled;

	private bool _isWallEditModeEnabled;

	public static InstancedMapGrid Instance => _instance;

	public bool IsInitialized => _renderer != null;

	public bool IsEditModeEnabled => _isEditModeEnabled;

	public bool IsWallEditModeEnabled => _isWallEditModeEnabled;

	public bool IsAnyEditModeEnabled
	{
		get
		{
			if (!_isEditModeEnabled)
			{
				return _isWallEditModeEnabled;
			}
			return true;
		}
	}

	internal float CellSize => _cellSize;

	internal InstancedMapGridRenderer Renderer => _renderer;

	private InstancedMapGrid()
	{
	}

	public void Initialize(float cellSize)
	{
		Initialize(cellSize, DefaultLineColor, DefaultValidColor, DefaultInvalidColor);
	}

	public void Initialize(float cellSize, Color lineColor, Color validColor, Color invalidColor)
	{
		if (IsInitialized)
		{
			throw new InvalidOperationException("InstancedMapGrid is already initialized.");
		}
		if (float.IsNaN(cellSize) || float.IsInfinity(cellSize) || cellSize <= 0f)
		{
			throw new ArgumentOutOfRangeException("cellSize", "Cell size must be finite and greater than zero.");
		}
		_cellSize = cellSize;
		_renderer = new InstancedMapGridRenderer(lineColor, validColor, invalidColor);
		_isEditModeEnabled = false;
		_isWallEditModeEnabled = false;
	}

	public void SetEditMode(bool enabled)
	{
		InstancedMapGridRenderer instancedMapGridRenderer = RequireRenderer();
		_isEditModeEnabled = enabled;
		instancedMapGridRenderer.SetGroundEditMode(enabled);
		if (!enabled)
		{
			instancedMapGridRenderer.Clear();
			instancedMapGridRenderer.ClearGuideRange();
		}
	}

	public void SetWallEditMode(bool enabled)
	{
		InstancedMapGridRenderer instancedMapGridRenderer = RequireRenderer();
		_isWallEditModeEnabled = enabled;
		instancedMapGridRenderer.SetWallEditMode(enabled);
		if (!enabled)
		{
			instancedMapGridRenderer.ClearWall();
			instancedMapGridRenderer.ClearWallGuideRange();
		}
	}

	public void SetWallFootprintState(NativeArray<int2> coordinates, bool isValid, in InstancedMapGridSurface surface)
	{
		ValidateSurface(in surface);
		RequireRenderer().SetWallFootprintState(coordinates, isValid, _cellSize, in surface);
	}

	internal void SetWallCellState(int2 coordinate, bool isValid, in InstancedMapGridSurface surface)
	{
		ValidateSurface(in surface);
		RequireRenderer().SetWallCellState(coordinate, isValid, _cellSize, in surface);
	}

	public void SetWallGuideRange(in InstancedMapGridGuideRange range, bool isValid, in InstancedMapGridSurface surface)
	{
		ValidateSurface(in surface);
		RequireRenderer().SetWallGuideRange(in range, isValid, _cellSize, in surface);
	}

	public void ClearWallCellStates()
	{
		RequireRenderer().ClearWall();
	}

	public void ClearWallGuideRange()
	{
		RequireRenderer().ClearWallGuideRange();
	}

	public void SetCellStates(NativeArray<InstancedMapGridCell> cells)
	{
		RequireRenderer().SetCellStates(cells, _cellSize);
	}

	public void SetFootprintState(NativeArray<int2> coordinates, bool isValid)
	{
		RequireRenderer().SetFootprintState(coordinates, isValid, _cellSize);
	}

	internal void SetCellStates(InstancedMapGridCell[] cells)
	{
		RequireRenderer().SetCellStates(cells, _cellSize);
	}

	internal void SetFootprintState(int2[] coordinates, bool isValid)
	{
		RequireRenderer().SetFootprintState(coordinates, isValid, _cellSize);
	}

	public void ClearCellStates()
	{
		RequireRenderer().Clear();
	}

	public void SetGuideRange(in InstancedMapGridGuideRange range)
	{
		RequireRenderer().SetGuideRange(in range, _cellSize);
	}

	public void SetGuideRange(in InstancedMapGridGuideRange range, bool isValid)
	{
		RequireRenderer().SetGuideRange(in range, isValid, _cellSize);
	}

	public void ClearGuideRange()
	{
		RequireRenderer().ClearGuideRange();
	}

	public void SetBaseGridVisible(bool visible)
	{
		RequireRenderer().SetBaseGridVisible(visible);
	}

	public void SetBaseGridBounds(Rect? bounds)
	{
		if (bounds.HasValue)
		{
			Rect value = bounds.Value;
			if (value.width <= 0f || value.height <= 0f || !math.all(math.isfinite(new float4(value.xMin, value.yMin, value.xMax, value.yMax))))
			{
				throw new ArgumentOutOfRangeException("bounds", "Grid bounds must be finite and have positive size.");
			}
		}
		RequireRenderer().SetBaseGridBounds(bounds);
	}

	public void Dispose()
	{
		if (_renderer != null)
		{
			_renderer.Dispose();
			_renderer = null;
			_cellSize = 0f;
			_isEditModeEnabled = false;
			_isWallEditModeEnabled = false;
		}
	}

	private static void ValidateSurface(in InstancedMapGridSurface surface)
	{
		if (!math.all(math.isfinite(surface.Origin)) || !math.all(math.isfinite(surface.AxisX)) || !math.all(math.isfinite(surface.AxisY)) || !math.all(math.isfinite(surface.Normal)) || math.abs(math.lengthsq(surface.AxisX) - 1f) > 0.0001f || math.abs(math.lengthsq(surface.AxisY) - 1f) > 0.0001f || math.abs(math.lengthsq(surface.Normal) - 1f) > 0.0001f || math.abs(math.dot(surface.AxisX, surface.AxisY)) > 0.0001f || math.abs(math.dot(surface.AxisX, surface.Normal)) > 0.0001f || math.abs(math.dot(surface.AxisY, surface.Normal)) > 0.0001f || math.abs(math.dot(math.cross(surface.AxisX, surface.AxisY), surface.Normal)) < 0.9999f)
		{
			throw new ArgumentException("Surface origin must be finite and its axes must form an orthonormal basis.", "surface");
		}
	}

	private InstancedMapGridRenderer RequireRenderer()
	{
		if (_renderer == null)
		{
			throw new InvalidOperationException("InstancedMapGrid must be initialized before use.");
		}
		return _renderer;
	}
}
