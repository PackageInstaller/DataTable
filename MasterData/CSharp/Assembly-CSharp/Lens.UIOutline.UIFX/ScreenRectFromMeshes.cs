using UnityEngine;
using UnityEngine.UI;

namespace Lens.UIOutline.UIFX;

public class ScreenRectFromMeshes
{
	private bool _isFirstPoint;

	internal Bounds _screenBounds;

	private Rect _screenRect;

	private Rect _localRect;

	private RectInt _textureRect;

	private Camera _camera;

	private static Vector3[] s_boundsPoints = new Vector3[8];

	private static Plane[] s_planes = new Plane[6];

	private Rect _innerRect;

	public void Start(Camera camera)
	{
		_screenBounds = default;
		_screenRect = Rect.zero;
		_localRect = Rect.zero;
		_camera = camera;
		_isFirstPoint = true;
	}

	public void AddMeshBounds(Transform xform, Mesh mesh)
	{
		if ((bool)mesh && mesh.vertexCount > 0)
		{
			AddBounds(xform, mesh.bounds.min, mesh.bounds.max);
		}
	}

	private void AddBounds(Transform xform, Vector3 boundsMin, Vector3 boundsMax)
	{
		_localRect = Rect.MinMaxRect(boundsMin.x, boundsMin.y, boundsMax.x, boundsMax.y);
		s_boundsPoints[0] = boundsMin;
		s_boundsPoints[1] = boundsMax;
		s_boundsPoints[2] = new Vector3(boundsMin.x, boundsMin.y, boundsMax.z);
		s_boundsPoints[3] = new Vector3(boundsMin.x, boundsMax.y, boundsMin.z);
		s_boundsPoints[4] = new Vector3(boundsMax.x, boundsMin.y, boundsMin.z);
		s_boundsPoints[5] = new Vector3(boundsMin.x, boundsMax.y, boundsMax.z);
		s_boundsPoints[6] = new Vector3(boundsMax.x, boundsMin.y, boundsMax.z);
		s_boundsPoints[7] = new Vector3(boundsMax.x, boundsMax.y, boundsMin.z);
		if ((bool)xform)
		{
			for (int i = 0; i < s_boundsPoints.Length; i++)
			{
				s_boundsPoints[i] = xform.localToWorldMatrix.MultiplyPoint(s_boundsPoints[i]);
			}
		}
		bool flag = false;
		if ((bool)_camera)
		{
			GeometryUtility.CalculateFrustumPlanes(_camera, s_planes);
			int num = 0;
			for (int j = 0; j < s_boundsPoints.Length; j++)
			{
				for (int k = 0; k < 6; k++)
				{
					if (!s_planes[k].GetSide(s_boundsPoints[j]))
					{
						num++;
						break;
					}
				}
			}
			flag = num > 0;
			if (num == 8)
			{
				return;
			}
		}
		if (flag)
		{
			int[] array = new int[24]
			{
				3, 7, 0, 4, 3, 0, 7, 4, 5, 1,
				2, 6, 5, 2, 1, 6, 5, 3, 2, 0,
				1, 7, 6, 4
			};
			for (int l = 0; l < 12; l++)
			{
				Vector3 vector = s_boundsPoints[array[l * 2]];
				Vector3 vector2 = s_boundsPoints[array[l * 2 + 1]];
				for (int m = 0; m < 6; m++)
				{
					Vector3 normalized = (vector2 - vector).normalized;
					float enter = 0f;
					if (s_planes[m].Raycast(new Ray(vector, normalized), out enter) && enter < (vector - vector2).magnitude)
					{
						vector += normalized * enter;
					}
				}
				for (int n = 0; n < 6; n++)
				{
					Vector3 normalized2 = (vector - vector2).normalized;
					float enter2 = 0f;
					if (s_planes[n].Raycast(new Ray(vector2, normalized2), out enter2) && enter2 < (vector - vector2).magnitude)
					{
						vector2 += normalized2 * enter2;
					}
				}
				vector = _camera.WorldToScreenPoint(vector);
				vector2 = _camera.WorldToScreenPoint(vector2);
				if (!_isFirstPoint)
				{
					_screenBounds.Encapsulate(vector);
					_screenBounds.Encapsulate(vector2);
				}
				else
				{
					_screenBounds.center = vector;
					_screenBounds.Encapsulate(vector2);
					_isFirstPoint = false;
				}
			}
			return;
		}
		for (int num2 = 0; num2 < s_boundsPoints.Length; num2++)
		{
			if ((bool)_camera)
			{
				s_boundsPoints[num2] = _camera.WorldToScreenPoint(s_boundsPoints[num2]);
			}
			if (!_isFirstPoint)
			{
				_screenBounds.Encapsulate(s_boundsPoints[num2]);
				continue;
			}
			_screenBounds.center = s_boundsPoints[num2];
			_isFirstPoint = false;
		}
	}

