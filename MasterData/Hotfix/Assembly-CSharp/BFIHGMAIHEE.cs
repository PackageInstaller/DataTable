using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class BFIHGMAIHEE
{
	private class EKAAAFJBJKB
	{
		public Vector3 PLBJLNMMDCI;

		public NavMeshLink HDJGHIGNODI;

		public int AINAKKLMPEA;

		public EKAAAFJBJKB MDANKFBCFDK;

		public EKAAAFJBJKB KOKKONFAHHP;

		public EKAAAFJBJKB(Vector3 PDHMIFOADMN, NavMeshLink EPKAPFGDHLC, int ACCGGGPIHAM)
		{
			PLBJLNMMDCI = PDHMIFOADMN;
			HDJGHIGNODI = EPKAPFGDHLC;
			AINAKKLMPEA = ACCGGGPIHAM;
		}
	}

	[CompilerGenerated]
	private sealed class NGPCEGKEACF
	{
		public int axis;

		internal int JLLBAMEHPKP(Tuple<Vector3, NavMeshLink> x, Tuple<Vector3, NavMeshLink> y)
		{
			return x.Item1.get_Item(axis).CompareTo(y.Item1.get_Item(axis));
		}

		public NGPCEGKEACF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private EKAAAFJBJKB IIHMKDNGOAA;

	private const float NMFNGJMBHHG = 0.2f;

	public List<NavMeshLink> MOHANHOCMJE(NavMeshPath LJOKKHADJFE, float FFJNBOFAEKN = 0.2f)
	{
		HashSet<NavMeshLink> hashSet = new HashSet<NavMeshLink>();
		Vector3[] corners = LJOKKHADJFE.corners;
		foreach (Vector3 iEELGIJIDAL in corners)
		{
			float IJEHAIBBNDO = float.MaxValue;
			NavMeshLink JNGOGCJMKGB = null;
			FIFGLGCPJGG(IIHMKDNGOAA, iEELGIJIDAL, ref IJEHAIBBNDO, ref JNGOGCJMKGB);
			if (JNGOGCJMKGB != null && IJEHAIBBNDO < FFJNBOFAEKN)
			{
				hashSet.Add(JNGOGCJMKGB);
			}
		}
		return new List<NavMeshLink>(hashSet);
	}

	public NavMeshLink DFKGOFFFLMA(Vector3 HIBJHKBGELE)
	{
		float IJEHAIBBNDO = float.MaxValue;
		NavMeshLink JNGOGCJMKGB = null;
		FIFGLGCPJGG(IIHMKDNGOAA, HIBJHKBGELE, ref IJEHAIBBNDO, ref JNGOGCJMKGB);
		return JNGOGCJMKGB;
	}

	private EKAAAFJBJKB OHMDACPIIBP(List<Tuple<Vector3, NavMeshLink>> MGGAMAAKFEI, int KABDNJFGKME)
	{
		NGPCEGKEACF CS_0024_003C_003E8__locals4 = new NGPCEGKEACF();
		if (MGGAMAAKFEI.Count == 0)
		{
			return null;
		}
		CS_0024_003C_003E8__locals4.axis = KABDNJFGKME % 3;
		MGGAMAAKFEI.Sort((Tuple<Vector3, NavMeshLink> x, Tuple<Vector3, NavMeshLink> y) => x.Item1.get_Item(CS_0024_003C_003E8__locals4.axis).CompareTo(y.Item1.get_Item(CS_0024_003C_003E8__locals4.axis)));
		int num = MGGAMAAKFEI.Count / 2;
		EKAAAFJBJKB eKAAAFJBJKB = new EKAAAFJBJKB(MGGAMAAKFEI.get_Item(num).Item1, MGGAMAAKFEI.get_Item(num).Item2, CS_0024_003C_003E8__locals4.axis);
		List<Tuple<Vector3, NavMeshLink>> range = MGGAMAAKFEI.GetRange(0, num);
		List<Tuple<Vector3, NavMeshLink>> range2 = MGGAMAAKFEI.GetRange(num + 1, MGGAMAAKFEI.Count - num - 1);
		eKAAAFJBJKB.MDANKFBCFDK = OHMDACPIIBP(range, KABDNJFGKME + 1);
		eKAAAFJBJKB.KOKKONFAHHP = OHMDACPIIBP(range2, KABDNJFGKME + 1);
		return eKAAAFJBJKB;
	}

	public BFIHGMAIHEE()
	{
		LCDPGLOIAGK();
	}

	public void LCDPGLOIAGK()
	{
		NavMeshLink[] array = UnityEngine.Object.FindObjectsOfType<NavMeshLink>();
		List<Tuple<Vector3, NavMeshLink>> list = new List<Tuple<Vector3, NavMeshLink>>();
		NavMeshLink[] array2 = array;
		foreach (NavMeshLink navMeshLink in array2)
		{
			Vector3 item = navMeshLink.transform.TransformPoint(navMeshLink.JNLDMJGCKEP);
			Vector3 item2 = navMeshLink.transform.TransformPoint(navMeshLink.EGOOMCHELHO);
			list.Add(new Tuple<Vector3, NavMeshLink>(item, navMeshLink));
			list.Add(new Tuple<Vector3, NavMeshLink>(item2, navMeshLink));
		}
		IIHMKDNGOAA = OHMDACPIIBP(list, 0);
	}

	public bool FLBOFJDAFAP(NavMeshPath LJOKKHADJFE, float FFJNBOFAEKN = 0.2f)
	{
		Vector3[] corners = LJOKKHADJFE.corners;
		foreach (Vector3 iEELGIJIDAL in corners)
		{
			float IJEHAIBBNDO = float.MaxValue;
			NavMeshLink JNGOGCJMKGB = null;
			FIFGLGCPJGG(IIHMKDNGOAA, iEELGIJIDAL, ref IJEHAIBBNDO, ref JNGOGCJMKGB);
			if (JNGOGCJMKGB != null && IJEHAIBBNDO < FFJNBOFAEKN)
			{
				return true;
			}
		}
		return false;
	}

	private void FIFGLGCPJGG(EKAAAFJBJKB NMHIDLMLBHE, Vector3 IEELGIJIDAL, ref float IJEHAIBBNDO, ref NavMeshLink JNGOGCJMKGB)
	{
		if (NMHIDLMLBHE != null)
		{
			float num = Vector3.Distance(IEELGIJIDAL, NMHIDLMLBHE.PLBJLNMMDCI);
			if (num < IJEHAIBBNDO)
			{
				IJEHAIBBNDO = num;
				JNGOGCJMKGB = NMHIDLMLBHE.HDJGHIGNODI;
			}
			int aINAKKLMPEA = NMHIDLMLBHE.AINAKKLMPEA;
			float num2 = IEELGIJIDAL.get_Item(aINAKKLMPEA) - NMHIDLMLBHE.PLBJLNMMDCI.get_Item(aINAKKLMPEA);
			EKAAAFJBJKB nMHIDLMLBHE = ((num2 < 0f) ? NMHIDLMLBHE.MDANKFBCFDK : NMHIDLMLBHE.KOKKONFAHHP);
			EKAAAFJBJKB nMHIDLMLBHE2 = ((num2 < 0f) ? NMHIDLMLBHE.KOKKONFAHHP : NMHIDLMLBHE.MDANKFBCFDK);
			FIFGLGCPJGG(nMHIDLMLBHE, IEELGIJIDAL, ref IJEHAIBBNDO, ref JNGOGCJMKGB);
			if (Math.Abs(num2) < IJEHAIBBNDO)
			{
				FIFGLGCPJGG(nMHIDLMLBHE2, IEELGIJIDAL, ref IJEHAIBBNDO, ref JNGOGCJMKGB);
			}
		}
	}
}
