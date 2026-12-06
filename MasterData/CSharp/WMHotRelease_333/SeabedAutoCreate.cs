using UnityEngine;

public class SeabedAutoCreate : HotBehaviour
{
	private void Start()
	{
		if (!transform.Find("seabed"))
		{
			GameObject gameObject = new GameObject("seabed");
			gameObject.transform.parent = transform;
			gameObject.transform.localPosition = new Vector3(0f, -0.5f, 0f);
			gameObject.transform.localScale = Vector3.one;
			Mesh sharedMesh = base.gameObject.GetComponent<MeshFilter>().sharedMesh;
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			meshFilter.mesh = sharedMesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.material = WMResources.Load<Material>("Materials/DepthOnly.mat");
		}
	}
}
