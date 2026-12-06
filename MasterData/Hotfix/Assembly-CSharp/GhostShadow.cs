using System.Collections.Generic;
using UnityEngine;

public class GhostShadow : MonoBehaviour
{
	public float duration = 0.5f;

	public float interval = 0.1f;

	public float positonRange = 0.05f;

	public float rotationRange = 10f;

	public List<Material> materials;

	public Gradient color;

	public string ColorProperty = "_Color";

	private int EONFACFFPLI;

	public Transform modelRoot;

	private List<SkinnedMeshRenderer> NIGECJLFBLI;

	private float BILAIJGNGMJ;

	private Vector3 JBMLGDMNKAH = Vector3.zero;

	private Vector3 ENPGOBNMAKI;

	private Quaternion FIJGKDJFAMF = Quaternion.identity;

	private Vector3 MJJFPEMKACM = Vector3.one;

	private List<GhostShadowItem> CHOFFPGEOAG = new List<GhostShadowItem>(8);

	private List<int> IGAIOFCCAMM = new List<int>(1024);

	private Vector3[] JDEPPHKMMHG;

	private Vector2[] GOKNMDIDKNB;

	private Vector3[] OGNKOHDOJLK;

	private void Update()
	{
		ENPGOBNMAKI = transform.position;
	}

	private void OnDestroy()
	{
		foreach (GhostShadowItem item in CHOFFPGEOAG)
		{
			if (item != null && item.gameObject != null)
			{
				Object.Destroy(item.gameObject);
			}
		}
		CHOFFPGEOAG.Clear();
	}

	private void FPIHNPKDHGP()
	{
		EONFACFFPLI = Shader.PropertyToID(ColorProperty);
		foreach (GhostShadowItem item in CHOFFPGEOAG)
		{
			MeshRenderer component = item.gameObject.GetComponent<MeshRenderer>();
			MLLLHGOEDEN(component);
		}
	}

	public void NALMLFBHNBK(GhostShadowItem OIAPNLFMIFI)
	{
		CHOFFPGEOAG.Add(OIAPNLFMIFI);
	}

