using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.TaT.Tools.Unity.VertexPainter;

[ExecuteInEditMode]
public class VertexInstanceStream : MonoBehaviour
{
	public bool keepRuntimeData;

	[HideInInspector]
	[SerializeField]
	private Color[] _colors;

	[HideInInspector]
	[SerializeField]
	private List<Vector4> _uv0;

	[HideInInspector]
	[SerializeField]
	private List<Vector4> _uv1;

	[HideInInspector]
	[SerializeField]
	private List<Vector4> _uv2;

	[HideInInspector]
	[SerializeField]
	private List<Vector4> _uv3;

	[HideInInspector]
	[SerializeField]
	private Vector3[] _positions;

	[HideInInspector]
	[SerializeField]
	private Vector3[] _normals;

	[HideInInspector]
	[SerializeField]
	private Vector4[] _tangents;

	private bool enforcedColorChannels;

	private Mesh meshStream;

	public Color[] colors
	{
		get
		{
			return _colors;
		}
		set
		{
			enforcedColorChannels = _colors != null && (value == null || _colors.Length == value.Length);
			_colors = value;
			Apply();
		}
	}

	public List<Vector4> uv0
	{
		get
		{
			return _uv0;
		}
		set
		{
			_uv0 = value;
			Apply();
		}
	}

	public List<Vector4> uv1
	{
		get
		{
			return _uv1;
		}
		set
		{
			_uv1 = value;
			Apply();
		}
	}

	public List<Vector4> uv2
	{
		get
		{
			return _uv2;
		}
		set
		{
			_uv2 = value;
			Apply();
		}
	}

	public List<Vector4> uv3
	{
		get
		{
			return _uv3;
		}
		set
		{
			_uv3 = value;
			Apply();
		}
	}

	public Vector3[] positions
	{
		get
		{
			return _positions;
		}
		set
		{
			_positions = value;
			Apply();
		}
	}

	public Vector3[] normals
	{
		get
		{
			return _normals;
		}
		set
		{
			_normals = value;
			Apply();
		}
	}

	public Vector4[] tangents
	{
		get
		{
			return _tangents;
		}
		set
		{
			_tangents = value;
			Apply();
		}
	}

	private void Start()
	{
		Apply(!keepRuntimeData);
		if (keepRuntimeData)
		{
			MeshFilter component = GetComponent<MeshFilter>();
			_positions = component.sharedMesh.vertices;
		}
	}

	private void OnDestroy()
	{
		if (!Application.isPlaying)
		{
			MeshRenderer component = GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.additionalVertexStreams = null;
			}
		}
	}

	private void EnforceOriginalMeshHasColors(Mesh p1)
	{
		if (!enforcedColorChannels)
		{
			enforcedColorChannels = true;
			MeshFilter component = GetComponent<MeshFilter>();
			Color[] array = component.sharedMesh.colors;
			if (p1 != null && p1.colors.Length != 0 && (array == null || array.Length == 0))
			{
				component.sharedMesh.colors = p1.colors;
			}
		}
	}

	public Mesh Apply(bool p1 = true)
	{
		MeshRenderer component = GetComponent<MeshRenderer>();
		MeshFilter component2 = GetComponent<MeshFilter>();
		if (component != null && component2 != null && component2.sharedMesh != null)
		{
			int vertexCount = component2.sharedMesh.vertexCount;
			Mesh mesh = meshStream;
			if (mesh == null || vertexCount != mesh.vertexCount)
			{
				if (mesh != null)
				{
					Object.DestroyImmediate(mesh);
				}
				mesh = new Mesh();
				mesh.vertices = new Vector3[component2.sharedMesh.vertexCount];
				mesh.vertices = component2.sharedMesh.vertices;
				mesh.MarkDynamic();
				mesh.triangles = component2.sharedMesh.triangles;
				meshStream = mesh;
				mesh.hideFlags = HideFlags.HideAndDontSave;
			}
			if (_positions != null && _positions.Length == vertexCount)
			{
				mesh.vertices = _positions;
			}
			if (_normals != null && _normals.Length == vertexCount)
			{
				mesh.normals = _normals;
			}
			else
			{
				mesh.normals = null;
			}
			if (_tangents != null && _tangents.Length == vertexCount)
			{
				mesh.tangents = _tangents;
			}
			else
			{
				mesh.tangents = null;
			}
			if (_colors != null && _colors.Length == vertexCount)
			{
				mesh.colors = _colors;
			}
			else
			{
				mesh.colors = null;
			}
			if (_uv0 != null && _uv0.Count == vertexCount)
			{
				mesh.SetUVs(0, _uv0);
			}
			else
			{
				mesh.uv = null;
			}
			if (_uv1 != null && _uv1.Count == vertexCount)
			{
				mesh.SetUVs(1, _uv1);
			}
			else
			{
				mesh.uv2 = null;
			}
			if (_uv2 != null && _uv2.Count == vertexCount)
			{
				mesh.SetUVs(2, _uv2);
			}
			else
			{
				mesh.uv3 = null;
			}
			if (_uv3 != null && _uv3.Count == vertexCount)
			{
				mesh.SetUVs(3, _uv3);
			}
			else
			{
				mesh.uv4 = null;
			}
			EnforceOriginalMeshHasColors(mesh);
			if (!Application.isPlaying || Application.isEditor)
			{
				p1 = false;
			}
			mesh.UploadMeshData(p1);
			component.additionalVertexStreams = mesh;
			return mesh;
		}
		return null;
	}
}
