using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

[Serializable]
public class LineChartData
{
	public float maxDamage = 500f;

	[Header("LineChart Axis Setting")]
	public bool IsDrawAxis = true;

	public float AxisWidth = 2f;

	public Color AxisColor = Color.white;

	public bool ShowArrow;

	[Header("LineChart Mesh Setting")]
	public bool IsDrawMeshX = true;

	public bool IsDrawMeshY = true;

	public float MeshWidth = 2f;

	public Color MeshColor = Color.gray;

	[Range(5f, 1000f)]
	public float MeshCellXSize = 25f;

	[Range(5f, 1000f)]
	public float MeshCellYSize = 25f;

	public bool IsImaginaryLine;

	[Header("LineChart Unit Setting")]
	public Color LineColors = Color.cyan;

	public bool IsShowUnit;

	public float XUnit = 1f;

	public float YUnit = 10f;

	public Text XUnitTemplate;

	public Text YUnitTemplate;

	[HideInInspector]
	public Dictionary<int, VertexStream> Lines = new Dictionary<int, VertexStream>();

	[HideInInspector]
	public Vector2 MeshCellSize => new Vector2(MeshCellXSize, MeshCellYSize);

	public void AddLine(IList<Vector2> vertexs)
	{
		Color lineColors = LineColors;
		Lines.Add(Lines.Count, new VertexStream(vertexs, lineColors));
	}

	public IList<Vector2> GetLine(int id)
	{
		return Lines.get_Item(id).vertexs;
	}

	public void ReplaceLines(int[] ids, IList<Vector2>[] vertexs)
	{
		for (int i = 0; i < ids.Length; i++)
		{
			Lines.set_Item(ids[i], new VertexStream(vertexs[i], LineColors));
		}
	}

	public void RemoveLine(int[] ids)
	{
		foreach (int key in ids)
		{
			Lines.Remove(key);
		}
	}

	public void ClearLines()
	{
		Lines.Clear();
	}
}
