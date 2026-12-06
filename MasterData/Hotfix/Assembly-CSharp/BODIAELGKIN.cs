using UnityEngine;
using UnityEngine.AI;

public class BODIAELGKIN : DJJIPCLPLAN
{
	private readonly NavMeshAgent KJFBOFMEJNJ;

	public bool NIGONFFMMMO
	{
		get
		{
			if (KJFBOFMEJNJ != null)
			{
				return KJFBOFMEJNJ.isOnNavMesh;
			}
			return false;
		}
	}

	public Vector3 LEKKJPKEGEA
	{
		get
		{
			return KJFBOFMEJNJ.nextPosition;
		}
		set
		{
			KJFBOFMEJNJ.nextPosition = value;
		}
	}

	public void OCHEEHEMFOP(bool DOPNDNCHIAB)
	{
		if (KJFBOFMEJNJ != null)
		{
			KJFBOFMEJNJ.enabled = DOPNDNCHIAB;
		}
	}

	public bool OKOGBHFNHHD(Vector3 MJKKFAGFKPA, float KAPFPJGADNO, int JPGMGGBEMJG)
	{
		if (KJFBOFMEJNJ == null)
		{
			return false;
		}
		if (!KJFBOFMEJNJ.enabled)
		{
			KJFBOFMEJNJ.enabled = true;
		}
		if (!EMKDCEAOPID.FMGGODHBDBA(MJKKFAGFKPA, out var DPPELIBFEDH, KAPFPJGADNO, JPGMGGBEMJG, CJKIGPHMAKG: false))
		{
			return false;
		}
		if (!KJFBOFMEJNJ.Warp(DPPELIBFEDH))
		{
			KJFBOFMEJNJ.nextPosition = DPPELIBFEDH;
			KJFBOFMEJNJ.transform.position = DPPELIBFEDH;
		}
		KJFBOFMEJNJ.isStopped = true;
		return KJFBOFMEJNJ.isOnNavMesh;
	}

	public void OFCHJEBIIKP()
	{
		if (!(KJFBOFMEJNJ == null) && KJFBOFMEJNJ.isOnNavMesh)
		{
			KJFBOFMEJNJ.isStopped = true;
		}
	}

	public BODIAELGKIN(NavMeshAgent BCEIOAPBEGC)
	{
		KJFBOFMEJNJ = BCEIOAPBEGC;
	}

	public Vector3 FEEJPOONKEC(Vector3 LNMBPJHDCHD)
	{
		KJFBOFMEJNJ.enabled = true;
		KJFBOFMEJNJ.Move(LNMBPJHDCHD);
		return KJFBOFMEJNJ.nextPosition;
	}
}
