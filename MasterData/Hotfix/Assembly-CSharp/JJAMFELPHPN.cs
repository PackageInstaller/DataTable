using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class JJAMFELPHPN : FPMCGHHDJCP
{
	private BDMBBEEBBJP JFBOPDPJMIN;

	public unsafe sealed override float HAAMHFDLLGF()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}

	public override Sprite HMFEOHIHKHC()
	{
		if (KNOHAFAPDHF.EAAILGLBIIC(JFBOPDPJMIN))
		{
			return APCFNMEIDEM.GAAKIGODILO("BtnDarkzone/Icon_Darkzone_Minigame");
		}
		return APCFNMEIDEM.GAAKIGODILO(JFBOPDPJMIN.EECLMFDFDOC.IOJKEEMPOOA.EHMICFAPOKH);
	}

	private void HJOGHIABLKF(CMDGNECGEKI HOKDMBIPFMG)
	{
		uint dJGPNFNMKKD = Singleton<PLNBFFABBEE>.Instance.CHAEHMFOMFH;
		uint eKMDKFBMHGM = (uint)DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF;
		uint bMOHLIGLBMD = DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO;
		uint dFIEAENAOEP = (uint)DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.GIHJMENPCML();
		uint eNCOLHJFDKJ = HOKDMBIPFMG.ENCOLHJFDKJ;
		uint iCNKNJLOLML = HOKDMBIPFMG.ICNKNJLOLML;
		uint lPOHFLALDKF = (uint)HOKDMBIPFMG.LPOHFLALDKF;
		uint mKLGCENPBKL = (uint)HOKDMBIPFMG.KKKKIHAGAIE;
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		AGOKFHOANOG aGOKFHOANOG = new AGOKFHOANOG(dJGPNFNMKKD, eKMDKFBMHGM, bMOHLIGLBMD, dFIEAENAOEP, eNCOLHJFDKJ, iCNKNJLOLML, lPOHFLALDKF, mKLGCENPBKL, level);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.DzMiniGamesLog, null, aGOKFHOANOG);
	}

	public override bool MKLHIFDIEGK()
	{
		return JFBOPDPJMIN.EECLMFDFDOC.IOJKEEMPOOA.GJEENBMFIHK != 0;
	}

	public override void ABBBNCGFAON()
	{
		if (KNOHAFAPDHF.JOPDEMBPJBG(JFBOPDPJMIN, out var ANJPBACMACF, out var KMAPKKMEFKJ))
		{
			if (Singleton<JNOKFCGCIOG>.Instance.PAHBAAHGMHP(ANJPBACMACF, KMAPKKMEFKJ, HAHCEGNLBLL, EEHOGJNLMNM, KNOHAFAPDHF.DMDHKOIPKOB()))
			{
				NCFFBJILFKD(IMBDBDFDNLH: true);
			}
		}
		else
		{
			HAHCEGNLBLL.ABBBNCGFAON();
		}
	}

	private void NCFFBJILFKD(bool IMBDBDFDNLH)
	{
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(IMBDBDFDNLH, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenTask);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000087u, !IMBDBDFDNLH, CPNPJMDIHLD.DzCarToEscort);
	}

	public unsafe sealed override void OJGGEIBIOOG()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}

	public override string AKGAKMDGDOC()
	{
		if (KNOHAFAPDHF.EAAILGLBIIC(JFBOPDPJMIN))
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(903610);
		}
		return JFBOPDPJMIN.EECLMFDFDOC.IOJKEEMPOOA.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public unsafe override bool EKCAGFBKGCJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}

	public JJAMFELPHPN(CLPBLLKJCIG PHGOECNEHKM)
		: base(PHGOECNEHKM)
	{
		JFBOPDPJMIN = PHGOECNEHKM.MCJPFDOOONA;
	}

	private void EEHOGJNLMNM(CMDGNECGEKI JHDGCEAFNKN)
	{
		JNOKFCGCIOG.IGAOKMACDAN lPOHFLALDKF = JHDGCEAFNKN.LPOHFLALDKF;
		object iDFMPOOJKII = JHDGCEAFNKN.IDFMPOOJKII;
		if (lPOHFLALDKF != JNOKFCGCIOG.IGAOKMACDAN.None)
		{
			bool flag = lPOHFLALDKF == JNOKFCGCIOG.IGAOKMACDAN.Win;
			bool flag2 = lPOHFLALDKF == JNOKFCGCIOG.IGAOKMACDAN.Defeat;
			if (flag)
			{
				(iDFMPOOJKII as CLPBLLKJCIG).ABBBNCGFAON();
			}
			(iDFMPOOJKII as CLPBLLKJCIG).MCJPFDOOONA.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.SetPickCd, KBCCFPEPHBO.MEKONCAOKFG(5f)));
			if (flag | flag2)
			{
				HJOGHIABLKF(JHDGCEAFNKN);
			}
			NCFFBJILFKD(IMBDBDFDNLH: false);
		}
	}

	public override int OIHOGHDOJED()
	{
		return (int)JFBOPDPJMIN.EECLMFDFDOC.NMDDKOLKCLD.OFEAMDIDEMG;
	}

	public unsafe sealed override void GGHJDMHBNOE()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}
}
