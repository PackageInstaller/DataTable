using System.Linq;
using UnityEngine;

[ExecuteInEditMode]
public class PaintingData : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private Color[] _colors;

	[SerializeField]
	public MeshVertexColor savedColors;

	private Mesh meshStream;

	private bool enforcedColorChannels;

	public Color[] colors
	{
		get
		{
			return _colors;
		}
		set
		{
			enforcedColorChannels = _colors != null && (value == null || _colors.Length == value.Length);
			if (savedColors != null)
			{
				savedColors._colors = value;
			}
			_colors = value;
			Apply();
		}
	}

	private void Start()
	{
		if (savedColors != null)
		{
			colors = savedColors._colors;
		}
		Apply();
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

	public Mesh Apply(bool markNoLongerReadable = true)
	{
		SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
		if (component != null)
		{
			Mesh mesh = ApplyMeshData(component.sharedMesh, isSkinMesh: true);
			component.sharedMesh.SetColors(mesh.colors.ToList());
			return mesh;
		}
		MeshRenderer component2 = GetComponent<MeshRenderer>();
		MeshFilter component3 = GetComponent<MeshFilter>();
		if (component2 != null && component3 != null && component3.sharedMesh != null)
		{
			return component2.additionalVertexStreams = ApplyMeshData(component3.sharedMesh, isSkinMesh: false);
		}
		return null;
	}

	public Mesh ApplyMeshData(Mesh mesh, bool isSkinMesh, bool markNoLongerReadable = false)
	{
		int vertexCount = mesh.vertexCount;
		Mesh mesh2 = meshStream;
		if (mesh2 == null || vertexCount != mesh2.vertexCount)
		{
			if (mesh2 != null)
			{
				Object.DestroyImmediate(mesh2);
			}
			mesh2 = new Mesh();
			mesh2.vertices = new Vector3[mesh.vertexCount];
			mesh2.vertices = mesh.vertices;
			mesh2.MarkDynamic();
			mesh2.triangles = mesh.triangles;
			meshStream = mesh2;
			mesh2.hideFlags = HideFlags.HideAndDontSave;
		}
		if (_colors != null && _colors.Length == vertexCount)
		{
			mesh2.colors = _colors;
		}
		else
		{
			mesh2.colors = null;
		}
		if (!Application.isPlaying || Application.isEditor)
		{
			markNoLongerReadable = false;
		}
		mesh2.UploadMeshData(markNoLongerReadable);
		return mesh2;
	}

	private void EnforceOriginalMeshHasColors(Mesh stream)
	{
		if (enforcedColorChannels)
		{
			return;
		}
		enforcedColorChannels = true;
		SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
		if (component != null)
		{
			Color[] array = component.sharedMesh.colors;
			if (stream != null && stream.colors.Length != 0 && (array == null || array.Length == 0))
			{
				component.sharedMesh.colors = stream.colors;
			}
			return;
		}
		MeshFilter component2 = GetComponent<MeshFilter>();
		Color[] array2 = component2.sharedMesh.colors;
		if (stream != null && stream.colors.Length != 0 && (array2 == null || array2.Length == 0))
		{
			component2.sharedMesh.colors = stream.colors;
		}
	}
}
