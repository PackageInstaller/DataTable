using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class IJKFABKBCFP : Singleton<IJKFABKBCFP>
{
	private List<FMFIMPKJNHH> IABHBEAKBCJ = new List<FMFIMPKJNHH>();

	private List<BKELKDEIPJL> NKHAPLILOEE = new List<BKELKDEIPJL>();

	private bool GIIICBEEJPP;

	public void NIJCKENBIHJ()
	{
		GIIICBEEJPP = false;
		IABHBEAKBCJ.Clear();
		foreach (BKELKDEIPJL item in NKHAPLILOEE)
		{
			item.NIJCKENBIHJ();
		}
		NKHAPLILOEE.Clear();
	}

	public void OOBMAFNFHCM()
	{
		GPNFPMLCOFO();
		PADJHECFOCO();
	}

	public void BPFPOABDLCD(uint ADGAEJOCILH)
	{
		if (NKHAPLILOEE == null)
		{
			return;
		}
		foreach (BKELKDEIPJL item in NKHAPLILOEE)
		{
			item.BPFPOABDLCD(ADGAEJOCILH);
		}
	}

	public void KPCBIGPMEIM(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		if (OEHBJHOIKDN is FMFIMPKJNHH item)
		{
			IABHBEAKBCJ.Insert(0, item);
			GPNFPMLCOFO();
		}
	}

	public void Update(float GCNNILCAMAF)
	{
		if (!GIIICBEEJPP)
		{
			return;
		}
		foreach (BKELKDEIPJL item in NKHAPLILOEE)
		{
			item.LHHNLIMKJJO(GCNNILCAMAF);
		}
	}

	public void OLHFJCKFJBL(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		if (OEHBJHOIKDN is FMFIMPKJNHH item)
		{
			IABHBEAKBCJ.Remove(item);
			GPNFPMLCOFO();
		}
	}

	public static bool FJPIEIKCHEE(List<uint> CJGGMGEDAPJ, List<uint> LIBLMFNEANJ)
	{
		if (CJGGMGEDAPJ == null || LIBLMFNEANJ == null)
		{
			return false;
		}
		if (CJGGMGEDAPJ.Count == 0 || LIBLMFNEANJ.Count == 0)
		{
			return false;
		}
		return CJGGMGEDAPJ.Intersect(LIBLMFNEANJ).Any();
	}

	public void PADJHECFOCO()
	{
		GIIICBEEJPP = true;
		foreach (BKELKDEIPJL item in NKHAPLILOEE)
		{
			item.PADJHECFOCO();
		}
	}

	private void GPNFPMLCOFO()
	{
		foreach (BKELKDEIPJL item in NKHAPLILOEE)
		{
			item.GGMBBFPLMHH();
		}
		NKHAPLILOEE.Clear();
		if (IABHBEAKBCJ.Count == 0)
		{
			NKHAPLILOEE.Clear();
		}
		else if (IABHBEAKBCJ.Count == 1)
		{
			BKELKDEIPJL bKELKDEIPJL = new BKELKDEIPJL();
			bKELKDEIPJL.KPCBIGPMEIM(IABHBEAKBCJ.get_Item(0));
			bKELKDEIPJL.GPNFPMLCOFO();
			NKHAPLILOEE.Add(bKELKDEIPJL);
		}
		else
		{
			EMDMDMOKFBE(IABHBEAKBCJ.Count - 1);
		}
	}

	private void EMDMDMOKFBE(int JCECOLIPJCB)
	{
		BKELKDEIPJL bKELKDEIPJL = new BKELKDEIPJL();
		bKELKDEIPJL.KPCBIGPMEIM(IABHBEAKBCJ.get_Item(JCECOLIPJCB));
		int num = JCECOLIPJCB - 1;
		int num2 = num;
		for (int num3 = num; num3 >= 0; num3--)
		{
			for (int num4 = num2; num4 >= 0; num4--)
			{
				if (bKELKDEIPJL.IIDABEEKBHL(IABHBEAKBCJ.get_Item(num4).CELKBGMJPAE()))
				{
					bKELKDEIPJL.KPCBIGPMEIM(IABHBEAKBCJ.get_Item(num4));
					if (num4 != num2)
					{
						List<FMFIMPKJNHH> iABHBEAKBCJ = IABHBEAKBCJ;
						int index = num4;
						List<FMFIMPKJNHH> iABHBEAKBCJ2 = IABHBEAKBCJ;
						int index2 = num2;
						FMFIMPKJNHH fMFIMPKJNHH = IABHBEAKBCJ.get_Item(num2);
						FMFIMPKJNHH fMFIMPKJNHH2 = IABHBEAKBCJ.get_Item(num4);
						FMFIMPKJNHH fMFIMPKJNHH3;
						iABHBEAKBCJ.set_Item(index, fMFIMPKJNHH3 = fMFIMPKJNHH);
						iABHBEAKBCJ2.set_Item(index2, fMFIMPKJNHH3 = fMFIMPKJNHH2);
					}
					if (num2 > 0)
					{
						num2--;
					}
					num--;
				}
			}
			if (num < 0)
			{
				break;
			}
		}
		bKELKDEIPJL.GPNFPMLCOFO();
		NKHAPLILOEE.Add(bKELKDEIPJL);
		if (num >= 0)
		{
			EMDMDMOKFBE(num);
		}
	}
}
