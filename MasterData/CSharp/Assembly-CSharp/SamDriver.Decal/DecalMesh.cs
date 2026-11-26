using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace SamDriver.Decal;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class DecalMesh : MonoBehaviour
{
	public DecalAsset DecalAsset;

	public float Opacity = 1f;

	public float ZFadeDistance = 0.1f;

	public float MinAngleFadeDegrees = 83f;

	public float MaxAngleFadeDegrees = 85f;

	public bool IsFlipU;

	public bool IsFlipV;

	public int DrawOrder;

	public bool ShouldUseSceneStaticMeshes = true;

	public List<MeshFilter> MeshesToProjectAgainst = new List<MeshFilter>();

	public bool ShouldReprojectOnMove;

	public LayerMask layerMask;

	public Material material;

	public float shift = 0.001f;

	public float terrainStep = 1f;

	public float minSkipAngle = 80f;

	public float minNormalDiff = 0.01f;

	public Vector4 tillingAndOffset = new Vector4(1f, 1f, 0f, 0f);

	public Vector3[] vertices;

	public Vector3[] normals;

	public Vector2[] uvs;

	public int[] triangles;

	public string errorInfo;

	private MeshProjection projectionInProgress;

	[SerializeField]
	private Vector3 positionOfProjection;

	[SerializeField]
	private Vector3 scaleOfProjection;

	[SerializeField]
	private Quaternion rotationOfProjection;

	[SerializeField]
	private bool isMeshUnprojected;

	private MeshFilter _meshFilter;

	private MeshRenderer _meshRenderer;

	private MaterialPropertyBlock materialPropertyBlock;

	private static int boundsID = Shader.PropertyToID("_Bounds");

	private static int opacityID = Shader.PropertyToID("_Opacity");

	private static int zFadeStartID = Shader.PropertyToID("_ZFadeStart");

	private static int minAngleFadeRadiansID = Shader.PropertyToID("_MinAngleFadeRadians");

	private static int maxAngleFadeRadiansID = Shader.PropertyToID("_MaxAngleFadeRadians");

	private static int flipUID = Shader.PropertyToID("_FlipU");

	private static int flipVID = Shader.PropertyToID("_FlipV");

	private static int zNudgeID = Shader.PropertyToID("_ZNudge");

	public bool IsAwaitingProjectionResult
	{
		get
		{
			if (projectionInProgress != null)
			{
				return projectionInProgress.InProgress;
			}
			return false;
		}
	}

	public bool HasTransformChangedSinceProjection
	{
		get
		{
			if (!(positionOfProjection != transform.position) && !(scaleOfProjection != transform.localScale))
			{
				return rotationOfProjection != transform.rotation;
			}
			return true;
		}
	}

	public MeshFilter meshFilter
	{
		get
		{
			if (_meshFilter == null)
			{
				_meshFilter = GetComponent<MeshFilter>();
			}
			return _meshFilter;
		}
	}

	private MeshRenderer meshRenderer
	{
		get
		{
			if (_meshRenderer == null)
			{
				_meshRenderer = GetComponent<MeshRenderer>();
			}
			return _meshRenderer;
		}
	}

	public bool IsGeneratedMeshEmpty
	{
		get
		{
			if (!(meshFilter.sharedMesh == null))
			{
				return meshFilter.sharedMesh.vertexCount == 0;
			}
			return true;
		}
	}

	public bool CanScaleToMatchDecal
	{
		get
		{
			if (DecalAsset != null)
			{
				return !DecalAsset.HasAnyZeroSizedDimensions;
			}
			return false;
		}
	}

	public bool HasDecalAsset => DecalAsset != null;

	public bool HasZeroDimensionsOnDecalAsset
	{
		get
		{
			if (DecalAsset != null)
			{
				return DecalAsset.HasAnyZeroSizedDimensions;
			}
			return false;
		}
	}

	public bool HasMeshToProjectAgainst
	{
		get
		{
			using (IEnumerator<MeshFilter> enumerator = WorldMeshFilters().GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					_ = enumerator.Current;
					return true;
				}
			}
			using (IEnumerator<Terrain> enumerator2 = WorldTerrains().GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					_ = enumerator2.Current;
					return true;
				}
			}
			return false;
		}
	}

	private void OnEnable()
	{
		materialPropertyBlock = new MaterialPropertyBlock();
		SetupMaterialPropertyBlock();
		BuildMesh();
		errorInfo = GetErrorInfo();
	}

	private void OnDisable()
	{
		if (projectionInProgress != null)
		{
			projectionInProgress.Abort();
			projectionInProgress = null;
		}
		AssetManager.Instance.DestroyNewAsset(meshFilter.sharedMesh);
	}

	private void EnforcePositiveScale()
	{
		if (transform.localScale.x < 0f)
		{
			transform.localScale = new Vector3(transform.localScale.x * -1f, transform.localScale.y, transform.localScale.z);
		}
		if (transform.localScale.y < 0f)
		{
			transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * -1f, transform.localScale.z);
		}
		if (transform.localScale.z < 0f)
		{
			transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z * -1f);
		}
	}

	public void SetupMaterialPropertyBlock()
	{
		if (!(material == null))
		{
			meshRenderer.sharedMaterial = material;
			meshRenderer.sortingOrder = DrawOrder;
		}
	}

	public void ScaleToMatchDecalBoundsRatio()
	{
		if (DecalAsset == null)
		{
			Debug.LogError("DecalMesh cannot scale to match decal when it doesn't have a DecalAsset.");
			return;
		}
		if (DecalAsset.HasAnyZeroSizedDimensions)
		{
			Debug.LogError("DecalMesh cannot scale to match a DecalAsset with zero width or height.");
		}
		EnforcePositiveScale();
		Vector3 localScale = transform.localScale;
		float num = DecalAsset.TexelsWidth / DecalAsset.TexelsHeight;
		if (localScale.x / localScale.y > num)
		{
			localScale.x = num * localScale.y;
		}
		else
		{
			localScale.y = localScale.x / num;
		}
		transform.localScale = localScale;
	}

	public void GenerateSimpleQuadMesh()
	{
		EnforcePositiveScale();
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Vector3> list3 = new List<Vector3>();
		List<Vector4> list4 = new List<Vector4>();
		Float2[] centeredUnitSquareCorners = Square.CenteredUnitSquareCorners;
		for (int i = 0; i < centeredUnitSquareCorners.Length; i++)
		{
			Float2 @float = centeredUnitSquareCorners[i];
			list.Add(new Vector3(@float.x, @float.y, -0.5f));
			list2.Add(new Vector2(@float.x + 0.5f, @float.y + 0.5f));
			list3.Add(Vector3.back);
			list4.Add(new Vector4(1f, 0f, 0f, -1f));
		}
		int[] array = new int[6] { 0, 2, 1, 0, 3, 2 };
		Mesh mesh = AssetManager.Instance.NewMesh("BuildMesh SimpleQuad");
		mesh.vertices = list.ToArray();
		mesh.normals = list3.ToArray();
		mesh.tangents = list4.ToArray();
		mesh.uv = list2.ToArray();
		mesh.triangles = array;
		meshFilter.sharedMesh = mesh;
		isMeshUnprojected = true;
	}

	public void GenerateProjectedMeshImmediate()
	{
		if (!HasMeshToProjectAgainst)
		{
			Debug.LogError("Projecting a DecalMesh requires at least one target mesh to project against.");
			return;
		}
		EnforcePositiveScale();
		Mesh mesh = MeshProjection.GenerateProjectedDecalMesh(WorldMeshFilters(), WorldTerrains(), transform, tillingAndOffset, shift, terrainStep, minSkipAngle, minNormalDiff);
		isMeshUnprojected = false;
		positionOfProjection = transform.position;
		scaleOfProjection = transform.localScale;
		rotationOfProjection = transform.rotation;
		vertices = mesh.vertices;
		normals = mesh.normals;
		uvs = mesh.uv;
		triangles = mesh.triangles;
		BuildMesh();
		errorInfo = GetErrorInfo();
		if (errorInfo != null)
		{
			Debug.LogError("DecalMesh  " + gameObject.name + "  error:" + errorInfo);
		}
	}

	public string GetErrorInfo()
	{
		string text = null;
		if (meshFilter.sharedMesh != null && meshFilter.sharedMesh.vertexCount > 1000)
		{
			text = "顶点数超过1000";
		}
		if (transform.localScale.z > 1f)
		{
			text = ((text != null) ? (text + "，transform的z值超过1") : "transform的z值超过1");
		}
		return text;
	}

	public void GenerateProjectedMeshDelayed(bool expectToTakeMoreThanFourFrames = false)
	{
		if (projectionInProgress == null)
		{
			if (!HasMeshToProjectAgainst)
			{
				Debug.LogError("Projecting a DecalMesh requires at least one target mesh to project against.");
				return;
			}
			EnforcePositiveScale();
			projectionInProgress = new MeshProjection(WorldMeshFilters(), transform, expectToTakeMoreThanFourFrames);
			projectionInProgress.Begin();
			positionOfProjection = transform.position;
			scaleOfProjection = transform.localScale;
			rotationOfProjection = transform.rotation;
		}
	}

	private void BuildMesh()
	{
		Mesh mesh = AssetManager.Instance.NewMesh("DecalMesh BuildMesh");
		mesh.vertices = vertices;
		mesh.normals = normals;
		mesh.uv = uvs;
		mesh.triangles = triangles;
		mesh.RecalculateTangents();
		meshFilter.sharedMesh = mesh;
	}

	private void ReceiveProjectionResult()
	{
		meshFilter.sharedMesh = projectionInProgress.Complete();
		projectionInProgress = null;
		isMeshUnprojected = false;
	}

	private IEnumerable<MeshFilter> WorldMeshFilters()
	{
		if (ShouldUseSceneStaticMeshes)
		{
			Vector3 decalCenter = transform.position;
			float decalRadiusSquared = (transform.TransformPoint(Vector3.one * 0.5f) - decalCenter).sqrMagnitude;
			Object[] array = Object.FindObjectsOfType(typeof(MeshFilter));
			for (int i = 0; i < array.Length; i++)
			{
				MeshFilter meshFilter = (MeshFilter)array[i];
				int num = 1 << meshFilter.gameObject.layer;
				if ((layerMask.value & num) != 0 && !meshFilter.gameObject.TryGetComponent<DecalMesh>(out var _) && (bool)meshFilter.sharedMesh)
				{
					Bounds bounds = meshFilter.sharedMesh.bounds;
					Vector3 vector = meshFilter.transform.TransformPoint(bounds.center);
					float sqrMagnitude = (meshFilter.transform.TransformPoint(bounds.max) - vector).sqrMagnitude;
					if ((vector - decalCenter).sqrMagnitude < decalRadiusSquared + sqrMagnitude)
					{
						yield return meshFilter;
					}
				}
			}
			yield break;
		}
		foreach (MeshFilter item in MeshesToProjectAgainst)
		{
			yield return item;
		}
	}

	private IEnumerable<Terrain> WorldTerrains()
	{
		Vector3 decalCenter = transform.position;
		float decalRadiusSquared = (transform.TransformPoint(Vector3.one * 0.5f) - decalCenter).sqrMagnitude;
		Terrain[] array = Object.FindObjectsOfType<Terrain>();
		Terrain[] array2 = array;
		foreach (Terrain terrain in array2)
		{
			int num = 1 << terrain.gameObject.layer;
			if ((layerMask.value & num) != 0 && !(terrain.terrainData == null))
			{
				Vector3 size = terrain.terrainData.size;
				Vector3 vector = terrain.transform.position + size * 0.5f;
				float sqrMagnitude = (size * 0.5f).sqrMagnitude;
				if ((vector - decalCenter).sqrMagnitude <= decalRadiusSquared + sqrMagnitude)
				{
					yield return terrain;
				}
			}
		}
	}
}
