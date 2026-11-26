using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

[ExecuteAlways]
public class LArcImage : Image
{
	[Serializable]
	public class Line
	{
		public RectTransform start;

		public RectTransform end;

		public RectTransform center;
	}

	private class RuntimeLine
	{
		public Vector3 start;

		public Vector3 end;

		public Vector3 center;

		public bool isStraight;
	}

	[SerializeField]
	private List<Line> lines = new List<Line>();

	private readonly List<RuntimeLine> runtimeLines = new List<RuntimeLine>();

	private bool useRuntime;

	[Header("Line Settings")]
	[Min(0.01f)]
	public float width = 10f;

	[Min(1f)]
	public int arcSmoothness = 40;

	[Header("Animation")]
	[Range(0f, 1f)]
	public float progress = 1f;

	private Vector4 outerUV;

	private Vector4 innerUV;

	private float leftWidth;

	private float rightWidth;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (sprite == null)
		{
			return;
		}
		int smoothness = Mathf.Max(1, arcSmoothness);
		float lineWidth = Mathf.Max(0.01f, width);
		float lineProgress = Mathf.Clamp01(progress);
		CacheSpriteInfo();
		if (Application.isPlaying && useRuntime)
		{
			for (int i = 0; i < runtimeLines.Count; i++)
			{
				RuntimeLine runtimeLine = runtimeLines.get_Item(i);
				Vector2 vector = transform.InverseTransformPoint(runtimeLine.start);
				Vector2 vector2 = transform.InverseTransformPoint(runtimeLine.end);
				if (runtimeLine.isStraight)
				{
					DrawStraight(vh, vector, vector2, lineWidth, lineProgress);
					continue;
				}
				Vector2 c = transform.InverseTransformPoint(runtimeLine.center);
				DrawArc(vh, vector, vector2, c, lineWidth, lineProgress, smoothness);
			}
			return;
		}
		for (int j = 0; j < lines.Count; j++)
		{
			Line line = lines.get_Item(j);
			if (line != null && !(line.start == null) && !(line.end == null))
			{
				Vector2 vector3 = transform.InverseTransformPoint(line.start.position);
				Vector2 vector4 = transform.InverseTransformPoint(line.end.position);
				if (line.center == null)
				{
					DrawStraight(vh, vector3, vector4, lineWidth, lineProgress);
					continue;
				}
				Vector2 c2 = transform.InverseTransformPoint(line.center.position);
				DrawArc(vh, vector3, vector4, c2, lineWidth, lineProgress, smoothness);
			}
		}
	}

	private void CacheSpriteInfo()
	{
		outerUV = DataUtility.GetOuterUV(sprite);
		innerUV = DataUtility.GetInnerUV(sprite);
		Vector4 border = sprite.border;
		float num = sprite.pixelsPerUnit;
		if (num <= 0f)
		{
			num = 100f;
		}
		leftWidth = border.x / num;
		rightWidth = border.z / num;
	}

	public void ClearRuntimeLines()
	{
		runtimeLines.Clear();
		useRuntime = true;
	}

	public void AddLine(Vector3 start, Vector3 end)
	{
		runtimeLines.Add(new RuntimeLine
		{
			start = start,
			end = end,
			isStraight = true
		});
	}

	public void AddLine(Vector3 start, Vector3 end, Vector3 center)
	{
		runtimeLines.Add(new RuntimeLine
		{
			start = start,
			end = end,
			center = center,
			isStraight = false
		});
	}

	public void BuildLines()
	{
		useRuntime = true;
		SetVerticesDirty();
	}

	private void DrawStraight(VertexHelper vh, Vector2 start, Vector2 end, float lineWidth, float lineProgress)
	{
		Vector2 vector = Vector2.Lerp(start, end, lineProgress);
		Vector2 vector2 = vector - start;
		if (!(vector2.sqrMagnitude <= 1E-06f))
		{
			Vector2 normalized = vector2.normalized;
			Vector2 vector3 = new Vector2(0f - normalized.y, normalized.x) * lineWidth * 0.5f;
			Vector2 a = start - vector3;
			Vector2 b = start + vector3;
			Vector2 c = vector + vector3;
			Vector2 d = vector - vector3;
			AddSimpleQuad(vh, a, b, c, d);
		}
	}

	private void AddSimpleQuad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
	{
		int currentVertCount = vh.currentVertCount;
		vh.AddVert(a, color, new Vector2(outerUV.x, outerUV.y));
		vh.AddVert(b, color, new Vector2(outerUV.x, outerUV.w));
		vh.AddVert(c, color, new Vector2(outerUV.z, outerUV.w));
		vh.AddVert(d, color, new Vector2(outerUV.z, outerUV.y));
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		vh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	private void DrawArc(VertexHelper vh, Vector2 s, Vector2 e, Vector2 c, float lineWidth, float lineProgress, int smoothness)
	{
		float num = Vector2.Distance(c, s);
		if (num <= 0.0001f)
		{
			return;
		}
		float num2 = Mathf.Atan2((s - c).y, (s - c).x);
		float num3 = Mathf.Atan2((e - c).y, (e - c).x);
		float num4 = Mathf.DeltaAngle(num2 * 57.29578f, num3 * 57.29578f) * (MathF.PI / 180f);
		if (Mathf.Abs(num4) <= 0.0001f)
		{
			return;
		}
		float num5 = num4 * lineProgress;
		if (Mathf.Abs(num5) <= 0.0001f)
		{
			return;
		}
		float num6 = num5 / (float)smoothness;
		float num7 = num - lineWidth * 0.5f;
		float num8 = num + lineWidth * 0.5f;
		if (num7 < 0f)
		{
			num7 = 0f;
		}
		float num9 = Mathf.Abs(num5) * num;
		if (!(num9 <= 0.0001f))
		{
			float num10 = leftWidth / num9;
			float num11 = rightWidth / num9;
			if (num9 < leftWidth + rightWidth && leftWidth + rightWidth > 0.0001f)
			{
				float num12 = num9 / (leftWidth + rightWidth);
				num10 *= num12;
				num11 *= num12;
			}
			num10 = Mathf.Clamp01(num10);
			num11 = Mathf.Clamp01(num11);
			float middleRatio = Mathf.Max(0.0001f, 1f - num10 - num11);
			for (int i = 0; i < smoothness; i++)
			{
				float f = num2 + num6 * (float)i;
				float f2 = num2 + num6 * (float)(i + 1);
				Vector2 a = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num7 + c;
				Vector2 b = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num8 + c;
				Vector2 c2 = new Vector2(Mathf.Cos(f2), Mathf.Sin(f2)) * num8 + c;
				Vector2 d = new Vector2(Mathf.Cos(f2), Mathf.Sin(f2)) * num7 + c;
				float ratio = (float)i / (float)smoothness;
				GetUV(ratio, num10, num11, middleRatio, smoothness, out var u, out var u2);
				AddQuad(vh, a, b, c2, d, u, u2);
			}
		}
	}

	private void GetUV(float ratio, float leftRatio, float rightRatio, float middleRatio, int smoothness, out float u0, out float u1)
	{
		float num = 1f / (float)smoothness;
		if (leftRatio > 0.0001f && ratio < leftRatio)
		{
			float t = Mathf.Clamp01(ratio / leftRatio);
			float t2 = Mathf.Clamp01((ratio + num) / leftRatio);
			u0 = Mathf.Lerp(outerUV.x, innerUV.x, t);
			u1 = Mathf.Lerp(outerUV.x, innerUV.x, t2);
		}
		else if (rightRatio > 0.0001f && ratio > 1f - rightRatio)
		{
			float num2 = 1f - rightRatio;
			float t3 = Mathf.Clamp01((ratio - num2) / rightRatio);
			float t4 = Mathf.Clamp01((ratio + num - num2) / rightRatio);
			u0 = Mathf.Lerp(innerUV.z, outerUV.z, t3);
			u1 = Mathf.Lerp(innerUV.z, outerUV.z, t4);
		}
		else
		{
			float t5 = Mathf.Clamp01((ratio - leftRatio) / middleRatio);
			float t6 = Mathf.Clamp01((ratio + num - leftRatio) / middleRatio);
			u0 = Mathf.Lerp(innerUV.x, innerUV.z, t5);
			u1 = Mathf.Lerp(innerUV.x, innerUV.z, t6);
		}
	}

	private void AddQuad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float u0, float u1)
	{
		int currentVertCount = vh.currentVertCount;
		float y = outerUV.y;
		float w = outerUV.w;
		vh.AddVert(a, color, new Vector2(u0, y));
		vh.AddVert(b, color, new Vector2(u0, w));
		vh.AddVert(c, color, new Vector2(u1, w));
		vh.AddVert(d, color, new Vector2(u1, y));
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		vh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	public void SetProgress(float value)
	{
		progress = Mathf.Clamp01(value);
		SetVerticesDirty();
	}
}
