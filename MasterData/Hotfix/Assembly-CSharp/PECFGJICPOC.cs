using UnityEngine;

[LEOAGHJNHIB(typeof(MeshFilter))]
internal sealed class PECFGJICPOC : EDGEICKCMLA
{
	private MeshFilter GDLEOKDBOJD;

	private string MIGFJICJLIE;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as MeshFilter;
		MIGFJICJLIE = (GDLEOKDBOJD.sharedMesh ? GDLEOKDBOJD.sharedMesh.vertexCount.ToString() : "0");
	}

	public override void BEGKLNCAFOL()
	{
		FOBAMACEKJC("Mesh", GDLEOKDBOJD.sharedMesh, 120);
		DOLDBKNDMDD("Vertex Count", MIGFJICJLIE, 120);
	}
}
