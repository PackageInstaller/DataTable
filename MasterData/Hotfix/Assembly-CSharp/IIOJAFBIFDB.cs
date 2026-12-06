using UnityEngine;

public struct IIOJAFBIFDB
{
	public Bounds CDNBHCNCOFM;

	public int JFDBEBMJNEE;

	public float MPEMILFGFEF()
	{
		return Mathf.Sqrt(Mathf.Pow(CDNBHCNCOFM.size.x * 0.5f, 2f) + Mathf.Pow(CDNBHCNCOFM.size.z * 0.5f, 2f));
	}

	public bool IFJABGMAMOB(Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM.y = 0f;
		return CDNBHCNCOFM.Contains(OPADFCOKLIM);
	}

	public bool JECAEOBFMFA(IIOJAFBIFDB IEELGIJIDAL)
	{
		return IEELGIJIDAL.JFDBEBMJNEE == JFDBEBMJNEE;
	}

	public Vector3 JNCMOPENDAC()
	{
		return CDNBHCNCOFM.center;
	}
}
