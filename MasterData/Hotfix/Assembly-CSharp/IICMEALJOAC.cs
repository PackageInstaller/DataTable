using System;
using GF2.FixedMath;

public class IICMEALJOAC
{
	private const int EDBLAHLJGBO = 10;

	private const int CAPOAGEPHNB = 30;

	private readonly HKFGHKCLKBI[] FDIEKLICBPK;

	private int NKECONKLHPB;

	public int HNGIOCOGMBJ => FDIEKLICBPK.Length;

	public int PLOJGEPEHHL => NKECONKLHPB;

	public void Update(HKFGHKCLKBI CBJNHMPKKCN)
	{
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (FDIEKLICBPK[i].GOOBACAAFPH == CBJNHMPKKCN.GOOBACAAFPH)
			{
				FDIEKLICBPK[i] = CBJNHMPKKCN;
				return;
			}
		}
		if (NKECONKLHPB < FDIEKLICBPK.Length)
		{
			FDIEKLICBPK[NKECONKLHPB] = CBJNHMPKKCN;
			NKECONKLHPB++;
			return;
		}
		int num = 0;
		long lHHNLIMKJJO = FDIEKLICBPK[0].LHHNLIMKJJO;
		for (int j = 1; j < NKECONKLHPB; j++)
		{
			if (FDIEKLICBPK[j].LHHNLIMKJJO < lHHNLIMKJJO)
			{
				lHHNLIMKJJO = FDIEKLICBPK[j].LHHNLIMKJJO;
				num = j;
			}
		}
		FDIEKLICBPK[num] = CBJNHMPKKCN;
	}

	public bool AFJJDPHPBKL(fixV3 OICBJOEIKKP, long NPCCFMGCDCI, fix64 FGMNCGMEIHI, uint FHIJAKCDICO, fix64 KINPDJNGLEL, out HKFGHKCLKBI CBJNHMPKKCN)
	{
		CBJNHMPKKCN = default;
		fix64 jNMGEKPDOCF = (fix64.FNCJFNAMCBH(FGMNCGMEIHI, fix64.Zero) ? fix64.EPKDOJLJKKD(FGMNCGMEIHI, FGMNCGMEIHI) : fix64.Zero);
		bool flag = fix64.FNCJFNAMCBH(FGMNCGMEIHI, fix64.Zero);
		int num = -1;
		fix64 fix65 = fix64.Zero;
		fix64 jNMGEKPDOCF2 = fix64.max_value;
		int num2 = -1;
		_ = fix64.Zero;
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (FDIEKLICBPK[i].GOOBACAAFPH == 0 || !FDIEKLICBPK[i].ELNGANCCGEM)
			{
				continue;
			}
			fix64 sqrMagnitude = fixV3.LIPKFHHPDOF(FDIEKLICBPK[i].BEGGJMADLDC, OICBJOEIKKP).sqrMagnitude;
			bool flag2 = NPCCFMGCDCI <= FDIEKLICBPK[i].GCHNNENGMBC;
			bool flag3 = flag && fix64.EADCAHOAADH(sqrMagnitude, jNMGEKPDOCF);
			if (flag2 || flag3)
			{
				if (FDIEKLICBPK[i].GOOBACAAFPH == FHIJAKCDICO)
				{
					num2 = i;
				}
				fix64 dEPDHMDLDNF = FDIEKLICBPK[i].DEPDHMDLDNF;
				if (num < 0 || fix64.FNCJFNAMCBH(dEPDHMDLDNF, fix65) || (fix64.DPCKPIFHMEG(dEPDHMDLDNF, fix65) && fix64.GJFPPBMKEJA(sqrMagnitude, jNMGEKPDOCF2)))
				{
					num = i;
					fix65 = dEPDHMDLDNF;
					jNMGEKPDOCF2 = sqrMagnitude;
				}
			}
		}
		if (num < 0)
		{
			return false;
		}
		if (num2 >= 0 && num != num2)
		{
			fix64 jNMGEKPDOCF3 = (fix64.FNCJFNAMCBH(KINPDJNGLEL, fix64.Zero) ? fix64.EPKDOJLJKKD(FDIEKLICBPK[num2].DEPDHMDLDNF, KINPDJNGLEL) : LDBIGGMIDHK.LMCNKGNODBF(FDIEKLICBPK[num2].DEPDHMDLDNF));
			if (!fix64.FNCJFNAMCBH(fix65, jNMGEKPDOCF3))
			{
				CBJNHMPKKCN = FDIEKLICBPK[num2];
				return true;
			}
		}
		CBJNHMPKKCN = FDIEKLICBPK[num];
		return true;
	}

	public bool ECKNKBCHKCE()
	{
		return NKECONKLHPB > 0;
	}

	public IICMEALJOAC()
		: this(10)
	{
	}

	public void NIJCKENBIHJ()
	{
		Array.Clear(FDIEKLICBPK, 0, FDIEKLICBPK.Length);
		NKECONKLHPB = 0;
	}

	public bool HMMJPFOMJEI(int JFDBEBMJNEE, out HKFGHKCLKBI CBJNHMPKKCN)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= NKECONKLHPB)
		{
			CBJNHMPKKCN = default;
			return false;
		}
		CBJNHMPKKCN = FDIEKLICBPK[JFDBEBMJNEE];
		return true;
	}

	public IICMEALJOAC(int BCILIFMFJHF)
	{
		if (BCILIFMFJHF <= 0 || BCILIFMFJHF > 30)
		{
			BCILIFMFJHF = 10;
		}
		FDIEKLICBPK = new HKFGHKCLKBI[BCILIFMFJHF];
		NKECONKLHPB = 0;
	}

	public bool POILCJBCFOC(uint MJLGNMONAGI, out HKFGHKCLKBI CBJNHMPKKCN)
	{
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (FDIEKLICBPK[i].GOOBACAAFPH == MJLGNMONAGI)
			{
				CBJNHMPKKCN = FDIEKLICBPK[i];
				return true;
			}
		}
		CBJNHMPKKCN = default;
		return false;
	}

	public int GPNNGOCBDGN(Func<uint, bool> CFACBHFGIJJ)
	{
		if (CFACBHFGIJJ == null || NKECONKLHPB == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			uint gOOBACAAFPH = FDIEKLICBPK[i].GOOBACAAFPH;
			if (gOOBACAAFPH != 0 && CFACBHFGIJJ(gOOBACAAFPH))
			{
				if (num != i)
				{
					FDIEKLICBPK[num] = FDIEKLICBPK[i];
				}
				num++;
			}
		}
		int num2 = NKECONKLHPB - num;
		if (num2 > 0)
		{
			Array.Clear(FDIEKLICBPK, num, NKECONKLHPB - num);
			NKECONKLHPB = num;
		}
		return num2;
	}
}
