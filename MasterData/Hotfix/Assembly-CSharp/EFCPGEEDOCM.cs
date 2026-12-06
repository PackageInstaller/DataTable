using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class EFCPGEEDOCM
{
	private const float DCPLHIDCJHJ = 4f;

	private const int FLNAJGODBCL = 256;

	private const int BFNIDFDALLF = 64;

	private List<OKOIFJCENEH> CPFMCLAGOKB;

	private int MCGMOHNMHEG;

	private int GEPMNMPOKEF = -1;

	private float PLLOJFGHDDM;

	private float MDCPDLKEGKO;

	private float LKEECKPJDHM;

	private float BHJCJHPLJIE;

	private float EEKJDMBFNGK;

	private int NCIKOIHPMDB;

	private int EENJLGIIMGG;

	private int[] FCKGFKPGJNC = Array.Empty<int>();

	private int[] KCNGJEJPKKN = Array.Empty<int>();

	private int[] KDKGIOHLENC = Array.Empty<int>();

	private readonly List<int> NLHOIJOKBPC = new List<int>();

	private int[] BPIHGFAJMPG = Array.Empty<int>();

	private int OFMOEFMOMLL;

	private int KFNCIOADKDD(int DMDHHKAKIGL)
	{
		return Mathf.Clamp(DMDHHKAKIGL, 0, EENJLGIIMGG - 1);
	}

	private int NDDNLEELAOF(float DMDHHKAKIGL)
	{
		return Mathf.FloorToInt((DMDHHKAKIGL - MDCPDLKEGKO) / EEKJDMBFNGK);
	}

	private void OIODGDLDHPI()
	{
		if (OFMOEFMOMLL == int.MaxValue)
		{
			Array.Clear(BPIHGFAJMPG, 0, BPIHGFAJMPG.Length);
			OFMOEFMOMLL = 0;
		}
		OFMOEFMOMLL++;
	}

	public void ELMNKGIHNAF(List<OKOIFJCENEH> IGAIOFCCAMM, int CIKJEHLNBCI)
	{
		int num = IGAIOFCCAMM?.Count ?? 0;
		if (IGAIOFCCAMM != CPFMCLAGOKB || CIKJEHLNBCI != MCGMOHNMHEG || num != GEPMNMPOKEF)
		{
			CPFMCLAGOKB = IGAIOFCCAMM;
			MCGMOHNMHEG = CIKJEHLNBCI;
			GEPMNMPOKEF = num;
			LCDPGLOIAGK(IGAIOFCCAMM, num);
		}
	}

	private int ENOFJNBGGHG(float MDLJCPCEJCM)
	{
		return Mathf.FloorToInt((MDLJCPCEJCM - PLLOJFGHDDM) / EEKJDMBFNGK);
	}

	private int FBGBCKGEOEF(int MDLJCPCEJCM)
	{
		return Mathf.Clamp(MDLJCPCEJCM, 0, NCIKOIHPMDB - 1);
	}

	private void LCDPGLOIAGK(List<OKOIFJCENEH> IGAIOFCCAMM, int CCFNJIAIHMB)
	{
		NLHOIJOKBPC.Clear();
		NCIKOIHPMDB = 0;
		EENJLGIIMGG = 0;
		if (CCFNJIAIHMB == 0)
		{
			return;
		}
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			Rect aMHLHACEGKA = IGAIOFCCAMM.get_Item(i).AMHLHACEGKA;
			if (aMHLHACEGKA.xMin < num)
			{
				num = aMHLHACEGKA.xMin;
			}
			if (aMHLHACEGKA.yMin < num2)
			{
				num2 = aMHLHACEGKA.yMin;
			}
			if (aMHLHACEGKA.xMax > num3)
			{
				num3 = aMHLHACEGKA.xMax;
			}
			if (aMHLHACEGKA.yMax > num4)
			{
				num4 = aMHLHACEGKA.yMax;
			}
		}
		float num5 = Mathf.Max(num3 - num, num4 - num2);
		EEKJDMBFNGK = Mathf.Max(4f, num5 / 256f);
		PLLOJFGHDDM = num;
		MDCPDLKEGKO = num2;
		LKEECKPJDHM = num3;
		BHJCJHPLJIE = num4;
		NCIKOIHPMDB = Mathf.Clamp(Mathf.FloorToInt((num3 - num) / EEKJDMBFNGK) + 1, 1, 256);
		EENJLGIIMGG = Mathf.Clamp(Mathf.FloorToInt((num4 - num2) / EEKJDMBFNGK) + 1, 1, 256);
		int num6 = NCIKOIHPMDB * EENJLGIIMGG;
		if (FCKGFKPGJNC.Length < num6 + 1)
		{
			FCKGFKPGJNC = new int[num6 + 1];
		}
		if (KDKGIOHLENC.Length < num6)
		{
			KDKGIOHLENC = new int[num6];
		}
		Array.Clear(FCKGFKPGJNC, 0, num6 + 1);
		if (BPIHGFAJMPG.Length < CCFNJIAIHMB)
		{
			BPIHGFAJMPG = new int[CCFNJIAIHMB];
		}
		Array.Clear(BPIHGFAJMPG, 0, CCFNJIAIHMB);
		OFMOEFMOMLL = 0;
		for (int j = 0; j < CCFNJIAIHMB; j++)
		{
			Rect aMHLHACEGKA2 = IGAIOFCCAMM.get_Item(j).AMHLHACEGKA;
			int num7 = FBGBCKGEOEF(ENOFJNBGGHG(aMHLHACEGKA2.xMin));
			int num8 = FBGBCKGEOEF(ENOFJNBGGHG(aMHLHACEGKA2.xMax));
			int num9 = KFNCIOADKDD(NDDNLEELAOF(aMHLHACEGKA2.yMin));
			int num10 = KFNCIOADKDD(NDDNLEELAOF(aMHLHACEGKA2.yMax));
			if ((num8 - num7 + 1) * (num10 - num9 + 1) > 64)
			{
				NLHOIJOKBPC.Add(j);
				continue;
			}
			for (int k = num9; k <= num10; k++)
			{
				for (int l = num7; l <= num8; l++)
				{
					FCKGFKPGJNC[k * NCIKOIHPMDB + l + 1]++;
				}
			}
		}
		for (int m = 0; m < num6; m++)
		{
			FCKGFKPGJNC[m + 1] += FCKGFKPGJNC[m];
		}
		int num11 = FCKGFKPGJNC[num6];
		if (KCNGJEJPKKN.Length < num11)
		{
			KCNGJEJPKKN = new int[num11];
		}
		Array.Copy(FCKGFKPGJNC, KDKGIOHLENC, num6);
		int num12 = 0;
		for (int n = 0; n < CCFNJIAIHMB; n++)
		{
			if (num12 < NLHOIJOKBPC.Count && NLHOIJOKBPC.get_Item(num12) == n)
			{
				num12++;
				continue;
			}
			Rect aMHLHACEGKA3 = IGAIOFCCAMM.get_Item(n).AMHLHACEGKA;
			int num13 = FBGBCKGEOEF(ENOFJNBGGHG(aMHLHACEGKA3.xMin));
			int num14 = FBGBCKGEOEF(ENOFJNBGGHG(aMHLHACEGKA3.xMax));
			int num15 = KFNCIOADKDD(NDDNLEELAOF(aMHLHACEGKA3.yMin));
			int num16 = KFNCIOADKDD(NDDNLEELAOF(aMHLHACEGKA3.yMax));
			for (int num17 = num15; num17 <= num16; num17++)
			{
				for (int num18 = num13; num18 <= num14; num18++)
				{
					KCNGJEJPKKN[KDKGIOHLENC[num17 * NCIKOIHPMDB + num18]++] = n;
				}
			}
		}
	}

	private void JCEDDIJHIFM(int AONBOMAEOHM, int IPECNGCHNGO, int NPGHDHCADLC, int FEJKEEJAKIO, List<int> FFGKAHJEJMD)
	{
		for (int i = NPGHDHCADLC; i <= FEJKEEJAKIO; i++)
		{
			int num = i * NCIKOIHPMDB;
			for (int j = AONBOMAEOHM; j <= IPECNGCHNGO; j++)
			{
				int num2 = num + j;
				int num3 = FCKGFKPGJNC[num2 + 1];
				for (int k = FCKGFKPGJNC[num2]; k < num3; k++)
				{
					int num4 = KCNGJEJPKKN[k];
					if (BPIHGFAJMPG[num4] != OFMOEFMOMLL)
					{
						BPIHGFAJMPG[num4] = OFMOEFMOMLL;
						FFGKAHJEJMD.Add(num4);
					}
				}
			}
		}
	}

	public void GPOEJNEMCKF(Rect FEPFJGPPNLA, List<int> FFGKAHJEJMD)
	{
		if (GEPMNMPOKEF > 0)
		{
			int count = FFGKAHJEJMD.Count;
			OIODGDLDHPI();
			for (int i = 0; i < NLHOIJOKBPC.Count; i++)
			{
				int num = NLHOIJOKBPC.get_Item(i);
				BPIHGFAJMPG[num] = OFMOEFMOMLL;
				FFGKAHJEJMD.Add(num);
			}
			if (FEPFJGPPNLA.xMax >= PLLOJFGHDDM && FEPFJGPPNLA.xMin <= LKEECKPJDHM && FEPFJGPPNLA.yMax >= MDCPDLKEGKO && FEPFJGPPNLA.yMin <= BHJCJHPLJIE)
			{
				JCEDDIJHIFM(FBGBCKGEOEF(ENOFJNBGGHG(FEPFJGPPNLA.xMin)), FBGBCKGEOEF(ENOFJNBGGHG(FEPFJGPPNLA.xMax)), KFNCIOADKDD(NDDNLEELAOF(FEPFJGPPNLA.yMin)), KFNCIOADKDD(NDDNLEELAOF(FEPFJGPPNLA.yMax)), FFGKAHJEJMD);
			}
			FFGKAHJEJMD.Sort(count, FFGKAHJEJMD.Count - count, null);
		}
	}
}
