using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GF.DarKov;

public class DrawPathLine : MonoBehaviour
{
	private Vector3 HBHFGKIHAPI;

	private List<Vector3> NPGKBDLMJBF = new List<Vector3>();

	private List<Vector3> DPNDBEBCAGB = new List<Vector3>();

	private void Awake()
	{
		HBHFGKIHAPI = transform.position;
	}

	public void ABJPHMIPPPP(List<Vector3> OHOBGIGFMNL)
	{
		NPGKBDLMJBF.Clear();
		NPGKBDLMJBF.AddRange(OHOBGIGFMNL);
	}

	private void OnDrawGizmos()
	{
		if (NPGKBDLMJBF.Count > 0)
		{
			GBNGJCMCGLE();
		}
	}

	private void GBNGJCMCGLE()
	{
		Gizmos.color = Color.red;
		EMKDCEAOPID.FMGGODHBDBA(NPGKBDLMJBF.First(), out var DPPELIBFEDH);
		DPNDBEBCAGB.Clear();
		foreach (Vector3 item in NPGKBDLMJBF)
		{
			if (!(DPPELIBFEDH == item))
			{
				EMKDCEAOPID.FMGGODHBDBA(item, out var DPPELIBFEDH2);
				EMKDCEAOPID.AMMHOPNKIPG(DPPELIBFEDH, DPPELIBFEDH2, 1, out var LJOKKHADJFE);
				DPPELIBFEDH = LJOKKHADJFE.Last();
				DPNDBEBCAGB.AddRange(LJOKKHADJFE);
			}
		}
		if (DPNDBEBCAGB.Count > 0)
		{
			DPPELIBFEDH = DPNDBEBCAGB.First();
		}
		foreach (Vector3 item2 in DPNDBEBCAGB)
		{
			Gizmos.DrawLine(DPPELIBFEDH, item2);
			DPPELIBFEDH = item2;
		}
	}
}
