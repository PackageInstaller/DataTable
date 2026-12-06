using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHIOJGDIDFF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class GLOJOINLNBL
	{
		public OHIOJGDIDFF _003C_003E4__this;

		public int uiType;

		public GLOJOINLNBL()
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

		internal void GJBGPJPONDD(int errorCodeNo)
		{
			if (errorCodeNo == -1000001)
			{
				_003C_003E4__this.KGJFJDLGFMH = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass);
			}
			if (!_003C_003E4__this.KGJFJDLGFMH && !_003C_003E4__this.JPPMOKBJDOE && (uiType == 41056 || uiType == 10008))
			{
				_003C_003E4__this.JPPMOKBJDOE = true;
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192095), null, null, _003C_003E4__this.IAFGMCJOLGB);
			}
		}
	}

	private JBNNPJMKCBL AFCAAJMKELO;

	private GOOEEODIOHN GPIBMEEFAIM;

	private bool PLIGAJMFEBE;

	private int AAGAGIJLKIO;

	private List<HIGLGPBIFOF> LICMPFIKNKN = new List<HIGLGPBIFOF>();

	private bool HCAPBLDENCA;

	private List<GameObject> OMBAEGACMBB;

	private List<GBLPLBHLLMP> KDOFLFBJCHA = new List<GBLPLBHLLMP>(2) { null, null };

	private GBLPLBHLLMP DJKKAPAHGFF;

	private bool KGJFJDLGFMH;

	private bool JPPMOKBJDOE;

	private bool ILMAECEKCNC;

	private bool OKAMFLBDOMN;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ACMCHBPIFLH;

	private RectTransform LKBMOPHHCME;

	private RectTransform ILHGMIKAKDM;

	private RectTransform BJDAMPIOEDG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild MAPNFODGIPL;

	private ScrollListChild BNDIALGGEMJ;

	private ScrollListChild MCJLLCMGCBC;

	private ScrollListChild JIKNICKEAKI;

	private ScrollListChild NKLIKGPKLIM;

	private ScrollListChild CAGOOGALKNF;

	private CanvasGroup MNAHFMGOMDC;

	private Animator IIELBLPBLKC;

	private RectTransform AEKHFMJNKDK;

	private RectTransform HLAJMHKKJCL;

	private Button CHCCILFNDKB;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = LIAFHLEDHLB.AHNACJKKOOC(41052);
		if (mCCHHLJGDBF == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(mCCHHLJGDBF);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		POHMCJOBCEN(CBLGHACLOKH.JKIJIJEMHLO);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CBLGHACLOKH.IEHPBGPBNPG = 0;
		LKLLPBOCBFH();
		if (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF != INCOCGJCMFI.None)
		{
			IIELBLPBLKC.SetTrigger("FadeIn");
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass/Task");
	}

	protected override bool HCDKEKMLENA()
	{
		return !PLIGAJMFEBE;
	}

	private void FOGJPEIFHPN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AAGAGIJLKIO == 1)
		{
			AOGMGGFOMDB();
		}
		else
		{
			ILMAECEKCNC = true;
		}
	}

	public OHIOJGDIDFF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = false;
		EIJFLKEIEOB = false;
	}

	private void IAFGMCJOLGB(object BLBAOLKJKLI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IIELBLPBLKC.Rebind();
		DJKKAPAHGFF?.FJCKNDEFDKB(OFMJFDHMOBG: false);
		IIELBLPBLKC.SetTrigger("FadeIn");
		if (!KGJFJDLGFMH)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1009u, null);
		}
		DJKKAPAHGFF?.CCCEDIBMMAM();
	}

	private void AOGMGGFOMDB()
	{
		if (LIAFHLEDHLB.LLBFHOCCPKL() is LAHMFOBEOJH && !OKAMFLBDOMN)
		{
			ILMAECEKCNC = true;
			return;
		}
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192099), null, null, (object obj) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1151u, EELALONBLNJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1158u, GHLKMAOEIDL);
		Singleton<MessageSystemEx>.Instance.AddListener(1175u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.AddListener(1009u, JPJDCFBHKAJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1930u, FOGJPEIFHPN);
		Singleton<MessageSystemEx>.Instance.AddListener(1153u, GOCJFAMDMMF);
		Singleton<MessageSystemEx>.Instance.AddListener(1185u, FGEAOMPFKLD);
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void KOEBFIMBAJM()
	{
		Singleton<AFAFONNFOPA>.Instance.ODMLCFMFOKJ(JGEOOKHMDHP);
	}

	private void FGEAOMPFKLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!HCAPBLDENCA)
		{
			JANJCJEIHJC(0);
		}
		JHLIBBFMJIG();
		DCKEKGFGFOF();
		if (Singleton<AFAFONNFOPA>.Instance.FKDCICCNLKE)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassLevelUpDialogV3);
		}
		if (CBLGHACLOKH.HNNIIOCAMJI)
		{
			CBLGHACLOKH.HNNIIOCAMJI = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(1186u, null);
		}
		if (ILMAECEKCNC && AAGAGIJLKIO == 1)
		{
			OKAMFLBDOMN = true;
			AOGMGGFOMDB();
			OKAMFLBDOMN = false;
			ILMAECEKCNC = false;
		}
	}

	private void EELALONBLNJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0028: Invalid comparison between Unknown and I8
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((float)/*Error near IL_0006: Stack underflow*/ <= ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xFC*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ >= /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_002a: Stack underflow*/ > 3861278507093730338L)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error: End of method reached without returning.*/;
	}

	private void JPJDCFBHKAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GLOJOINLNBL CS_0024_003C_003E8__locals9 = new GLOJOINLNBL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.uiType = LIAFHLEDHLB.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG;
		if (KGJFJDLGFMH)
		{
			return;
		}
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(3u, (int errorCodeNo) =>
		{
			if (errorCodeNo == -1000001)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.KGJFJDLGFMH = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass);
			}
			if (!CS_0024_003C_003E8__locals9._003C_003E4__this.KGJFJDLGFMH && !CS_0024_003C_003E8__locals9._003C_003E4__this.JPPMOKBJDOE && (CS_0024_003C_003E8__locals9.uiType == 41056 || CS_0024_003C_003E8__locals9.uiType == 10008))
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.JPPMOKBJDOE = true;
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192095), null, null, CS_0024_003C_003E8__locals9._003C_003E4__this.IAFGMCJOLGB);
			}
		});
	}

	public void NDGGLFMDHID(int MLIFPOFBLAD)
	{
		GFPSHintContainer component = CHCCILFNDKB.transform.parent.GetComponent<GFPSHintContainer>();
		if (component != null)
		{
			component.DMHCGNACDFI(HOMJKCMHFCE.OEFJKLGKDEC(MLIFPOFBLAD));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		for (int i = 0; i < LICMPFIKNKN.Count; i++)
		{
			LICMPFIKNKN.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < KDOFLFBJCHA.Count; j++)
		{
			if (KDOFLFBJCHA.get_Item(j) != null)
			{
				KDOFLFBJCHA.get_Item(j).MHEEICBDOEE();
			}
		}
		CBLGHACLOKH.IEHPBGPBNPG = 0;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CBLGHACLOKH.BMAHNMEKGJN = GGNNICINCMJ.OnTop;
		JANJCJEIHJC(CBLGHACLOKH.JKIJIJEMHLO);
	}

	private void LKLLPBOCBFH()
	{
		if (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF == INCOCGJCMFI.None)
		{
			ONLDEJINHBA();
		}
	}

	public void CIEBPENFJHC()
	{
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	public void FOEAPGNGJAG()
	{
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (ILMAECEKCNC && JFDBEBMJNEE == 1)
		{
			AOGMGGFOMDB();
			return;
		}
		if (!HCAPBLDENCA && JFDBEBMJNEE == 0)
		{
			CBLGHACLOKH.BMAHNMEKGJN = GGNNICINCMJ.FristShow;
			HCAPBLDENCA = true;
		}
		AAGAGIJLKIO = JFDBEBMJNEE;
		if (DJKKAPAHGFF != null)
		{
			DJKKAPAHGFF.AKPGFBCHOBE();
		}
		if (JFDBEBMJNEE == 1 && GPIBMEEFAIM == null)
		{
			GPIBMEEFAIM = new GOOEEODIOHN(BNDIALGGEMJ.GHHMGPGKEBD(), this);
			KDOFLFBJCHA.set_Item(1, (GBLPLBHLLMP)GPIBMEEFAIM);
			GPIBMEEFAIM.EEJMJGMPEBJ(DCKEKGFGFOF);
		}
		CBLGHACLOKH.JKIJIJEMHLO = JFDBEBMJNEE;
		DJKKAPAHGFF = KDOFLFBJCHA.get_Item(JFDBEBMJNEE);
		DJKKAPAHGFF.FJCKNDEFDKB(OFMJFDHMOBG: false);
		DJKKAPAHGFF.CCCEDIBMMAM();
		for (int i = 0; i < OMBAEGACMBB.Count; i++)
		{
			bool eCACABAAFDJ = JFDBEBMJNEE == i;
			OMBAEGACMBB.get_Item(i).JMHGAPHAOEO(eCACABAAFDJ);
		}
		for (int j = 0; j < LICMPFIKNKN.Count; j++)
		{
			bool flag = JFDBEBMJNEE == j;
			LICMPFIKNKN.get_Item(j).GHFBIPNAGJM(!flag);
		}
		POHMCJOBCEN(JFDBEBMJNEE);
		Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIBattlePassPanelV4, LICMPFIKNKN.get_Item(JFDBEBMJNEE).BNMGLCDJFAD());
	}

	private void GHLKMAOEIDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
		DJKKAPAHGFF?.OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	private void GOCJFAMDMMF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
	}

	private void ONLDEJINHBA()
	{
		if (LKPKEOCIFAI.HJEOEEHIBHG.NNDBILCGNGC == "")
		{
			KOEBFIMBAJM();
			return;
		}
		AEKHFMJNKDK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PLIGAJMFEBE = true;
		PBFFJGGCJIH.LLCFHNLCHIG(LKPKEOCIFAI.HJEOEEHIBHG.NNDBILCGNGC, DMOMGLOICFB.eVideoPath, KOEBFIMBAJM, KDENJOBHODO: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ACMCHBPIFLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main");
		LKBMOPHHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mission");
		ILHGMIKAKDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Collection");
		BJDAMPIOEDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Shop");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		MAPNFODGIPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Main");
		BNDIALGGEMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Mission");
		MCJLLCMGCBC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Collection");
		JIKNICKEAKI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Shop");
		NKLIKGPKLIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopMidBtn");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		MNAHFMGOMDC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas_Root");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		AEKHFMJNKDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Black");
		HLAJMHKKJCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnReceive_PS");
		CHCCILFNDKB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack_PS");
	}

	private void BCACMACNEJC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
	}

	private void JMKLCKEIIIA()
	{
		for (int i = 0; i < 2; i++)
		{
			HIGLGPBIFOF hIGLGPBIFOF = new HIGLGPBIFOF(NKLIKGPKLIM.GHHMGPGKEBD());
			hIGLGPBIFOF.PKBKGFGNFBL(i, MELCDMIKKLM);
			hIGLGPBIFOF.LDHOJBIGGDF(CBLGHACLOKH.JANFBAJHINJ.get_Item(i));
			hIGLGPBIFOF.GHFBIPNAGJM(NGADOECMJMP: true);
			LICMPFIKNKN.Add(hIGLGPBIFOF);
		}
		LICMPFIKNKN.get_Item(0).GHFBIPNAGJM(NGADOECMJMP: false);
	}

	private void JHLIBBFMJIG()
	{
		LICMPFIKNKN.get_Item(0).MAIFJPCNBGP(Singleton<AFAFONNFOPA>.Instance.PAADBPIMBJK() > 0);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		DJKKAPAHGFF?.LKOLLIOIEBI();
		KGJFJDLGFMH = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass);
	}

	private void POHMCJOBCEN(int JFDBEBMJNEE)
	{
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(CBLGHACLOKH.EAHJEPJENHG.get_Item(JFDBEBMJNEE));
		IEFJJDIPBFP.JPCFHINBFMJ.KEJPNJJNEFB();
	}

	private void MELCDMIKKLM(int JFDBEBMJNEE)
	{
		CBLGHACLOKH.BMAHNMEKGJN = GGNNICINCMJ.ClickTab;
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
		PLIGAJMFEBE = false;
		AAGAGIJLKIO = 0;
		HCAPBLDENCA = false;
		OMBAEGACMBB = new List<GameObject> { MAPNFODGIPL.gameObject, BNDIALGGEMJ.gameObject, MCJLLCMGCBC.gameObject, JIKNICKEAKI.gameObject };
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		JMKLCKEIIIA();
		if (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF != INCOCGJCMFI.None)
		{
			IIELBLPBLKC.SetTrigger("FadeIn");
		}
		AFCAAJMKELO = new JBNNPJMKCBL(MAPNFODGIPL.GHHMGPGKEBD(), HLAJMHKKJCL);
		KDOFLFBJCHA.set_Item(0, (GBLPLBHLLMP)AFCAAJMKELO);
		BKLNOBHICGJ();
	}

	private void JGEOOKHMDHP(int FKIIPJDABHC)
	{
		Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF = INCOCGJCMFI.Base;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass");
		DJKKAPAHGFF?.OOBMAFNFHCM(DBBDAAEOGJN: false);
		RectTransform aEKHFMJNKDK = AEKHFMJNKDK;
		if ((object)aEKHFMJNKDK != null)
		{
			aEKHFMJNKDK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		PLIGAJMFEBE = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(1440u, null);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1151u, EELALONBLNJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1158u, GHLKMAOEIDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1175u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1009u, JPJDCFBHKAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1930u, FOGJPEIFHPN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1153u, GOCJFAMDMMF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1185u, FGEAOMPFKLD);
	}

	private void DCKEKGFGFOF()
	{
		LICMPFIKNKN.get_Item(1).MAIFJPCNBGP(Singleton<AFAFONNFOPA>.Instance.PPEEMJBINLP() > 0);
	}
}
