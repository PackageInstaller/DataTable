using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class JALENEHDNEB
{
	private float EEKJDMBFNGK = 4f;

	private float HNMEDNOAEGM = 0.25f;

	private float EGDEOFILCGF = 8f;

	private uint[] DJIDLCGGJNP;

	private long[] NHGANPAIKDC;

	private int NKECONKLHPB;

	private readonly Dictionary<long, long> EBLNGOGNECM = new Dictionary<long, long>(256);

	private readonly Dictionary<long, int> KCCGPIMJDPP = new Dictionary<long, int>(256);

	private readonly Dictionary<long, int> NJHBDEHDFEO = new Dictionary<long, int>(256);

	private int[] FODKMHDGKKI;

	private uint[] DGIKLJJKBBA;

	private float[] LMBHFELPBHH;

	private float[] NHBGKMPCCFJ;

	private float[] JOKLBGAJOCF;

	private int EGGIBKCFJFM;

	private float DHCEJIGDNIA;

	[CompilerGenerated]
	private int PNJJCGKAHFN__BackingField;

	public float INBKPHMDIJI => DHCEJIGDNIA;

	public int IIJNLCEIHOF => EGGIBKCFJFM;

	public int APFFMGEEKHL
	{
		[CompilerGenerated]
		get
		{
			return PNJJCGKAHFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNJJCGKAHFN__BackingField = value;
		}
	}

	public int MNELADAJEDD => NKECONKLHPB;

	public void EHMPPDHGAEJ(float MDLJCPCEJCM, float DMDHHKAKIGL, float EHDMCGPHGEC, List<uint> PLDNADKNAIA)
	{
		if (float.IsPositiveInfinity(EHDMCGPHGEC))
		{
			for (int i = 0; i < NKECONKLHPB; i++)
			{
				PLDNADKNAIA.Add(DJIDLCGGJNP[i]);
			}
			for (int j = 0; j < EGGIBKCFJFM; j++)
			{
				PLDNADKNAIA.Add(DGIKLJJKBBA[j]);
			}
			return;
		}
		float num = EHDMCGPHGEC + DHCEJIGDNIA;
		int num2 = NCNKMEFOGOP(MDLJCPCEJCM - num);
		int num3 = NCNKMEFOGOP(MDLJCPCEJCM + num);
		int num4 = NCNKMEFOGOP(DMDHHKAKIGL - num);
		int num5 = NCNKMEFOGOP(DMDHHKAKIGL + num);
		for (int k = num2; k <= num3; k++)
		{
			for (int l = num4; l <= num5; l++)
			{
				long key = BBBNMJBJKFD(k, l);
				if (EBLNGOGNECM.TryGetValue(key, out var value))
				{
					int num6 = (int)(value >> 32);
					int num7 = (int)(value & 0xFFFFFFFFu);
					for (int m = 0; m < num7; m++)
					{
						PLDNADKNAIA.Add(DJIDLCGGJNP[FODKMHDGKKI[num6 + m]]);
					}
				}
			}
		}
		for (int n = 0; n < EGGIBKCFJFM; n++)
		{
			float num8 = LMBHFELPBHH[n] - MDLJCPCEJCM;
			float num9 = NHBGKMPCCFJ[n] - DMDHHKAKIGL;
			float num10 = EHDMCGPHGEC + JOKLBGAJOCF[n];
			if (num8 * num8 + num9 * num9 <= num10 * num10)
			{
				PLDNADKNAIA.Add(DGIKLJJKBBA[n]);
			}
		}
	}

	private void LDCLFLCGALP(int OAOGNLALFOE)
	{
		if (DJIDLCGGJNP == null || DJIDLCGGJNP.Length < OAOGNLALFOE)
		{
			int num;
			for (num = ((DJIDLCGGJNP == null) ? 256 : (DJIDLCGGJNP.Length * 2)); num < OAOGNLALFOE; num *= 2)
			{
			}
			Array.Resize(ref DJIDLCGGJNP, num);
			Array.Resize(ref NHGANPAIKDC, num);
		}
	}

	public void FHBCJJDONJI(uint IHCHOJFOAAJ, float MDLJCPCEJCM, float DMDHHKAKIGL, float KKLLNAOJDIL)
	{
		if (KKLLNAOJDIL > EGDEOFILCGF)
		{
			EPFJHHDJCPI(EGGIBKCFJFM + 1);
			DGIKLJJKBBA[EGGIBKCFJFM] = IHCHOJFOAAJ;
			LMBHFELPBHH[EGGIBKCFJFM] = MDLJCPCEJCM;
			NHBGKMPCCFJ[EGGIBKCFJFM] = DMDHHKAKIGL;
			JOKLBGAJOCF[EGGIBKCFJFM] = KKLLNAOJDIL;
			EGGIBKCFJFM++;
			return;
		}
		if (KKLLNAOJDIL > DHCEJIGDNIA)
		{
			DHCEJIGDNIA = KKLLNAOJDIL;
		}
		LDCLFLCGALP(NKECONKLHPB + 1);
		long num = BBBNMJBJKFD(NCNKMEFOGOP(MDLJCPCEJCM), NCNKMEFOGOP(DMDHHKAKIGL));
		DJIDLCGGJNP[NKECONKLHPB] = IHCHOJFOAAJ;
		NHGANPAIKDC[NKECONKLHPB] = num;
		NKECONKLHPB++;
		KCCGPIMJDPP.TryGetValue(num, out var value);
		KCCGPIMJDPP.set_Item(num, value + 1);
	}

	private int NCNKMEFOGOP(float NECKPKCEBJM)
	{
		return Mathf.FloorToInt(NECKPKCEBJM * HNMEDNOAEGM);
	}

	private void JLDJHAICJOA(int OAOGNLALFOE)
	{
		if (FODKMHDGKKI == null || FODKMHDGKKI.Length < OAOGNLALFOE)
		{
			int num;
			for (num = ((FODKMHDGKKI == null) ? 256 : (FODKMHDGKKI.Length * 2)); num < OAOGNLALFOE; num *= 2)
			{
			}
			Array.Resize(ref FODKMHDGKKI, num);
		}
	}

	public void AJNNPCEBOHN(float GNPBLFGJKDM, float JKNHNEOOFHA)
	{
		EEKJDMBFNGK = Mathf.Max(0.5f, GNPBLFGJKDM);
		HNMEDNOAEGM = 1f / EEKJDMBFNGK;
		EGDEOFILCGF = JKNHNEOOFHA;
		NKECONKLHPB = 0;
		DHCEJIGDNIA = 0f;
		APFFMGEEKHL = 0;
		EGGIBKCFJFM = 0;
		EBLNGOGNECM.Clear();
		KCCGPIMJDPP.Clear();
		NJHBDEHDFEO.Clear();
	}

	public void BNEPFCHDDDH()
	{
		if (NKECONKLHPB == 0)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<long, int> item in KCCGPIMJDPP)
		{
			int value = item.Value;
			EBLNGOGNECM.set_Item(item.Key, ((long)num << 32) | (uint)value);
			NJHBDEHDFEO.set_Item(item.Key, num);
			num += value;
			if (value > APFFMGEEKHL)
			{
				APFFMGEEKHL = value;
			}
		}
		JLDJHAICJOA(NKECONKLHPB);
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			long key = NHGANPAIKDC[i];
			int num2 = NJHBDEHDFEO.get_Item(key);
			NJHBDEHDFEO.set_Item(key, num2 + 1);
			FODKMHDGKKI[num2] = i;
		}
	}

	public bool NMOKCCBFBKG(float EHDMCGPHGEC, int GLCCCIMHHDB)
	{
		if (float.IsPositiveInfinity(EHDMCGPHGEC))
		{
			return true;
		}
		float num = EHDMCGPHGEC + DHCEJIGDNIA;
		int num2 = 2 * Mathf.CeilToInt(num * HNMEDNOAEGM) + 1;
		return (long)num2 * (long)num2 > GLCCCIMHHDB;
	}

	private static long BBBNMJBJKFD(int EGCOIJFBDHL, int AMMLMJHEIJE)
	{
		return ((long)EGCOIJFBDHL << 32) | (uint)AMMLMJHEIJE;
	}

	private void EPFJHHDJCPI(int OAOGNLALFOE)
	{
		if (DGIKLJJKBBA == null || DGIKLJJKBBA.Length < OAOGNLALFOE)
		{
			int num;
			for (num = ((DGIKLJJKBBA == null) ? 16 : (DGIKLJJKBBA.Length * 2)); num < OAOGNLALFOE; num *= 2)
			{
			}
			Array.Resize(ref DGIKLJJKBBA, num);
			Array.Resize(ref LMBHFELPBHH, num);
			Array.Resize(ref NHBGKMPCCFJ, num);
			Array.Resize(ref JOKLBGAJOCF, num);
		}
	}
}
