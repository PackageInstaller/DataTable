using System;
using System.Collections.Generic;
using UnityEngine;

namespace URPEffects;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class URPLensFlare : MonoBehaviour
{
	[Serializable]
	public class FlareSettings
	{
		public float RayPosition;

		public Material Material;

		[ColorUsage(true, true)]
		public Color Color;

		public bool MultiplyByLightColor;

		public Vector2 Size;

		public float Rotation;

		public bool AutoRotate;

		public bool CoronaRay;

		public FlareSettings()
		{
			RayPosition = 0f;
			Color = Color.white;
			MultiplyByLightColor = true;
			Size = new Vector2(0.3f, 0.3f);
			Rotation = 0f;
			AutoRotate = false;
			CoronaRay = false;
		}
	}

	[HideInInspector]
	[SerializeField]
	private MeshRenderer m_MeshRenderer;

	[HideInInspector]
	[SerializeField]
	private MeshFilter m_MeshFilter;

	[SerializeField]
	private Light m_Light;

	[Header("Global Settings")]
	public float OcclusionRadius = 1f;

	public float NearFadeStartDistance = 1f;

	public float NearFadeEndDistance = 3f;

	public float FarFadeStartDistance = 10f;

	public float FarFadeEndDistance = 50f;

	[SerializeField]
	[Header("Flare Element Settings")]
	public List<FlareSettings> Flares;

	private List<Color> PLHFNDMFBAG()
	{
		List<Color> list = new List<Color>();
		foreach (FlareSettings flare in Flares)
		{
			Color item = ((flare.MultiplyByLightColor && m_Light != null) ? (flare.Color * m_Light.color * m_Light.intensity) : flare.Color);
			list.Add(item);
			list.Add(item);
			list.Add(item);
			list.Add(item);
		}
		return list;
	}

	private Mesh MDMIMLGOCDI()
	{
		Mesh mesh = new Mesh();
		mesh.MarkDynamic();
		return mesh;
	}

	private List<Vector4> PPAMBNHENIL()
	{
		List<Vector4> list = new List<Vector4>();
		foreach (FlareSettings flare in Flares)
		{
			_ = flare;
			Vector4 item = new Vector4(NearFadeStartDistance, NearFadeEndDistance, FarFadeStartDistance, FarFadeEndDistance);
			list.Add(item);
			list.Add(item);
			list.Add(item);
			list.Add(item);
		}
		return list;
	}

	private void FKICBJBEBDK()
	{
		Material[] array = new Material[Flares.Count];
		int num = 0;
		foreach (FlareSettings flare in Flares)
		{
			array[num] = flare.Material;
			num++;
		}
		m_MeshRenderer.sharedMaterials = array;
	}

	private List<Vector4> ICBIDIEDHOA()
	{
		List<Vector4> list = new List<Vector4>();
		Vector3 position = transform.position;
		Vector4 item = new Vector4(position.x, position.y, position.z, OcclusionRadius);
		foreach (FlareSettings flare in Flares)
		{
			_ = flare;
			list.Add(item);
			list.Add(item);
			list.Add(item);
			list.Add(item);
		}
		return list;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
		Gizmos.DrawSphere(transform.position, OcclusionRadius);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, OcclusionRadius);
	}

	private List<Vector4> ABACOFCFLEO()
	{
		List<Vector4> list = new List<Vector4>();
		foreach (FlareSettings flare in Flares)
		{
			Vector4 item = new Vector4(flare.RayPosition, flare.AutoRotate ? (-1f) : Mathf.Abs(flare.Rotation), flare.Size.x, flare.Size.y);
			list.Add(item);
			list.Add(item);
			list.Add(item);
			list.Add(item);
		}
		return list;
	}

	private void OnValidate()
	{
		ENENBDMNBKF();
		FKICBJBEBDK();
	}

	private void ENENBDMNBKF()
	{
		Mesh sharedMesh = m_MeshFilter.sharedMesh;
		if (sharedMesh == null)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		foreach (FlareSettings flare in Flares)
		{
			if (flare.CoronaRay)
			{
				list.Add(new Vector3(-1f, 0f, 0f));
				list.Add(new Vector3(1f, 0f, 0f));
				list.Add(new Vector3(1f, 1f, 0f));
				list.Add(new Vector3(-1f, 1f, 0f));
			}
			else
			{
				list.Add(new Vector3(-1f, -1f, 0f));
				list.Add(new Vector3(1f, -1f, 0f));
				list.Add(new Vector3(1f, 1f, 0f));
				list.Add(new Vector3(-1f, 1f, 0f));
			}
		}
		sharedMesh.SetVertices(list);
		List<Vector2> list2 = new List<Vector2>();
		foreach (FlareSettings flare2 in Flares)
		{
			_ = flare2;
			list2.Add(new Vector2(0f, 1f));
			list2.Add(new Vector2(1f, 1f));
			list2.Add(new Vector2(1f, 0f));
			list2.Add(new Vector2(0f, 0f));
		}
		sharedMesh.SetUVs(0, list2);
		sharedMesh.SetColors(PLHFNDMFBAG());
		sharedMesh.SetUVs(1, ABACOFCFLEO());
		sharedMesh.SetUVs(2, ICBIDIEDHOA());
		sharedMesh.SetUVs(3, PPAMBNHENIL());
		sharedMesh.subMeshCount = Flares.Count;
		for (int i = 0; i < Flares.Count; i++)
		{
			sharedMesh.SetTriangles(new int[6]
			{
				i * 4,
				i * 4 + 1,
				i * 4 + 2,
				i * 4 + 2,
				i * 4 + 3,
				i * 4
			}, i);
		}
		Bounds bounds = sharedMesh.bounds;
		bounds.extents = new Vector3(OcclusionRadius, OcclusionRadius, OcclusionRadius);
		sharedMesh.bounds = bounds;
		sharedMesh.UploadMeshData(markNoLongerReadable: false);
	}

	private void Update()
	{
		if (Camera.main != null && m_Light != null)
		{
			transform.position = Camera.main.transform.position - m_Light.transform.forward * Camera.main.farClipPlane;
		}
		AFIGHNJNOOA();
	}

	private void AFIGHNJNOOA()
	{
		Mesh sharedMesh = m_MeshFilter.sharedMesh;
		if (!(sharedMesh == null))
		{
			sharedMesh.SetColors(PLHFNDMFBAG());
			sharedMesh.SetUVs(1, ABACOFCFLEO());
			sharedMesh.SetUVs(2, ICBIDIEDHOA());
			sharedMesh.SetUVs(3, PPAMBNHENIL());
			Bounds bounds = sharedMesh.bounds;
			bounds.extents = new Vector3(OcclusionRadius, OcclusionRadius, OcclusionRadius);
			sharedMesh.bounds = bounds;
			sharedMesh.name = "LensFlare (" + gameObject.name + ")";
		}
	}

	private void Start()
	{
		m_Light = GetComponent<Light>();
	}

	private void OnEnable()
	{
		ENENBDMNBKF();
	}

	private void Awake()
	{
		if (m_MeshFilter == null)
		{
			m_MeshFilter = GetComponent<MeshFilter>();
		}
		if (m_MeshRenderer == null)
		{
			m_MeshRenderer = GetComponent<MeshRenderer>();
		}
		m_Light = GetComponent<Light>();
		m_MeshFilter.hideFlags = HideFlags.None;
		m_MeshRenderer.hideFlags = HideFlags.None;
		if (Flares == null)
		{
			Flares = new List<FlareSettings>();
		}
		m_MeshFilter.mesh = MDMIMLGOCDI();
	}
}
