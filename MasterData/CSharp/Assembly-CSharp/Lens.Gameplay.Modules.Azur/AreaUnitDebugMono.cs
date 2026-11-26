using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AreaUnitDebugMono : MonoBehaviour
{
	private uint uid;

	[SerializeField]
	private List<string> inUnits;

	public bool showBorder = true;

	public float vertexHandleSize = 0.5f;

	private List<Vector3> points;

	private float height;

	private int showType;

	private static Material s_GizmoFillMaterial;

	public void SetUid(uint useUid)
	{
		uid = useUid;
		if (AzurWorld.areaManager.TryGetAreaCheckInfo(uid, out var info))
		{
			inUnits = new List<string>();
			ShowShape(info);
		}
	}

	private void Update()
	{
		if (inUnits == null || !AzurWorld.areaManager.TryGetAreaCheckInfo(uid, out var info))
		{
			return;
		}
		List<IAreaUint> inAreaUnits = info.inAreaUnits;
		inUnits.Clear();
		foreach (IAreaUint item in inAreaUnits)
		{
			if (item != null)
			{
				inUnits.Add(item.GetDebugMonoShowName());
			}
		}
		transform.position = info.areaCheck.GetAreaCenterPos();
	}

	private void ShowShape(AreaCheckInfo areaCheck)
	{
		if (!(areaCheck.areaCheck is AreaCheckWorldAreaUnitCfg areaCheckWorldAreaUnitCfg))
		{
			return;
		}
		TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(areaCheckWorldAreaUnitCfg.worldAreaUnitCfgId);
		if (data == null)
		{
			WorldAreaUnitTypeDefine worldAreaUnitTypeDefine = (WorldAreaUnitTypeDefine)(showType = (int)areaCheckWorldAreaUnitCfg.areaType);
			height = areaCheckWorldAreaUnitCfg.height;
			if (areaCheckWorldAreaUnitCfg.vecList != null && areaCheckWorldAreaUnitCfg.vecList.Count != 0)
			{
				switch (worldAreaUnitTypeDefine)
				{
				case WorldAreaUnitTypeDefine.Rect:
				{
					float num = areaCheckWorldAreaUnitCfg.vecList.get_Item(0).x / 2f;
					float num2 = areaCheckWorldAreaUnitCfg.vecList.get_Item(0).z / 2f;
					points = new List<Vector3>
					{
						new Vector3(0f - num, 0f, num2),
						new Vector3(num, 0f, num2),
						new Vector3(num, 0f, 0f - num2),
						new Vector3(0f - num, 0f, 0f - num2)
					};
					break;
				}
				case WorldAreaUnitTypeDefine.Circle:
				case WorldAreaUnitTypeDefine.Cylinder:
					points = new List<Vector3>
					{
						new Vector3(areaCheckWorldAreaUnitCfg.vecList.get_Item(0).x, 0f, 0f)
					};
					break;
				}
			}
		}
		else
		{
			points = data.VerticesListVec();
			height = data.GetHeight();
			showType = data.GetAreaType();
			if (showType == 0)
			{
				float num3 = points.get_Item(0).x / 2f;
				float num4 = points.get_Item(0).z / 2f;
				points = new List<Vector3>();
				points.Add(new Vector3(0f - num3, 0f, num4));
				points.Add(new Vector3(num3, 0f, num4));
				points.Add(new Vector3(num3, 0f, 0f - num4));
				points.Add(new Vector3(0f - num3, 0f, 0f - num4));
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!showBorder || points == null || points.Count < 1)
		{
			return;
		}
		Gizmos.color = Color.red;
		switch ((WorldAreaUnitTypeDefine)showType)
		{
		case WorldAreaUnitTypeDefine.Rect:
		case WorldAreaUnitTypeDefine.Polygon_SameHeight:
		{
			DrawShapeFill();
			Gizmos.color = Color.red;
			Vector3 vector = transform.TransformPoint(points.get_Item(0));
			Vector3 vector2 = Vector3.zero;
			for (int i = 1; i < points.Count; i++)
			{
				vector2 = transform.TransformPoint(points.get_Item(i));
				Gizmos.DrawLine(vector, vector2);
				vector = vector2;
			}
			Gizmos.DrawLine(vector2, transform.TransformPoint(points.get_Item(0)));
			if (height > 0f)
			{
				Vector3 vector3 = new Vector3(0f, height, 0f);
				vector = transform.TransformPoint(points.get_Item(0));
				vector += vector3;
				for (int j = 1; j < points.Count; j++)
				{
					vector2 = transform.TransformPoint(points.get_Item(j));
					Gizmos.DrawLine(vector2, vector2 + vector3);
					vector2 += vector3;
					Gizmos.DrawLine(vector, vector2);
					vector = vector2;
				}
				Vector3 vector4 = transform.TransformPoint(points.get_Item(0));
				Gizmos.DrawLine(vector4, vector4 + vector3);
				vector4 += vector3;
				Gizmos.DrawLine(vector2, vector4);
			}
			break;
		}
		case WorldAreaUnitTypeDefine.Circle:
		{
			Color red = Color.red;
			red.a = 0.5f;
			Gizmos.color = red;
			Gizmos.DrawSphere(transform.position, points.get_Item(0).x);
			break;
		}
		case WorldAreaUnitTypeDefine.Cylinder:
			DrawCylinderWire(transform.position, points.get_Item(0).x, height);
			break;
		}
	}

	private void DrawCylinderWire(Vector3 center, float radius, float h)
	{
		if (radius <= 0f)
		{
			return;
		}
		float num = 11.25f;
		DrawCircleWireWorld(center, radius, 0f, 32, num);
		if (h > 0f)
		{
			DrawCircleWireWorld(center, radius, h, 32, num);
			for (int i = 0; i <= 32; i++)
			{
				float f = (float)i * num * (MathF.PI / 180f);
				float x = Mathf.Cos(f) * radius;
				float z = Mathf.Sin(f) * radius;
				Gizmos.DrawLine(center + new Vector3(x, 0f, z), center + new Vector3(x, h, z));
			}
		}
	}

	private void DrawCircleWireWorld(Vector3 center, float radius, float yOff, int segments, float step)
	{
		Vector3 vector = Vector3.zero;
		for (int i = 0; i <= segments; i++)
		{
			float f = (float)i * step * (MathF.PI / 180f);
			Vector3 vector2 = center + new Vector3(Mathf.Cos(f) * radius, yOff, Mathf.Sin(f) * radius);
			if (i > 0)
			{
				Gizmos.DrawLine(vector, vector2);
			}
			vector = vector2;
		}
	}

	private void DrawShapeFill()
	{
		if (points == null || points.Count < 1)
		{
			return;
		}
		Color color = new Color(1f, 0f, 0f, 0.5f);
		if (showType == 0)
		{
			Vector3 vector = points.get_Item(0);
			Vector3 vector2 = points.get_Item(2);
			float num = Mathf.Abs(vector2.x - vector.x);
			float num2 = Mathf.Abs(vector.z - vector2.z);
			Matrix4x4 matrix = Gizmos.matrix;
			Gizmos.matrix = transform.localToWorldMatrix;
			Gizmos.color = color;
			Gizmos.DrawCube(Vector3.zero, new Vector3(num, 0.001f, num2));
			if (height > 0f)
			{
				Gizmos.DrawCube(new Vector3(0f, height, 0f), new Vector3(num, 0.001f, num2));
				Gizmos.DrawCube(new Vector3(0f, height / 2f, (0f - num2) / 2f), new Vector3(num, height, 0.001f));
				Gizmos.DrawCube(new Vector3(0f, height / 2f, num2 / 2f), new Vector3(num, height, 0.001f));
				Gizmos.DrawCube(new Vector3((0f - num) / 2f, height / 2f, 0f), new Vector3(0.001f, height, num2));
				Gizmos.DrawCube(new Vector3(num / 2f, height / 2f, 0f), new Vector3(0.001f, height, num2));
			}
			Gizmos.matrix = matrix;
		}
		else if (showType == 1 && points.Count >= 3)
		{
			DrawPolygonFill(points, 0f, color);
			if (height > 0f)
			{
				DrawPolygonFill(points, height, color);
				DrawPolygonSideFill(points, height, color);
			}
		}
	}

	private static Material GetGizmoFillMaterial()
	{
		if (s_GizmoFillMaterial == null)
		{
			Shader shader = Shader.Find("Hidden/Internal-Colored");
			if (shader != null)
			{
				s_GizmoFillMaterial = new Material(shader);
				s_GizmoFillMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
		}
		return s_GizmoFillMaterial;
	}

	private void DrawPolygonFill(List<Vector3> localPoints, float yOffset, Color fillColor)
	{
		if (localPoints == null || localPoints.Count < 3)
		{
			return;
		}
		Material gizmoFillMaterial = GetGizmoFillMaterial();
		if (!(gizmoFillMaterial == null))
		{
			gizmoFillMaterial.SetPass(0);
			GL.PushMatrix();
			GL.MultMatrix(transform.localToWorldMatrix);
			GL.Begin(4);
			GL.Color(fillColor);
			Vector3 vector = new Vector3(0f, yOffset, 0f);
			for (int i = 1; i < localPoints.Count - 1; i++)
			{
				GL.Vertex(localPoints.get_Item(0) + vector);
				GL.Vertex(localPoints.get_Item(i) + vector);
				GL.Vertex(localPoints.get_Item(i + 1) + vector);
			}
			GL.End();
			GL.PopMatrix();
		}
	}

	private void DrawPolygonSideFill(List<Vector3> localPoints, float sideHeight, Color fillColor)
	{
		if (localPoints == null || localPoints.Count < 2)
		{
			return;
		}
		Material gizmoFillMaterial = GetGizmoFillMaterial();
		if (!(gizmoFillMaterial == null))
		{
			gizmoFillMaterial.SetPass(0);
			GL.PushMatrix();
			GL.MultMatrix(transform.localToWorldMatrix);
			GL.Begin(4);
			GL.Color(fillColor);
			int count = localPoints.Count;
			for (int i = 0; i < count; i++)
			{
				Vector3 vector = localPoints.get_Item(i);
				Vector3 vector2 = localPoints.get_Item((i + 1) % count);
				GL.Vertex(new Vector3(vector.x, 0f, vector.z));
				GL.Vertex(new Vector3(vector2.x, 0f, vector2.z));
				GL.Vertex(new Vector3(vector2.x, sideHeight, vector2.z));
				GL.Vertex(new Vector3(vector.x, 0f, vector.z));
				GL.Vertex(new Vector3(vector2.x, sideHeight, vector2.z));
				GL.Vertex(new Vector3(vector.x, sideHeight, vector.z));
			}
			GL.End();
			GL.PopMatrix();
		}
	}
}
