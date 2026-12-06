using System.Collections.Generic;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FFLPNDHANPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OBHCBMNFAEH
	{
		public int PCHDAEBJACK;

		public int JCPFEHMMEEJ;

		public int NAMCNIHPEPF;

		public bool KMGLFKCHAII;

		public OBHCBMNFAEH()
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

	private enum OEKKDHGPGJA
	{
		Duty,
		Element
	}

	private class GODJPBGLCFK : global::ILIPKMFINDP<OEKKDHGPGJA>
	{
		private Text DCLHIBHKHKB;

		public GODJPBGLCFK(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		}

		protected override void OHDNOGJGOEC(OEKKDHGPGJA GGFKMNJJDLE)
		{
			switch (GGFKMNJJDLE)
			{
			case OEKKDHGPGJA.Duty:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(160051);
				break;
			case OEKKDHGPGJA.Element:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(160052);
				break;
			}
		}

		protected override void IBFLLHDMMKE()
		{
			base.IBFLLHDMMKE();
			Object.Destroy(OCJJGAOBAFC.gameObject);
		}
	}

	private OEKKDHGPGJA IHHBGHJPBAK;

	private int LGKAHCJLFDE;

	private int IDHFBEIDNDB;

	private bool KMGLFKCHAII;

	private List<int> HPHPCMLLBCC;

	private List<int> OFJKJKKKONM;

	private List<EEEJPMFLHDD> AOBINMMCPGL;

	private global::GCIBBJCGLOA<OEKKDHGPGJA> MJPGHMECBDF;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild IIDOLMCHOHF;

	private ScrollListChild KJANJDLOCEC;

	private Button GDAFPBPJKPG;

	private AutoScrollFade FEOMNIIFBHP;

	private ScrollRect INOAGEMGOAL;

	private RectTransform DFKHKPJCBEP;

	private void LONFKADMIAH(int JFDBEBMJNEE, EEEJPMFLHDD IIAFALNHEHI)
	{
		switch (IHHBGHJPBAK)
		{
		case OEKKDHGPGJA.Duty:
			IIAFALNHEHI.MOKJDJEMCMH(HPHPCMLLBCC.get_Item(JFDBEBMJNEE), KMGLFKCHAII);
			IIAFALNHEHI.OCJHPGDFPFE(LGKAHCJLFDE == HPHPCMLLBCC.get_Item(JFDBEBMJNEE));
			break;
		case OEKKDHGPGJA.Element:
			IIAFALNHEHI.CBJBPFGBMCH(OFJKJKKKONM.get_Item(JFDBEBMJNEE), KMGLFKCHAII);
			IIAFALNHEHI.OCJHPGDFPFE(IDHFBEIDNDB == OFJKJKKKONM.get_Item(JFDBEBMJNEE));
			break;
		}
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	private void BLJFJJDBHPC(OEKKDHGPGJA EOIJJAOADOC, OEKKDHGPGJA KALELNHKEBM)
	{
		IHHBGHJPBAK = KALELNHKEBM;
		float num = 0f;
		switch (IHHBGHJPBAK)
		{
		case OEKKDHGPGJA.Duty:
		{
			BBAHFHJFANH(HPHPCMLLBCC.Count);
			for (int j = 1; j < HPHPCMLLBCC.Count; j++)
			{
				if (LGKAHCJLFDE == HPHPCMLLBCC.get_Item(j))
				{
					num = (float)j / (float)(HPHPCMLLBCC.Count - 1);
					break;
				}
			}
			break;
		}
		case OEKKDHGPGJA.Element:
		{
			BBAHFHJFANH(OFJKJKKKONM.Count);
			for (int i = 1; i < OFJKJKKKONM.Count; i++)
			{
				if (IDHFBEIDNDB == OFJKJKKKONM.get_Item(i))
				{
					num = (float)i / (float)(OFJKJKKKONM.Count - 1);
					break;
				}
			}
			break;
		}
		}
		INOAGEMGOAL.verticalNormalizedPosition = 1f - num;
		global::ILIPKMFINDP<OEKKDHGPGJA> iLIPKMFINDP = MJPGHMECBDF.CLFKLDPMKCE(KALELNHKEBM);
		if (iLIPKMFINDP != null)
		{
			EBPOFLJGDIC.JDDIIOKDCEM(IIDOLMCHOHF.transform, iLIPKMFINDP.MEEDMDMIPFM.transform, MJCHDMEICGH: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		MJPGHMECBDF.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		MJPGHMECBDF = new global::GCIBBJCGLOA<OEKKDHGPGJA>();
		MJPGHMECBDF.LPGHBBNLIFA(LEDMDHLNKCJ, null, null, BLJFJJDBHPC);
		PEFEECLIDJG();
		MJPGHMECBDF.MLOGMAKDOEA(IHHBGHJPBAK);
	}

	private void MPCNKJNKGOL()
	{
		HPHPCMLLBCC = new List<int>(4);
		foreach (NJEACMNLNFB item in LKPKEOCIFAI.POFLOCECNIK.GetList())
		{
			HPHPCMLLBCC.Add((int)item.BJHIGAPDGBP);
		}
		OFJKJKKKONM = new List<int>(6);
		foreach (MDMJDHJHNHF item2 in LKPKEOCIFAI.GJCANLMIECC.GetList())
		{
			if (item2.NKMONCHJLNJ != 0)
			{
				OFJKJKKKONM.Add((int)item2.BJHIGAPDGBP);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IIDOLMCHOHF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_TabRoot");
		KJANJDLOCEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FEOMNIIFBHP = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAni_ScrollFade");
		INOAGEMGOAL = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Item");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_BgClose");
	}

	private void GMEFNBIMCGK(Transform IIHMKDNGOAA)
	{
		EEEJPMFLHDD item = new EEEJPMFLHDD(IIHMKDNGOAA);
		AOBINMMCPGL.Add(item);
	}

	private global::ILIPKMFINDP<OEKKDHGPGJA> LEDMDHLNKCJ(OEKKDHGPGJA GGFKMNJJDLE)
	{
		return new GODJPBGLCFK(IIDOLMCHOHF.AGKMMNILDEP());
	}

	private void PEFEECLIDJG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = JDCDBANLCCB;
	}

	public FFLPNDHANPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is OBHCBMNFAEH oBHCBMNFAEH)
		{
			IHHBGHJPBAK = (OEKKDHGPGJA)oBHCBMNFAEH.PCHDAEBJACK;
			LGKAHCJLFDE = oBHCBMNFAEH.JCPFEHMMEEJ;
			IDHFBEIDNDB = oBHCBMNFAEH.NAMCNIHPEPF;
			KMGLFKCHAII = oBHCBMNFAEH.KMGLFKCHAII;
		}
		else
		{
			IHHBGHJPBAK = OEKKDHGPGJA.Duty;
			LGKAHCJLFDE = -1;
			IDHFBEIDNDB = -1;
			KMGLFKCHAII = false;
		}
		AOBINMMCPGL = new List<EEEJPMFLHDD>(6);
	}

	private void BBAHFHJFANH(int CCFNJIAIHMB)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (i >= AOBINMMCPGL.Count)
			{
				GMEFNBIMCGK(KJANJDLOCEC.JBJILGPFMHJ());
			}
			LONFKADMIAH(i, AOBINMMCPGL.get_Item(i));
			AOBINMMCPGL.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: true);
		}
		for (int j = CCFNJIAIHMB; j < AOBINMMCPGL.Count; j++)
		{
			AOBINMMCPGL.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		FEOMNIIFBHP.EMIDGKKCKEG();
	}

	private void AJADEGGCNOK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = null;
	}
}
