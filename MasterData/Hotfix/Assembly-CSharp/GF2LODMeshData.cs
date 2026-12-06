using UnityEngine;

public class GF2LODMeshData : ScriptableObject
{
	public readonly bool allowEditor;

	[SerializeField]
	public GameObject parent;

	[SerializeField]
	public int lodLevel;

	[SerializeField]
	public Mesh[] lodMesh;

	public void HAFNGDOFENJ(GF2LODMeshData DMLAAAJAFLL)
	{
		lodLevel = DMLAAAJAFLL.lodLevel;
		lodMesh = DMLAAAJAFLL.lodMesh;
		parent = DMLAAAJAFLL.parent;
	}

	public void BJDCIDPCPHA(int JJDBINEHHEK, LOD EGMNGJHACHK)
	{
		int num = EGMNGJHACHK.renderers?.Length ?? 0;
		lodLevel = JJDBINEHHEK;
		if (num <= 0)
		{
			return;
		}
		lodMesh = new Mesh[num];
		for (int i = 0; i < num; i++)
		{
			MeshFilter component = EGMNGJHACHK.renderers[i].GetComponent<MeshFilter>();
			if (!(null == component))
			{
				lodMesh[i] = component.sharedMesh;
			}
		}
	}

	public GF2LODMeshData()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static GF2LODMeshData[] BONCKDHLJGK(LODGroup HJNGBAFOIOH, GameObject BPNAMLNEDMJ)
	{
		LOD[] lODs = HJNGBAFOIOH.GetLODs();
		if (lODs == null)
		{
			return null;
		}
		GF2LODMeshData[] array = new GF2LODMeshData[lODs.Length];
		for (int i = 0; i < lODs.Length; i++)
		{
			array[i] = ScriptableObject.CreateInstance<GF2LODMeshData>();
			array[i].BJDCIDPCPHA(i, lODs[i]);
			array[i].parent = BPNAMLNEDMJ;
		}
		return array;
	}
}
