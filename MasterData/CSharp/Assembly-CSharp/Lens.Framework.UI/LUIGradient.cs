using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Framework.UI.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("UI/Effects/LUIGradient")]
[RequireComponent(typeof(RectTransform))]
public class LUIGradient : BaseMeshEffect
{
	public enum UIGradientBlendMode
	{
		Override,
		Multiply
	}

	public enum UIGradientType
	{
		Linear,
		Corner,
		ComplexLinear
	}

	[Tooltip("How the gradient color will be blended with the graphics color.")]
	[SerializeField]
	private UIGradientBlendMode blendMode;

	[SerializeField]
	[Range(0f, 1f)]
	private float intensity = 1f;

	[SerializeField]
	private UIGradientType gradientType;

	[SerializeField]
	private Color linearColor1 = Color.yellow;

	[SerializeField]
	private Color linearColor2 = Color.red;

	[SerializeField]
	private Color cornerColorUpperLeft = Color.red;

	[SerializeField]
	private Color cornerColorUpperRight = Color.yellow;

	[SerializeField]
	private Color cornerColorLowerRight = Color.green;

	[SerializeField]
	private Color cornerColorLowerLeft = Color.blue;

	[SerializeField]
	private Gradient linearGradient;

	[SerializeField]
	[Range(0f, 360f)]
	private float angle;

	private RectTransform _rectTransform;

	protected RectTransform rectTransform
	{
		get
		{
			if (_rectTransform == null)
			{
				_rectTransform = transform as RectTransform;
			}
			return _rectTransform;
		}
	}

	public UIGradientBlendMode BlendMode
	{
		get
		{
			return blendMode;
		}
		set
		{
			blendMode = value;
			ForceUpdateGraphic();
		}
	}

	public float Intensity
	{
		get
		{
			return intensity;
		}
		set
		{
			intensity = Mathf.Clamp01(value);
			ForceUpdateGraphic();
		}
	}

	public UIGradientType GradientType
	{
		get
		{
			return gradientType;
		}
		set
		{
			gradientType = value;
			ForceUpdateGraphic();
		}
	}

	public Color LinearColor1
	{
		get
		{
			return linearColor1;
		}
		set
		{
			linearColor1 = value;
			ForceUpdateGraphic();
		}
	}

	public Color LinearColor2
	{
		get
		{
			return linearColor2;
		}
		set
		{
			linearColor2 = value;
			ForceUpdateGraphic();
		}
	}

	public Color CornerColorUpperLeft
	{
		get
		{
			return cornerColorUpperLeft;
		}
		set
		{
			cornerColorUpperLeft = value;
			ForceUpdateGraphic();
		}
	}

	public Color CornerColorUpperRight
	{
		get
		{
			return cornerColorUpperRight;
		}
		set
		{
			cornerColorUpperRight = value;
			ForceUpdateGraphic();
		}
	}

	public Color CornerColorLowerRight
	{
		get
		{
			return cornerColorLowerRight;
		}
		set
		{
			cornerColorLowerRight = value;
			ForceUpdateGraphic();
		}
	}

	public Color CornerColorLowerLeft
	{
		get
		{
			return cornerColorLowerLeft;
		}
		set
		{
			cornerColorLowerLeft = value;
			ForceUpdateGraphic();
		}
	}

	public float Angle
	{
		get
		{
			return angle;
		}
		set
		{
			if (value < 0f)
			{
				angle = value % 360f + 360f;
			}
			else
			{
				angle = value % 360f;
			}
			ForceUpdateGraphic();
		}
	}

