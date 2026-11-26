using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Lens;

[AddComponentMenu("UI/LRoundedImage", 12)]
public class LRoundedImage : LImage
{
	private readonly struct GradientCtx(bool enabled, Vector2 dirUnit, float minProj, float maxProj, LEasingType easingType, AnimationCurve customCurve, float startAlpha, float endAlpha, float startOffset, Vector2 rectCenter)
	{
		public readonly bool enabled = enabled;

		public readonly Vector2 dirUnit = dirUnit;

		public readonly float minProj = minProj;

		public readonly float maxProj = maxProj;

		public readonly LEasingType easingType = easingType;

		public readonly AnimationCurve customCurve = customCurve;

		public readonly float startAlpha = startAlpha;

		public readonly float endAlpha = endAlpha;

		public readonly float startOffset = startOffset;

		public readonly Vector2 rectCenter = rectCenter;
	}

	[SerializeField]
	[Tooltip("圆角半径")]
	private float m_cornerRadius = 20f;

	[SerializeField]
	[Range(3f, 32f)]
	[Tooltip("圆角分段数")]
	private int m_cornerSegments = 8;

	[SerializeField]
	[Range(0f, 5f)]
	[Tooltip("圆角边缘羽化半径")]
	private float m_cornerFeather = 1f;

	[Header("渐变")]
	[SerializeField]
	[Tooltip("渐变总开关。关闭时所有顶点走原 color 路径，零成本")]
	private bool m_gradientEnabled;

	[SerializeField]
	[Tooltip("4 方向快速预设。angle != 0 时本字段被忽略")]
	private LGradientDirection m_gradientDirection = LGradientDirection.BottomToTop;

