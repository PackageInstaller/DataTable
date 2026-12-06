using System.Collections.Generic;
using GF2.Data;

public class KNLFOJIAFEI
{
	public long GPNEDNDNELJ;

	public int FNLEFMLEHNK;

	public int GDINNFLFIBD;

	public uint JEPIDDBKLIN;

	public int FGEPKHPHEIM;

	public int DKKIMFPDBFC;

	public int KFEFKPKMNBF;

	public int HINKEHNBMFC;

	public int[] BMIAHEKADNK;

	public bool JOEHCBDOCIB;

	public List<long> KAJHAJDJJJN;

	public ulong AFAJCAIAFPN;

	public bool BPILEHJOEJO;

	public uint KKADNMJJGNA;

	public bool LADOMFNPHAO;

	public Dictionary<int, (long makerId, int tier)> BDMKMMENEHD;

	private Dictionary<BIHDIDKEHCB, int> KAHBPCMJHEM = new Dictionary<BIHDIDKEHCB, int>();

	public Dictionary<int, int> LBLEOIOAMGM = new Dictionary<int, int>();

	public Dictionary<int, int> KFIIIANDLNC = new Dictionary<int, int>();

	public Dictionary<int, int> LCCPAGHHCHG = new Dictionary<int, int>();

	public int OEOOIJHDHDH
	{
		get
		{
			if (KAHBPCMJHEM.TryGetValue(BIHDIDKEHCB.Virtual, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public void FJGCIBBAJMA(int JDIOPLGDMBD, long FDNLLFPJDHD, int BCMBHJGIGCM)
	{
		if (BDMKMMENEHD == null)
		{
			BDMKMMENEHD = new Dictionary<int, (long, int)>();
		}
		BDMKMMENEHD.set_Item(JDIOPLGDMBD, (FDNLLFPJDHD, BCMBHJGIGCM));
	}

	public void MGAFHOLJMJN(DevelopProperty EFKLPICPEEE, int MMOOFMKFLBC)
	{
		if (!LADOMFNPHAO)
		{
			switch (EFKLPICPEEE)
			{
			case DevelopProperty.Hp:
				FNLEFMLEHNK = MMOOFMKFLBC;
				break;
			case DevelopProperty.ShieldHp:
				GDINNFLFIBD = MMOOFMKFLBC;
				break;
			case DevelopProperty.WillValue:
				FGEPKHPHEIM = MMOOFMKFLBC;
				break;
			case DevelopProperty.Potential:
				KFEFKPKMNBF = MMOOFMKFLBC;
				break;
			case DevelopProperty.SpecialEnergy:
				HINKEHNBMFC = MMOOFMKFLBC;
				break;
			case DevelopProperty.MaxWillValue:
				DKKIMFPDBFC = MMOOFMKFLBC;
				break;
			}
		}
	}

	public void HOCBOBECAFG(uint LIIAEDJDEMG, int BEEMCABLIIG)
	{
		if (BMIAHEKADNK != null && LIIAEDJDEMG < BMIAHEKADNK.Length)
		{
			BMIAHEKADNK[LIIAEDJDEMG] = BEEMCABLIIG;
		}
	}

	public void CKOIIDKOMCM(BIHDIDKEHCB BHEFEOACDDB, int MMOOFMKFLBC)
	{
		KAHBPCMJHEM.set_Item(BHEFEOACDDB, MMOOFMKFLBC);
	}

	public int NBFLBEPNJJB(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (BMIAHEKADNK == null)
		{
			return 0;
		}
		if (!(IOJPEFJHEJM is FEAOJHGABFL fEAOJHGABFL))
		{
			return 0;
		}
		int num = fEAOJHGABFL.ENDLCOGKOPI();
		int num2 = 0;
		int[] bMIAHEKADNK = BMIAHEKADNK;
		for (int i = 0; i < bMIAHEKADNK.Length; i++)
		{
			if (bMIAHEKADNK[i] > 0)
			{
				num2++;
			}
		}
		return num2 - num;
	}

	public void BMBLHGHAKLE(bool NJHOOKGFIDN, int IHADGKONDPK, int NALIIOEGOEI)
	{
		if (NJHOOKGFIDN)
		{
			LCCPAGHHCHG.set_Item(IHADGKONDPK, NALIIOEGOEI);
		}
		else
		{
			LCCPAGHHCHG.Remove(IHADGKONDPK);
		}
	}

	public void FJGCIBBAJMA(int JDIOPLGDMBD, FPJOLKOMCBK OKMABFADNIH, int BCMBHJGIGCM)
	{
		if (OKMABFADNIH != null)
		{
			long fDNLLFPJDHD = OKMABFADNIH.OLGAMPAGFCE;
			FJGCIBBAJMA(JDIOPLGDMBD, fDNLLFPJDHD, BCMBHJGIGCM);
			return;
		}
		if (BDMKMMENEHD == null)
		{
			BDMKMMENEHD = new Dictionary<int, (long, int)>();
		}
		if (BDMKMMENEHD.TryGetValue(JDIOPLGDMBD, out (long, int) value))
		{
			if (BCMBHJGIGCM == 0)
			{
				BDMKMMENEHD.Remove(JDIOPLGDMBD);
				return;
			}
			value.Item2 = BCMBHJGIGCM;
			BDMKMMENEHD.set_Item(JDIOPLGDMBD, value);
		}
	}

	public void NEJMONNNEGM(uint ADGAEJOCILH)
	{
		JEPIDDBKLIN = ADGAEJOCILH;
	}

	public void DPKCKJPOADD(int NALIIOEGOEI, int JJDBINEHHEK)
	{
		LBLEOIOAMGM.set_Item(NALIIOEGOEI, JJDBINEHHEK);
	}

	public void JMFDHAJAFDK(int NALIIOEGOEI, int JJDBINEHHEK)
	{
		KFIIIANDLNC.set_Item(NALIIOEGOEI, JJDBINEHHEK);
	}
}
