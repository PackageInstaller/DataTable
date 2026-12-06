using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MBECKLJNLHG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static readonly int NEMEIKAIIFD = Animator.StringToHash("Bool");

	private List<uint> HFFIFELANKD;

	private List<BJBNHJGCABF> GENDOEGDHOI;

	private DCJPJPJMPCH.IKBAPJDLNJL NLKLOBIBFNP;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private GFButton NLHEFBAELJH;

	private GFButton MKFMPMFFOLA;

	private GFButton HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController FNPEFHIBJNF;

	private Animator LKEFPFINFME;

	private void DCOMCMODNMG(LoopGridViewItem OIAPNLFMIFI)
	{
		BJBNHJGCABF bJBNHJGCABF = (BJBNHJGCABF)(OIAPNLFMIFI.DMLAAAJAFLL = new BJBNHJGCABF(OIAPNLFMIFI.transform));
		bJBNHJGCABF.EGPJBLEJBEO(COIINJFIHAN);
		bJBNHJGCABF.MAOGACEKHFH(ONCNPOMHPBE);
		GENDOEGDHOI.Add(bJBNHJGCABF);
	}

	private int CNKBGOGMNBP(uint JNIDIJFAOFC, uint CEPNJDNFMEA)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > 94)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ != /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	private void COIINJFIHAN(uint PEHHNJEDGLP)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.JKCKOJMEAHE(PEHHNJEDGLP))
		{
			Singleton<AccountNetCmdHandler>.Instance.KGMCFBHGJAF(PEHHNJEDGLP);
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.LFCDCCDIMCJ(PEHHNJEDGLP);
		}
	}

	private void ONCNPOMHPBE(uint PEHHNJEDGLP)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.CFDEADGEOLG(PEHHNJEDGLP))
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(PEHHNJEDGLP).LFGKLDPELDJ.EFBNCCHMFCE);
			return;
		}
		if (NLKLOBIBFNP == null)
		{
			NLKLOBIBFNP = new DCJPJPJMPCH.IKBAPJDLNJL();
			NLKLOBIBFNP.BLIFJGECOKJ = new List<uint>();
			for (int i = 0; i < HFFIFELANKD.Count && Singleton<AccountNetCmdHandler>.Instance.CFDEADGEOLG(HFFIFELANKD.get_Item(i)); i++)
			{
				NLKLOBIBFNP.BLIFJGECOKJ.Add(HFFIFELANKD.get_Item(i));
			}
		}
		for (int j = 0; j < NLKLOBIBFNP.BLIFJGECOKJ.Count; j++)
		{
			if (PEHHNJEDGLP == NLKLOBIBFNP.BLIFJGECOKJ.get_Item(j))
			{
				NLKLOBIBFNP.INLLLLLKLDA = j;
				break;
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILoadingCGDialog, NLKLOBIBFNP);
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		FNPEFHIBJNF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpContent");
		LKEFPFINFME = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_SwitchButton");
	}

	private void JMMFKBAAGHE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KGMDBNNJBJO();
		LKEFPFINFME.SetBool(NEMEIKAIIFD, Singleton<AccountNetCmdHandler>.Instance.JFLEJFGMJMF());
	}

	private void LODGKAEGJLJ(GameObject ILBHDFODPJI)
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.JFLEJFGMJMF();
		Singleton<AccountNetCmdHandler>.Instance.JIPNEDKCECP(!flag);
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

	private void KGMDBNNJBJO()
	{
		for (int i = 0; i < GENDOEGDHOI.Count; i++)
		{
			BJBNHJGCABF bJBNHJGCABF = GENDOEGDHOI.get_Item(i);
			bJBNHJGCABF.FMLOJIJGJJI();
			if (Singleton<AccountNetCmdHandler>.Instance.JFLEJFGMJMF())
			{
				bJBNHJGCABF.GHFBIPNAGJM(NGADOECMJMP: false);
				bJBNHJGCABF.OCJHPGDFPFE(BBIDFCCAKMM: false);
			}
			else
			{
				bJBNHJGCABF.GHFBIPNAGJM(NGADOECMJMP: true);
				bJBNHJGCABF.OCJHPGDFPFE(Singleton<AccountNetCmdHandler>.Instance.JKCKOJMEAHE(bJBNHJGCABF.GKLMHLJCBBK));
			}
		}
	}

	private void AJADEGGCNOK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = null;
		FNPEFHIBJNF.FNDPOPNPFMI = null;
		FNPEFHIBJNF.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(9012u, JMMFKBAAGHE);
	}

	private void DJPCCKMOKOI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is BJBNHJGCABF bJBNHJGCABF)
		{
			uint iHCHOJFOAAJ = HFFIFELANKD.get_Item(JFDBEBMJNEE);
			bJBNHJGCABF.PKBKGFGNFBL(iHCHOJFOAAJ);
			if (Singleton<AccountNetCmdHandler>.Instance.JFLEJFGMJMF())
			{
				bJBNHJGCABF.GHFBIPNAGJM(NGADOECMJMP: false);
				bJBNHJGCABF.OCJHPGDFPFE(BBIDFCCAKMM: false);
			}
			else
			{
				bJBNHJGCABF.GHFBIPNAGJM(NGADOECMJMP: true);
				bJBNHJGCABF.OCJHPGDFPFE(Singleton<AccountNetCmdHandler>.Instance.JKCKOJMEAHE(iHCHOJFOAAJ));
			}
		}
	}

	public MBECKLJNLHG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void PEFEECLIDJG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LODGKAEGJLJ;
		FNPEFHIBJNF.FNDPOPNPFMI = DCOMCMODNMG;
		FNPEFHIBJNF.PLPAJEHLGFB = DJPCCKMOKOI;
		Singleton<MessageSystemEx>.Instance.AddListener(9012u, JMMFKBAAGHE);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBDODGGDMAE.GetDataById(1L).BJHIGAPDGBP;
		HFFIFELANKD = new List<uint>(repeatedField.Count);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(repeatedField[i], HOMJKCMHFCE.AMIMOHLAOML.LoadingPic))
			{
				HFFIFELANKD.Add(repeatedField[i]);
			}
		}
		HFFIFELANKD.Sort(CNKBGOGMNBP);
		GENDOEGDHOI = new List<BJBNHJGCABF>(20);
		FNPEFHIBJNF.FHFAPLPACHG(HFFIFELANKD.Count);
		PEFEECLIDJG();
		OOBMAFNFHCM();
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		FNPEFHIBJNF.OOBMAFNFHCM();
		LKEFPFINFME.SetBool(NEMEIKAIIFD, Singleton<AccountNetCmdHandler>.Instance.JFLEJFGMJMF());
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		for (int i = 0; i < GENDOEGDHOI.Count; i++)
		{
			GENDOEGDHOI.get_Item(i).EGPJBLEJBEO(null);
			GENDOEGDHOI.get_Item(i).MAOGACEKHFH(null);
			GENDOEGDHOI.get_Item(i).MHEEICBDOEE();
		}
		GENDOEGDHOI.Clear();
		base.FALCDMCOLAO();
	}
}
