using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HADDFNFOLMA : BCPEHIMIDCE
{
	private readonly NavMeshPath JDAFILGMNGL = new NavMeshPath();

	private Vector3[] LNMFPICGIOO = new Vector3[64];

	public string MOLMKCBPIAH => "UnityNavMesh";

	public bool CJMIODAMPAK => true;

	public bool IMHBIDPMKNF(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, int JPGMGGBEMJG, out Vector3 KDOGBLGEPFJ, out Vector3 AOAIDJBOEHA)
	{
		bool result = NavMesh.Raycast(FEJNILNCPEL, BHPNAHLMIHE, out var hit, JPGMGGBEMJG);
		KDOGBLGEPFJ = hit.position;
		AOAIDJBOEHA = hit.normal;
		return result;
	}

	public void KDJGOAOGOLM()
	{
	}

	public bool IMHBIDPMKNF(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, int JPGMGGBEMJG)
	{
		NavMeshHit hit;
		return NavMesh.Raycast(FEJNILNCPEL, BHPNAHLMIHE, out hit, JPGMGGBEMJG);
	}

	public bool OFCDBIPLNDJ(Vector3 HIBJHKBGELE, int JPGMGGBEMJG, out Vector3 HCAMKFEPJJI)
	{
		bool flag = NavMesh.FindClosestEdge(HIBJHKBGELE, out var hit, JPGMGGBEMJG);
		HCAMKFEPJJI = (flag ? hit.position : HIBJHKBGELE);
		return flag;
	}

	public bool MIELPGNNDKD(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, int JPGMGGBEMJG, List<Vector3> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		bool flag = NavMesh.CalculatePath(CONEILLICCH, JCECOLIPJCB, JPGMGGBEMJG, JDAFILGMNGL);
		if (flag)
		{
			int cornersNonAlloc;
			for (cornersNonAlloc = JDAFILGMNGL.GetCornersNonAlloc(LNMFPICGIOO); cornersNonAlloc == LNMFPICGIOO.Length; cornersNonAlloc = JDAFILGMNGL.GetCornersNonAlloc(LNMFPICGIOO))
			{
				LNMFPICGIOO = new Vector3[LNMFPICGIOO.Length * 2];
			}
			for (int i = 0; i < cornersNonAlloc; i++)
			{
				PLDNADKNAIA.Add(LNMFPICGIOO[i]);
			}
		}
		return flag;
	}

	public bool OFBICPGPCLK(Vector3 HIBJHKBGELE, float FLFFOBIOCPG, int JPGMGGBEMJG, out Vector3 HCAMKFEPJJI)
	{
		bool flag = NavMesh.SamplePosition(HIBJHKBGELE, out var hit, FLFFOBIOCPG, JPGMGGBEMJG);
		HCAMKFEPJJI = (flag ? hit.position : HIBJHKBGELE);
		return flag;
	}
}
