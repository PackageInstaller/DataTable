using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GridPointColliderGizmos : MonoBehaviour
{
	public Transform A;

	public Transform B;

	public bool upLand;

	private List<NCNLJOAEJGK> JPFCMHEDDEJ = new List<NCNLJOAEJGK>();

	private void OnDrawGizmos()
	{
		IKBMMCDGCBJ eBGFBIEOANH = Singleton<IKBMMCDGCBJ>.Instance;
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ() is HEAICBMAIDH hEAICBMAIDH)
		{
			hEAICBMAIDH.JAFFGPMFOJE(eBGFBIEOANH, upLand);
		}
		if (!(A == null) && !(B == null))
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(A.position, B.position);
		}
	}
}