	public Gradient LinearGradient
	{
		get
		{
			return linearGradient;
		}
		set
		{
			linearGradient = value;
			ForceUpdateGraphic();
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!enabled)
		{
			return;
		}
		Vector2 vector = rectTransform.rect.max - rectTransform.rect.min;
		if (vector.x < 0.001f || vector.y < 0.001f)
		{
			return;
		}
		UIVertex vertex = default;
		if (gradientType == UIGradientType.ComplexLinear)
		{
			CutMesh(vh);
		}
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			vh.PopulateUIVertex(ref vertex, i);
			Vector2 normalizedPosition = ((Vector2)vertex.position - rectTransform.rect.min) / vector;
			normalizedPosition = RotateNormalizedPosition(normalizedPosition, angle);
			Color c = Color.black;
			if (gradientType == UIGradientType.Linear)
			{
				c = GetColorInGradient(linearColor1, linearColor1, linearColor2, linearColor2, normalizedPosition);
			}
			else if (gradientType == UIGradientType.Corner)
			{
				c = GetColorInGradient(cornerColorUpperLeft, cornerColorUpperRight, cornerColorLowerRight, cornerColorLowerLeft, normalizedPosition);
			}
			else if (gradientType == UIGradientType.ComplexLinear)
			{
				c = linearGradient.Evaluate(Mathf.Clamp01(normalizedPosition.y));
			}
			vertex.color = BlendColor(vertex.color, c, blendMode, intensity);
			vh.SetUIVertex(vertex, i);
		}
	}

	protected void CutMesh(VertexHelper vh)
	{
		new List<UIVertex>();
		Vector2 cutDirection = GetCutDirection();
		foreach (float item in linearGradient.alphaKeys.Select((GradientAlphaKey x) => x.time).Union(linearGradient.colorKeys.Select((GradientColorKey x) => x.time)))
		{
			if (!((double)item < 0.001) && !((double)item > 0.999))
			{
				TriangleUtility.CutTriangles(vh, in cutDirection, GetCutOrigin(item));
			}
		}
	}

	private UIVertex UIVertexLerp(UIVertex v1, UIVertex v2, float f)
	{
		return new UIVertex
		{
			position = Vector3.Lerp(v1.position, v2.position, f),
			normal = Vector3.Lerp(v1.normal, v2.normal, f),
			tangent = Vector4.Lerp(v1.tangent, v2.tangent, f),
			color = Color.Lerp(v1.color, v2.color, f),
			uv0 = Vector2.Lerp(v1.uv0, v2.uv0, f),
			uv1 = Vector2.Lerp(v1.uv1, v2.uv1, f),
			uv2 = Vector2.Lerp(v1.uv2, v2.uv2, f),
			uv3 = Vector2.Lerp(v1.uv3, v2.uv3, f)
		};
	}

	private Vector2 GetCutDirection()
	{
		Vector2 v = Rotate(Vector2.up, 0f - angle);
		v = new Vector2(v.x / rectTransform.rect.size.x, v.y / rectTransform.rect.size.y);
		return Rotate(v, 90f);
	}

	private float ProjectedDistance(Vector2 p1, Vector2 p2, Vector2 normal)
	{
		return Vector2.Distance(Vector3.Project(p1, normal), Vector3.Project(p2, normal));
	}

	private Vector2 GetCutOrigin(float f)
	{
		Vector2 vector = Rotate(Vector2.up, 0f - angle);
		vector = new Vector2(vector.x / rectTransform.rect.size.x, vector.y / rectTransform.rect.size.y);
		Vector3 vector2;
		Vector3 vector3;
		if (angle % 180f < 90f)
		{
			vector2 = Vector3.Project(Vector2.Scale(rectTransform.rect.size, Vector2.down + Vector2.left) * 0.5f, vector);
			vector3 = Vector3.Project(Vector2.Scale(rectTransform.rect.size, Vector2.up + Vector2.right) * 0.5f, vector);
		}
		else
		{
			vector2 = Vector3.Project(Vector2.Scale(rectTransform.rect.size, Vector2.up + Vector2.left) * 0.5f, vector);
			vector3 = Vector3.Project(Vector2.Scale(rectTransform.rect.size, Vector2.down + Vector2.right) * 0.5f, vector);
		}
		if (angle % 360f >= 180f)
		{
			return Vector2.Lerp(vector3, vector2, f) + rectTransform.rect.center;
		}
		return Vector2.Lerp(vector2, vector3, f) + rectTransform.rect.center;
	}

	private Color BlendColor(Color c1, Color c2, UIGradientBlendMode mode, float intensity)
	{
		switch (mode)
		{
		case UIGradientBlendMode.Override:
			return Color.Lerp(c1, c2, intensity);
		case UIGradientBlendMode.Multiply:
			return Color.Lerp(c1, c1 * c2, intensity);
		default:
			Debug.LogErrorFormat("Mode is not supported: {0}", mode);
			return c1;
		}
	}

	private Vector2 RotateNormalizedPosition(Vector2 normalizedPosition, float angle)
	{
		float f = MathF.PI / 180f * ((angle < 0f) ? (angle % 90f + 90f) : (angle % 90f));
		float num = Mathf.Sin(f) + Mathf.Cos(f);
		return Rotate(normalizedPosition - Vector2.one * 0.5f, angle) / num + Vector2.one * 0.5f;
	}

	public void ForceUpdateGraphic()
	{
		if (graphic != null)
		{
			graphic.SetVerticesDirty();
		}
	}

	private Color GetColorInGradient(Color ul, Color ur, Color lr, Color ll, Vector2 normalizedPosition)
	{
		return Color.Lerp(Color.Lerp(ll, lr, normalizedPosition.x), Color.Lerp(ul, ur, normalizedPosition.x), normalizedPosition.y);
	}

	private static Vector2 Rotate(Vector2 v, float degrees)
	{
		float num = Mathf.Sin(degrees * (MathF.PI / 180f));
		float num2 = Mathf.Cos(degrees * (MathF.PI / 180f));
		float x = v.x;
		float y = v.y;
		v.x = num2 * x - num * y;
		v.y = num * x + num2 * y;
		return v;
	}
}
