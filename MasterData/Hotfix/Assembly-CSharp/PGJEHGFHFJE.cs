using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class PGJEHGFHFJE : FMABEJIKOKB, IAOOPEPOJDO, GEPNBLDKMLJ, DAOMBDEIFKC
{
	private static bool GCILFMHLOED = true;

	private static bool IMEOFPFLLGA;

	private static int DBONIOOFHCA = 1;

	private static uint PFPDBMHHILP = 0u;

	private int ABDJOGEPBPG;

	private bool HEKLLCPNMCB
	{
		get
		{
			if (GCILFMHLOED && ABDJOGEPBPG >= 2 && !IMEOFPFLLGA)
			{
				return PFPDBMHHILP == GIHKAGKCKEL.CNOBGOCOIDG.BJHIGAPDGBP;
			}
			return false;
		}
	}

	private bool GACCPJJBLCJ => ECIONBNMFJI(CKGMLKHKBNH.RunningState);

	private bool HCKPFHABEEL => ECIONBNMFJI(CKGMLKHKBNH.UnactivatedState);

	private void BFJOBEIFELL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GCILFMHLOED = false;
		GAIKMHANPFF();
	}

	private bool ECIONBNMFJI(CKGMLKHKBNH PLLGHJIBPNG)
	{
		return (int)((uint)DBONIOOFHCA & (uint)PLLGHJIBPNG) > 0;
	}

	private void FEMKFCMMLEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PFPDBMHHILP = Convert.ToUInt32(DKMPBDOFJNA.PGLIFEADPLM);
		DGDHCJHOMMM();
		CNKICALIHKL();
	}

	public override void Init()
	{
		ABDJOGEPBPG = ELFICDNIAOL(GIHKAGKCKEL).Count;
		Singleton<MessageSystemEx>.Instance.AddListener(2000031u, MOGFGCCEAIE);
		Singleton<MessageSystemEx>.Instance.AddListener(2000020u, MGPPMMAJCMO);
		Singleton<MessageSystemEx>.Instance.AddListener(2000021u, BFJOBEIFELL);
		Singleton<MessageSystemEx>.Instance.AddListener(2000036u, FEMKFCMMLEA);
		Singleton<MessageSystemEx>.Instance.AddListener(1100021u, GEMPKGACJMA);
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzBattleOverFail))
		{
			CNKICALIHKL();
		}
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		GAIKMHANPFF();
		CNKICALIHKL();
	}

	private void GEMPKGACJMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!HCKPFHABEEL)
		{
			GAIKMHANPFF();
			CNKICALIHKL();
		}
	}

	private void GAIKMHANPFF()
	{
		BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.KGEIICEKNJL?.FLOHBLILOAF(GIHKAGKCKEL.IICBBKPDMIA);
		IMEOFPFLLGA = false;
	}

	private void MOGFGCCEAIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DBONIOOFHCA == 1)
		{
			PFPDBMHHILP = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.AJPJMJOIHAN.KPNGOLPJMBL.BJHIGAPDGBP;
		}
		DBONIOOFHCA = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzBattleOverFail) || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle) || HCKPFHABEEL || !GACCPJJBLCJ)
		{
			return;
		}
		if (PFPDBMHHILP != 0 && PFPDBMHHILP == GIHKAGKCKEL.CNOBGOCOIDG.BJHIGAPDGBP)
		{
			if (ABDJOGEPBPG >= 2)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(2000033u, false, GIHKAGKCKEL);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(2000034u, false, GIHKAGKCKEL);
			}
			PFPDBMHHILP = 0u;
		}
		GAIKMHANPFF();
	}

	private void MGPPMMAJCMO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GCILFMHLOED = true;
		CNKICALIHKL();
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.CarPointSelectPath && !KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC))
		{
			CNKICALIHKL();
		}
	}

	private void CNKICALIHKL()
	{
		if (GIHKAGKCKEL.CNOBGOCOIDG.KOAKOLGDPAL.BEGNADIHLDK != IMMMJMIOIGL.StartPoint && HEKLLCPNMCB)
		{
			BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.KGEIICEKNJL?.ONFCAEFGODJ(GIHKAGKCKEL.IICBBKPDMIA);
			IMEOFPFLLGA = true;
		}
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		CNKICALIHKL();
	}

	public static void AFNBDDBGBMP()
	{
		PFPDBMHHILP = 0u;
		GCILFMHLOED = true;
		IMEOFPFLLGA = false;
		DBONIOOFHCA = 1;
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public PGJEHGFHFJE(BDMBBEEBBJP AGFOOEIJDHF)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void DGDHCJHOMMM()
	{
		if (!HCKPFHABEEL && PFPDBMHHILP == GIHKAGKCKEL.CNOBGOCOIDG.BJHIGAPDGBP)
		{
			if (ABDJOGEPBPG >= 2)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(2000033u, true, GIHKAGKCKEL);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(2000034u, true, GIHKAGKCKEL);
			}
			BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL?.HJDKIFCBDPH.LHBBNPMLHHG(PFPDBMHHILP);
		}
	}

	public override void Destroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000031u, MOGFGCCEAIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000020u, MGPPMMAJCMO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000021u, BFJOBEIFELL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000036u, FEMKFCMMLEA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100021u, GEMPKGACJMA);
	}

	private List<uint> ELFICDNIAOL(BDMBBEEBBJP AGGMOOOMOEM)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, NAPKFPOOGCH> item in AGGMOOOMOEM.CNOBGOCOIDG.KOAKOLGDPAL.OCJPLHHBJCB)
		{
			if (item.Value.LNHHOGOKAGA != ODDNKIGFOIL.Disable)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}
}