	private void LateUpdate()
	{
		if (NIGECJLFBLI == null || materials == null || materials.Count == 0 || color == null || Time.time - BILAIJGNGMJ < interval)
		{
			return;
		}
		BILAIJGNGMJ = Time.time;
		if (Vector3.Distance(JBMLGDMNKAH, modelRoot.position) < positonRange && Quaternion.Angle(FIJGKDJFAMF, modelRoot.rotation) < rotationRange && MJJFPEMKACM == modelRoot.localScale)
		{
			return;
		}
		JBMLGDMNKAH = modelRoot.position;
		FIJGKDJFAMF = modelRoot.rotation;
		MJJFPEMKACM = modelRoot.localScale;
		int num = 0;
		for (int i = 0; i < NIGECJLFBLI.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = NIGECJLFBLI.get_Item(i);
			if (skinnedMeshRenderer.sharedMesh != null)
			{
				num += skinnedMeshRenderer.sharedMesh.vertexCount;
			}
		}
		if (JDEPPHKMMHG == null || JDEPPHKMMHG.Length != num)
		{
			JDEPPHKMMHG = new Vector3[num];
			GOKNMDIDKNB = new Vector2[num];
			OGNKOHDOJLK = new Vector3[num];
		}
		IGAIOFCCAMM.Clear();
		int num2 = 0;
		Matrix4x4 worldToLocalMatrix = base.transform.worldToLocalMatrix;
		for (int j = 0; j < NIGECJLFBLI.Count; j++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer2 = NIGECJLFBLI.get_Item(j);
			if (skinnedMeshRenderer2.sharedMesh != null)
			{
				Mesh mesh = new Mesh();
				skinnedMeshRenderer2.BakeMesh(mesh);
				Vector3[] vertices = mesh.vertices;
				Vector2[] uv = mesh.uv;
				Vector3[] normals = mesh.normals;
				int[] triangles = mesh.triangles;
				for (int k = 0; k < triangles.Length; k++)
				{
					IGAIOFCCAMM.Add(num2 + triangles[k]);
				}
				Matrix4x4 matrix4x = worldToLocalMatrix * skinnedMeshRenderer2.transform.localToWorldMatrix;
				for (int l = 0; l < vertices.Length; l++)
				{
					JDEPPHKMMHG[l + num2] = matrix4x * vertices[l];
					GOKNMDIDKNB[l + num2] = uv[l];
					OGNKOHDOJLK[l + num2] = normals[l];
				}
				num2 += vertices.Length;
			}
		}
		GhostShadowItem ghostShadowItem;
		if (CHOFFPGEOAG.Count <= 0)
		{
			GameObject gameObject = new GameObject(base.gameObject.name + "_Shadow");
			ghostShadowItem = gameObject.AddComponent<GhostShadowItem>();
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			MLLLHGOEDEN(meshRenderer);
			ghostShadowItem.meshFilter = meshFilter;
			ghostShadowItem.material = meshRenderer.material;
			ghostShadowItem.parent = this;
			meshRenderer.material.SetColor(EONFACFFPLI, color.Evaluate(0f));
		}
		else
		{
			ghostShadowItem = CHOFFPGEOAG.get_Item(CHOFFPGEOAG.Count - 1);
			CHOFFPGEOAG.RemoveAt(CHOFFPGEOAG.Count - 1);
		}
		Transform transform = base.transform;
		Transform transform2 = ghostShadowItem.transform;
		transform2.localScale = transform.localScale;
		transform2.position = ENPGOBNMAKI;
		transform2.rotation = transform.rotation;
		ghostShadowItem.duration = duration;
		ghostShadowItem.color = color;
		ghostShadowItem.propertyID = EONFACFFPLI;
		Mesh mesh2 = new Mesh();
		mesh2.vertices = JDEPPHKMMHG;
		mesh2.uv = GOKNMDIDKNB;
		mesh2.normals = OGNKOHDOJLK;
		mesh2.triangles = IGAIOFCCAMM.ToArray();
		mesh2.RecalculateBounds();
		ghostShadowItem.meshFilter.mesh = mesh2;
		ghostShadowItem.gameObject.SetActive(value: true);
	}

	private void MLLLHGOEDEN(MeshRenderer JDNIJOHPFOB)
	{
		if (materials.Count > 1)
		{
			Material[] array = new Material[materials.Count];
			for (int i = 0; i < materials.Count; i++)
			{
				array[i] = Object.Instantiate(materials.get_Item(i));
			}
			JDNIJOHPFOB.materials = array;
		}
		else if (materials.Count == 1)
		{
			JDNIJOHPFOB.material = Object.Instantiate(materials.get_Item(0));
		}
	}

	private void Start()
	{
		NIGECJLFBLI = new List<SkinnedMeshRenderer>(4);
		LODCustomGroup componentInChildren = transform.GetComponentInChildren<LODCustomGroup>();
		if (componentInChildren != null)
		{
			Renderer[] array = componentInChildren.GLLIKLGKAGO(2);
			if (array != null)
			{
				Renderer[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] is SkinnedMeshRenderer item)
					{
						NIGECJLFBLI.Add(item);
					}
				}
			}
		}
		else
		{
			SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (skinnedMeshRenderer.enabled)
				{
					NIGECJLFBLI.Add(skinnedMeshRenderer);
				}
			}
		}
		if (modelRoot == null)
		{
			modelRoot = transform;
		}
		ENPGOBNMAKI = transform.position;
		EONFACFFPLI = Shader.PropertyToID(ColorProperty);
		if (materials == null || materials.Count == 0)
		{
			Shader shader = Shader.Find("gf_shader/misc/cucoloris");
			if (shader != null)
			{
				materials = new List<Material>();
				materials.Add(new Material(shader));
			}
		}
	}
}
