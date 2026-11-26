using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.Avatar;

public class GeometrySelector : MonoBehaviour
{
	[HideInInspector]
	public MeshHideAsset meshAsset;

	public BitArray selectedTriangles;

	public bool visualizeNormals;

	public float normalsLength = 0.1f;

	public Color32 normalsColor = Color.white;

	private Mesh _sharedMesh;

	public Color32 occlusionColor = Color.white;

	public bool occlusionWireframe = true;

	private Mesh _occlusionMesh;

	private MeshRenderer _meshRenderer;

	private MeshCollider _meshCollider;

	private Material[] _Materials;

	private Shader _Shader;

	public Mesh sharedMesh
	{
		get
		{
			return _sharedMesh;
		}
		set
		{
			if (_sharedMesh != null)
			{
				AssetManager.Instance.DestroyNewAsset(_sharedMesh);
			}
			_sharedMesh = AssetManager.Instance.Instantiate("GeometrySelector", value);
			Initialize();
		}
	}

	public Mesh occlusionMesh
	{
		get
		{
			return _occlusionMesh;
		}
		set
		{
			_occlusionMesh = value;
		}
	}

	public MeshRenderer meshRenderer => _meshRenderer;

	public MeshCollider meshCollider => _meshCollider;

	public void Initialize()
	{
		gameObject.name = "GeometrySelector";
		if (_sharedMesh == null)
		{
			_ = Debug.isDebugBuild;
			return;
		}
		if (meshAsset != null && meshAsset.asset.meshData.rootBoneHash == AvatarUtils.StringToHash("Global"))
		{
			gameObject.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
		}
		gameObject.transform.hideFlags = HideFlags.HideInInspector | HideFlags.NotEditable;
		if (selectedTriangles == null)
		{
			selectedTriangles = new BitArray(_sharedMesh.triangles.Length / 3);
		}
		if (!gameObject.GetComponent<MeshFilter>())
		{
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			meshFilter.mesh = _sharedMesh;
			meshFilter.hideFlags = HideFlags.HideInInspector;
		}
		if (!gameObject.GetComponent<MeshRenderer>())
		{
			_meshRenderer = gameObject.AddComponent<MeshRenderer>();
			_meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			_meshRenderer.receiveShadows = false;
			_meshRenderer.hideFlags = HideFlags.HideInInspector;
		}
		if (!gameObject.GetComponent<MeshCollider>())
		{
			_meshCollider = gameObject.AddComponent<MeshCollider>();
			_meshCollider.convex = false;
			_meshCollider.sharedMesh = _sharedMesh;
			_meshCollider.hideFlags = HideFlags.HideInInspector;
		}
		if (GraphicsSettings.renderPipelineAsset == null)
		{
			_Shader = Shader.Find("Standard");
		}
		else
		{
			_Shader = Shader.Find("Unlit/Color");
		}
		if (_Materials == null && _Shader != null)
		{
			_Materials = new Material[2];
			_Materials[1] = AssetManager.Instance.NewMaterial("GeometrySelector 1", _Shader);
			_Materials[1].name = "Selected";
			_Materials[1].color = Color.red;
			_Materials[0] = AssetManager.Instance.NewMaterial("GeometrySelector 0", _Shader);
			_Materials[0].name = "UnSelected";
			_Materials[0].color = Color.gray;
			_sharedMesh.subMeshCount = 2;
			_meshRenderer.sharedMaterials = _Materials;
			_meshRenderer.sharedMaterials[0].hideFlags = HideFlags.HideInInspector;
			_meshRenderer.sharedMaterials[1].hideFlags = HideFlags.HideInInspector;
		}
	}

