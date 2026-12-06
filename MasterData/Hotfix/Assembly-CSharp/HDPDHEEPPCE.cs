using System;
using System.Collections.Generic;
using UnityEngine;

public static class HDPDHEEPPCE
{
	private const float ENGCPNJJFAH = 1E-05f;

	public static bool IGGEBPGCEDO(OCBCMFOBANC ACCGGGPIHAM, OCBCMFOBANC FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.HFMEINEPBBE == COAFAECBGHI.Circle && FMDHHEJLPML.HFMEINEPBBE == COAFAECBGHI.Circle)
		{
			return (ACCGGGPIHAM.LLNFIDOBHCG - FMDHHEJLPML.LLNFIDOBHCG).sqrMagnitude < Mathf.Max(0f, ACCGGGPIHAM.EAEOCKOMKAO + FMDHHEJLPML.EAEOCKOMKAO - 1E-05f) * Mathf.Max(0f, ACCGGGPIHAM.EAEOCKOMKAO + FMDHHEJLPML.EAEOCKOMKAO - 1E-05f);
		}
		if (ACCGGGPIHAM.HFMEINEPBBE == COAFAECBGHI.Aabb && FMDHHEJLPML.HFMEINEPBBE == COAFAECBGHI.Aabb)
		{
			if (Mathf.Abs(ACCGGGPIHAM.LLNFIDOBHCG.x - FMDHHEJLPML.LLNFIDOBHCG.x) < ACCGGGPIHAM.DPMEPAOLEDB.x + FMDHHEJLPML.DPMEPAOLEDB.x - 1E-05f)
			{
				return Mathf.Abs(ACCGGGPIHAM.LLNFIDOBHCG.y - FMDHHEJLPML.LLNFIDOBHCG.y) < ACCGGGPIHAM.DPMEPAOLEDB.y + FMDHHEJLPML.DPMEPAOLEDB.y - 1E-05f;
			}
			return false;
		}
		if (ACCGGGPIHAM.HFMEINEPBBE == COAFAECBGHI.Circle)
		{
			return IGGEBPGCEDO(FMDHHEJLPML, ACCGGGPIHAM);
		}
		Rect rect = ACCGGGPIHAM.KLHFEKGGHDN;
		return (new Vector2(Mathf.Clamp(FMDHHEJLPML.LLNFIDOBHCG.x, rect.xMin, rect.xMax), Mathf.Clamp(FMDHHEJLPML.LLNFIDOBHCG.y, rect.yMin, rect.yMax)) - FMDHHEJLPML.LLNFIDOBHCG).sqrMagnitude < Mathf.Max(0f, FMDHHEJLPML.EAEOCKOMKAO - 1E-05f) * Mathf.Max(0f, FMDHHEJLPML.EAEOCKOMKAO - 1E-05f);
	}

	public static Vector2 MHPACOAEGAP(int BAEFHEELICO, int AFNGPMOHCIG, Vector2 HPFIIAAENEO, Vector2 BIOCKGJNEOP)
	{
		return new Vector2((float)BAEFHEELICO * (HPFIIAAENEO.x + BIOCKGJNEOP.x) - BIOCKGJNEOP.x, (float)AFNGPMOHCIG * (HPFIIAAENEO.y + BIOCKGJNEOP.y) - BIOCKGJNEOP.y) / 100f;
	}

	public static Rect JLKPCEEJOCA(Vector4 FHPEIBHNCNJ, Vector2 MICLJJNHJEA, Vector2 HPFIIAAENEO, Vector2 BIOCKGJNEOP)
	{
		Vector2 vector = (HPFIIAAENEO + BIOCKGJNEOP) / 100f;
		Vector2 vector2 = BIOCKGJNEOP / 200f;
		return Rect.MinMaxRect(Mathf.Clamp(MICLJJNHJEA.x - FHPEIBHNCNJ.w * vector.x + vector2.x, 0f, MICLJJNHJEA.x), Mathf.Clamp(MICLJJNHJEA.y - FHPEIBHNCNJ.z * vector.y + vector2.y, 0f, MICLJJNHJEA.y), Mathf.Clamp(MICLJJNHJEA.x - (FHPEIBHNCNJ.y - 1f) * vector.x + vector2.x, 0f, MICLJJNHJEA.x), Mathf.Clamp(MICLJJNHJEA.y - (FHPEIBHNCNJ.x - 1f) * vector.y + vector2.y, 0f, MICLJJNHJEA.y));
	}

	private static void IPAIAEEBFCH(Dictionary<Vector2, List<Vector2>> JEIPODLBIJA, Vector2 CONEILLICCH, Vector2 JCECOLIPJCB)
	{
		if (!JEIPODLBIJA.TryGetValue(CONEILLICCH, out var value))
		{
			value = new List<Vector2>();
			JEIPODLBIJA.Add(CONEILLICCH, value);
		}
		value.Add(JCECOLIPJCB);
	}

	public static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	public static Vector2 NMOJPMHFEJO(Vector2 MOMKFFADDKH, OCBCMFOBANC DFADCJIPDON, Vector2 DJPBLHKGAJE)
	{
		Vector2 lLNFIDOBHCG = DFADCJIPDON.LLNFIDOBHCG;
		lLNFIDOBHCG.x = Mathf.Clamp(lLNFIDOBHCG.x, DFADCJIPDON.DPMEPAOLEDB.x, DJPBLHKGAJE.x - DFADCJIPDON.DPMEPAOLEDB.x);
		lLNFIDOBHCG.y = Mathf.Clamp(lLNFIDOBHCG.y, DFADCJIPDON.DPMEPAOLEDB.y, DJPBLHKGAJE.y - DFADCJIPDON.DPMEPAOLEDB.y);
		return MOMKFFADDKH + lLNFIDOBHCG - DFADCJIPDON.LLNFIDOBHCG;
	}

	private static void CFMIANCOHBA(IList<Vector2> FBIDOAPEDIM, Vector2 MICLJJNHJEA, float FGCMPAFPBJP, float KKLLNAOJDIL, List<Vector3> JDEPPHKMMHG, List<int> IGAIOFCCAMM, List<Vector2> GOKNMDIDKNB)
	{
		if (FBIDOAPEDIM.Count < 3)
		{
			return;
		}
		int count = JDEPPHKMMHG.Count;
		for (int i = 0; i < FBIDOAPEDIM.Count; i++)
		{
			Vector2 vector = FBIDOAPEDIM.get_Item(i);
			Vector2 vector2 = vector - FBIDOAPEDIM.get_Item((i + FBIDOAPEDIM.Count - 1) % FBIDOAPEDIM.Count);
			Vector2 vector3 = FBIDOAPEDIM.get_Item((i + 1) % FBIDOAPEDIM.Count) - vector;
			float num = Mathf.Min(KKLLNAOJDIL, Mathf.Min(vector2.magnitude, vector3.magnitude) * 0.5f);
			vector2.Normalize();
			vector3.Normalize();
			float num2 = vector2.x * vector3.y - vector2.y * vector3.x;
			Vector2 vector4 = vector - vector2 * num + vector3 * num;
			float num3 = Mathf.Atan2(0f - vector3.y, 0f - vector3.x);
			float num4 = Mathf.Max(0f, num + num2 * FGCMPAFPBJP);
			for (int j = 0; j <= 12; j++)
			{
				float f = num3 + num2 * (float)Math.PI * 0.5f * (float)j / 12f;
				Vector2 vector5 = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
				Vector2 vector6 = vector4 + vector5 * num;
				Vector2 vector7 = vector4 + vector5 * num4;
				JDEPPHKMMHG.Add(vector6);
				JDEPPHKMMHG.Add(vector7);
				GOKNMDIDKNB.Add(new Vector2(vector6.x / MICLJJNHJEA.x, vector6.y / MICLJJNHJEA.y));
				GOKNMDIDKNB.Add(new Vector2(vector7.x / MICLJJNHJEA.x, vector7.y / MICLJJNHJEA.y));
			}
		}
		int num5 = (JDEPPHKMMHG.Count - count) / 2;
		for (int k = 0; k < num5; k++)
		{
			int num6 = count + k * 2;
			int num7 = count + (k + 1) % num5 * 2;
			IGAIOFCCAMM.Add(num6);
			IGAIOFCCAMM.Add(num7);
			IGAIOFCCAMM.Add(num6 + 1);
			IGAIOFCCAMM.Add(num7);
			IGAIOFCCAMM.Add(num7 + 1);
			IGAIOFCCAMM.Add(num6 + 1);
		}
	}

	private static void OLJMLOFBHND(Vector2 OPADFCOKLIM, Vector2 LNMBPJHDCHD, Func<Vector2, bool> LOILLEENKPO, ref Vector2 NECBFGMOMEM, ref float MEEPBPJJGMN)
	{
		if (!(LNMBPJHDCHD.sqrMagnitude >= MEEPBPJJGMN) && LOILLEENKPO(OPADFCOKLIM + LNMBPJHDCHD))
		{
			NECBFGMOMEM = OPADFCOKLIM + LNMBPJHDCHD;
			MEEPBPJJGMN = LNMBPJHDCHD.sqrMagnitude;
		}
	}

	private static void GDJMKHAACDK(Vector2 OPADFCOKLIM, OCBCMFOBANC DPDOBDFHAAO, OCBCMFOBANC IEELGIJIDAL, Rect PMMLMFADNNA, bool BMJNBDJJLMO, float FFJNBOFAEKN, Func<Vector2, bool> LOILLEENKPO, ref Vector2 NECBFGMOMEM, ref float MEEPBPJJGMN)
	{
		float num = (BMJNBDJJLMO ? DPDOBDFHAAO.EAEOCKOMKAO : (0f - DPDOBDFHAAO.EAEOCKOMKAO));
		for (int i = 0; i < 4; i++)
		{
			bool flag = i < 2;
			float num2 = i switch
			{
				2 => PMMLMFADNNA.yMin + num, 
				1 => PMMLMFADNNA.xMax - num, 
				0 => PMMLMFADNNA.xMin + num, 
				_ => PMMLMFADNNA.yMax - num, 
			};
			float num3 = (flag ? DPDOBDFHAAO.LLNFIDOBHCG.x : DPDOBDFHAAO.LLNFIDOBHCG.y);
			if (Mathf.Abs(num2 - num3) > FFJNBOFAEKN)
			{
				continue;
			}
			double num4 = num2 - (flag ? IEELGIJIDAL.LLNFIDOBHCG.x : IEELGIJIDAL.LLNFIDOBHCG.y);
			double num5 = DPDOBDFHAAO.EAEOCKOMKAO + IEELGIJIDAL.EAEOCKOMKAO;
			double num6 = num5 * num5 - num4 * num4;
			if (num6 < 0.0)
			{
				continue;
			}
			float num7 = (float)Math.Sqrt(num6);
			float num8 = (flag ? IEELGIJIDAL.LLNFIDOBHCG.y : IEELGIJIDAL.LLNFIDOBHCG.x);
			for (int j = -1; j <= 1; j += 2)
			{
				float num9 = num8 + (float)j * num7;
				if (!(num9 < (flag ? PMMLMFADNNA.yMin : PMMLMFADNNA.xMin)) && !(num9 > (flag ? PMMLMFADNNA.yMax : PMMLMFADNNA.xMax)))
				{
					Vector2 lNMBPJHDCHD = (flag ? new Vector2(num2, num9) : new Vector2(num9, num2)) - DPDOBDFHAAO.LLNFIDOBHCG;
					if (lNMBPJHDCHD.sqrMagnitude <= FFJNBOFAEKN * FFJNBOFAEKN)
					{
						OLJMLOFBHND(OPADFCOKLIM, lNMBPJHDCHD, LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
					}
				}
			}
		}
	}

	private static void PPNPIKOMIPF(List<Rect> CEAEALKNCLM, Rect AGCEGPFDELB)
	{
		for (int num = CEAEALKNCLM.Count - 1; num >= 0; num--)
		{
			Rect rect = CEAEALKNCLM.get_Item(num);
			float num2 = Mathf.Max(rect.xMin, AGCEGPFDELB.xMin);
			float num3 = Mathf.Min(rect.xMax, AGCEGPFDELB.xMax);
			float num4 = Mathf.Max(rect.yMin, AGCEGPFDELB.yMin);
			float num5 = Mathf.Min(rect.yMax, AGCEGPFDELB.yMax);
			if (!(num2 >= num3) && !(num4 >= num5))
			{
				CEAEALKNCLM.RemoveAt(num);
				if (rect.xMin < num2)
				{
					CEAEALKNCLM.Add(Rect.MinMaxRect(rect.xMin, rect.yMin, num2, rect.yMax));
				}
				if (num3 < rect.xMax)
				{
					CEAEALKNCLM.Add(Rect.MinMaxRect(num3, rect.yMin, rect.xMax, rect.yMax));
				}
				if (rect.yMin < num4)
				{
					CEAEALKNCLM.Add(Rect.MinMaxRect(num2, rect.yMin, num3, num4));
				}
				if (num5 < rect.yMax)
				{
					CEAEALKNCLM.Add(Rect.MinMaxRect(num2, num5, num3, rect.yMax));
				}
			}
		}
	}

	public static List<Rect> EBCJEJALILE(Vector2 MICLJJNHJEA, IList<Rect> GEJGDFKNKJM)
	{
		List<Rect> list = new List<Rect>
		{
			new Rect(Vector2.zero, MICLJJNHJEA)
		};
		foreach (Rect item in GEJGDFKNKJM)
		{
			PPNPIKOMIPF(list, item);
		}
		return list;
	}

	public static bool BPBGGLJHHIO(OCBCMFOBANC DFADCJIPDON, Vector2 DJPBLHKGAJE, IList<Rect> GEJGDFKNKJM)
	{
		Rect rect = DFADCJIPDON.KLHFEKGGHDN;
		if (!KHJMECKLPGG(rect.xMin) || !KHJMECKLPGG(rect.yMin) || !KHJMECKLPGG(rect.xMax) || !KHJMECKLPGG(rect.yMax) || rect.xMin < -1E-05f || rect.yMin < -1E-05f || rect.xMax > DJPBLHKGAJE.x + 1E-05f || rect.yMax > DJPBLHKGAJE.y + 1E-05f)
		{
			return false;
		}
		for (int i = 0; i < GEJGDFKNKJM.Count; i++)
		{
			Rect rect2 = GEJGDFKNKJM.get_Item(i);
			if (IGGEBPGCEDO(DFADCJIPDON, new OCBCMFOBANC
			{
				HFMEINEPBBE = COAFAECBGHI.Aabb,
				LLNFIDOBHCG = rect2.center,
				DPMEPAOLEDB = rect2.size * 0.5f
			}))
			{
				return false;
			}
		}
		return true;
	}

	public static bool DHDKHEFJBMC(Vector2 OPADFCOKLIM, Func<Vector2, bool> LOILLEENKPO, out Vector2 PLDNADKNAIA)
	{
		PLDNADKNAIA = OPADFCOKLIM;
		if (!KHJMECKLPGG(OPADFCOKLIM.x) || !KHJMECKLPGG(OPADFCOKLIM.y) || OPADFCOKLIM.x < -0.001f || OPADFCOKLIM.y < -0.001f || OPADFCOKLIM.x > 65.536f || OPADFCOKLIM.y > 65.536f)
		{
			return false;
		}
		int num = (int)Math.Round((double)OPADFCOKLIM.x * 1000.0, MidpointRounding.AwayFromZero);
		int num2 = (int)Math.Round((double)OPADFCOKLIM.y * 1000.0, MidpointRounding.AwayFromZero);
		Vector2 vector = new Vector2((float)num / 1000f, (float)num2 / 1000f);
		if (num >= 0 && num <= 65535 && num2 >= 0 && num2 <= 65535 && LOILLEENKPO(vector))
		{
			PLDNADKNAIA = vector;
			return true;
		}
		float num3 = float.MaxValue;
		bool result = false;
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i == 0 && j == 0)
				{
					continue;
				}
				int num4 = num + i;
				int num5 = num2 + j;
				if (num4 >= 0 && num4 <= 65535 && num5 >= 0 && num5 <= 65535)
				{
					Vector2 vector2 = new Vector2((float)num4 / 1000f, (float)num5 / 1000f);
					float sqrMagnitude = (vector2 - OPADFCOKLIM).sqrMagnitude;
					if (!(sqrMagnitude >= num3) && LOILLEENKPO(vector2))
					{
						PLDNADKNAIA = vector2;
						num3 = sqrMagnitude;
						result = true;
					}
				}
			}
		}
		return result;
	}

	public static OCBCMFOBANC OIIJCLGOLKF(COAFAECBGHI FJGNLLKNIHD, Vector2 OPADFCOKLIM, float DHGMFPJDFNG, bool ONNHDJNINMJ, Vector2 MKEMAJFGGCH, Vector2 PFELAHGAKCI, float GMFEAPEFCJP = -1f)
	{
		if (ONNHDJNINMJ)
		{
			MKEMAJFGGCH.x = 0f - MKEMAJFGGCH.x;
		}
		if (FJGNLLKNIHD == COAFAECBGHI.Circle)
		{
			float num = ((GMFEAPEFCJP >= 0f) ? GMFEAPEFCJP : PFELAHGAKCI.magnitude);
			return new OCBCMFOBANC
			{
				HFMEINEPBBE = FJGNLLKNIHD,
				LLNFIDOBHCG = OPADFCOKLIM + DCLAJKEOCMC(MKEMAJFGGCH, DHGMFPJDFNG),
				EAEOCKOMKAO = num,
				DPMEPAOLEDB = Vector2.one * num
			};
		}
		Vector2 vector = DCLAJKEOCMC(new Vector2(PFELAHGAKCI.x, 0f), DHGMFPJDFNG);
		Vector2 vector2 = DCLAJKEOCMC(new Vector2(0f, PFELAHGAKCI.y), DHGMFPJDFNG);
		return new OCBCMFOBANC
		{
			HFMEINEPBBE = FJGNLLKNIHD,
			LLNFIDOBHCG = OPADFCOKLIM + DCLAJKEOCMC(MKEMAJFGGCH, DHGMFPJDFNG),
			DPMEPAOLEDB = new Vector2(Mathf.Abs(vector.x) + Mathf.Abs(vector2.x), Mathf.Abs(vector.y) + Mathf.Abs(vector2.y))
		};
	}

	public static Vector2 BCBJBHOCOKG(Vector2 OPADFCOKLIM, OCBCMFOBANC DFADCJIPDON, Vector2 DJPBLHKGAJE, IList<OCBCMFOBANC> DBBKMPFPCAD, float FFJNBOFAEKN, Func<Vector2, bool> LOILLEENKPO, IList<Rect> GEJGDFKNKJM = null)
	{
		Rect rect = DFADCJIPDON.KLHFEKGGHDN;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		IKIGBEMBPMC(0f - rect.xMin, FFJNBOFAEKN, list);
		IKIGBEMBPMC(DJPBLHKGAJE.x - rect.xMax, FFJNBOFAEKN, list);
		IKIGBEMBPMC(0f - rect.yMin, FFJNBOFAEKN, list2);
		IKIGBEMBPMC(DJPBLHKGAJE.y - rect.yMax, FFJNBOFAEKN, list2);
		foreach (OCBCMFOBANC item in DBBKMPFPCAD)
		{
			if (DFADCJIPDON.HFMEINEPBBE != COAFAECBGHI.Circle && item.HFMEINEPBBE != COAFAECBGHI.Circle)
			{
				Rect rect2 = item.KLHFEKGGHDN;
				IKIGBEMBPMC(rect2.xMin - rect.xMin, FFJNBOFAEKN, list);
				IKIGBEMBPMC(rect2.xMin - rect.xMax, FFJNBOFAEKN, list);
				IKIGBEMBPMC(rect2.xMax - rect.xMin, FFJNBOFAEKN, list);
				IKIGBEMBPMC(rect2.xMax - rect.xMax, FFJNBOFAEKN, list);
				IKIGBEMBPMC(rect2.yMin - rect.yMin, FFJNBOFAEKN, list2);
				IKIGBEMBPMC(rect2.yMin - rect.yMax, FFJNBOFAEKN, list2);
				IKIGBEMBPMC(rect2.yMax - rect.yMin, FFJNBOFAEKN, list2);
				IKIGBEMBPMC(rect2.yMax - rect.yMax, FFJNBOFAEKN, list2);
			}
		}
		if (GEJGDFKNKJM != null && DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Aabb)
		{
			foreach (Rect item2 in GEJGDFKNKJM)
			{
				if (rect.yMax >= item2.yMin - FFJNBOFAEKN && rect.yMin <= item2.yMax + FFJNBOFAEKN)
				{
					IKIGBEMBPMC(item2.xMin - rect.xMax, FFJNBOFAEKN, list);
					IKIGBEMBPMC(item2.xMax - rect.xMin, FFJNBOFAEKN, list);
				}
				if (rect.xMax >= item2.xMin - FFJNBOFAEKN && rect.xMin <= item2.xMax + FFJNBOFAEKN)
				{
					IKIGBEMBPMC(item2.yMin - rect.yMax, FFJNBOFAEKN, list2);
					IKIGBEMBPMC(item2.yMax - rect.yMin, FFJNBOFAEKN, list2);
				}
			}
		}
		Vector2 NECBFGMOMEM = OPADFCOKLIM;
		float MEEPBPJJGMN = float.PositiveInfinity;
		foreach (float item3 in list)
		{
			foreach (float item4 in list2)
			{
				OLJMLOFBHND(OPADFCOKLIM, new Vector2(item3, item4), LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
		}
		if (float.IsPositiveInfinity(MEEPBPJJGMN))
		{
			foreach (float item5 in list)
			{
				OLJMLOFBHND(OPADFCOKLIM, new Vector2(item5, 0f), LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
			foreach (float item6 in list2)
			{
				OLJMLOFBHND(OPADFCOKLIM, new Vector2(0f, item6), LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
		}
		if (DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Circle)
		{
			foreach (OCBCMFOBANC item7 in DBBKMPFPCAD)
			{
				if (item7.HFMEINEPBBE != COAFAECBGHI.Circle)
				{
					continue;
				}
				Vector2 vector = DFADCJIPDON.LLNFIDOBHCG - item7.LLNFIDOBHCG;
				float magnitude = vector.magnitude;
				if (!(magnitude <= 1E-05f))
				{
					float num = DFADCJIPDON.EAEOCKOMKAO + item7.EAEOCKOMKAO - magnitude;
					if (Mathf.Abs(num) <= FFJNBOFAEKN)
					{
						OLJMLOFBHND(OPADFCOKLIM, vector * (num / magnitude), LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
					}
				}
			}
		}
		foreach (OCBCMFOBANC item8 in DBBKMPFPCAD)
		{
			if (DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Circle && item8.HFMEINEPBBE == COAFAECBGHI.Aabb)
			{
				EOIIIBAJECG(OPADFCOKLIM, DFADCJIPDON, item8.KLHFEKGGHDN, CCBAIAGMJJL: true, FFJNBOFAEKN, LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
			else if (DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Aabb && item8.HFMEINEPBBE == COAFAECBGHI.Circle)
			{
				EOIIIBAJECG(OPADFCOKLIM, item8, DFADCJIPDON.KLHFEKGGHDN, CCBAIAGMJJL: false, FFJNBOFAEKN, LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
		}
		if (DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Circle && GEJGDFKNKJM != null)
		{
			foreach (Rect item9 in GEJGDFKNKJM)
			{
				EOIIIBAJECG(OPADFCOKLIM, DFADCJIPDON, item9, CCBAIAGMJJL: true, FFJNBOFAEKN, LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
		}
		if (DFADCJIPDON.HFMEINEPBBE == COAFAECBGHI.Circle)
		{
			Vector2 NECBFGMOMEM2 = OPADFCOKLIM;
			float MEEPBPJJGMN2 = float.PositiveInfinity;
			for (int i = 0; i < DBBKMPFPCAD.Count; i++)
			{
				OCBCMFOBANC oCBCMFOBANC = DBBKMPFPCAD.get_Item(i);
				if (oCBCMFOBANC.HFMEINEPBBE != COAFAECBGHI.Circle || Mathf.Abs((DFADCJIPDON.LLNFIDOBHCG - oCBCMFOBANC.LLNFIDOBHCG).magnitude - DFADCJIPDON.EAEOCKOMKAO - oCBCMFOBANC.EAEOCKOMKAO) > FFJNBOFAEKN)
				{
					continue;
				}
				GDJMKHAACDK(OPADFCOKLIM, DFADCJIPDON, oCBCMFOBANC, new Rect(Vector2.zero, DJPBLHKGAJE), BMJNBDJJLMO: true, FFJNBOFAEKN, LOILLEENKPO, ref NECBFGMOMEM2, ref MEEPBPJJGMN2);
				if (GEJGDFKNKJM != null)
				{
					foreach (Rect item10 in GEJGDFKNKJM)
					{
						GDJMKHAACDK(OPADFCOKLIM, DFADCJIPDON, oCBCMFOBANC, item10, BMJNBDJJLMO: false, FFJNBOFAEKN, LOILLEENKPO, ref NECBFGMOMEM2, ref MEEPBPJJGMN2);
					}
				}
				for (int j = i + 1; j < DBBKMPFPCAD.Count; j++)
				{
					OCBCMFOBANC hDONKAAPFGN = DBBKMPFPCAD.get_Item(j);
					if (hDONKAAPFGN.HFMEINEPBBE == COAFAECBGHI.Circle && !(Mathf.Abs((DFADCJIPDON.LLNFIDOBHCG - hDONKAAPFGN.LLNFIDOBHCG).magnitude - DFADCJIPDON.EAEOCKOMKAO - hDONKAAPFGN.EAEOCKOMKAO) > FFJNBOFAEKN))
					{
						IJHHPABIHND(OPADFCOKLIM, DFADCJIPDON, oCBCMFOBANC, hDONKAAPFGN, FFJNBOFAEKN, LOILLEENKPO, ref NECBFGMOMEM2, ref MEEPBPJJGMN2);
					}
				}
			}
			if (!float.IsPositiveInfinity(MEEPBPJJGMN2))
			{
				return NECBFGMOMEM2;
			}
		}
		return NECBFGMOMEM;
	}

	public static void OIHMLHMFFDN(Vector2 MICLJJNHJEA, IList<Rect> GEJGDFKNKJM, List<Vector3> JDEPPHKMMHG, List<int> IGAIOFCCAMM, List<Vector2> GOKNMDIDKNB, float JFNOPJALJEH = 0f, float MGJLCKIBPPG = 0f)
	{
		JDEPPHKMMHG.Clear();
		IGAIOFCCAMM.Clear();
		GOKNMDIDKNB.Clear();
		List<Rect> list = EBCJEJALILE(MICLJJNHJEA, GEJGDFKNKJM);
		if (JFNOPJALJEH > 0f && MGJLCKIBPPG > 0f)
		{
			LMKEBGNEPLM(list, MICLJJNHJEA, JFNOPJALJEH, MGJLCKIBPPG, JDEPPHKMMHG, IGAIOFCCAMM, GOKNMDIDKNB);
			return;
		}
		if (JFNOPJALJEH > 0f)
		{
			List<Rect> list2 = new List<Rect>();
			foreach (Rect item in list)
			{
				List<Rect> list3 = new List<Rect> { Rect.MinMaxRect(item.xMin - JFNOPJALJEH, item.yMin - JFNOPJALJEH, item.xMax + JFNOPJALJEH, item.yMax + JFNOPJALJEH) };
				foreach (Rect item2 in list2)
				{
					PPNPIKOMIPF(list3, item2);
				}
				list2.AddRange(list3);
			}
			foreach (Rect item3 in list)
			{
				PPNPIKOMIPF(list2, item3);
			}
			list = list2;
		}
		foreach (Rect item4 in list)
		{
			int count = JDEPPHKMMHG.Count;
			JDEPPHKMMHG.Add(new Vector3(item4.xMin, item4.yMin));
			JDEPPHKMMHG.Add(new Vector3(item4.xMax, item4.yMin));
			JDEPPHKMMHG.Add(new Vector3(item4.xMax, item4.yMax));
			JDEPPHKMMHG.Add(new Vector3(item4.xMin, item4.yMax));
			for (int i = count; i < count + 4; i++)
			{
				GOKNMDIDKNB.Add(new Vector2(JDEPPHKMMHG.get_Item(i).x / MICLJJNHJEA.x, JDEPPHKMMHG.get_Item(i).y / MICLJJNHJEA.y));
			}
			IGAIOFCCAMM.Add(count);
			IGAIOFCCAMM.Add(count + 2);
			IGAIOFCCAMM.Add(count + 1);
			IGAIOFCCAMM.Add(count);
			IGAIOFCCAMM.Add(count + 3);
			IGAIOFCCAMM.Add(count + 2);
		}
	}

	private static void IJHHPABIHND(Vector2 OPADFCOKLIM, OCBCMFOBANC DPDOBDFHAAO, OCBCMFOBANC LAPECPONGPF, OCBCMFOBANC HDONKAAPFGN, float FFJNBOFAEKN, Func<Vector2, bool> LOILLEENKPO, ref Vector2 NECBFGMOMEM, ref float MEEPBPJJGMN)
	{
		Vector2 vector = HDONKAAPFGN.LLNFIDOBHCG - LAPECPONGPF.LLNFIDOBHCG;
		double num = vector.magnitude;
		double num2 = DPDOBDFHAAO.EAEOCKOMKAO + LAPECPONGPF.EAEOCKOMKAO;
		double num3 = DPDOBDFHAAO.EAEOCKOMKAO + HDONKAAPFGN.EAEOCKOMKAO;
		if (num <= 9.999999747378752E-06 || num > num2 + num3 || num < Math.Abs(num2 - num3))
		{
			return;
		}
		double num4 = (num2 * num2 - num3 * num3 + num * num) / (2.0 * num);
		double num5 = Math.Sqrt(Math.Max(0.0, num2 * num2 - num4 * num4));
		Vector2 vector2 = vector / (float)num;
		Vector2 vector3 = LAPECPONGPF.LLNFIDOBHCG + vector2 * (float)num4;
		Vector2 vector4 = new Vector2(0f - vector2.y, vector2.x) * (float)num5;
		for (int i = -1; i <= 1; i += 2)
		{
			Vector2 lNMBPJHDCHD = vector3 + vector4 * i - DPDOBDFHAAO.LLNFIDOBHCG;
			if (lNMBPJHDCHD.sqrMagnitude <= FFJNBOFAEKN * FFJNBOFAEKN)
			{
				OLJMLOFBHND(OPADFCOKLIM, lNMBPJHDCHD, LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
		}
	}

	private static void LMKEBGNEPLM(IList<Rect> CEAEALKNCLM, Vector2 MICLJJNHJEA, float FGCMPAFPBJP, float KKLLNAOJDIL, List<Vector3> JDEPPHKMMHG, List<int> IGAIOFCCAMM, List<Vector2> GOKNMDIDKNB)
	{
		SortedSet<float> sortedSet = new SortedSet<float>();
		SortedSet<float> sortedSet2 = new SortedSet<float>();
		foreach (Rect item in CEAEALKNCLM)
		{
			sortedSet.Add(item.xMin);
			sortedSet.Add(item.xMax);
			sortedSet2.Add(item.yMin);
			sortedSet2.Add(item.yMax);
		}
		List<float> list = new List<float>(sortedSet);
		List<float> list2 = new List<float>(sortedSet2);
		if (list.Count < 2 || list2.Count < 2)
		{
			return;
		}
		bool[,] array = new bool[list.Count - 1, list2.Count - 1];
		for (int i = 0; i < list.Count - 1; i++)
		{
			for (int j = 0; j < list2.Count - 1; j++)
			{
				Vector2 point = new Vector2((list.get_Item(i) + list.get_Item(i + 1)) * 0.5f, (list2.get_Item(j) + list2.get_Item(j + 1)) * 0.5f);
				foreach (Rect item2 in CEAEALKNCLM)
				{
					if (item2.Contains(point))
					{
						array[i, j] = true;
						break;
					}
				}
			}
		}
		Dictionary<Vector2, List<Vector2>> dictionary = new Dictionary<Vector2, List<Vector2>>();
		for (int k = 0; k < list.Count - 1; k++)
		{
			for (int l = 0; l < list2.Count - 1; l++)
			{
				if (array[k, l])
				{
					Vector2 vector = new Vector2(list.get_Item(k), list2.get_Item(l));
					Vector2 vector2 = new Vector2(list.get_Item(k + 1), list2.get_Item(l));
					Vector2 vector3 = new Vector2(list.get_Item(k + 1), list2.get_Item(l + 1));
					Vector2 vector4 = new Vector2(list.get_Item(k), list2.get_Item(l + 1));
					if (l == 0 || !array[k, l - 1])
					{
						IPAIAEEBFCH(dictionary, vector, vector2);
					}
					if (k == list.Count - 2 || !array[k + 1, l])
					{
						IPAIAEEBFCH(dictionary, vector2, vector3);
					}
					if (l == list2.Count - 2 || !array[k, l + 1])
					{
						IPAIAEEBFCH(dictionary, vector3, vector4);
					}
					if (k == 0 || !array[k - 1, l])
					{
						IPAIAEEBFCH(dictionary, vector4, vector);
					}
				}
			}
		}
		while (dictionary.Count > 0)
		{
			Vector2 vector5 = default;
			using (Dictionary<Vector2, List<Vector2>>.Enumerator enumerator2 = dictionary.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					vector5 = enumerator2.Current.Key;
				}
			}
			List<Vector2> list3 = new List<Vector2>();
			Vector2 vector6 = vector5;
			Vector2 vector7 = Vector2.zero;
			do
			{
				list3.Add(vector6);
				List<Vector2> list4 = dictionary.get_Item(vector6);
				int index = 0;
				if (list4.Count > 1)
				{
					float num = float.MinValue;
					for (int m = 0; m < list4.Count; m++)
					{
						Vector2 normalized = (list4.get_Item(m) - vector6).normalized;
						float num2 = vector7.x * normalized.y - vector7.y * normalized.x;
						if (!(num2 <= num))
						{
							num = num2;
							index = m;
						}
					}
				}
				Vector2 vector8 = list4.get_Item(index);
				list4.RemoveAt(index);
				if (list4.Count == 0)
				{
					dictionary.Remove(vector6);
				}
				vector7 = (vector8 - vector6).normalized;
				vector6 = vector8;
			}
			while (!vector6.Equals(vector5));
			for (int num3 = list3.Count - 1; num3 >= 0; num3--)
			{
				Vector2 lhs = list3.get_Item(num3) - list3.get_Item((num3 + list3.Count - 1) % list3.Count);
				Vector2 rhs = list3.get_Item((num3 + 1) % list3.Count) - list3.get_Item(num3);
				if (lhs.x * rhs.y - lhs.y * rhs.x == 0f && Vector2.Dot(lhs, rhs) > 0f)
				{
					list3.RemoveAt(num3);
				}
			}
			CFMIANCOHBA(list3, MICLJJNHJEA, FGCMPAFPBJP, KKLLNAOJDIL, JDEPPHKMMHG, IGAIOFCCAMM, GOKNMDIDKNB);
		}
	}

	private static void IKIGBEMBPMC(float LNMBPJHDCHD, float FFJNBOFAEKN, List<float> FNKONFFJOBC)
	{
		if (Mathf.Abs(LNMBPJHDCHD) <= FFJNBOFAEKN && !FNKONFFJOBC.Contains(LNMBPJHDCHD))
		{
			FNKONFFJOBC.Add(LNMBPJHDCHD);
		}
	}

	private static void EOIIIBAJECG(Vector2 OPADFCOKLIM, OCBCMFOBANC LJCDACMECBD, Rect ODKMBEEDKME, bool CCBAIAGMJJL, float FFJNBOFAEKN, Func<Vector2, bool> LOILLEENKPO, ref Vector2 NECBFGMOMEM, ref float MEEPBPJJGMN)
	{
		Vector2 vector = new Vector2(Mathf.Clamp(LJCDACMECBD.LLNFIDOBHCG.x, ODKMBEEDKME.xMin, ODKMBEEDKME.xMax), Mathf.Clamp(LJCDACMECBD.LLNFIDOBHCG.y, ODKMBEEDKME.yMin, ODKMBEEDKME.yMax));
		Vector2 vector2 = LJCDACMECBD.LLNFIDOBHCG - vector;
		float magnitude = vector2.magnitude;
		if (!(magnitude <= 1E-05f))
		{
			float num = LJCDACMECBD.EAEOCKOMKAO - magnitude;
			if (!(Mathf.Abs(num) > FFJNBOFAEKN))
			{
				Vector2 vector3 = vector2 * (num / magnitude);
				OLJMLOFBHND(OPADFCOKLIM, CCBAIAGMJJL ? vector3 : (-vector3), LOILLEENKPO, ref NECBFGMOMEM, ref MEEPBPJJGMN);
			}
		}
	}

	public static Vector2 DCLAJKEOCMC(Vector2 PLBJLNMMDCI, float DHGMFPJDFNG)
	{
		float num = Mathf.Repeat(DHGMFPJDFNG, 360f);
		if (num == 0f)
		{
			return PLBJLNMMDCI;
		}
		if (num == 90f)
		{
			return new Vector2(0f - PLBJLNMMDCI.y, PLBJLNMMDCI.x);
		}
		if (num == 180f)
		{
			return -PLBJLNMMDCI;
		}
		if (num == 270f)
		{
			return new Vector2(PLBJLNMMDCI.y, 0f - PLBJLNMMDCI.x);
		}
		float f = DHGMFPJDFNG * ((float)Math.PI / 180f);
		return new Vector2(PLBJLNMMDCI.x * Mathf.Cos(f) - PLBJLNMMDCI.y * Mathf.Sin(f), PLBJLNMMDCI.x * Mathf.Sin(f) + PLBJLNMMDCI.y * Mathf.Cos(f));
	}

	public static HashSet<int> ENFLGAFEDIP(IList<OCBCMFOBANC> DFADCJIPDON)
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < DFADCJIPDON.Count; i++)
		{
			for (int j = i + 1; j < DFADCJIPDON.Count; j++)
			{
				if (IGGEBPGCEDO(DFADCJIPDON.get_Item(i), DFADCJIPDON.get_Item(j)))
				{
					hashSet.Add(i);
					hashSet.Add(j);
				}
			}
		}
		return hashSet;
	}

	public static Vector2 NDGEKDKFMKI(Vector2 OEKBDIEELED, Rect LCJLMKKNLKN)
	{
		return new Vector2(Mathf.Clamp(OEKBDIEELED.x, LCJLMKKNLKN.xMin, LCJLMKKNLKN.xMax), Mathf.Clamp(OEKBDIEELED.y, LCJLMKKNLKN.yMin, LCJLMKKNLKN.yMax));
	}
}
