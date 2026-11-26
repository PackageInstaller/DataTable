using UnityEngine;

[ExecuteInEditMode]
public class SubMeshDrawer : MonoBehaviour
{
	[HideInInspector]
	public Material[] materials;

	private MeshFilter meshFilter;

	private int showIndex;

	private bool isShowing;

	private void OnEnable()
	{
		materials = GetComponent<MeshRenderer>().sharedMaterials;
		TryGetComponent<MeshFilter>(out meshFilter);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		if (isShowing)
		{
			Gizmos.DrawWireMesh(meshFilter.sharedMesh, showIndex, transform.position, transform.rotation, transform.localScale);
		}
	}

	public void SetShowIndex(int index)
	{
		showIndex = index;
	}

	public void SetShow(bool show)
	{
		isShowing = show;
	}
}
