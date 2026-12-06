using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public static class KHIFCNCGDLK
{
	private struct MJNBLPHJMJG
	{
		public float BJPOPJMEDKP;

		public float EAEOCKOMKAO;

		public bool BEKHOLNEJPB;

		public GEOBAEMHBHB NAGCHEHLIDE;
	}

	private static Vector3[] AHPDNENFNDC = new Vector3[4]
	{
		new Vector3(1f, 0f, 1f),
		new Vector3(1f, 0f, -1f),
		new Vector3(-1f, 0f, -1f),
		new Vector3(-1f, 0f, 1f)
	};

	private static PHIKKEPADGA[] JCKLHEABNMP = new PHIKKEPADGA[4]
	{
		PHIKKEPADGA.eUp,
		PHIKKEPADGA.eRight,
		PHIKKEPADGA.eDown,
		PHIKKEPADGA.eLeft
	};

	private static Vector2[] GFFCFINCFBP = new Vector2[4]
	{
		new Vector2(0.9f, 0.9f),
		new Vector2(0.9f, -0.9f),
		new Vector2(-0.9f, -0.9f),
		new Vector2(-0.9f, 0.9f)
	};

	private static Vector2Int[] BKHMJIPDAOE = new Vector2Int[4]
	{
		new Vector2Int(0, 1),
		new Vector2Int(1, 0),
		new Vector2Int(0, -1),
		new Vector2Int(-1, 0)
	};

	private static Vector3 OOGBPEIGKPH(uint HBHJPAJAFIH, Vector3 MEEPHIGOIHK, MJNBLPHJMJG ABJEEAEBBID, Vector3 MKEMAJFGGCH)
	{
		bool flag = BNEDGAKGEJP(HBHJPAJAFIH, ABJEEAEBBID);
		Vector2 vector = OEOECJDKKGM.IPNEBCLEHDD(HBHJPAJAFIH);
		Vector2 vector2 = vector + GFFCFINCFBP[3];
		float num = ABJEEAEBBID.EAEOCKOMKAO * ABJEEAEBBID.EAEOCKOMKAO;
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector3 = vector + GFFCFINCFBP[i];
			if (flag || PEILBEFDBEK(HBHJPAJAFIH, JCKLHEABNMP[i], ABJEEAEBBID))
			{
				float num2 = MEEPHIGOIHK.x - vector2.x;
				float num3 = MEEPHIGOIHK.z - vector2.y;
				float num4 = vector3.x - vector2.x;
				float num5 = vector3.y - vector2.y;
				float num6 = (num2 * num4 + num3 * num5) / (num4 * num4 + num5 * num5);
				if (num6 <= 0f)
				{
					float num7 = num / (num2 * num2 + num3 * num3);
					if (num7 > 1f)
					{
						num7 = Mathf.Sqrt(num7) - 1f;
						MKEMAJFGGCH.x = KCMNEFHFOKH(MKEMAJFGGCH.x, num2 * num7);
						MKEMAJFGGCH.z = KCMNEFHFOKH(MKEMAJFGGCH.z, num3 * num7);
					}
				}
				else if (num6 >= 1f)
				{
					float num8 = MEEPHIGOIHK.x - vector3.x;
					float num9 = MEEPHIGOIHK.y - vector3.y;
					float num10 = num / (num8 * num8 + num9 * num9);
					if (num10 > 1f)
					{
						num10 = Mathf.Sqrt(num10) - 1f;
						MKEMAJFGGCH.x = KCMNEFHFOKH(MKEMAJFGGCH.x, num8 * num10);
						MKEMAJFGGCH.z = KCMNEFHFOKH(MKEMAJFGGCH.z, num9 * num10);
					}
				}
				else
				{
					float num11 = num2 - num6 * num4;
					float num12 = num3 - num6 * num5;
					float num13 = num / (num11 * num11 + num12 * num12);
					if (num13 > 1.05f)
					{
						num13 = Mathf.Sqrt(num13) - 1f;
						MKEMAJFGGCH.x = KCMNEFHFOKH(MKEMAJFGGCH.x, num11 * num13);
						MKEMAJFGGCH.z = KCMNEFHFOKH(MKEMAJFGGCH.z, num12 * num13);
					}
				}
			}
			vector2 = vector3;
		}
		return MKEMAJFGGCH;
	}

	public static Vector3 CNFBKHPHBLJ(Vector3 MEEPHIGOIHK, Vector3 HOIOOMJHBJL, float KKLLNAOJDIL, Vector3 AFEANGCIHIP, float GJDGIBEOFHA, Vector3 MHLMPFFFKNJ)
	{
		Vector3 mJKKFAGFKPA = MEEPHIGOIHK + MHLMPFFFKNJ;
		Vector3 vector = HOIOOMJHBJL + MHLMPFFFKNJ;
		MJNBLPHJMJG aBJEEAEBBID = default;
		aBJEEAEBBID.BEKHOLNEJPB = fix64.FNCJFNAMCBH(fix64.MEKONCAOKFG(mJKKFAGFKPA.y - KKLLNAOJDIL), OEOECJDKKGM.FHONLPNJDHA);
		aBJEEAEBBID.EAEOCKOMKAO = KKLLNAOJDIL;
		aBJEEAEBBID.BJPOPJMEDKP = mJKKFAGFKPA.y;
		aBJEEAEBBID.NAGCHEHLIDE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
		uint num = OEOECJDKKGM.OOMJHFMKNCA(OEOECJDKKGM.KLOPCBPOFEP(mJKKFAGFKPA));
		Vector3 mEEPHIGOIHK = MEEPHIGOIHK;
		if (BNEDGAKGEJP(num, aBJEEAEBBID))
		{
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			List<Vector2> list2 = global::CBJBMMNFNCJ<List<Vector2>>.BPNNBLKPKGL();
			DMIMJJAIIBH(list, list2, num, new Vector2(AFEANGCIHIP.x, AFEANGCIHIP.z), GJDGIBEOFHA * GJDGIBEOFHA, aBJEEAEBBID);
			float num2 = float.MaxValue;
			foreach (Vector2 item in list2)
			{
				Vector3 vector2 = new Vector3(item.x, MEEPHIGOIHK.y, item.y);
				float num3 = Vector3.SqrMagnitude(vector2 - vector);
				if (num3 < num2)
				{
					num2 = num3;
					mEEPHIGOIHK = vector2;
				}
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			global::CBJBMMNFNCJ<List<Vector2>>.ReleaseGlobal(list2);
		}
		return HKNBGKDGOOK(mEEPHIGOIHK, aBJEEAEBBID, MHLMPFFFKNJ);
	}

	private static Vector2 JCFKAPPMEME(Vector2 EPCMFJADIGC, float PKNMNHLCDOE, Vector2 NPCDOEFAJHH, Vector2 IIMJMBHHALK)
	{
		Vector2 vector = NPCDOEFAJHH - IIMJMBHHALK;
		float num = Vector2.Dot(EPCMFJADIGC - IIMJMBHHALK, vector) / vector.sqrMagnitude;
		Vector2 vector2 = IIMJMBHHALK + vector * num;
		float num2 = Mathf.Sqrt(PKNMNHLCDOE - (vector2 - EPCMFJADIGC).sqrMagnitude);
		Vector2 vector3 = vector2 - IIMJMBHHALK;
		float magnitude = vector3.magnitude;
		return IIMJMBHHALK + vector3 * (magnitude - num2) / magnitude;
	}

	private static void DMIMJJAIIBH(List<uint> KEEBCPENLIK, List<Vector2> JNPKKNPHAOK, uint ADGAEJOCILH, Vector2 IEELGIJIDAL, float BBBIJIOMNCP, MJNBLPHJMJG ABJEEAEBBID)
	{
		KEEBCPENLIK.Add(ADGAEJOCILH);
		ushort num = OEOECJDKKGM.PNLPOAPCPPF(ADGAEJOCILH);
		ushort num2 = OEOECJDKKGM.MGPCLHCKCHA(ADGAEJOCILH);
		Vector2 vector = OEOECJDKKGM.IPNEBCLEHDD(num, num2);
		Vector2 vector2 = vector + GFFCFINCFBP[3];
		bool flag = (vector2 - IEELGIJIDAL).sqrMagnitude < BBBIJIOMNCP;
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector3 = vector + GFFCFINCFBP[i];
			bool flag2 = (vector3 - IEELGIJIDAL).sqrMagnitude < BBBIJIOMNCP;
			if (flag != flag2)
			{
				Vector2Int vector2Int = BKHMJIPDAOE[i];
				uint num3 = OEOECJDKKGM.OOMJHFMKNCA((ushort)(num + vector2Int.x), (ushort)(num2 + vector2Int.y));
				if (!KEEBCPENLIK.Contains(num3))
				{
					if (BNEDGAKGEJP(num3, ABJEEAEBBID))
					{
						DMIMJJAIIBH(KEEBCPENLIK, JNPKKNPHAOK, num3, IEELGIJIDAL, BBBIJIOMNCP, ABJEEAEBBID);
					}
					else
					{
						Vector2 item = (flag ? JCFKAPPMEME(IEELGIJIDAL, BBBIJIOMNCP, vector2, vector3) : JCFKAPPMEME(IEELGIJIDAL, BBBIJIOMNCP, vector3, vector2)) + new Vector2((float)vector2Int.x * ABJEEAEBBID.EAEOCKOMKAO, (float)vector2Int.y * ABJEEAEBBID.EAEOCKOMKAO);
						JNPKKNPHAOK.Add(item);
					}
				}
			}
			else if (!flag && GLOHNDDICHG.LCLNHDBBCJM(IEELGIJIDAL.x, IEELGIJIDAL.y, vector2.x, vector2.y, vector3.x, vector3.y) < BBBIJIOMNCP)
			{
				Vector2Int vector2Int2 = BKHMJIPDAOE[i];
				uint num4 = OEOECJDKKGM.OOMJHFMKNCA((ushort)(num + vector2Int2.x), (ushort)(num2 + vector2Int2.y));
				if (!KEEBCPENLIK.Contains(num4))
				{
					if (BNEDGAKGEJP(num4, ABJEEAEBBID))
					{
						DMIMJJAIIBH(KEEBCPENLIK, JNPKKNPHAOK, num4, IEELGIJIDAL, BBBIJIOMNCP, ABJEEAEBBID);
					}
					else
					{
						DMLBNLIICBC(IEELGIJIDAL, BBBIJIOMNCP, vector2, vector3, out var DHJCDCCAMOA, out var MMDAOCFNNBE);
						Vector2 vector4 = new Vector2((float)vector2Int2.x * ABJEEAEBBID.EAEOCKOMKAO, (float)vector2Int2.y * ABJEEAEBBID.EAEOCKOMKAO);
						JNPKKNPHAOK.Add(DHJCDCCAMOA + vector4);
						JNPKKNPHAOK.Add(MMDAOCFNNBE + vector4);
					}
				}
			}
			if (JNPKKNPHAOK.Count >= 2)
			{
				break;
			}
			flag = flag2;
			vector2 = vector3;
		}
	}

	private static bool BNEDGAKGEJP(uint HBHJPAJAFIH, MJNBLPHJMJG ABJEEAEBBID)
	{
		if (!ABJEEAEBBID.BEKHOLNEJPB && ABJEEAEBBID.NAGCHEHLIDE.HEONOLNPPJC(HBHJPAJAFIH) != null)
		{
			return true;
		}
		if (ABJEEAEBBID.NAGCHEHLIDE.PDBOGHDKNJB(HBHJPAJAFIH, out var ODGIBDIELGO))
		{
			float num = ODGIBDIELGO.BEGGJMADLDC.y + (ODGIBDIELGO.FLCALEBFJAH ? 1f : fix64.KPIDMNAKHIJ(OEOECJDKKGM.KHEAEPNPJNE));
			return ABJEEAEBBID.BJPOPJMEDKP - ABJEEAEBBID.EAEOCKOMKAO < num;
		}
		return false;
	}

	private static void DMLBNLIICBC(Vector2 EPCMFJADIGC, float PKNMNHLCDOE, Vector2 DKJAFIMDMJJ, Vector2 JPBKFJGOIKG, out Vector2 DHJCDCCAMOA, out Vector2 MMDAOCFNNBE)
	{
		Vector2 vector = JPBKFJGOIKG - DKJAFIMDMJJ;
		float num = Vector2.Dot(EPCMFJADIGC - DKJAFIMDMJJ, vector) / vector.sqrMagnitude;
		Vector2 vector2 = DKJAFIMDMJJ + vector * num;
		float num2 = Mathf.Sqrt(PKNMNHLCDOE - (vector2 - EPCMFJADIGC).sqrMagnitude);
		Vector2 vector3 = vector2 - DKJAFIMDMJJ;
		float magnitude = vector3.magnitude;
		DHJCDCCAMOA = DKJAFIMDMJJ + vector3 * (magnitude - num2) / magnitude;
		MMDAOCFNNBE = DKJAFIMDMJJ + vector3 * (magnitude + num2) / magnitude;
	}

	private static float KCMNEFHFOKH(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		if (!(Mathf.Abs(ACCGGGPIHAM) > Mathf.Abs(FMDHHEJLPML)))
		{
			return FMDHHEJLPML;
		}
		return ACCGGGPIHAM;
	}

	private static Vector3 HKNBGKDGOOK(Vector3 MEEPHIGOIHK, MJNBLPHJMJG ABJEEAEBBID, Vector3 MHLMPFFFKNJ)
	{
		Vector3 vector = MEEPHIGOIHK + MHLMPFFFKNJ;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		Vector3 vector2 = Vector3.zero;
		for (int i = 0; i < 4; i++)
		{
			uint num = OEOECJDKKGM.BOHFMGEONNH(vector + AHPDNENFNDC[i] * ABJEEAEBBID.EAEOCKOMKAO);
			if (!list.Contains(num))
			{
				list.Add(num);
				vector2 = OOGBPEIGKPH(num, vector, ABJEEAEBBID, vector2);
			}
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		return MEEPHIGOIHK + vector2;
	}

	private static bool PEILBEFDBEK(uint HBHJPAJAFIH, PHIKKEPADGA JHFANBOIACB, MJNBLPHJMJG ABJEEAEBBID)
	{
		if (ABJEEAEBBID.NAGCHEHLIDE.EKCGLNHHPGD(HBHJPAJAFIH, JHFANBOIACB, out var ODGIBDIELGO))
		{
			float num = ODGIBDIELGO.BEGGJMADLDC.y + (ODGIBDIELGO.FLCALEBFJAH ? 1f : fix64.KPIDMNAKHIJ(OEOECJDKKGM.KHEAEPNPJNE));
			return ABJEEAEBBID.BJPOPJMEDKP - ABJEEAEBBID.EAEOCKOMKAO < num;
		}
		return false;
	}
}
