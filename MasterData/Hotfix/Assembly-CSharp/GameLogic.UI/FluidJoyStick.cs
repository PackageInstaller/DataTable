using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using InControl;
using UnityEngine;

namespace GameLogic.UI;

public class FluidJoyStick : TouchStickControl
{
	private float UISCALE = 6.084f / (float)Mathf.Max(Screen.width, Screen.height);

	public UI2DSprite uiSprite_innerCircle;

	public UI2DSprite uiSprite_outerCircle;

	public static float SlideThreshold = 15f;

	public Material mat;

	public float innerRadius;

	public float outerRadius;

	public int density;

	[Header("Curve Type")]
	public ECurveType CurveType;

	public float Gs_c = 0.33f;

	public float Phy = 4f;

	private MeshFilter _mFilter;

	private MeshRenderer _mRenderer;

	private Mesh _mesh;

	private Vector3 _center = Vector3.zero;

	private float _deformParam;

	private Vector2 _lastDir;

	private InControl.Touch currentTouch;

	private float _length;

	private Vector3[] _vertices;

	private Vector2[] _uvs;

	private int[] _triangles;

	private bool _enable;

	private bool _reached;

	private bool _continuous;

	private DCombater _combater;

	private float _oriOuterRadius;

	private float _expansion;

	private float _threshold = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_DIRCTRL_ACTIVE_LENGTH);

	private Camera _camera;

	public Vector2 LastDirection => _lastDir;

	public float Length => _length;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongPress>(Callback_CombatLongPress);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongRelease>(Callback_CombatLongRelease);
		OnInit();
	}

	private void Update()
	{
		if (_continuous)
		{
			Expand();
		}
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongPress>(Callback_CombatLongPress);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongRelease>(Callback_CombatLongRelease);
		_mesh.Clear();
	}

	public override void ConfigureControl()
	{
		base.ConfigureControl();
		OnInit();
	}

	public override void TouchBegan(InControl.Touch touch)
	{
		if (_enable)
		{
			base.TouchBegan(touch);
			OnTouchBegin(touch);
		}
	}

	public override void TouchMoved(InControl.Touch touch)
	{
		if (_enable)
		{
			base.TouchMoved(touch);
			OnTouchMove(touch);
		}
	}

	public override void TouchEnded(InControl.Touch touch)
	{
		if (_enable)
		{
			base.TouchEnded(touch);
			OnTouchEnd(touch);
		}
	}

	public void EnableJoystick(bool enabled)
	{
		_enable = enabled;
	}

	private void Callback_CombatLongPress(int index, Vector2 startPos, Vector2 nowPos)
	{
		_length = 0f;
		_deformParam = 0f;
		_reached = false;
		_continuous = true;
		_combater = Singleton<DCombatManager>.Get().GetManualCombater();
	}

	private void Callback_CombatLongRelease(int index)
	{
		_continuous = false;
		_combater = null;
		ResetExpand();
	}

	private void OnTouchBegin(InControl.Touch touch)
	{
		if (currentTouch == null)
		{
			currentTouch = touch;
			_mesh.Clear();
			_center = touch.position;
			Quaternion identity = Quaternion.identity;
			_lastDir = Vector2.zero;
			_deformParam = 0f;
			if (IsActive)
			{
				Draw(_center, _center, identity);
				SetCirclePos(uiSprite_outerCircle, _center);
				SetCirclePos(uiSprite_innerCircle, _center);
				_reached = false;
			}
		}
	}

	private void OnTouchMove(InControl.Touch touch)
	{
		if (currentTouch != touch)
		{
			return;
		}
		_mesh.Clear();
		Vector3 vector = touch.position;
		if (_continuous)
		{
			if (_combater != null && _combater.Alive && _camera != null)
			{
				_lastDir = vector - _center;
				if (_lastDir.magnitude < _threshold)
				{
					_lastDir = Vector2.zero;
				}
				else
				{
					_center = _camera.WorldToScreenPoint(_combater.BindChar.ActiveModel.transform.position);
					_lastDir = vector - _center;
				}
				if (IsActive)
				{
					Draw(vector, vector, Quaternion.identity);
					SetCirclePos(uiSprite_innerCircle, vector);
					SetCirclePos(uiSprite_outerCircle, vector);
				}
			}
			return;
		}
		_length = Vector3.Distance(vector, _center) + innerRadius - outerRadius;
		Quaternion rotation = SetRotation(vector);
		_lastDir = vector - _center;
		if (IsActive)
		{
			Draw(vector, _center, rotation);
			SetCirclePos(uiSprite_innerCircle, vector);
			if (!_reached && _lastDir.magnitude > SlideThreshold)
			{
				_reached = true;
				Singleton<SignalManager>.Get().Find<Signal_Input__LStickSlideMove>()?.Invoke(0);
			}
			else if (_reached && _lastDir.magnitude <= SlideThreshold)
			{
				_reached = false;
			}
		}
	}

	private void OnTouchEnd(InControl.Touch touch)
	{
		if (currentTouch == touch)
		{
			currentTouch = null;
			_mesh.Clear();
			HideCircles();
			_reached = false;
			_length = 0f;
		}
	}

	private void OnInit()
	{
		HideCircles();
		_mFilter = gameObject.GetComponent<MeshFilter>();
		if (_mFilter == null)
		{
			_mFilter = gameObject.AddComponent<MeshFilter>();
		}
		_mRenderer = gameObject.GetComponent<MeshRenderer>();
		if (_mRenderer == null)
		{
			_mRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		_mRenderer.material = mat;
		_mesh = new Mesh();
		_mFilter.sharedMesh = _mesh;
		_vertices = new Vector3[density + 1];
		_uvs = new Vector2[density + 1];
		_triangles = new int[density * 3];
		_enable = true;
		_continuous = false;
		_combater = null;
		if (MonoSingleton<VGMain>.Valid())
		{
			_camera = MonoSingleton<VGMain>.Get().MainCamera;
		}
		_oriOuterRadius = outerRadius;
		ResetExpand();
	}

	private void Draw(Vector2 innerCenter, Vector2 outerCenter, Quaternion rotation)
	{
		DrawVertices(innerCenter, outerCenter, rotation);
		DrawUV();
		DrawTriangles();
	}

	private void DrawVertices(Vector2 innerCenter, Vector2 outerCenter, Quaternion rotation)
	{
		DrawCircleVertices(innerCenter, outerCenter, rotation);
		_mesh.vertices = _vertices;
	}

	private void DrawCircleVertices(Vector2 current, Vector2 center, Quaternion rotation)
	{
		current = TouchManager.ScreenToWorldPoint(current);
		center = TouchManager.ScreenToWorldPoint(center);
		float num = Vector2.Distance(current, center) / UISCALE + innerRadius - outerRadius;
		_deformParam = num / outerRadius;
		_vertices[0] = new Vector3(center.x, center.y, 0f);
		float num2 = MathF.PI * 2f / (float)density;
		float num3 = 0f;
		for (int i = 1; i < density + 1; i++)
		{
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			if (num > 0f && num5 > 0f)
			{
				if (num4 * outerRadius > 0f - innerRadius && num4 * outerRadius < innerRadius)
				{
					float num6 = (num - innerRadius) / outerRadius;
					float num7 = Mathf.Max(CurveFx(num4), Mathf.Sqrt(Mathf.Pow(innerRadius / outerRadius, 2f) - num4 * num4) + num6);
					Vector3 vector = new Vector3(num4, 0f - num7 - num5, 0f) * outerRadius * UISCALE;
					Vector3 vector2 = rotation * vector + _vertices[0];
					_vertices[i] = vector2;
				}
				else
				{
					float num8 = CurveFx(num4);
					Vector3 vector3 = new Vector3(num4, 0f - num8 - num5, 0f) * outerRadius * UISCALE;
					Vector3 vector4 = rotation * vector3 + _vertices[0];
					_vertices[i] = vector4;
				}
			}
			else
			{
				Vector3 vector5 = new Vector3(num4, 0f - num5, 0f) * outerRadius * UISCALE;
				Vector3 vector6 = rotation * vector5 + _vertices[0];
				_vertices[i] = vector6;
			}
			num3 += num2;
		}
	}

	private void DrawUV()
	{
		float num = MathF.PI * 2f / (float)density;
		float num2 = 0f;
		_uvs[0] = new Vector2(0.5f, 0.5f);
		for (int i = 1; i < density + 1; i++)
		{
			_uvs[i] = new Vector2(Mathf.Cos(num2), 0f - Mathf.Sin(num2)) * 0.5f + new Vector2(0.5f, 0.5f);
			num2 += num;
		}
		_mesh.uv = _uvs;
	}

	private void DrawTriangles()
	{
		for (int i = 0; i < density; i++)
		{
			int num = i * 3;
			_triangles[num] = 0;
			_triangles[num + 1] = i + 1;
			if (i == density - 1)
			{
				_triangles[num + 2] = 1;
			}
			else
			{
				_triangles[num + 2] = i + 2;
			}
		}
		_mesh.triangles = _triangles;
	}

	private void SetCirclePos(UI2DSprite uiSprite, Vector2 pos)
	{
		if (!GLMisc.GetActive(uiSprite))
		{
			GLMisc.SetActive(uiSprite, in_enable: true);
		}
		Vector3 position = TouchManager.ScreenToWorldPoint(pos);
		uiSprite.transform.position = position;
	}

	private Quaternion SetRotation(Vector3 pos)
	{
		Quaternion result = Quaternion.identity;
		float num = Vector3.Distance(pos, _center);
		if (num > 0f)
		{
			float num2 = 0f;
			num2 = ((!(pos.x < _center.x)) ? (Mathf.Acos((_center.y - pos.y) / num) / MathF.PI * 180f) : ((0f - Mathf.Acos((_center.y - pos.y) / num)) / MathF.PI * 180f));
			result = Quaternion.Euler(0f, 0f, num2);
		}
		return result;
	}

	private float CurveFx(float x)
	{
		float num = 0f;
		if (CurveType == ECurveType.Cosine)
		{
			return _deformParam * (Mathf.Cos(x * MathF.PI) + 1f) / 2f;
		}
		if (CurveType == ECurveType.Physic)
		{
			return _deformParam / (1f + Phy * x * x);
		}
		return _deformParam * Mathf.Exp((0f - Mathf.Pow(x, 2f)) / 2f / Mathf.Pow(Gs_c, 2f));
	}

	private void HideCircles()
	{
		if (GLMisc.GetActive(uiSprite_innerCircle))
		{
			GLMisc.SetActive(uiSprite_innerCircle, in_enable: false);
		}
		if (GLMisc.GetActive(uiSprite_outerCircle))
		{
			GLMisc.SetActive(uiSprite_outerCircle, in_enable: false);
		}
	}

	private void Expand()
	{
		outerRadius += _expansion;
		_expansion -= 0.004f;
		if (_expansion <= 0f)
		{
			ResetExpand();
		}
	}

	private void ResetExpand()
	{
		_expansion = 0.4f;
		outerRadius = _oriOuterRadius;
	}
}
