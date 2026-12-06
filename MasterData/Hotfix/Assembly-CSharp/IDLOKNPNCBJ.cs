using System;
using System.Collections.Generic;
using UnityEngine;

public static class IDLOKNPNCBJ
{
	public struct ILMOCGJOHPP
	{
		public int DCMCLJHBLGK;

		public float BNPLKFKGFEJ;
	}

	private struct NKOPANPHDAC
	{
		public Vector3 BEGGJMADLDC;

		public float EAEOCKOMKAO;

		public uint EJNJEKKMDMC;
	}

	public const float MEAJHJFMIBP = 2.5f;

	public const int EEGJCMELANB = 8;

	public const float AGGEOMHHDLG = 1.6f;

	public const float JGALNHHLEMD = 30f;

	public const float OJHBDCJLJLH = 0.5f;

	public const float EBCIFMONJHP = 0.05f;

	public const float HDIPJDHDOIF = 2f;

	private static NKOPANPHDAC[] HGAEILOPHMF = new NKOPANPHDAC[128];

	private static int PKMHEJPNOLJ;

	private static int MMPJNJOFFJK = -1;

	private static HashSet<NOIBENINIII> FNJIOIOFEFG = new HashSet<NOIBENINIII>();

	private static readonly int[] MPBPAHOKHNH = new int[8];

	private static readonly float[] DCEJIKAEPGO = new float[8];

	private static int MCBIHBHNDDK(uint BMFBFOHDLHM, Vector3 JOCLPKEJGPM)
	{
		int num = 0;
		for (int i = 0; i < PKMHEJPNOLJ; i++)
		{
			ref NKOPANPHDAC reference = ref HGAEILOPHMF[i];
			if (reference.EJNJEKKMDMC == BMFBFOHDLHM)
			{
				continue;
			}
			float num2 = reference.BEGGJMADLDC.y - JOCLPKEJGPM.y;
			if (num2 > 2f || num2 < -2f)
			{
				continue;
			}
			float num3 = reference.BEGGJMADLDC.x - JOCLPKEJGPM.x;
			float num4 = reference.BEGGJMADLDC.z - JOCLPKEJGPM.z;
			float num5 = num3 * num3 + num4 * num4;
			if (!(num5 >= 6.25f) && (num != 8 || !(num5 >= DCEJIKAEPGO[num - 1])))
			{
				int num6 = ((num < 8) ? num : 7);
				while (num6 > 0 && DCEJIKAEPGO[num6 - 1] > num5)
				{
					DCEJIKAEPGO[num6] = DCEJIKAEPGO[num6 - 1];
					MPBPAHOKHNH[num6] = MPBPAHOKHNH[num6 - 1];
					num6--;
				}
				DCEJIKAEPGO[num6] = num5;
				MPBPAHOKHNH[num6] = i;
				if (num < 8)
				{
					num++;
				}
			}
		}
		return num;
	}

	private static void PNBKFCLMPAN(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, uint MKCJOCBBDMM)
	{
		if (PKMHEJPNOLJ == HGAEILOPHMF.Length)
		{
			Array.Resize(ref HGAEILOPHMF, HGAEILOPHMF.Length * 2);
		}
		HGAEILOPHMF[PKMHEJPNOLJ].BEGGJMADLDC = HIBJHKBGELE;
		HGAEILOPHMF[PKMHEJPNOLJ].EAEOCKOMKAO = KKLLNAOJDIL;
		HGAEILOPHMF[PKMHEJPNOLJ].EJNJEKKMDMC = MKCJOCBBDMM;
		PKMHEJPNOLJ++;
	}

	private static void HGPIBPOOIAB()
	{
		if (MMPJNJOFFJK == Time.frameCount)
		{
			return;
		}
		MMPJNJOFFJK = Time.frameCount;
		PKMHEJPNOLJ = 0;
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return;
		}
		FNJIOIOFEFG.Clear();
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref FNJIOIOFEFG, GBDIEGOIIHH: false);
		foreach (NOIBENINIII item in FNJIOIOFEFG)
		{
			if (item != null && !item.PCEENLDJAOB)
			{
				AGHPFPLIHLN eFNIKCHMADF = item.EFNIKCHMADF;
				if (eFNIKCHMADF == null || !eFNIKCHMADF.LADOMFNPHAO)
				{
					PNBKFCLMPAN(item.COAJIAIFHLN.NNIKPDKALCI, OPLLFDNKEAC(item), item.EJNJEKKMDMC);
				}
			}
		}
	}

	public static float OPLLFDNKEAC(NOIBENINIII DKCCIKDMMLJ)
	{
		uint num = DKCCIKDMMLJ.LCJGEJKPIFD?.AKFBPHIKGDJ?.MCJMNDGLKEG ?? 0;
		if (num == 0)
		{
			return 0.3f;
		}
		return Mathf.Clamp((float)num / 100f, 0.2f, 1f);
	}

	public static Vector3 KHHAIAPMDAF(NOIBENINIII AGFOOEIJDHF, Vector3 JOCLPKEJGPM, Vector3 GCJPMPHCKAN, out ILMOCGJOHPP FCDKIJEAMOF)
	{
		FCDKIJEAMOF = default;
		if (AGFOOEIJDHF == null)
		{
			return GCJPMPHCKAN;
		}
		Vector3 vector = GCJPMPHCKAN - JOCLPKEJGPM;
		Vector3 vector2 = new Vector3(vector.x, 0f, vector.z);
		float magnitude = vector2.magnitude;
		if (magnitude <= 1E-05f)
		{
			return GCJPMPHCKAN;
		}
		HGPIBPOOIAB();
		int num = (FCDKIJEAMOF.DCMCLJHBLGK = MCBIHBHNDDK(AGFOOEIJDHF.EJNJEKKMDMC, JOCLPKEJGPM));
		if (num == 0)
		{
			return GCJPMPHCKAN;
		}
		float num2 = OPLLFDNKEAC(AGFOOEIJDHF);
		Vector3 rhs = vector2 / magnitude;
		Vector3 rhs2 = Vector3.Cross(Vector3.up, rhs);
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			ref NKOPANPHDAC reference = ref HGAEILOPHMF[MPBPAHOKHNH[i]];
			Vector3 lhs = reference.BEGGJMADLDC - JOCLPKEJGPM;
			lhs.y = 0f;
			float num4 = Mathf.Sqrt(DCEJIKAEPGO[i]);
			float num5 = num2 + reference.EAEOCKOMKAO;
			float num6 = num5 - num4;
			if (!(Vector3.Dot(lhs, rhs) > 0f))
			{
				continue;
			}
			float num7 = Mathf.Min(num5 * 1.6f, 2.5f);
			if (num4 < num7)
			{
				float num8 = Vector3.Dot(lhs, rhs2);
				float num9;
				if (num8 * num8 < 0.05f)
				{
					num9 = 1f;
				}
				else
				{
					num9 = ((num8 > 0f) ? (-1f) : 1f);
				}
				float num10 = 1f - num4 / num7;
				if (num6 > 0f)
				{
					num10 += num6 / num5;
				}
				num3 += num9 * num10;
			}
		}
		if (num3 == 0f)
		{
			return GCJPMPHCKAN;
		}
		return JOCLPKEJGPM + Quaternion.AngleAxis(FCDKIJEAMOF.BNPLKFKGFEJ = Mathf.Clamp(num3 * 30f, -30f, 30f), Vector3.up) * vector2 + Vector3.up * vector.y;
	}
}
