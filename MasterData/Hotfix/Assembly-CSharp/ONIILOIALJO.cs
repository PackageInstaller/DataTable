using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class ONIILOIALJO : global::ANCBEFNHEDD<HHFBFDPJFDA>
{
	private AJNFIGOJILM OKGAJKGPNKI;

	private AJNFIGOJILM KNPGBPCJHJF;

	private AJNFIGOJILM CCAHDMJKLIO;

	private bool LELJNHONNAG;

	private bool CBFHBFHMJJD;

	private NOIBENINIII EFOBLFABMBD;

	private PMNDGJJMIOH LBMHMAJPAPD;

	private ADNICNOHBJB DHMAEALNDPO;

	private NOIBENINIII EADIPKHCNFB
	{
		get
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xAE*/;
		}
	}

	private bool CGJFNGPINNP
	{
		get
		{
			if (CBFHBFHMJJD && AJEIKDPGGEK.CNLJGFPPGDH.OCIOEKODNBC && KGCFOODLHMC && EFOBLFABMBD != null && !EFOBLFABMBD.PCEENLDJAOB)
			{
				return EFOBLFABMBD == EADIPKHCNFB;
			}
			return false;
		}
	}

	public override void CBNHIAGIGNK()
	{
		JBEPJACKKGG();
	}

	public override void OONPKLNIDAK()
	{
		CIEOCHGBBEO();
		if (CCAHDMJKLIO != null)
		{
			AJEIKDPGGEK.CNLJGFPPGDH.OKGPBAEAKEB = null;
		}
		base.OONPKLNIDAK();
	}

	private void FJBBAPEFNDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CMJHDEAMBNN();
	}

	public override void OIEOBHAPMEJ()
	{
		JBEPJACKKGG();
	}

	private void KCCFLHAEGFG()
	{
		EEIPOPIDPGA();
		CJNLNFPAAAI();
		CMJHDEAMBNN();
	}

	private void PCNECCBDNMD(Vector2 OPADFCOKLIM)
	{
		if (!KGCFOODLHMC)
		{
			JBEPJACKKGG();
			return;
		}
		CBFHBFHMJJD = true;
		EFOBLFABMBD = EADIPKHCNFB;
		CCAHDMJKLIO.DPKIFEBIKEK(OPADFCOKLIM);
	}

	private void CMJHDEAMBNN()
	{
		JBEPJACKKGG();
		CCAHDMJKLIO = (LBKIEKEGODH.MCNFHOPPNKA() ? OKGAJKGPNKI : KNPGBPCJHJF);
		CCAHDMJKLIO.GGMBBFPLMHH();
	}

	private void EEIPOPIDPGA()
	{
		if (!LELJNHONNAG)
		{
			LELJNHONNAG = true;
			AJEIKDPGGEK.CNLJGFPPGDH.OnPointerDown.AddListener(PCNECCBDNMD);
			AJEIKDPGGEK.CNLJGFPPGDH.OnPointerUp.AddListener(ILKLGNDCKOH);
			AJEIKDPGGEK.CNLJGFPPGDH.OnValueChanged.AddListener(GHLFPMPFBBA);
			AJEIKDPGGEK.CNLJGFPPGDH.OKGPBAEAKEB = KNKNOAABMJF;
			Singleton<MessageSystemEx>.Instance.AddListener(43020u, FJBBAPEFNDN);
		}
	}

	private bool KNKNOAABMJF(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!LELJNHONNAG || !KGCFOODLHMC || EADIPKHCNFB == null || EADIPKHCNFB.PCEENLDJAOB)
		{
			return false;
		}
		return CCAHDMJKLIO.JENLCKAKJMI(HOCCILHDMBC, PKONBMECNDM);
	}

	private void GHLFPMPFBBA(Vector2 OPADFCOKLIM)
	{
		Vector2 MAFGBGEHLBJ;
		if (!CGJFNGPINNP)
		{
			JBEPJACKKGG();
		}
		else if (CCAHDMJKLIO.DEFOCPCFFAA(OPADFCOKLIM, out MAFGBGEHLBJ))
		{
			Vector3 vector = new Vector3(MAFGBGEHLBJ.x, 0f, MAFGBGEHLBJ.y);
			float y = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC.transform.eulerAngles.y;
			Vector3 vector2 = Quaternion.Euler(0f, y, 0f) * vector;
			EFOBLFABMBD.JCOLNIOJDID.LMLJCKHHONP(new IAAJCMKPMCF(new Vector2(vector2.x, vector2.z)));
		}
	}

	private void GHLECOCMHFL()
	{
		NOIBENINIII eFOBLFABMBD = EFOBLFABMBD;
		EFOBLFABMBD = null;
		CBFHBFHMJJD = false;
		DKIKOPNMBOP(eFOBLFABMBD);
		if (EADIPKHCNFB != eFOBLFABMBD)
		{
			DKIKOPNMBOP(EADIPKHCNFB);
		}
		CCAHDMJKLIO.GGMBBFPLMHH();
	}

	private void JBEPJACKKGG()
	{
		if (AJEIKDPGGEK.CNLJGFPPGDH.OCIOEKODNBC)
		{
			AJEIKDPGGEK.CNLJGFPPGDH.MBKGKJIFEKB();
		}
		else
		{
			GHLECOCMHFL();
		}
	}

	private void OFKFDGKKJBH(NOIBENINIII LHNLBNABPBD)
	{
		JBEPJACKKGG();
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI CKAAEELGKDP)
	{
		if (CCAHDMJKLIO == null)
		{
			JHDENNOBIJM lABLEGMFPDM = new JHDENNOBIJM(AJEIKDPGGEK);
			OKGAJKGPNKI = new FDGGHDHMALE(lABLEGMFPDM);
			KNPGBPCJHJF = new JLKFGKJNDBA(lABLEGMFPDM);
			CCAHDMJKLIO = OKGAJKGPNKI;
		}
		KCCFLHAEGFG();
	}

	private static void DKIKOPNMBOP(NOIBENINIII IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && !IEELGIJIDAL.PCEENLDJAOB && IEELGIJIDAL.HPMHAMDGPII?.JMPFMEIHELG != null)
		{
			IEELGIJIDAL.JCOLNIOJDID?.LMLJCKHHONP<GEBJIEOECGK>(default);
		}
	}

	private void FOFJBJFIGNG()
	{
		LBMHMAJPAPD?.JFCDJJLOEBD.MODICEEOPPK(OFKFDGKKJBH);
		DHMAEALNDPO?.AMECKCGCKGD.MODICEEOPPK(LJPJDPECAGI);
		LBMHMAJPAPD = null;
		DHMAEALNDPO = null;
	}

	private void CJNLNFPAAAI()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK;
		if (LBMHMAJPAPD != pMNDGJJMIOH)
		{
			FOFJBJFIGNG();
			LBMHMAJPAPD = pMNDGJJMIOH;
			DHMAEALNDPO = LBMHMAJPAPD?.OOAMFGHCGLH;
			LBMHMAJPAPD?.JFCDJJLOEBD.BKLNOBHICGJ(OFKFDGKKJBH);
			DHMAEALNDPO?.AMECKCGCKGD.BKLNOBHICGJ(LJPJDPECAGI);
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		CIEOCHGBBEO();
	}

	private void ILKLGNDCKOH(Vector2 OPADFCOKLIM)
	{
		GHLECOCMHFL();
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (object)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CIEOCHGBBEO()
	{
		if (LELJNHONNAG)
		{
			JBEPJACKKGG();
			LELJNHONNAG = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(43020u, FJBBAPEFNDN);
			FOFJBJFIGNG();
			AJEIKDPGGEK.CNLJGFPPGDH.OnPointerDown.RemoveListener(PCNECCBDNMD);
			AJEIKDPGGEK.CNLJGFPPGDH.OnPointerUp.RemoveListener(ILKLGNDCKOH);
			AJEIKDPGGEK.CNLJGFPPGDH.OnValueChanged.RemoveListener(GHLFPMPFBBA);
		}
	}

	public override void IMMBAAMFMKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (object)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void LJPJDPECAGI(FNGGKNFPLFG JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB.MAAHNFPPCKM != NCBMLCNIHJP.PlayerSwitch || !JDNMKPCKAOB.KDIIJLLPADC || !CGJFNGPINNP)
		{
			JBEPJACKKGG();
		}
	}
}
