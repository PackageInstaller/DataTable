using UnityEngine;

public class ExtractSubMeshTag : MonoBehaviour
{
	public Mesh m_OriginMesh;

	public Mesh[] m_ExtractedSubMeshArray;

	public GameObject[] m_NewRenderNodeArray;

	public static bool TryToAddTag(MeshFilter meshFilter)
	{
		bool result = false;
		if (!(meshFilter == null))
		{
			MeshRenderer component = meshFilter.GetComponent<MeshRenderer>();
			if (!(meshFilter == null) && !(component == null))
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				if (!(null == sharedMesh))
				{
					int subMeshCount = sharedMesh.subMeshCount;
					if (subMeshCount > 1)
					{
						GameObject gameObject = meshFilter.gameObject;
						int num = component.sharedMaterials.Length;
						if (subMeshCount != num)
						{
							Debug.LogError($"[ExtractSubMeshTag] TryToAddTag failed. go: {gameObject.name}, originMesh: {sharedMesh.name}, subMeshCount: {subMeshCount} materialCount: {num}", gameObject);
						}
						else
						{
							result = true;
							ExtractSubMeshTag extractSubMeshTag = meshFilter.GetComponent<ExtractSubMeshTag>();
							if (null == extractSubMeshTag)
							{
								extractSubMeshTag = gameObject.AddComponent<ExtractSubMeshTag>();
							}
							for (int num2 = gameObject.transform.childCount - 1; num2 > -1; num2--)
							{
								gameObject.transform.GetChild(num2).SetParent(gameObject.transform.parent, worldPositionStays: true);
							}
							extractSubMeshTag.m_OriginMesh = sharedMesh;
							extractSubMeshTag.m_ExtractedSubMeshArray = null;
							extractSubMeshTag.m_NewRenderNodeArray = null;
							Debug.Log($"[ExtractSubMeshTag] TryToAddTag success. go: {gameObject.name}, originMesh: {sharedMesh.name}, subMeshCount: {subMeshCount}", gameObject);
						}
					}
				}
			}
		}
		return result;
	}
}
