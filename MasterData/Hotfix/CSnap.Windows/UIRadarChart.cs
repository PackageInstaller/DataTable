using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XCharts;

public class UIRadarChart : Image
{
	[Serializable]
	public class RaderData
	{
		public float[] arySegment;

		public float valueMax = 100f;

		public float value;

		public float valueUp;
	}

	public struct LineData(Vector3 p1, Vector3 p2)
	{
		public Vector3 p1 = p1;

		public Vector3 p2 = p2;
	}

	public struct TriangleData(Vector3 p1, Vector3 p2, Vector3 p3)
	{
		public Vector3 p1 = p1;

		public Vector3 p2 = p2;

		public Vector3 p3 = p3;
	}

	[Header("数据")]
	public RaderData[] aryData;

	[Header("分段线颜色")]
	public Color lineColor = Color.white;

	[Header("分段描边颜色")]
	public Color valueOutLineColor = Color.white;

	[Header("填充数据颜色")]
	public Color centerTriangleColor = Color.white;

	[Header("对比数据颜色")]
	public Color centerUpTriangleColor = Color.white;

	[Header("分段填充颜色")]
	public Color[] arySegmentColor;

	[Header("圆点颜色")]
	public Color circlePointColor = Color.black;

	[Header("圆点半径")]
	public float circleRadius = 4f;

	public float triangularEdgeSize = 100f;

	public float segementThickness = 1f;

	private List<LineData> listValueOutLine = new List<LineData>();

	private List<LineData> listLine = new List<LineData>();

	private List<TriangleData> listTriangle = new List<TriangleData>();

	private List<TriangleData> listTriangleUp = new List<TriangleData>();

	private List<Vector3> listCirclePoint = new List<Vector3>();

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		DrawBackground(vh);
	}

	private void DrawBackground(VertexHelper vh)
	{
		if (aryData == null)
		{
			return;
		}
		float num = ((aryData.Length == 0) ? 60f : (360f / (float)aryData.Length));
		float num2 = Mathf.Sin(num * (MathF.PI / 180f)) * triangularEdgeSize * 0.5f;
		Vector3 vector = new Vector3(0f, 0f);
		Vector3 vector2 = new Vector3(0f, num2);
		float y = Mathf.Cos(num * 0.5f * (MathF.PI / 180f)) * num2;
		Vector3 vector3 = Quaternion.Euler(0f, 0f, num * 0.5f) * new Vector3(0f, y);
		listLine.Clear();
		listValueOutLine.Clear();
		listTriangle.Clear();
		listTriangleUp.Clear();
		listCirclePoint.Clear();
		int i = 0;
		for (int num3 = aryData.Length; i < num3; i++)
		{
			int num4 = ((i + 1 < num3) ? (i + 1) : 0);
			RaderData raderData = aryData[i];
			RaderData raderData2 = aryData[num4];
			Vector3 vector4 = Quaternion.Euler(0f, 0f, num * (float)i) * vector2;
			Vector3 vector5 = Quaternion.Euler(0f, 0f, num) * vector4;
			Vector3 vector6 = vector4 * (raderData.value / ((raderData.valueMax == 0f) ? raderData.value : raderData.valueMax));
			Vector3 vector7 = vector5 * (raderData2.value / ((raderData2.valueMax == 0f) ? raderData2.value : raderData2.valueMax));
			Vector3 intersection = ChartHelper.GetIntersection(vector6, vector7, vector, vector3 * 1.1f);
			TriangleData item = new TriangleData(vector, vector6, intersection);
			TriangleData item2 = new TriangleData(vector, intersection, vector7);
			listTriangle.Add(item);
			listTriangle.Add(item2);
			listValueOutLine.Add(new LineData(vector6, vector7));
			vector3 = Quaternion.Euler(0f, 0f, num) * vector3;
		}
		foreach (LineData item3 in listLine)
		{
			ChartDrawer.DrawLine(vh, item3.p1, item3.p2, segementThickness, lineColor);
		}
		foreach (LineData item4 in listValueOutLine)
		{
			ChartDrawer.DrawLine(vh, item4.p1, item4.p2, segementThickness, valueOutLineColor);
		}
		foreach (TriangleData item5 in listTriangle)
		{
			ChartDrawer.DrawTriangle(vh, item5.p1, item5.p2, item5.p3, centerTriangleColor);
		}
		foreach (TriangleData item6 in listTriangleUp)
		{
			ChartDrawer.DrawTriangle(vh, item6.p1, item6.p2, item6.p3, centerUpTriangleColor);
		}
		foreach (Vector3 item7 in listCirclePoint)
		{
			ChartDrawer.DrawCricle(vh, item7, circleRadius, circlePointColor);
		}
	}
}