	public void End()
	{
		Vector3 min = _screenBounds.min;
		Vector3 max = _screenBounds.max;
		_screenRect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
	}

	public void Adjust(Vector2Int leftDown, Vector2Int rightUp)
	{
		_screenRect.min -= (Vector2)leftDown;
		_screenRect.max += (Vector2)rightUp;
	}

	internal void SetRect(Rect rect)
	{
		_screenRect = rect;
	}

	public Rect GetRect()
	{
		return _screenRect;
	}

	public Rect GetLocalRect()
	{
		return _localRect;
	}

	public RectInt GetTextureRect()
	{
		return _textureRect;
	}

	public void OptimiseRects(RectAdjustOptions options)
	{
		if (options.clampToScreen)
		{
			Rect screenRect = _screenRect;
			_innerRect = (_screenRect = screenRect);
		}
		else
		{
			_innerRect = _screenRect;
			if (options.padding > 0 || options.roundToNextMultiple > 1)
			{
				int num = MathUtils.PadAndRoundToNextMultiple(_screenRect.width, options.padding, options.roundToNextMultiple);
				int num2 = MathUtils.PadAndRoundToNextMultiple(_screenRect.height, options.padding, options.roundToNextMultiple);
				float num3 = (float)num - _screenRect.width;
				float num4 = (float)num2 - _screenRect.height;
				num3 -= (float)(Mathf.CeilToInt(num3) % 2);
				num4 -= (float)(Mathf.CeilToInt(num4) % 2);
				_screenRect.x -= num3 / 2f;
				_screenRect.y -= num4 / 2f;
				_screenRect.width = num;
				_screenRect.height = num2;
			}
		}
		_textureRect = new RectInt(Mathf.FloorToInt(_screenRect.xMin), Mathf.FloorToInt(_screenRect.yMin), Mathf.CeilToInt(_screenRect.xMax) - Mathf.FloorToInt(_screenRect.xMin), Mathf.CeilToInt(_screenRect.yMax) - Mathf.FloorToInt(_screenRect.yMin));
	}

	public void BuildScreenQuad(Camera camera, Transform xform, float alpha, VertexHelper vh)
	{
		Rect innerRect = _innerRect;
		Vector3 vector = new Vector2(innerRect.xMin, innerRect.yMax);
		Vector3 vector2 = new Vector2(innerRect.xMax, innerRect.yMax);
		Vector3 vector3 = new Vector2(innerRect.xMax, innerRect.yMin);
		Vector3 vector4 = new Vector2(innerRect.xMin, innerRect.yMin);
		vector4.z = (vector3.z = (vector2.z = (vector.z = _screenBounds.max.z)));
		if ((bool)camera)
		{
			vector = camera.ScreenToWorldPoint(vector);
			vector2 = camera.ScreenToWorldPoint(vector2);
			vector3 = camera.ScreenToWorldPoint(vector3);
			vector4 = camera.ScreenToWorldPoint(vector4);
		}
		if ((bool)xform)
		{
			Matrix4x4 worldToLocalMatrix = xform.worldToLocalMatrix;
			vector = worldToLocalMatrix.MultiplyPoint(vector);
			vector2 = worldToLocalMatrix.MultiplyPoint(vector2);
			vector3 = worldToLocalMatrix.MultiplyPoint(vector3);
			vector4 = worldToLocalMatrix.MultiplyPoint(vector4);
		}
		Rect rect = new Rect(Mathf.FloorToInt(_screenRect.xMin), Mathf.FloorToInt(_screenRect.yMin), Mathf.CeilToInt(_screenRect.xMax) - Mathf.FloorToInt(_screenRect.xMin), Mathf.CeilToInt(_screenRect.yMax) - Mathf.FloorToInt(_screenRect.yMin));
		float x = (_innerRect.xMin - rect.xMin) / rect.width;
		float y = (_innerRect.yMin - rect.yMin) / rect.height;
		float x2 = (_innerRect.xMax - rect.xMin) / rect.width;
		float y2 = (_innerRect.yMax - rect.yMin) / rect.height;
		vh.Clear();
		Color32 color = new Color(1f, 1f, 1f, alpha);
		vh.AddVert(vector, color, new Vector4(x, y2, 0f, 0f));
		vh.AddVert(vector2, color, new Vector4(x2, y2, 0f, 0f));
		vh.AddVert(vector3, color, new Vector4(x2, y, 0f, 0f));
		vh.AddVert(vector4, color, new Vector4(x, y, 0f, 0f));
		vh.AddTriangle(0, 1, 2);
		vh.AddTriangle(0, 2, 3);
	}
}
