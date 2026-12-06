using System;
using System.Collections.Generic;
using UnityEngine;

public static class EAGDJBGADOG
{
	private sealed class NJBHGLGHNIF
	{
		public readonly Dictionary<uint, int> DFEGOCLPCME = new Dictionary<uint, int>();

		public readonly Dictionary<int, uint> AEIHKGDNCED = new Dictionary<int, uint>();
	}

	private const int ENPGLHKCIEC = 6;

	private const int PDDIJKDPOCE = 16;

	private static readonly Dictionary<uint, NJBHGLGHNIF> OHJDEDJFBEK = new Dictionary<uint, NJBHGLGHNIF>();

	private static float CDHBKMAOBAB(uint IMBDBDFDNLH)
	{
		IMBDBDFDNLH ^= IMBDBDFDNLH >> 16;
		IMBDBDFDNLH *= 2146121005;
		IMBDBDFDNLH ^= IMBDBDFDNLH >> 15;
		return (float)IMBDBDFDNLH / 4.2949673E+09f * 2f * (float)Math.PI;
	}

	private static Vector3 BOOOMKJPADP(Vector3 AIKBEILBMJH, float KKLLNAOJDIL, int LIIAEDJDEMG, int CCFNJIAIHMB)
	{
		int num = LIIAEDJDEMG / CCFNJIAIHMB;
		float f = (float)(LIIAEDJDEMG % CCFNJIAIHMB) * ((float)Math.PI * 2f / (float)CCFNJIAIHMB);
		float num2 = Mathf.Max(0.5f, KKLLNAOJDIL) + (float)num * 0.8f;
		return AIKBEILBMJH + new Vector3(Mathf.Cos(f) * num2, 0f, Mathf.Sin(f) * num2);
	}

	public static void OEMNCLPKOPA(uint MDGKPNMCALN, uint NAOPAJELEDP)
	{
		if (OHJDEDJFBEK.TryGetValue(MDGKPNMCALN, out var value) && value.DFEGOCLPCME.TryGetValue(NAOPAJELEDP, out var value2))
		{
			value.DFEGOCLPCME.Remove(NAOPAJELEDP);
			value.AEIHKGDNCED.Remove(value2);
		}
	}

	public static void GCOIBHGFMOC(uint NAOPAJELEDP)
	{
		foreach (KeyValuePair<uint, NJBHGLGHNIF> item in OHJDEDJFBEK)
		{
			if (item.Value.DFEGOCLPCME.TryGetValue(NAOPAJELEDP, out var value))
			{
				item.Value.DFEGOCLPCME.Remove(NAOPAJELEDP);
				item.Value.AEIHKGDNCED.Remove(value);
			}
		}
	}

	private static int LGPJKKIJMAE(NJBHGLGHNIF NFKHNKCGMMP, int CCFNJIAIHMB, Vector3 NGLMAAGAABF, Vector3 AIKBEILBMJH, uint NAOPAJELEDP)
	{
		Vector3 vector = NGLMAAGAABF - AIKBEILBMJH;
		int num = Mathf.RoundToInt(((vector.sqrMagnitude > 0.001f) ? Mathf.Atan2(vector.z, vector.x) : CDHBKMAOBAB(NAOPAJELEDP)) / ((float)Math.PI * 2f) * (float)CCFNJIAIHMB);
		num = (num % CCFNJIAIHMB + CCFNJIAIHMB) % CCFNJIAIHMB;
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			int num2 = (num + i) % CCFNJIAIHMB;
			if (!NFKHNKCGMMP.AEIHKGDNCED.ContainsKey(num2))
			{
				return num2;
			}
			int num3 = (num - i + CCFNJIAIHMB) % CCFNJIAIHMB;
			if (!NFKHNKCGMMP.AEIHKGDNCED.ContainsKey(num3))
			{
				return num3;
			}
		}
		return CCFNJIAIHMB + (int)(NAOPAJELEDP % (uint)CCFNJIAIHMB);
	}

	public static Vector3 KIOMHMGBHLJ(uint MDGKPNMCALN, uint NAOPAJELEDP, Vector3 NGLMAAGAABF, Vector3 AIKBEILBMJH, float KKLLNAOJDIL, float NAGNPNOMGGA)
	{
		if (!OHJDEDJFBEK.TryGetValue(MDGKPNMCALN, out var value))
		{
			value = new NJBHGLGHNIF();
			OHJDEDJFBEK.Add(MDGKPNMCALN, value);
		}
		int cCFNJIAIHMB = Mathf.Clamp(Mathf.FloorToInt((float)Math.PI * 2f * Mathf.Max(KKLLNAOJDIL, 0.5f) / Mathf.Max(NAGNPNOMGGA * 2f + 0.15f, 0.35f)), 6, 16);
		if (!value.DFEGOCLPCME.TryGetValue(NAOPAJELEDP, out var value2))
		{
			value2 = LGPJKKIJMAE(value, cCFNJIAIHMB, NGLMAAGAABF, AIKBEILBMJH, NAOPAJELEDP);
			value.DFEGOCLPCME.set_Item(NAOPAJELEDP, value2);
			value.AEIHKGDNCED.set_Item(value2, NAOPAJELEDP);
		}
		return BOOOMKJPADP(AIKBEILBMJH, KKLLNAOJDIL, value2, cCFNJIAIHMB);
	}
}
