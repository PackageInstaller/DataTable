using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule.Operation;

public class ArrowAuxHint : AuxHintBase
{
	private static readonly int ARROW_HINT_TRIG = 12;

	protected MeshFilter mFilter;

	protected MeshRenderer mRenderer;

	protected Mesh mesh;

	private DCombater _owner;

	private Vector3[] _vertices;

	private Vector2[] _uvs;

	private int[] _triangles;

	private float _smooth0;

	private float _smooth1 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_MOVE_SENSITIVITY);

	private float _threshold = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_SWITCH_ANGLE) / 2f;

	private Transform _currentBody;

	public override void InitData(DCombater dc, OpHintGroup group)
	{
		base.InitData(dc, group);
	}

	protected override void Init()
	{
		base.Init();
		mFilter = gameObject.GetComponent<MeshFilter>();
		if (mFilter == null)
		{
			mFilter = gameObject.AddComponent<MeshFilter>();
		}
		mRenderer = gameObject.GetComponent<MeshRenderer>();
		if (mRenderer == null)
		{
			mRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		mesh = new Mesh();
		mFilter.sharedMesh = mesh;
	}

	private void DrawVertices(OpHintData data)
	{
		mesh.vertices = _vertices;
	}

	private void DrawUV(OpHintData data)
	{
		_uvs[0] = new Vector2(0.5f, 0f);
		_uvs[1] = new Vector2(0f, 0f);
		_uvs[2] = new Vector2(0f, 1f);
		_uvs[3] = new Vector2(0.5f, 1f);
		_uvs[4] = new Vector2(1f, 1f);
		_uvs[5] = new Vector2(1f, 0f);
		mesh.uv = _uvs;
	}

	private void DrawTriangles()
	{
		for (int i = 0; i < ARROW_HINT_TRIG / 3; i++)
		{
			_triangles[i * 3] = 0;
			_triangles[i * 3 + 1] = i + 1;
			_triangles[i * 3 + 2] = i + 2;
		}
		mesh.triangles = _triangles;
	}

	protected override void Draw(OpHintData data)
	{
		DrawVertices(data);
		DrawUV(data);
		DrawTriangles();
	}

	protected override void Move()
	{
		_angle = 0f;
		Transform transform = _owner.BindChar?.ActiveModel?.transform;
		if (transform == null)
		{
			return;
		}
		Vector2 vector = (_owner.InManual ? MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, _owner.BindChar) : Vector2.zero);
		if (vector != Vector2.zero)
		{
			Vector3 to = -MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(vector).normalized;
			_angle = Vector3.SignedAngle(base.transform.forward, to, base.transform.up);
			_sensitivity = _smooth1;
			return;
		}
		if (_currentBody != null)
		{
			_sensitivity = _smooth1;
		}
		else
		{
			_sensitivity = _smooth0;
		}
		float num = 0f;
		if (_mgr.HitPoint != null)
		{
			Vector3 to2 = _mgr.HitBody.position - transform.position;
			num = Vector3.SignedAngle(base.transform.forward, to2, base.transform.up);
		}
		else
		{
			num = Vector3.SignedAngle(base.transform.forward, transform.forward, base.transform.up);
		}
		if (_currentBody != _mgr.HitPoint || Mathf.Abs(num) > _threshold)
		{
			_currentBody = _mgr.HitPoint;
			_angle = num;
		}
	}

	private void FixAngle()
	{
		Move();
		transform.Rotate(0f, _angle, 0f);
		_angle = 0f;
	}

	protected override void Dispose()
	{
		base.Dispose();
		mesh.Clear();
	}
}
