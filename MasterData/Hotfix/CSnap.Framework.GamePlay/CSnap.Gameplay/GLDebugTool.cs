using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay;

public class GLDebugTool : MonoSingleton<GLDebugTool>
{
	private struct Circle
	{
		public Vector3 startPos;

		public Vector3 endPos;

		public float radius;

		public Color color;

		public float time;
	}

	public Material DebugMaterial;

	private List<Circle> circleList = new List<Circle>();

	public void GLDrawCircle(Vector3 startPos, Vector3 endPos, float radius, Color color, float duration, bool depthTest = true)
	{
		Circle item = new Circle
		{
			startPos = startPos,
			endPos = endPos,
			radius = radius,
			color = color,
			time = Time.unscaledTime + duration
		};
		circleList.Add(item);
	}

	private void DrawCircle(Circle circle)
	{
		if (null == DebugMaterial)
		{
			return;
		}
		DebugMaterial.SetPass(0);
		GL.wireframe = true;
		GL.Color(circle.color);
		GL.PushMatrix();
		GL.Begin(1);
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, circle.endPos - circle.startPos);
		_ = Vector3.zero;
		Vector3 v = Vector3.zero;
		for (float num = 0f; num < 360f; num += 10f)
		{
			Vector3 vector = quaternion * Quaternion.AngleAxis(num, Vector3.down) * Vector3.right * circle.radius;
			if (num == 0f)
			{
				v = circle.endPos + vector;
				continue;
			}
			Vector3 vector2 = circle.endPos + vector;
			GL.Vertex(v);
			GL.Vertex(vector2);
			v = vector2;
		}
		GL.End();
		GL.PopMatrix();
		GL.wireframe = false;
	}

	private void DrawCircleList()
	{
		for (int i = 0; i < circleList.Count; i++)
		{
			if (circleList.get_Item(i).time < Time.unscaledTime)
			{
				circleList.Remove(circleList.get_Item(i));
				i--;
			}
			else
			{
				DrawCircle(circleList.get_Item(i));
			}
		}
	}

	private void OnRenderObject()
	{
		DrawCircleList();
	}

	protected override void Dispose()
	{
	}
}
