using UnityEngine;

public class TaskCompassSegment : MonoBehaviour
{
	private static readonly float _SEGMENT_WIDTH = 1f;

	public MeshFilter MF;

	public MeshRenderer MR;

	public Texture Texture;

	private Vector3[] _vertices = new Vector3[4];

	private Vector2[] _uvs = new Vector2[4];

	private void Awake()
	{
		MF.sharedMesh = new Mesh();
		MF.sharedMesh.MarkDynamic();
	}

	public void UpdateContent(Vector3 in_startPos, Vector3 in_endPos)
	{
		Mesh sharedMesh = MF.sharedMesh;
		Vector3 laserBegin = new Vector3(in_startPos.x, 0.1f, in_startPos.z);
		Vector3 laserEnd = new Vector3(in_endPos.x, laserBegin.y, in_endPos.z);
		BuildVertices(ref laserBegin, ref laserEnd);
		BuildUVs();
		sharedMesh.vertices = _vertices;
		sharedMesh.uv = _uvs;
		sharedMesh.triangles = new int[6] { 0, 3, 2, 0, 2, 1 };
	}

	private void BuildVertices(ref Vector3 laserBegin, ref Vector3 laserEnd)
	{
		Vector3 vector = laserEnd - laserBegin;
		vector.Set(vector.x, 0f, vector.z);
		vector.Normalize();
		vector.Set(vector.z, vector.y, -1f * vector.x);
		vector = vector * _SEGMENT_WIDTH / 2f;
		_vertices[0].Set(laserBegin.x + vector.x, laserBegin.y, laserBegin.z + vector.z);
		_vertices[1].Set(laserEnd.x + vector.x, laserEnd.y, laserEnd.z + vector.z);
		_vertices[2].Set(laserEnd.x - vector.x, laserEnd.y, laserEnd.z - vector.z);
		_vertices[3].Set(laserBegin.x - vector.x, laserBegin.y, laserBegin.z - vector.z);
		Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
		for (int i = 0; i < _vertices.Length; i++)
		{
			_vertices[i] = worldToLocalMatrix.MultiplyPoint3x4(_vertices[i]);
		}
	}

	private void BuildUVs()
	{
		Vector2 one = Vector2.one;
		int num = 0 / (int)one.x;
		int num2 = 0 % (int)one.x;
		Vector2 vector = new Vector2((float)num2 / one.x, 1f - (float)num / one.y);
		Vector2 vector2 = new Vector2((float)(num2 + 1) / one.x, 1f - (float)(num + 1) / one.y);
		_uvs[0].Set(vector.x, vector2.y);
		_uvs[1].Set(vector2.x, vector2.y);
		_uvs[2].Set(vector2.x, vector.y);
		_uvs[3].Set(vector.x, vector.y);
	}
}
