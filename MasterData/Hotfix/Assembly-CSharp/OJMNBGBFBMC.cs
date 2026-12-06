using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJMNBGBFBMC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IKCBNLIIOEO
	{
		public OJMNBGBFBMC _003C_003E4__this;

		public int uiType;

		internal void GJBGPJPONDD(int errorCodeNo)
		{
			if (errorCodeNo == -1000001)
			{
				_003C_003E4__this.KGJFJDLGFMH = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass1);
			}
			if (!_003C_003E4__this.KGJFJDLGFMH && !_003C_003E4__this.JPPMOKBJDOE && (uiType == 41064 || uiType == 41066))
			{
				_003C_003E4__this.JPPMOKBJDOE = true;
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192177), null, null, _003C_003E4__this.IAFGMCJOLGB);
			}
		}

		public IKCBNLIIOEO()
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

	private INJDCLNILNO AFCAAJMKELO;

	private ACIIBLPPBCE GPIBMEEFAIM;

	private bool PLIGAJMFEBE;

	private int AAGAGIJLKIO;

	private List<IFHELNHIOEB> LICMPFIKNKN = new List<IFHELNHIOEB>();

	private bool HCAPBLDENCA;

	private List<GameObject> OMBAEGACMBB;

	private List<GBLPLBHLLMP> KDOFLFBJCHA = new List<GBLPLBHLLMP>(2) { null, null };

	private GBLPLBHLLMP DJKKAPAHGFF;

	private bool KGJFJDLGFMH;

	private bool JPPMOKBJDOE;

	private bool ILMAECEKCNC;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ACMCHBPIFLH;

	private RectTransform LKBMOPHHCME;

	private Component ILHGMIKAKDM;

	private Component BJDAMPIOEDG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild MAPNFODGIPL;

	private ScrollListChild BNDIALGGEMJ;

	private Component MCJLLCMGCBC;

	private Component JIKNICKEAKI;

	private ScrollListChild NKLIKGPKLIM;

	private ScrollListChild CAGOOGALKNF;

	private CanvasGroup MNAHFMGOMDC;

	private Animator IIELBLPBLKC;

	private RectTransform AEKHFMJNKDK;

	public OJMNBGBFBMC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = false;
		EIJFLKEIEOB = false;
	}

	private void KOEBFIMBAJM()
	{
		Singleton<OPGCIHCJCFK>.Instance.ODMLCFMFOKJ(JGEOOKHMDHP);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		POPBKJOCPNH.IEHPBGPBNPG = 0;
		LKLLPBOCBFH();
		if (Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF != INCOCGJCMFI.None)
		{
			IIELBLPBLKC.SetTrigger("FadeIn");
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePassTask");
	}

	private void JMKLCKEIIIA()
	{
		for (int i = 0; i < 2; i++)
		{
			IFHELNHIOEB iFHELNHIOEB = new IFHELNHIOEB(NKLIKGPKLIM.GHHMGPGKEBD());
			iFHELNHIOEB.PKBKGFGNFBL(i, MELCDMIKKLM);
			iFHELNHIOEB.LDHOJBIGGDF(POPBKJOCPNH.JANFBAJHINJ.get_Item(i));
			iFHELNHIOEB.GHFBIPNAGJM(NGADOECMJMP: true);
			LICMPFIKNKN.Add(iFHELNHIOEB);
		}
		LICMPFIKNKN.get_Item(0).GHFBIPNAGJM(NGADOECMJMP: false);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41903u, EELALONBLNJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41902u, GHLKMAOEIDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41912u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1009u, JPJDCFBHKAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1930u, FOGJPEIFHPN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41906u, GOCJFAMDMMF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41904u, FGEAOMPFKLD);
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41903u, EELALONBLNJ);
		Singleton<MessageSystemEx>.Instance.AddListener(41902u, GHLKMAOEIDL);
		Singleton<MessageSystemEx>.Instance.AddListener(41912u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.AddListener(1009u, JPJDCFBHKAJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1930u, FOGJPEIFHPN);
		Singleton<MessageSystemEx>.Instance.AddListener(41906u, GOCJFAMDMMF);
		Singleton<MessageSystemEx>.Instance.AddListener(41904u, FGEAOMPFKLD);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		POPBKJOCPNH.BMAHNMEKGJN = MGNOGBAHNIK.OnTop;
		JANJCJEIHJC(POPBKJOCPNH.JKIJIJEMHLO);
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
			POPBKJOCPNH.BMAHNMEKGJN = MGNOGBAHNIK.FristShow;
			HCAPBLDENCA = true;
		}
		AAGAGIJLKIO = JFDBEBMJNEE;
		if (DJKKAPAHGFF != null)
		{
			DJKKAPAHGFF.AKPGFBCHOBE();
		}
		if (JFDBEBMJNEE == 1 && GPIBMEEFAIM == null)
		{
			GPIBMEEFAIM = new ACIIBLPPBCE(BNDIALGGEMJ.GHHMGPGKEBD(), this);
			KDOFLFBJCHA.set_Item(1, (GBLPLBHLLMP)GPIBMEEFAIM);
			GPIBMEEFAIM.EEJMJGMPEBJ(DCKEKGFGFOF);
		}
		POPBKJOCPNH.JKIJIJEMHLO = JFDBEBMJNEE;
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
		Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIBattlePassAcPanel, LICMPFIKNKN.get_Item(JFDBEBMJNEE).BNMGLCDJFAD());
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		DJKKAPAHGFF?.LKOLLIOIEBI();
		KGJFJDLGFMH = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass1);
	}

	protected override bool HCDKEKMLENA()
	{
		return !PLIGAJMFEBE;
	}

	public void FOEAPGNGJAG()
	{
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	private void GHLKMAOEIDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
		DJKKAPAHGFF?.OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	private void POHMCJOBCEN(int JFDBEBMJNEE)
	{
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(POPBKJOCPNH.EAHJEPJENHG.get_Item(JFDBEBMJNEE));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ACMCHBPIFLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main");
		LKBMOPHHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mission");
		ILHGMIKAKDM = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Collection");
		BJDAMPIOEDG = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Shop");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		MAPNFODGIPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Main");
		BNDIALGGEMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Mission");
		MCJLLCMGCBC = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollListChild_Collection");
		JIKNICKEAKI = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollListChild_Shop");
		NKLIKGPKLIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopMidBtn");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		MNAHFMGOMDC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas_Root");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		AEKHFMJNKDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Black");
	}

	private void BCACMACNEJC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
	}

	private void JGEOOKHMDHP(int FKIIPJDABHC)
	{
		Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF = INCOCGJCMFI.Base;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePass");
		DJKKAPAHGFF?.OOBMAFNFHCM(DBBDAAEOGJN: false);
		AEKHFMJNKDK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		PLIGAJMFEBE = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(41914u, null);
	}

	private void IAFGMCJOLGB(object BLBAOLKJKLI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePassMain");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePassTask");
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
		POPBKJOCPNH.IEHPBGPBNPG = 0;
	}

	private void JPJDCFBHKAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IKCBNLIIOEO CS_0024_003C_003E8__locals9 = new IKCBNLIIOEO();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.uiType = LIAFHLEDHLB.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG;
		if (KGJFJDLGFMH)
		{
			return;
		}
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(93u, (int errorCodeNo) =>
		{
			if (errorCodeNo == -1000001)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.KGJFJDLGFMH = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass1);
			}
			if (!CS_0024_003C_003E8__locals9._003C_003E4__this.KGJFJDLGFMH && !CS_0024_003C_003E8__locals9._003C_003E4__this.JPPMOKBJDOE && (CS_0024_003C_003E8__locals9.uiType == 41064 || CS_0024_003C_003E8__locals9.uiType == 41066))
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.JPPMOKBJDOE = true;
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192177), null, null, CS_0024_003C_003E8__locals9._003C_003E4__this.IAFGMCJOLGB);
			}
		});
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!HCAPBLDENCA)
		{
			JANJCJEIHJC(0);
		}
		JHLIBBFMJIG();
		DCKEKGFGFOF();
		if (Singleton<OPGCIHCJCFK>.Instance.FKDCICCNLKE)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcLevelUpDialogV3);
		}
		if (POPBKJOCPNH.HNNIIOCAMJI)
		{
			POPBKJOCPNH.HNNIIOCAMJI = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(41913u, null);
		}
	}

	private void DCKEKGFGFOF()
	{
		LICMPFIKNKN.get_Item(1).MAIFJPCNBGP(Singleton<OPGCIHCJCFK>.Instance.PPEEMJBINLP() > 0);
	}

	private void AOGMGGFOMDB()
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192099), null, null, (object obj) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void FGEAOMPFKLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
	}

	private void JHLIBBFMJIG()
	{
		LICMPFIKNKN.get_Item(0).MAIFJPCNBGP(Singleton<OPGCIHCJCFK>.Instance.PAADBPIMBJK() > 0);
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = LIAFHLEDHLB.AHNACJKKOOC(41065);
		if (mCCHHLJGDBF == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(mCCHHLJGDBF);
		}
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
		OMBAEGACMBB = new List<GameObject> { MAPNFODGIPL.gameObject, BNDIALGGEMJ.gameObject };
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		JMKLCKEIIIA();
		if (Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF != INCOCGJCMFI.None)
		{
			IIELBLPBLKC.SetTrigger("FadeIn");
		}
		AFCAAJMKELO = new INJDCLNILNO(MAPNFODGIPL.GHHMGPGKEBD());
		KDOFLFBJCHA.set_Item(0, (GBLPLBHLLMP)AFCAAJMKELO);
		BKLNOBHICGJ();
	}

	private void EELALONBLNJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (LIAFHLEDHLB.LLBFHOCCPKL() == this)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcLevelUpDialogV3, DKMPBDOFJNA.NGKDJOAJPGD);
		}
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

	private void GOCJFAMDMMF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JHLIBBFMJIG();
		DCKEKGFGFOF();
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

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		POHMCJOBCEN(POPBKJOCPNH.JKIJIJEMHLO);
	}

	private void MELCDMIKKLM(int JFDBEBMJNEE)
	{
		POPBKJOCPNH.BMAHNMEKGJN = MGNOGBAHNIK.ClickTab;
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	public void CIEBPENFJHC()
	{
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	private void LKLLPBOCBFH()
	{
		if (Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF == INCOCGJCMFI.None)
		{
			ONLDEJINHBA();
		}
	}
}
