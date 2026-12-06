using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BCOFDNEEGBA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum POEPFLPCIFL
	{
		ListDetail,
		WeaponList,
		Costume
	}

	public class GOJCICBJAOE
	{
		public uint JFGJBOGNEBB;

		public GOJCICBJAOE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public enum CIPNCKANKDN
	{
		PlayerAvatar = 1,
		PlayerFrame,
		IdCardTitle,
		PlayerCard,
		Clothes,
		WeaponSkin,
		WeaponModSkin
	}

	private class DKIMEGJONIF : global::ILIPKMFINDP<CIPNCKANKDN>
	{
		private ALGMBMKKMHF GBHEEMBOAEC;

		public void MEGBENKDIPG(string OBGCHNBPGJP)
		{
			GBHEEMBOAEC.MEGBENKDIPG(OBGCHNBPGJP);
		}

		public DKIMEGJONIF(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			GBHEEMBOAEC = new ALGMBMKKMHF(IIHMKDNGOAA);
		}

		public void FNHOIPPPNIL(string JOKMLKMJMFD)
		{
			GBHEEMBOAEC.FNHOIPPPNIL(JOKMLKMJMFD);
		}
	}

	private List<CBAMJIFPJOK> BGHHLFBIOBP;

	private global::HEOAPNMHEJM<POEPFLPCIFL, CDENNMLBEGK> IIHOKAHIMOC;

	private List<CCGKOOAGNBL> OKNFAMEKGGH;

	private FLOFOGOHMIL KHFGNDGPCBO;

	private uint FKOEBBDDBOO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild AJJBIMFLEEN;

	private ScrollListChild HIDGHBBKLCB;

	private RectTransform MBMCIEDOFJP;

	private RectTransform BPAGCIHBBMJ;

	private RectTransform HBJOICOMJEP;

	private void EEBDGNBKAHC()
	{
		long count = LKPKEOCIFAI.JNFGLGOINLH.Count;
		for (int i = 0; i < count; i++)
		{
			AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
			CBAMJIFPJOK cBAMJIFPJOK = new CBAMJIFPJOK(AJJBIMFLEEN.JBJILGPFMHJ());
			cBAMJIFPJOK.FNOENKPNKHI(dataByIndex.IHCHOJFOAAJ);
			cBAMJIFPJOK.HACMGHNIMIE(APCFNMEIDEM.OOIALDOLBOF(dataByIndex.HJANMMINPGN));
			cBAMJIFPJOK.FNHOIPPPNIL(Singleton<NHMFHBPOCJF>.Instance.JCMFDADMGFG(dataByIndex.IHCHOJFOAAJ));
			cBAMJIFPJOK.KCIIJLMLLPI(HCHFJOFIDLA);
			BGHHLFBIOBP.Add(cBAMJIFPJOK);
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		if (FKOEBBDDBOO != 0)
		{
			ILGCCKJFKFB(FKOEBBDDBOO);
		}
		IIHOKAHIMOC.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	private CCGKOOAGNBL JMKAHCONCCI(int JFDBEBMJNEE)
	{
		CCGKOOAGNBL cCGKOOAGNBL;
		if (JFDBEBMJNEE < OKNFAMEKGGH.Count)
		{
			cCGKOOAGNBL = OKNFAMEKGGH.get_Item(JFDBEBMJNEE);
		}
		else
		{
			cCGKOOAGNBL = new CCGKOOAGNBL(HIDGHBBKLCB.JBJILGPFMHJ());
			cCGKOOAGNBL.BIAOPJMJOEO(OICBBCENBPF);
			OKNFAMEKGGH.Add(cCGKOOAGNBL);
		}
		return cCGKOOAGNBL;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HBJOICOMJEP.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPAGCIHBBMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
		BAPLPIKFMKH();
		BGHHLFBIOBP = new List<CBAMJIFPJOK>();
		OKNFAMEKGGH = new List<CCGKOOAGNBL>();
		IIHOKAHIMOC = new global::HEOAPNMHEJM<POEPFLPCIFL, CDENNMLBEGK>();
		IIHOKAHIMOC.LPGHBBNLIFA(PAJLEMDGHCA);
		EEBDGNBKAHC();
		if (MMCIMBBDCPD.CEGOMBCLFEM is GOJCICBJAOE gOJCICBJAOE)
		{
			HCHFJOFIDLA(gOJCICBJAOE.JFGJBOGNEBB);
		}
		else
		{
			HCHFJOFIDLA(BGHHLFBIOBP.get_Item(0).BJHIGAPDGBP);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IIHOKAHIMOC.GOEHODJKPNG()?.OOBMAFNFHCM();
	}

	private void OICBBCENBPF(uint BNNMHPAMBPG)
	{
		AAEBONIGLBC(BNNMHPAMBPG);
	}

	private CDENNMLBEGK PAJLEMDGHCA(POEPFLPCIFL BAHMLNBGDEE)
	{
		return BAHMLNBGDEE switch
		{
			POEPFLPCIFL.Costume => (CDENNMLBEGK)new OJEPJJIGJBI(HBJOICOMJEP), 
			POEPFLPCIFL.WeaponList => new FMOJDBCEGPC(BPAGCIHBBMJ), 
			POEPFLPCIFL.ListDetail => new FLOFOGOHMIL(MBMCIEDOFJP), 
			_ => null, 
		};
	}

	private void ILGCCKJFKFB(uint OEFOFOENJAE, uint BCIMOPDJDME)
	{
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(OEFOFOENJAE);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.GFJBMGCOCDC.Count; i++)
			{
				Singleton<NHMFHBPOCJF>.Instance.JGOJKHDFODP(dataById.GFJBMGCOCDC[i], BCIMOPDJDME);
			}
		}
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
	}

	private void HCHFJOFIDLA(uint HNDJFLMBJMI)
	{
		JKCCLMPJHKI(HNDJFLMBJMI);
		IIHOKAHIMOC.GOEHODJKPNG().AFBMDCNKJCO(HNDJFLMBJMI);
		for (int i = 0; i < BGHHLFBIOBP.Count; i++)
		{
			BGHHLFBIOBP.get_Item(i).OCJHPGDFPFE(HNDJFLMBJMI == BGHHLFBIOBP.get_Item(i).BJHIGAPDGBP);
		}
		AGOKPEHJKJG(HNDJFLMBJMI);
		AAEBONIGLBC(0u);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
	}

	private void AAEBONIGLBC(uint BNNMHPAMBPG)
	{
		for (int i = 0; i < OKNFAMEKGGH.Count; i++)
		{
			CCGKOOAGNBL cCGKOOAGNBL = OKNFAMEKGGH.get_Item(i);
			cCGKOOAGNBL.OCJHPGDFPFE(cCGKOOAGNBL.BJHIGAPDGBP == BNNMHPAMBPG);
		}
		CDENNMLBEGK cDENNMLBEGK = IIHOKAHIMOC.GOEHODJKPNG();
		ILGCCKJFKFB(FKOEBBDDBOO, cDENNMLBEGK.BNGIJKJJHPO);
		cDENNMLBEGK.EMOKGFCIBIH(BNNMHPAMBPG);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		CDENNMLBEGK cDENNMLBEGK = IIHOKAHIMOC.GOEHODJKPNG();
		if (cDENNMLBEGK == null || !(cDENNMLBEGK is FLOFOGOHMIL fLOFOGOHMIL) || fLOFOGOHMIL == null || fLOFOGOHMIL.JLKMOMMEIEI == null || !(fLOFOGOHMIL.JLKMOMMEIEI is CHPABGIEOPC))
		{
			cDENNMLBEGK?.OOBMAFNFHCM();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		AJJBIMFLEEN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_TopTab");
		HIDGHBBKLCB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LefTab");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		BPAGCIHBBMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkin");
		HBJOICOMJEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrSkin");
	}

	private void JKCCLMPJHKI(uint HNDJFLMBJMI)
	{
		if (FKOEBBDDBOO != 0)
		{
			ILGCCKJFKFB(FKOEBBDDBOO);
		}
		FKOEBBDDBOO = HNDJFLMBJMI;
		switch ((LGKMAACCKOO)LKPKEOCIFAI.JNFGLGOINLH.GetDataById(HNDJFLMBJMI).GFJBMGCOCDC[0])
		{
		case LGKMAACCKOO.Costume:
		case LGKMAACCKOO.ClothesPart:
			IIHOKAHIMOC.OECFILBFIJL(POEPFLPCIFL.Costume);
			break;
		case LGKMAACCKOO.WeaponSkin:
			IIHOKAHIMOC.OECFILBFIJL(POEPFLPCIFL.WeaponList);
			break;
		default:
			IIHOKAHIMOC.OECFILBFIJL(POEPFLPCIFL.ListDetail);
			break;
		}
	}

	private void ILGCCKJFKFB(uint OEFOFOENJAE)
	{
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(OEFOFOENJAE);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.GFJBMGCOCDC.Count; i++)
			{
				Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM(dataById.GFJBMGCOCDC[i]);
			}
		}
	}

	public BCOFDNEEGBA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void AGOKPEHJKJG(uint OAPBDPNMAFI)
	{
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(OAPBDPNMAFI);
		uint num = 0u;
		CCGKOOAGNBL cCGKOOAGNBL = JMKAHCONCCI(0);
		cCGKOOAGNBL.AGHHMENBCAK(IDJOLHPECMD: true);
		cCGKOOAGNBL.FNOENKPNKHI(0u);
		cCGKOOAGNBL.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(590021));
		cCGKOOAGNBL.OCJHPGDFPFE(num == 0);
		cCGKOOAGNBL.FNHOIPPPNIL(Singleton<NHMFHBPOCJF>.Instance.JCMFDADMGFG(OAPBDPNMAFI));
		for (int i = 1; i <= dataById.KCEPAOONDPK.Count; i++)
		{
			CCGKOOAGNBL cCGKOOAGNBL2 = JMKAHCONCCI(i);
			cCGKOOAGNBL2.AGHHMENBCAK(IDJOLHPECMD: true);
			uint num2 = dataById.KCEPAOONDPK[i - 1];
			cCGKOOAGNBL2.FNOENKPNKHI(num2);
			HMLOEKHEHDH dataById2 = LKPKEOCIFAI.EMDJHEMFHMB.GetDataById(num2);
			cCGKOOAGNBL2.MEGBENKDIPG(dataById2.DDBPIHKDGCM.EFBNCCHMFCE);
			cCGKOOAGNBL2.OCJHPGDFPFE(num2 == num);
			cCGKOOAGNBL2.FNHOIPPPNIL(Singleton<NHMFHBPOCJF>.Instance.JCMFDADMGFG(OAPBDPNMAFI, num2));
		}
		for (int j = dataById.KCEPAOONDPK.Count + 1; j < OKNFAMEKGGH.Count; j++)
		{
			OKNFAMEKGGH.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
