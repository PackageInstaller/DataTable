using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Experimental.AI;

internal sealed class GGFAABCGDNP
{
	public uint PBKALMJHNED;

	public NavMeshSurface IKNLDOJGAGM;

	internal readonly Dictionary<int, ADKKBAEMDBP> AEECBPBGMCK = new Dictionary<int, ADKKBAEMDBP>();

	public bool ACGENNOBIBO;

	public Bounds DHLIAHPGIBF;

	public bool PFKPIFEAADB;

	public bool CIPGOHOCHPI;

	public bool CDOAPPCFFPI;

	public readonly Dictionary<int, NavMeshSurface> DACIHGKKBNE = new Dictionary<int, NavMeshSurface>();

	public readonly HashSet<int> NJNHLDCKODK = new HashSet<int>();

	public GGFAABCGDNP(uint IHCHOJFOAAJ, NavMeshSurface AEBNHOBAMIG)
	{
		PBKALMJHNED = IHCHOJFOAAJ;
		IKNLDOJGAGM = AEBNHOBAMIG;
		if (AEBNHOBAMIG != null)
		{
			GOBHEFBOIJL(AEBNHOBAMIG);
		}
	}

	public void GOBHEFBOIJL(NavMeshSurface AEBNHOBAMIG, ADKKBAEMDBP BLPFCCCIHMH = null)
	{
		if (!(AEBNHOBAMIG == null))
		{
			DACIHGKKBNE.set_Item(AEBNHOBAMIG.JBMKPLJNBDA, AEBNHOBAMIG);
			if (BLPFCCCIHMH != null)
			{
				AEECBPBGMCK.set_Item(AEBNHOBAMIG.JBMKPLJNBDA, BLPFCCCIHMH);
			}
			else
			{
				GPBIDELPFAI(AEBNHOBAMIG);
			}
			if (IKNLDOJGAGM == null)
			{
				IKNLDOJGAGM = AEBNHOBAMIG;
			}
		}
	}

	public void GFDBFLGJDLA(Bounds DFADCJIPDON, bool FDOCNFDHCEO)
	{
		DHLIAHPGIBF = DFADCJIPDON;
		PFKPIFEAADB = true;
		CIPGOHOCHPI = FDOCNFDHCEO;
	}

	public bool OLKMJMHGPLE(NavMeshSurface AEBNHOBAMIG, Vector3 PLBJLNMMDCI, float KKLLNAOJDIL, NavMeshQueryFilter MODJLNFBHEH, uint DJFKEAEFNPD, NavMeshQuery? ELNHGGFEDLN, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = PLBJLNMMDCI;
		if (!AEECBPBGMCK.TryGetValue(MODJLNFBHEH.agentTypeID, out var value) || value == null || value.MDOEPDEILIN != AEBNHOBAMIG.AGOMJJPIGOP)
		{
			return false;
		}
		if (ELNHGGFEDLN.HasValue)
		{
			return value.HEPMBOMENEN(AEBNHOBAMIG, PLBJLNMMDCI, KKLLNAOJDIL, MODJLNFBHEH, DJFKEAEFNPD, ELNHGGFEDLN.Value, out GHOPEGKKGML);
		}
		using NavMeshQuery bCGBGNEEECD = ADKKBAEMDBP.BGAKKCNHGCO();
		return value.HEPMBOMENEN(AEBNHOBAMIG, PLBJLNMMDCI, KKLLNAOJDIL, MODJLNFBHEH, DJFKEAEFNPD, bCGBGNEEECD, out GHOPEGKKGML);
	}

	public bool AEMOMLLHDPP(int KCLDINHJKDC, out NavMeshSurface AEBNHOBAMIG)
	{
		if (DACIHGKKBNE.TryGetValue(KCLDINHJKDC, out AEBNHOBAMIG))
		{
			return true;
		}
		AEBNHOBAMIG = IKNLDOJGAGM;
		return AEBNHOBAMIG != null;
	}

	public bool IFJABGMAMOB(Vector3 OPADFCOKLIM)
	{
		if (PFKPIFEAADB)
		{
			return DHLIAHPGIBF.Contains(OPADFCOKLIM);
		}
		return false;
	}

	public void GPBIDELPFAI(NavMeshSurface AEBNHOBAMIG)
	{
		int num = AEBNHOBAMIG.JBMKPLJNBDA;
		if (!AEECBPBGMCK.TryGetValue(num, out var value) || value == null || value.MDOEPDEILIN != AEBNHOBAMIG.AGOMJJPIGOP)
		{
			AEECBPBGMCK.set_Item(num, LKDNGLIEFPB.FMGMCEJGNEJ(AEBNHOBAMIG.AGOMJJPIGOP, num));
		}
	}
}
