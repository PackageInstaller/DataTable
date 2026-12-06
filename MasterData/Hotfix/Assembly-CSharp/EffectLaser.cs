using Framework.Helper;
using UnityEngine;

public class EffectLaser : EffectSegment
{
	private Vector2 _tiles;

	private AnimationCurve _frameCurve;

	private AnimationCurve _alphaCurve;

	private float _width;

	private Vector2 _speed;

	private Transform _laser;

	private Vector3 _beginPos;

	private float _timeElapse;

	private Vector2 _timeScroll;

	private int _colorName;

	private Vector3[] _vertices;

	private Vector2[] _uvs;

	public override void Init(CommonEffect effect)
	{
		_tiles = effect.laserTiles;
		_frameCurve = effect.laserFrameCurve;
		_alphaCurve = effect.laserAlphaCurve;
		_width = effect.laserWidth;
		_speed = effect.laserSpeed;
		GameObject gameObject = new GameObject("laser");
		_laser = gameObject.transform;
		Misc.SetParent(_laser, transform);
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		meshFilter.sharedMesh = new Mesh();
		meshFilter.sharedMesh.MarkDynamic();
		gameObject.AddComponent<MeshRenderer>().sharedMaterial = new Material(effect.laserShader)
		{
			mainTexture = effect.laserTex
		};
		_colorName = Shader.PropertyToID("_TintColor");
		_vertices = new Vector3[8];
		_uvs = new Vector2[8];
		_beginPos = _laser.position;
	}

	public override void Tick(float deltaTime)
	{
		_timeElapse += deltaTime;
		_timeScroll += deltaTime * _speed;
		BuildLaser();
	}

	private void BuildLaser()
	{
		Mesh sharedMesh = _laser.GetComponent<MeshFilter>().sharedMesh;
		Vector3 laserBegin = _beginPos;
		Vector3 laserEnd = _laser.position;
		BuildVertices(ref laserBegin, ref laserEnd);
		BuildUVs();
		sharedMesh.vertices = _vertices;
		sharedMesh.uv = _uvs;
		sharedMesh.triangles = new int[12]
		{
			0, 3, 2, 0, 2, 1, 4, 7, 6, 4,
			6, 5
		};
		Material sharedMaterial = _laser.GetComponent<MeshRenderer>().sharedMaterial;
		sharedMaterial.mainTextureOffset = -_timeScroll;
		if (_colorName != 0)
		{
			Color color = sharedMaterial.GetColor(_colorName);
			color.a = _alphaCurve.Evaluate(_timeElapse);
			sharedMaterial.SetColor(_colorName, color);
		}
	}

	private void BuildVertices(ref Vector3 laserBegin, ref Vector3 laserEnd)
	{
		_vertices[0].Set(laserBegin.x, laserBegin.y - _width / 2f, laserBegin.z);
		_vertices[1].Set(laserEnd.x, laserEnd.y - _width / 2f, laserEnd.z);
		_vertices[2].Set(laserEnd.x, laserEnd.y + _width / 2f, laserEnd.z);
		_vertices[3].Set(laserBegin.x, laserBegin.y + _width / 2f, laserBegin.z);
		_vertices[4].Set(laserBegin.x, laserBegin.y, laserBegin.z - _width / 2f);
		_vertices[5].Set(laserEnd.x, laserEnd.y, laserEnd.z - _width / 2f);
		_vertices[6].Set(laserEnd.x, laserEnd.y, laserEnd.z + _width / 2f);
		_vertices[7].Set(laserBegin.x, laserBegin.y, laserBegin.z + _width / 2f);
		Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
		for (int i = 0; i < _vertices.Length; i++)
		{
			_vertices[i] = worldToLocalMatrix.MultiplyPoint3x4(_vertices[i]);
		}
	}

	private void BuildUVs()
	{
		int num = (int)_frameCurve.Evaluate(_timeElapse);
		int num2 = num / (int)_tiles.x;
		int num3 = num % (int)_tiles.x;
		Vector2 vector = new Vector2((float)num3 / _tiles.x, 1f - (float)num2 / _tiles.y);
		Vector2 vector2 = new Vector2((float)(num3 + 1) / _tiles.x, 1f - (float)(num2 + 1) / _tiles.y);
		_uvs[0].Set(vector.x, vector2.y);
		_uvs[1].Set(vector2.x, vector2.y);
		_uvs[2].Set(vector2.x, vector.y);
		_uvs[3].Set(vector.x, vector.y);
		_uvs[4].Set(vector.x, vector2.y);
		_uvs[5].Set(vector2.x, vector2.y);
		_uvs[6].Set(vector2.x, vector.y);
		_uvs[7].Set(vector.x, vector.y);
	}
}