	public void InitializeFromMeshData(MeshData meshData)
	{
		if (meshData == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("InitializeFromMeshData: meshData is null!");
			}
			return;
		}
		_sharedMesh = AssetManager.Instance.NewMesh("GeometrySelector");
		_sharedMesh.subMeshCount = 1;
		_sharedMesh.vertices = meshData.vertices;
		_sharedMesh.normals = meshData.normals;
		_sharedMesh.tangents = meshData.tangents;
		_sharedMesh.uv = meshData.uv;
		_sharedMesh.uv2 = meshData.uv2;
		_sharedMesh.uv3 = meshData.uv3;
		_sharedMesh.uv4 = meshData.uv4;
		_sharedMesh.colors32 = meshData.colors32;
		_sharedMesh.SetTriangles(meshData.submeshes[meshAsset.asset.subMeshIndex].triangles, 0);
		_sharedMesh.RecalculateBounds();
		Initialize();
	}

	public void SelectAll()
	{
		if (!(_sharedMesh == null) && selectedTriangles != null)
		{
			selectedTriangles.SetAll(value: true);
			UpdateSelectionMesh();
		}
	}

	public void Invert()
	{
		if (!(_sharedMesh == null))
		{
			selectedTriangles = selectedTriangles.Not();
			UpdateSelectionMesh();
		}
	}

	public void ClearAll()
	{
		if (selectedTriangles != null)
		{
			selectedTriangles.SetAll(value: false);
			UpdateSelectionMesh();
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
	}

	public void UpdateSelectionMesh()
	{
		int[] array = new int[AvatarUtils.GetCardinality(selectedTriangles) * 3];
		int num = 0;
		int[] triangles = sharedMesh.triangles;
		for (int i = 0; i < selectedTriangles.Length; i++)
		{
			if (selectedTriangles.get_Item(i))
			{
				array[num] = triangles[i * 3];
				array[num + 1] = triangles[i * 3 + 1];
				array[num + 2] = triangles[i * 3 + 2];
				num += 3;
			}
		}
		sharedMesh.SetTriangles(array, 1);
	}

	public void UpdateFromTexture(Texture2D tex)
	{
		if (_sharedMesh == null)
		{
			return;
		}
		if (_sharedMesh.uv == null)
		{
			_ = Debug.isDebugBuild;
			return;
		}
		if (selectedTriangles == null)
		{
			_ = Debug.isDebugBuild;
			return;
		}
		for (int i = 0; i < meshAsset.asset.meshData.submeshes[0].triangles.Length; i += 3)
		{
			bool value = false;
			Vector2 vector = default;
			for (int j = 0; j < 3; j++)
			{
				int num = meshAsset.asset.meshData.submeshes[0].triangles[i + j];
				vector += meshAsset.asset.meshData.uv[num];
				int x = Mathf.FloorToInt(meshAsset.asset.meshData.uv[num].x * (float)tex.width);
				int y = Mathf.FloorToInt(meshAsset.asset.meshData.uv[num].y * (float)tex.height);
				if (tex.GetPixel(x, y).grayscale > 0.5f)
				{
					value = true;
				}
			}
			vector /= 3f;
			int x2 = Mathf.FloorToInt(vector.x * (float)tex.width);
			int y2 = Mathf.FloorToInt(vector.y * (float)tex.height);
			if (tex.GetPixel(x2, y2).grayscale > 0.5f)
			{
				value = true;
			}
			selectedTriangles.set_Item(i / 3, value);
		}
		UpdateSelectionMesh();
	}

	public void CreateOcclusionMesh(MeshHideAsset meshHide)
	{
		if (meshHide == null)
		{
			return;
		}
		CreateOcclusionMesh(meshHide.asset.meshData);
		int[] triangles = _occlusionMesh.GetTriangles(0);
		BitArray bitArray = meshHide.triangleFlags[meshHide.asset.subMeshIndex];
		List<int> list = new List<int>();
		if (bitArray.Length * 3 != triangles.Length)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("BitArray length does not match Triangle length!");
			}
			return;
		}
		for (int i = 0; i < bitArray.Length; i++)
		{
			if (bitArray.get_Item(i))
			{
				int num = i * 3;
				list.Add(triangles[num]);
				list.Add(triangles[num + 1]);
				list.Add(triangles[num + 2]);
			}
		}
		_occlusionMesh.SetTriangles(list, 0);
	}

	public void CreateOcclusionMesh(MeshData meshData)
	{
		if (!(meshData == null))
		{
			if (_occlusionMesh == null)
			{
				_occlusionMesh = AssetManager.Instance.NewMesh("GeometrySelector-CreateOcclusionMesh");
			}
			else
			{
				_occlusionMesh.Clear();
			}
			_occlusionMesh.subMeshCount = meshData.subMeshCount;
			_occlusionMesh.vertices = meshData.vertices;
			_occlusionMesh.normals = meshData.normals;
			_occlusionMesh.tangents = meshData.tangents;
			_occlusionMesh.uv = meshData.uv;
			_occlusionMesh.uv2 = meshData.uv2;
			_occlusionMesh.uv3 = meshData.uv3;
			_occlusionMesh.uv4 = meshData.uv4;
			_occlusionMesh.colors32 = meshData.colors32;
			_occlusionMesh.triangles = new int[0];
			_occlusionMesh.subMeshCount = meshData.subMeshCount;
			for (int i = 0; i < meshData.subMeshCount; i++)
			{
				occlusionMesh.SetTriangles(meshData.submeshes[i].triangles, i);
			}
		}
	}

	public void UpdateOcclusionMesh(MeshData meshData, float offset, Vector3 pos, Vector3 rot, Vector3 s)
	{
		CreateOcclusionMesh(meshData);
		UpdateOcclusionMesh(offset, pos, rot, s);
	}

	public void UpdateOcclusionMesh(MeshHideAsset meshHide, float offset, Vector3 pos, Vector3 rot, Vector3 s)
	{
		CreateOcclusionMesh(meshHide);
		UpdateOcclusionMesh(offset, pos, rot, s);
	}

	private void UpdateOcclusionMesh(float offset, Vector3 pos, Vector3 rot, Vector3 s)
	{
		if (!Mathf.Approximately(offset, 0f) || !(rot == Vector3.zero) || !(pos == Vector3.zero) || !(s == Vector3.one))
		{
			Quaternion q = Quaternion.Euler(rot);
			Matrix4x4 matrix4x = Matrix4x4.TRS(pos, q, s);
			Vector3[] vertices = _occlusionMesh.vertices;
			Vector3[] normals = _occlusionMesh.normals;
			Vector3[] array = new Vector3[_occlusionMesh.vertexCount];
			for (int i = 0; i < _occlusionMesh.vertexCount; i++)
			{
				array[i] = vertices[i] + normals[i].normalized * offset;
				array[i] = matrix4x.MultiplyPoint3x4(array[i]);
			}
			_occlusionMesh.vertices = array;
		}
	}

	private void OnDrawGizmos()
	{
		if (_occlusionMesh != null)
		{
			Gizmos.color = occlusionColor;
			if (occlusionWireframe)
			{
				Gizmos.DrawWireMesh(_occlusionMesh);
			}
			else
			{
				Gizmos.DrawMesh(_occlusionMesh);
			}
		}
		if (visualizeNormals)
		{
			Matrix4x4 localToWorldMatrix = gameObject.transform.localToWorldMatrix;
			Vector3[] vertices = sharedMesh.vertices;
			Vector3[] normals = sharedMesh.normals;
			Gizmos.color = normalsColor;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = localToWorldMatrix.MultiplyPoint3x4(vertices[i]);
				normals[i] = localToWorldMatrix.MultiplyPoint3x4(normals[i]) * normalsLength;
				Gizmos.DrawLine(vertices[i], vertices[i] + normals[i]);
			}
		}
	}
}