	[SerializeField]
	[Range(0f, 360f)]
	[Tooltip("任意渐变角度（度）。非 0 时优先于 direction")]
	private float m_gradientAngle;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("起点 alpha 乘子")]
	private float m_gradientStartAlpha = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("终点 alpha 乘子")]
	private float m_gradientEndAlpha = 0.3f;

	[SerializeField]
	[Range(0f, 0.99f)]
	[Tooltip("渐变起始偏移（百分比）。0=从边缘开始渐变，0.5=从中间开始渐变，偏移之前区域为纯色")]
	private float m_gradientStartOffset;

	[SerializeField]
	[Tooltip("缓动曲线类型。控制渐变过渡的非线性效果")]
	private LEasingType m_easingType;

	[SerializeField]
	[Tooltip("自定义缓动曲线。仅当 easingType=Custom 时生效，横轴[0,1]纵轴[0,1]")]
	private AnimationCurve m_customCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	[SerializeField]
	[Tooltip("四角统一圆角")]
	private bool m_uniformCorners = true;

	[SerializeField]
	[Tooltip("左上角圆角半径")]
	private float m_cornerRadiusTL = 20f;

	[SerializeField]
	[Tooltip("右上角圆角半径")]
	private float m_cornerRadiusTR = 20f;

	[SerializeField]
	[Tooltip("右下角圆角半径")]
	private float m_cornerRadiusBR = 20f;

	[SerializeField]
	[Tooltip("左下角圆角半径")]
	private float m_cornerRadiusBL = 20f;

	public float cornerRadius
	{
		get
		{
			return m_cornerRadius;
		}
		set
		{
			m_cornerRadius = Mathf.Max(0f, value);
			SetVerticesDirty();
		}
	}

	public int cornerSegments
	{
		get
		{
			return m_cornerSegments;
		}
		set
		{
			m_cornerSegments = Mathf.Clamp(value, 3, 32);
			SetVerticesDirty();
		}
	}

	public float cornerFeather
	{
		get
		{
			return m_cornerFeather;
		}
		set
		{
			m_cornerFeather = Mathf.Clamp(value, 0f, 5f);
			SetVerticesDirty();
		}
	}

	public bool uniformCorners
	{
		get
		{
			return m_uniformCorners;
		}
		set
		{
			if (m_uniformCorners != value)
			{
				m_uniformCorners = value;
				SetVerticesDirty();
			}
		}
	}

	public float cornerRadiusTL
	{
		get
		{
			if (!m_uniformCorners)
			{
				return m_cornerRadiusTL;
			}
			return m_cornerRadius;
		}
		set
		{
			value = Mathf.Max(0f, value);
			if (m_cornerRadiusTL != value)
			{
				m_cornerRadiusTL = value;
				SetVerticesDirty();
			}
		}
	}

	public float cornerRadiusTR
	{
		get
		{
			if (!m_uniformCorners)
			{
				return m_cornerRadiusTR;
			}
			return m_cornerRadius;
		}
		set
		{
			value = Mathf.Max(0f, value);
			if (m_cornerRadiusTR != value)
			{
				m_cornerRadiusTR = value;
				SetVerticesDirty();
			}
		}
	}

	public float cornerRadiusBR
	{
		get
		{
			if (!m_uniformCorners)
			{
				return m_cornerRadiusBR;
			}
			return m_cornerRadius;
		}
		set
		{
			value = Mathf.Max(0f, value);
			if (m_cornerRadiusBR != value)
			{
				m_cornerRadiusBR = value;
				SetVerticesDirty();
			}
		}
	}

	public float cornerRadiusBL
	{
		get
		{
			if (!m_uniformCorners)
			{
				return m_cornerRadiusBL;
			}
			return m_cornerRadius;
		}
		set
		{
			value = Mathf.Max(0f, value);
			if (m_cornerRadiusBL != value)
			{
				m_cornerRadiusBL = value;
				SetVerticesDirty();
			}
		}
	}

	public bool gradientEnabled
	{
		get
		{
			return m_gradientEnabled;
		}
		set
		{
			if (m_gradientEnabled != value)
			{
				m_gradientEnabled = value;
				SetVerticesDirty();
			}
		}
	}

	public LGradientDirection gradientDirection
	{
		get
		{
			return m_gradientDirection;
		}
		set
		{
			if (m_gradientDirection != value)
			{
				m_gradientDirection = value;
				SetVerticesDirty();
			}
		}
	}

	public float gradientAngle
	{
		get
		{
			return m_gradientAngle;
		}
		set
		{
			if (value > 360f)
			{
				value = 360f;
			}
			if (value < 0f)
			{
				value = 0f;
			}
			if (!Mathf.Approximately(m_gradientAngle, value))
			{
				m_gradientAngle = value;
				SetVerticesDirty();
			}
		}
	}

	public float gradientStartAlpha
	{
		get
		{
			return m_gradientStartAlpha;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (!Mathf.Approximately(m_gradientStartAlpha, value))
			{
				m_gradientStartAlpha = value;
				SetVerticesDirty();
			}
		}
	}

	public float gradientEndAlpha
	{
		get
		{
			return m_gradientEndAlpha;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (!Mathf.Approximately(m_gradientEndAlpha, value))
			{
				m_gradientEndAlpha = value;
				SetVerticesDirty();
			}
		}
	}

	public float gradientStartOffset
	{
		get
		{
			return m_gradientStartOffset;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 0.99f);
			if (!Mathf.Approximately(m_gradientStartOffset, value))
			{
				m_gradientStartOffset = value;
				SetVerticesDirty();
			}
		}
	}

	public LEasingType easingType
	{
		get
		{
			return m_easingType;
		}
		set
		{
			if (m_easingType != value)
			{
				m_easingType = value;
				SetVerticesDirty();
			}
		}
	}

	public AnimationCurve customCurve
	{
		get
		{
			return m_customCurve;
		}
		set
		{
			m_customCurve = value ?? new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
			SetVerticesDirty();
		}
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (CullNoneSprite() || !LImage.spriteIsReady(overrideSprite))
		{
			toFill.Clear();
		}
		else if (type != Type.Simple)
		{
			base.OnPopulateMesh(toFill);
		}
		else
		{
			GenerateRoundedCornerMesh(toFill);
		}
	}

	private void GenerateRoundedCornerMesh(VertexHelper vh)
	{
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		float width = pixelAdjustedRect.width;
		float height = pixelAdjustedRect.height;
		if (width <= 0f || height <= 0f)
		{
			vh.Clear();
			return;
		}
		float a = width * 0.5f;
		float b = height * 0.5f;
		float value = (m_uniformCorners ? m_cornerRadius : m_cornerRadiusTL);
		float value2 = (m_uniformCorners ? m_cornerRadius : m_cornerRadiusTR);
		float value3 = (m_uniformCorners ? m_cornerRadius : m_cornerRadiusBR);
		float value4 = (m_uniformCorners ? m_cornerRadius : m_cornerRadiusBL);
		value = Mathf.Clamp(value, 0f, Mathf.Min(a, b));
		value2 = Mathf.Clamp(value2, 0f, Mathf.Min(a, b));
		value3 = Mathf.Clamp(value3, 0f, Mathf.Min(a, b));
		value4 = Mathf.Clamp(value4, 0f, Mathf.Min(a, b));
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		float num4 = 1f;
		if (value + value4 > height)
		{
			float b2 = height / (value + value4);
			num = Mathf.Min(num, b2);
			num4 = Mathf.Min(num4, b2);
		}
		if (value2 + value3 > height)
		{
			float b3 = height / (value2 + value3);
			num2 = Mathf.Min(num2, b3);
			num3 = Mathf.Min(num3, b3);
		}
		if (value4 + value3 > width)
		{
			float b4 = width / (value4 + value3);
			num4 = Mathf.Min(num4, b4);
			num3 = Mathf.Min(num3, b4);
		}
		if (value + value2 > width)
		{
			float b5 = width / (value + value2);
			num = Mathf.Min(num, b5);
			num2 = Mathf.Min(num2, b5);
		}
		value *= num;
		value2 *= num2;
		value3 *= num3;
		value4 *= num4;
		float xMin = pixelAdjustedRect.xMin;
		float xMax = pixelAdjustedRect.xMax;
		float yMin = pixelAdjustedRect.yMin;
		float yMax = pixelAdjustedRect.yMax;
		Vector4 vector = ((overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : new Vector4(0f, 0f, 1f, 1f));
		float num5 = (vector.z - vector.x) / width;
		float num6 = (vector.w - vector.y) / height;
		float uvCenterX = (vector.x + vector.z) * 0.5f - pixelAdjustedRect.center.x * num5;
		float uvCenterY = (vector.y + vector.w) * 0.5f - pixelAdjustedRect.center.y * num6;
		vh.Clear();
		int segments = m_cornerSegments;
		float num7 = m_cornerFeather;
		GradientCtx gradientCtx = BuildGradientCtx(pixelAdjustedRect);
		float num8 = xMin + Mathf.Max(value, value4);
		float num9 = xMax - Mathf.Max(value2, value3);
		float num10 = yMin + Mathf.Max(value4, value3);
		float num11 = yMax - Mathf.Max(value, value2);
		int vertIndex = 0;
		bool flag = num9 > num8;
		bool flag2 = num11 > num10;
		if (flag & flag2)
		{
			AddRoundedCornerQuad(vh, ref vertIndex, num8, num10, num9, num11, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
		}
		if ((value > 0f || value2 > 0f) & flag)
		{
			float y = yMax - Mathf.Max(value, value2);
			AddRoundedCornerQuad(vh, ref vertIndex, xMin + value, y, xMax - value2, yMax, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			if (num7 > 0f)
			{
				AddFeatherQuad(vh, ref vertIndex, xMin + value, yMax, xMax - value2, yMax, xMin + value, yMax + num7, xMax - value2, yMax + num7, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			}
		}
		if ((value4 > 0f || value3 > 0f) & flag)
		{
			float y2 = yMin + Mathf.Max(value4, value3);
			AddRoundedCornerQuad(vh, ref vertIndex, xMin + value4, yMin, xMax - value3, y2, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			if (num7 > 0f)
			{
				AddFeatherQuad(vh, ref vertIndex, xMin + value4, yMin, xMax - value3, yMin, xMin + value4, yMin - num7, xMax - value3, yMin - num7, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			}
		}
		if ((value > 0f || value4 > 0f) & flag2)
		{
			float x = xMin + Mathf.Max(value, value4);
			AddRoundedCornerQuad(vh, ref vertIndex, xMin, yMin + value4, x, yMax - value, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			if (num7 > 0f)
			{
				AddFeatherQuad(vh, ref vertIndex, xMin, yMin + value4, xMin, yMax - value, xMin - num7, yMin + value4, xMin - num7, yMax - value, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			}
		}
		if ((value2 > 0f || value3 > 0f) & flag2)
		{
			float x2 = xMax - Mathf.Max(value2, value3);
			AddRoundedCornerQuad(vh, ref vertIndex, x2, yMin + value3, xMax, yMax - value2, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			if (num7 > 0f)
			{
				AddFeatherQuad(vh, ref vertIndex, xMax, yMin + value3, xMax, yMax - value2, xMax + num7, yMin + value3, xMax + num7, yMax - value2, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
			}
		}
		if (value > 0f)
		{
			AddCornerFan(vh, ref vertIndex, xMin + value, yMax - value, value, MathF.PI / 2f, MathF.PI, segments, num7, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
		}
		if (value2 > 0f)
		{
			AddCornerFan(vh, ref vertIndex, xMax - value2, yMax - value2, value2, 0f, MathF.PI / 2f, segments, num7, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
		}
		if (value3 > 0f)
		{
			AddCornerFan(vh, ref vertIndex, xMax - value3, yMin + value3, value3, 4.712389f, MathF.PI * 2f, segments, num7, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
		}
		if (value4 > 0f)
		{
			AddCornerFan(vh, ref vertIndex, xMin + value4, yMin + value4, value4, MathF.PI, 4.712389f, segments, num7, uvCenterX, uvCenterY, num5, num6, in gradientCtx);
		}
	}

	private GradientCtx BuildGradientCtx(Rect rect)
	{
		Vector2 center = rect.center;
		if (!m_gradientEnabled)
		{
			return new GradientCtx(enabled: false, Vector2.zero, 0f, 0f, LEasingType.Linear, null, m_gradientStartAlpha, m_gradientEndAlpha, m_gradientStartOffset, center);
		}
		float angle = Mathf.Clamp(m_gradientAngle, 0f, 360f);
		Vector2 vector = ResolveGradientDirection(m_gradientDirection, angle);
		float num = rect.width * 0.5f;
		float num2 = rect.height * 0.5f;
		Vector2 vector2 = new Vector2(center.x - num, center.y - num2);
		Vector2 vector3 = new Vector2(center.x + num, center.y - num2);
		Vector2 vector4 = new Vector2(center.x + num, center.y + num2);
		Vector2 vector5 = new Vector2(center.x - num, center.y + num2);
		float a = Vector2.Dot(vector2 - center, vector);
		float b = Vector2.Dot(vector3 - center, vector);
		float a2 = Vector2.Dot(vector4 - center, vector);
		float b2 = Vector2.Dot(vector5 - center, vector);
		float minProj = Mathf.Min(Mathf.Min(a, b), Mathf.Min(a2, b2));
		float maxProj = Mathf.Max(Mathf.Max(a, b), Mathf.Max(a2, b2));
		return new GradientCtx(enabled: true, vector, minProj, maxProj, m_easingType, m_customCurve, m_gradientStartAlpha, m_gradientEndAlpha, m_gradientStartOffset, center);
	}

	private static Vector2 ResolveGradientDirection(LGradientDirection direction, float angle)
	{
		if (!Mathf.Approximately(angle, 0f))
		{
			float f = (0f - angle) * (MathF.PI / 180f);
			return new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		}
		return direction switch
		{
			LGradientDirection.BottomToTop => new Vector2(0f, 1f), 
			LGradientDirection.TopToBottom => new Vector2(0f, -1f), 
			LGradientDirection.LeftToRight => new Vector2(1f, 0f), 
			LGradientDirection.RightToLeft => new Vector2(-1f, 0f), 
			_ => new Vector2(0f, 1f), 
		};
	}

	private static Color32 MixColor(Color32 baseColor, float x, float y, in GradientCtx ctx)
	{
		if (!ctx.enabled)
		{
			return baseColor;
		}
		float num = x - ctx.rectCenter.x;
		float num2 = y - ctx.rectCenter.y;
		float num3 = num * ctx.dirUnit.x + num2 * ctx.dirUnit.y;
		float num4 = ctx.maxProj - ctx.minProj;
		float num5 = ((num4 > 1E-06f) ? Mathf.Clamp01((num3 - ctx.minProj) / num4) : 0f);
		float startOffset = ctx.startOffset;
		float t;
		if (startOffset <= 0f)
		{
			t = num5;
		}
		else
		{
			t = ((!(num5 <= startOffset)) ? ((num5 - startOffset) / (1f - startOffset)) : 0f);
		}
		float t2 = ApplyEasing(t, ctx.easingType, ctx.customCurve);
		float num6 = Mathf.Lerp(ctx.startAlpha, ctx.endAlpha, t2);
		Color32 result = baseColor;
		result.a = (byte)Mathf.Clamp(Mathf.RoundToInt((float)(int)baseColor.a * num6), 0, 255);
		return result;
	}

	private static float ApplyEasing(float t, LEasingType easingType, AnimationCurve customCurve)
	{
		switch (easingType)
		{
		case LEasingType.Linear:
			return t;
		case LEasingType.EaseIn:
			return t * t;
		case LEasingType.EaseOut:
			return 1f - (1f - t) * (1f - t);
		case LEasingType.EaseInOut:
			if (t < 0.5f)
			{
				return 2f * t * t;
			}
			return 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
		case LEasingType.SShaped:
			return t * t * (3f - 2f * t);
		case LEasingType.Bounce:
			return BounceEaseOut(t);
		case LEasingType.Custom:
			return customCurve?.Evaluate(t) ?? t;
		default:
			return t;
		}
	}

	private static float BounceEaseOut(float t)
	{
		if (t < 372f / 1023f)
		{
			return 7.5625f * t * t;
		}
		if (t < 744f / 1023f)
		{
			t -= 558f / 1023f;
			return 7.5625f * t * t + 0.75f;
		}
		if (t < 930f / 1023f)
		{
			t -= 837f / 1023f;
			return 7.5625f * t * t + 0.9375f;
		}
		t -= 21f / 22f;
		return 7.5625f * t * t + 63f / 64f;
	}

	private void AddFeatherQuad(VertexHelper vh, ref int vertIndex, float ix0, float iy0, float ix1, float iy1, float ox0, float oy0, float ox1, float oy1, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx gradientCtx)
	{
		UIVertex simpleVert = UIVertex.simpleVert;
		Color32 color = this.color;
		color.a = 0;
		simpleVert.position = new Vector3(ix0, iy0, 0f);
		simpleVert.uv0 = PosToUV(ix0, iy0, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(this.color, ix0, iy0, in gradientCtx);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(ix1, iy1, 0f);
		simpleVert.uv0 = PosToUV(ix1, iy1, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(this.color, ix1, iy1, in gradientCtx);
		vh.AddVert(simpleVert);
		simpleVert.color = color;
		simpleVert.position = new Vector3(ox0, oy0, 0f);
		simpleVert.uv0 = PosToUV(ox0, oy0, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(ox1, oy1, 0f);
		simpleVert.uv0 = PosToUV(ox1, oy1, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		vh.AddVert(simpleVert);
		int num = vertIndex;
		vh.AddTriangle(num, num + 1, num + 2);
		vh.AddTriangle(num + 1, num + 3, num + 2);
		vertIndex += 4;
	}

	private static Vector2 PosToUV(float x, float y, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY)
	{
		return new Vector2(uvCenterX + x * uvScaleX, uvCenterY + y * uvScaleY);
	}

	private void AddRoundedCornerQuad(VertexHelper vh, ref int vertIndex, float x0, float y0, float x1, float y1, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx gradientCtx)
	{
		bool flag = Mathf.Abs(gradientCtx.dirUnit.x) < 1E-06f || Mathf.Abs(gradientCtx.dirUnit.y) < 1E-06f;
		if ((gradientCtx.enabled && gradientCtx.startOffset > 0f) & flag)
		{
			AddOffsetSubdividedQuad(vh, ref vertIndex, x0, y0, x1, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in gradientCtx);
		}
		else
		{
			AddSimpleQuad(vh, ref vertIndex, x0, y0, x1, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in gradientCtx);
		}
	}

	private void AddSimpleQuad(VertexHelper vh, ref int vertIndex, float x0, float y0, float x1, float y1, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx gradientCtx)
	{
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(x0, y0, 0f);
		simpleVert.uv0 = PosToUV(x0, y0, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(color, x0, y0, in gradientCtx);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(x1, y0, 0f);
		simpleVert.uv0 = PosToUV(x1, y0, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(color, x1, y0, in gradientCtx);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(x1, y1, 0f);
		simpleVert.uv0 = PosToUV(x1, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(color, x1, y1, in gradientCtx);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(x0, y1, 0f);
		simpleVert.uv0 = PosToUV(x0, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(color, x0, y1, in gradientCtx);
		vh.AddVert(simpleVert);
		int num = vertIndex;
		vh.AddTriangle(num, num + 1, num + 2);
		vh.AddTriangle(num + 2, num + 3, num);
		vertIndex += 4;
	}

	private void AddOffsetSubdividedQuad(VertexHelper vh, ref int vertIndex, float x0, float y0, float x1, float y1, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx ctx)
	{
		float a = CalcTSmooth(x0, y0, in ctx);
		float b = CalcTSmooth(x1, y0, in ctx);
		float a2 = CalcTSmooth(x1, y1, in ctx);
		float b2 = CalcTSmooth(x0, y1, in ctx);
		float startOffset = ctx.startOffset;
		float num = Mathf.Min(Mathf.Min(a, b), Mathf.Min(a2, b2));
		if (Mathf.Max(Mathf.Max(a, b), Mathf.Max(a2, b2)) <= startOffset || num >= startOffset)
		{
			AddSimpleQuad(vh, ref vertIndex, x0, y0, x1, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
			return;
		}
		float x2 = ctx.dirUnit.x;
		float y2 = ctx.dirUnit.y;
		float num2 = ctx.maxProj - ctx.minProj;
		float num3 = startOffset * num2 + ctx.minProj;
		if (Mathf.Abs(y2) >= Mathf.Abs(x2))
		{
			float num4 = (num3 - (0.5f * (x0 + x1) - ctx.rectCenter.x) * x2) / y2 + ctx.rectCenter.y;
			float num5 = Mathf.Min(y0, y1);
			float num6 = Mathf.Max(y0, y1);
			if (num4 <= num5 + 0.001f || num4 >= num6 - 0.001f)
			{
				AddSimpleQuad(vh, ref vertIndex, x0, y0, x1, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
				return;
			}
			AddSimpleQuad(vh, ref vertIndex, x0, num5, x1, num4, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
			AddSimpleQuad(vh, ref vertIndex, x0, num4, x1, num6, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
		}
		else
		{
			float num7 = (num3 - (0.5f * (y0 + y1) - ctx.rectCenter.y) * y2) / x2 + ctx.rectCenter.x;
			float num8 = Mathf.Min(x0, x1);
			float num9 = Mathf.Max(x0, x1);
			if (num7 <= num8 + 0.001f || num7 >= num9 - 0.001f)
			{
				AddSimpleQuad(vh, ref vertIndex, x0, y0, x1, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
				return;
			}
			AddSimpleQuad(vh, ref vertIndex, num8, y0, num7, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
			AddSimpleQuad(vh, ref vertIndex, num7, y0, num9, y1, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx);
		}
	}

	private static float CalcTSmooth(float x, float y, in GradientCtx ctx)
	{
		float num = x - ctx.rectCenter.x;
		float num2 = y - ctx.rectCenter.y;
		float num3 = num * ctx.dirUnit.x + num2 * ctx.dirUnit.y;
		float num4 = ctx.maxProj - ctx.minProj;
		if (!(num4 > 1E-06f))
		{
			return 0f;
		}
		return Mathf.Clamp01((num3 - ctx.minProj) / num4);
	}

	private void AddCornerFan(VertexHelper vh, ref int vertIndex, float centerX, float centerY, float radius, float startAngle, float endAngle, int segments, float feather, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx gradientCtx)
	{
		float num = radius + feather;
		float num2 = (endAngle - startAngle) / (float)segments;
		Color32 color = this.color;
		Span<float> cosArr = stackalloc float[segments + 1];
		Span<float> sinArr = stackalloc float[segments + 1];
		for (int i = 0; i <= segments; i++)
		{
			float f = startAngle + (float)i * num2;
			cosArr.get_Item(i) = Mathf.Cos(f);
			sinArr.get_Item(i) = Mathf.Sin(f);
		}
		bool flag = Mathf.Abs(gradientCtx.dirUnit.x) < 1E-06f || Mathf.Abs(gradientCtx.dirUnit.y) < 1E-06f;
		if ((gradientCtx.enabled && gradientCtx.startOffset > 0f) & flag)
		{
			AddCornerFanWithOffsetCut(vh, ref vertIndex, centerX, centerY, radius, feather, segments, cosArr, sinArr, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in gradientCtx, color);
			return;
		}
		int num3 = vertIndex;
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(centerX, centerY, 0f);
		simpleVert.uv0 = PosToUV(centerX, centerY, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(color, centerX, centerY, in gradientCtx);
		vh.AddVert(simpleVert);
		vertIndex++;
		for (int j = 0; j <= segments; j++)
		{
			float x = centerX + cosArr.get_Item(j) * radius;
			float y = centerY + sinArr.get_Item(j) * radius;
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = new Vector3(x, y, 0f);
			simpleVert2.uv0 = PosToUV(x, y, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
			simpleVert2.color = MixColor(color, x, y, in gradientCtx);
			vh.AddVert(simpleVert2);
			vertIndex++;
		}
		if (feather > 0f)
		{
			Color32 baseColor = color;
			baseColor.a = 0;
			for (int k = 0; k <= segments; k++)
			{
				float x2 = centerX + cosArr.get_Item(k) * num;
				float y2 = centerY + sinArr.get_Item(k) * num;
				UIVertex simpleVert3 = UIVertex.simpleVert;
				simpleVert3.position = new Vector3(x2, y2, 0f);
				simpleVert3.uv0 = PosToUV(x2, y2, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
				simpleVert3.color = MixColor(baseColor, x2, y2, in gradientCtx);
				vh.AddVert(simpleVert3);
				vertIndex++;
			}
		}
		for (int l = 0; l < segments; l++)
		{
			vh.AddTriangle(num3, num3 + 1 + l, num3 + 1 + l + 1);
		}
		if (feather > 0f)
		{
			int num4 = num3 + 1;
			int num5 = num3 + 1 + segments + 1;
			for (int m = 0; m < segments; m++)
			{
				int idx = num4 + m;
				int num6 = num4 + m + 1;
				int idx2 = num5 + m;
				int idx3 = num5 + m + 1;
				vh.AddTriangle(idx, idx2, num6);
				vh.AddTriangle(num6, idx2, idx3);
			}
		}
	}

	private void AddCornerFanWithOffsetCut(VertexHelper vh, ref int vertIndex, float centerX, float centerY, float radius, float feather, int segments, Span<float> cosArr, Span<float> sinArr, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx ctx, Color32 vertColor)
	{
		float startOffset = ctx.startOffset;
		Span<float> span = stackalloc float[segments + 1];
		Span<bool> span2 = stackalloc bool[segments + 1];
		bool flag = false;
		for (int i = 0; i <= segments; i++)
		{
			float num = centerX + cosArr.get_Item(i) * radius;
			float num2 = centerY + sinArr.get_Item(i) * radius;
			float num3 = num - centerX;
			float num4 = num2 - centerY;
			float num5 = (centerX - ctx.rectCenter.x) * ctx.dirUnit.x + (centerY - ctx.rectCenter.y) * ctx.dirUnit.y;
			float num6 = num3 * ctx.dirUnit.x + num4 * ctx.dirUnit.y;
			float num7 = ctx.maxProj - ctx.minProj;
			if (Mathf.Abs(num6) < 1E-06f || num7 < 1E-06f)
			{
				span2.get_Item(i) = false;
				span.get_Item(i) = 0f;
				continue;
			}
			float num8 = (startOffset * num7 + ctx.minProj - num5) / num6;
			if (num8 > 0.01f && num8 < 0.99f)
			{
				span2.get_Item(i) = true;
				span.get_Item(i) = num8;
				flag = true;
			}
			else
			{
				span2.get_Item(i) = false;
				span.get_Item(i) = 0f;
			}
		}
		if (!flag)
		{
			AddCornerFanSimple(vh, ref vertIndex, centerX, centerY, radius, feather, segments, cosArr, sinArr, uvCenterX, uvCenterY, uvScaleX, uvScaleY, in ctx, vertColor);
			return;
		}
		int num9 = vertIndex;
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(centerX, centerY, 0f);
		simpleVert.uv0 = PosToUV(centerX, centerY, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(vertColor, centerX, centerY, in ctx);
		vh.AddVert(simpleVert);
		vertIndex++;
		for (int j = 0; j <= segments; j++)
		{
			float x;
			float y;
			if (span2.get_Item(j))
			{
				float num10 = span.get_Item(j);
				x = centerX + num10 * (cosArr.get_Item(j) * radius);
				y = centerY + num10 * (sinArr.get_Item(j) * radius);
			}
			else
			{
				x = centerX + cosArr.get_Item(j) * radius;
				y = centerY + sinArr.get_Item(j) * radius;
			}
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = new Vector3(x, y, 0f);
			simpleVert2.uv0 = PosToUV(x, y, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
			simpleVert2.color = MixColor(vertColor, x, y, in ctx);
			vh.AddVert(simpleVert2);
			vertIndex++;
		}
		for (int k = 0; k <= segments; k++)
		{
			float x2 = centerX + cosArr.get_Item(k) * radius;
			float y2 = centerY + sinArr.get_Item(k) * radius;
			UIVertex simpleVert3 = UIVertex.simpleVert;
			simpleVert3.position = new Vector3(x2, y2, 0f);
			simpleVert3.uv0 = PosToUV(x2, y2, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
			simpleVert3.color = MixColor(vertColor, x2, y2, in ctx);
			vh.AddVert(simpleVert3);
			vertIndex++;
		}
		if (feather > 0f)
		{
			float num11 = radius + feather;
			Color32 baseColor = vertColor;
			baseColor.a = 0;
			for (int l = 0; l <= segments; l++)
			{
				float x3 = centerX + cosArr.get_Item(l) * num11;
				float y3 = centerY + sinArr.get_Item(l) * num11;
				UIVertex simpleVert4 = UIVertex.simpleVert;
				simpleVert4.position = new Vector3(x3, y3, 0f);
				simpleVert4.uv0 = PosToUV(x3, y3, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
				simpleVert4.color = MixColor(baseColor, x3, y3, in ctx);
				vh.AddVert(simpleVert4);
				vertIndex++;
			}
		}
		int num12 = num9 + 1;
		int num13 = num9 + 1 + segments + 1;
		for (int m = 0; m < segments; m++)
		{
			vh.AddTriangle(num9, num12 + m, num12 + m + 1);
			vh.AddTriangle(num12 + m, num13 + m, num13 + m + 1);
			vh.AddTriangle(num12 + m, num13 + m + 1, num12 + m + 1);
		}
		if (feather > 0f)
		{
			int num14 = num13 + segments + 1;
			for (int n = 0; n < segments; n++)
			{
				int idx = num13 + n;
				int num15 = num13 + n + 1;
				int idx2 = num14 + n;
				int idx3 = num14 + n + 1;
				vh.AddTriangle(idx, idx2, num15);
				vh.AddTriangle(num15, idx2, idx3);
			}
		}
	}

	private void AddCornerFanSimple(VertexHelper vh, ref int vertIndex, float centerX, float centerY, float radius, float feather, int segments, Span<float> cosArr, Span<float> sinArr, float uvCenterX, float uvCenterY, float uvScaleX, float uvScaleY, in GradientCtx gradientCtx, Color32 vertColor)
	{
		float num = radius + feather;
		int num2 = vertIndex;
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = new Vector3(centerX, centerY, 0f);
		simpleVert.uv0 = PosToUV(centerX, centerY, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
		simpleVert.color = MixColor(vertColor, centerX, centerY, in gradientCtx);
		vh.AddVert(simpleVert);
		vertIndex++;
		for (int i = 0; i <= segments; i++)
		{
			float x = centerX + cosArr.get_Item(i) * radius;
			float y = centerY + sinArr.get_Item(i) * radius;
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = new Vector3(x, y, 0f);
			simpleVert2.uv0 = PosToUV(x, y, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
			simpleVert2.color = MixColor(vertColor, x, y, in gradientCtx);
			vh.AddVert(simpleVert2);
			vertIndex++;
		}
		if (feather > 0f)
		{
			Color32 baseColor = vertColor;
			baseColor.a = 0;
			for (int j = 0; j <= segments; j++)
			{
				float x2 = centerX + cosArr.get_Item(j) * num;
				float y2 = centerY + sinArr.get_Item(j) * num;
				UIVertex simpleVert3 = UIVertex.simpleVert;
				simpleVert3.position = new Vector3(x2, y2, 0f);
				simpleVert3.uv0 = PosToUV(x2, y2, uvCenterX, uvCenterY, uvScaleX, uvScaleY);
				simpleVert3.color = MixColor(baseColor, x2, y2, in gradientCtx);
				vh.AddVert(simpleVert3);
				vertIndex++;
			}
		}
		for (int k = 0; k < segments; k++)
		{
			vh.AddTriangle(num2, num2 + 1 + k, num2 + 1 + k + 1);
		}
		if (feather > 0f)
		{
			int num3 = num2 + 1;
			int num4 = num2 + 1 + segments + 1;
			for (int l = 0; l < segments; l++)
			{
				int idx = num3 + l;
				int num5 = num3 + l + 1;
				int idx2 = num4 + l;
				int idx3 = num4 + l + 1;
				vh.AddTriangle(idx, idx2, num5);
				vh.AddTriangle(num5, idx2, idx3);
			}
		}
	}
}
