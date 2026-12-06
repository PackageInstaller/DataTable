using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

internal sealed class EPGNJJAKPEI
{
	private readonly struct HAJPMEMALOB(PKANBNGCLPO LAPECPONGPF, PKANBNGCLPO NHLLDNKMFMG, float JKGKBGCPPDN)
	{
		public readonly PKANBNGCLPO AMIMBJODCHH = LAPECPONGPF;

		public readonly PKANBNGCLPO PLMDONKADHH = NHLLDNKMFMG;

		public readonly float LFBGOBBCKDE = JKGKBGCPPDN;
	}

	private const int AFHFLEFEMJA = 64;

	private const int MJFBPDFHPOH = 128;

	private const int DPACFIOLFCM = 128;

	private readonly NavMeshPath IFJJCFMFHBH = new NavMeshPath();

	private readonly List<PKANBNGCLPO> NKGGIMNHNNH = new List<PKANBNGCLPO>();

	private readonly List<HAJPMEMALOB> GLFGBJADIPJ = new List<HAJPMEMALOB>();

	private int CKOEGNMDBAF;

	private int GLJCCEBHDLE;

	private NavMeshPathStatus ADHLBIPMIAH;

	public int PBOCHGGEOKP => CKOEGNMDBAF;

	internal static float HGKCMDNAMMK(NavMeshPath LJOKKHADJFE, Vector3 CONEILLICCH, Vector3 JAHKKHCNIIK)
	{
		Vector3[] corners = LJOKKHADJFE.corners;
		if (corners.Length < 2)
		{
			return Vector3.Distance(CONEILLICCH, JAHKKHCNIIK);
		}
		float num = 0f;
		for (int i = 1; i < corners.Length; i++)
		{
			num += Vector3.Distance(corners[i - 1], corners[i]);
		}
		return num;
	}

	private bool EKCECBIAJIK(PKANBNGCLPO HEHGOKEBIPF)
	{
		foreach (HAJPMEMALOB item in GLFGBJADIPJ)
		{
			PKANBNGCLPO pLMDONKADHH = item.PLMDONKADHH;
			if (pLMDONKADHH.IPJBJMLHOOF == HEHGOKEBIPF.IPJBJMLHOOF && pLMDONKADHH.FPBKHFHPBFI == HEHGOKEBIPF.FPBKHFHPBFI && pLMDONKADHH.CGLOBFDDGLJ == HEHGOKEBIPF.CGLOBFDDGLJ && (pLMDONKADHH.KLEANFKHHMK - HEHGOKEBIPF.KLEANFKHHMK).sqrMagnitude < 0.0001f && (pLMDONKADHH.NNFJBNCIEJP - HEHGOKEBIPF.NNFJBNCIEJP).sqrMagnitude < 0.0001f)
			{
				return true;
			}
		}
		return false;
	}

	private Vector3? NHCMBFMAOOJ()
	{
		if (ADHLBIPMIAH != NavMeshPathStatus.PathPartial)
		{
			return null;
		}
		Vector3[] corners = IFJJCFMFHBH.corners;
		if (corners.Length == 0)
		{
			return null;
		}
		return corners[corners.Length - 1];
	}

	public bool PKJOILKLOJA(AALDJFEKHMN BCEIOAPBEGC, CGPKHKENIJG IMJEPJKHLDA, Vector3 CONEILLICCH, Vector3 JAHKKHCNIIK, out PKANBNGCLPO LAPECPONGPF, out float JKGKBGCPPDN, int BEDCEBOLBLP = 128, Vector3? PMJOMDFDENC = null)
	{
		LAPECPONGPF = default;
		JKGKBGCPPDN = 0f;
		GLFGBJADIPJ.Clear();
		CKOEGNMDBAF = 0;
		GLJCCEBHDLE = Mathf.Clamp(BEDCEBOLBLP, 0, 128);
		int num = 512;
		if (IMJEPJKHLDA == null)
		{
			return false;
		}
		for (int i = -1; i < GLFGBJADIPJ.Count; i++)
		{
			if (CKOEGNMDBAF >= GLJCCEBHDLE)
			{
				break;
			}
			Vector3 vector = ((i < 0) ? CONEILLICCH : GLFGBJADIPJ.get_Item(i).PLMDONKADHH.NNFJBNCIEJP);
			if (i >= 0 && NJDPIGFIJDJ(BCEIOAPBEGC, vector, JAHKKHCNIIK, out var JKGKBGCPPDN2))
			{
				LAPECPONGPF = GLFGBJADIPJ.get_Item(i).AMIMBJODCHH;
				JKGKBGCPPDN = GLFGBJADIPJ.get_Item(i).LFBGOBBCKDE + JKGKBGCPPDN2;
				return true;
			}
			NKGGIMNHNNH.Clear();
			if (BCEIOAPBEGC is EEPFACLAADJ eEPFACLAADJ)
			{
				num -= eEPFACLAADJ.LCIOHMLDLPO(JAHKKHCNIIK, (i < 0) ? PMJOMDFDENC : NHCMBFMAOOJ(), NKGGIMNHNNH, Mathf.Min(128, num));
			}
			else
			{
				IMJEPJKHLDA.PJAPEAGMDGP(vector, JAHKKHCNIIK, NKGGIMNHNNH);
			}
			foreach (PKANBNGCLPO item in NKGGIMNHNNH)
			{
				if (GLFGBJADIPJ.Count >= 64 || CKOEGNMDBAF >= GLJCCEBHDLE)
				{
					break;
				}
				if (!EKCECBIAJIK(item))
				{
					PKANBNGCLPO EOFDOIEAMBE = item;
					if ((!(BCEIOAPBEGC is EEPFACLAADJ eEPFACLAADJ2) || eEPFACLAADJ2.OCKGADEJGKF(item, out EOFDOIEAMBE)) && !EKCECBIAJIK(EOFDOIEAMBE) && NJDPIGFIJDJ(BCEIOAPBEGC, vector, EOFDOIEAMBE.KLEANFKHHMK, out var JKGKBGCPPDN3))
					{
						float num2 = ((i < 0) ? 0f : GLFGBJADIPJ.get_Item(i).LFBGOBBCKDE);
						GLFGBJADIPJ.Add(new HAJPMEMALOB((i < 0) ? EOFDOIEAMBE : GLFGBJADIPJ.get_Item(i).AMIMBJODCHH, EOFDOIEAMBE, num2 + JKGKBGCPPDN3 + Vector3.Distance(EOFDOIEAMBE.KLEANFKHHMK, EOFDOIEAMBE.NNFJBNCIEJP)));
					}
				}
			}
		}
		return false;
	}

	private bool NJDPIGFIJDJ(AALDJFEKHMN BCEIOAPBEGC, Vector3 CONEILLICCH, Vector3 JAHKKHCNIIK, out float JKGKBGCPPDN)
	{
		JKGKBGCPPDN = 0f;
		CKOEGNMDBAF++;
		if (!BCEIOAPBEGC.AMMHOPNKIPG(CONEILLICCH, JAHKKHCNIIK, IFJJCFMFHBH, out ADHLBIPMIAH) || ADHLBIPMIAH != NavMeshPathStatus.PathComplete)
		{
			return false;
		}
		JKGKBGCPPDN = HGKCMDNAMMK(IFJJCFMFHBH, CONEILLICCH, JAHKKHCNIIK);
		return true;
	}
}
