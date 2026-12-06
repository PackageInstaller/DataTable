using System.Collections.Generic;
using UnityEngine;

public static class KKEOKEBKONI
{
	private static readonly List<IFAFKFBACLD> IGLBNMLFMAE = new List<IFAFKFBACLD>(2);

	private static readonly HashSet<object> LHGOGMGJKHF = new HashSet<object>();

	public static void LDLOOKIHCMO(IFAFKFBACLD EPCMFJADIGC)
	{
		if (EPCMFJADIGC != null && !IGLBNMLFMAE.Contains(EPCMFJADIGC))
		{
			IGLBNMLFMAE.Add(EPCMFJADIGC);
		}
	}

	public static bool DNKNBABAIKK(NOIBENINIII AGFOOEIJDHF, ref Vector3 LNMBPJHDCHD)
	{
		if (IGLBNMLFMAE.Count == 0 || LHGOGMGJKHF.Count > 0 || AGFOOEIJDHF == null)
		{
			return false;
		}
		Vector3 bLDENLPOKIM = ((AGFOOEIJDHF.NKGLAKNLJJM != null) ? AGFOOEIJDHF.NKGLAKNLJJM.DIMLPEDMIBI : null)?.EKJFIIHOJHE() ?? AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
		bool result = false;
		for (int i = 0; i < IGLBNMLFMAE.Count; i++)
		{
			if (IGLBNMLFMAE.get_Item(i).DNKNBABAIKK(AGFOOEIJDHF, bLDENLPOKIM, ref LNMBPJHDCHD))
			{
				result = true;
			}
		}
		return result;
	}

	internal static void NIJCKENBIHJ()
	{
		IGLBNMLFMAE.Clear();
		LHGOGMGJKHF.Clear();
	}

	public static void JCOJEOOFMAO(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			LHGOGMGJKHF.Remove(AGFOOEIJDHF);
		}
	}

	public static void LPIICKOJHBH(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			LHGOGMGJKHF.Add(AGFOOEIJDHF);
		}
	}

	public static bool FPPFLEFPNEL(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			return LHGOGMGJKHF.Contains(AGFOOEIJDHF);
		}
		return false;
	}

	public static void BPHECINOEEH(IFAFKFBACLD EPCMFJADIGC)
	{
		if (EPCMFJADIGC != null)
		{
			IGLBNMLFMAE.Remove(EPCMFJADIGC);
		}
	}
}
