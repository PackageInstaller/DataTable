using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OAPDKMBDAJH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DPIDDDDFAOF
	{
		public uint BBADBPKMNDA;

		public DPIDDDDFAOF()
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

	private uint BBADBPKMNDA;

	private KLIKAKFHHHP GLJCEGGBFHC;

	private List<uint> GHFCLDDMBHP;

	private List<EEILNMDAJDC> FJCKKPPFOEF = new List<EEILNMDAJDC>();

	private DBANNHOBLNH OGGABLMKIKB;

	private NIIHMMBJNKI MBAPJNBDGKN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController JBOBDDPIHMG;

	private Image DLFHAGFCLPB;

	private Text OKPDPCGGKGI;

	private UIRichText OJHIINFELKE;

	private ScrollListChild DEIAPPONLNP;

	private ScrollListChild PNKKHICJCKH;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OGGABLMKIKB = new DBANNHOBLNH(DEIAPPONLNP.JBJILGPFMHJ());
		MBAPJNBDGKN = new NIIHMMBJNKI(PNKKHICJCKH.JBJILGPFMHJ(), MJNHLHOIFMD);
		MBAPJNBDGKN.AGHHMENBCAK(IDJOLHPECMD: false);
		PNKKHICJCKH.KJKHOEOBEPE(JLDANEKNAAH: true);
		BAPLPIKFMKH();
		GLJCEGGBFHC = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(BBADBPKMNDA);
		if (GLJCEGGBFHC == null)
		{
			LoggerHelper.Error($"世界boss挑战期({BBADBPKMNDA})未开启");
			OBBAHOMKLNP();
			return;
		}
		MGABOLIJOPJ(GLJCEGGBFHC.KLCKEEDOBPO.IHCHOJFOAAJ, GLJCEGGBFHC.OGEKMBHDCCN);
		MHJLIKCPLAK mHJLIKCPLAK = GLJCEGGBFHC.KLCKEEDOBPO;
		KCJOPGJEPAG dataById = LKPKEOCIFAI.AEFKKBMHFJJ.GetDataById(mHJLIKCPLAK.FKFPPADFNOP);
		GHFCLDDMBHP = new List<uint>(dataById.BJHIGAPDGBP);
		JBOBDDPIHMG.FHFAPLPACHG(GHFCLDDMBHP.Count);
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
		DLFHAGFCLPB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GunBuff");
		OKPDPCGGKGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunBuffName");
		OJHIINFELKE = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_GunBuffDescription");
		DEIAPPONLNP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_AssistLevel");
		PNKKHICJCKH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_GunBuffInfo");
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is EEILNMDAJDC eEILNMDAJDC)
		{
			OOKDHKGILDA dataById = LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(GHFCLDDMBHP.get_Item(JFDBEBMJNEE));
			DateTime bKAHDCCPEHL = DKPKAKAEJLO.ODOGCFLNIEM(GLJCEGGBFHC.HEGNNAHOGHM() + dataById.EAFGFACGJOP * 3600);
			eEILNMDAJDC.PKBKGFGNFBL(dataById, bKAHDCCPEHL);
			eEILNMDAJDC.NKKEJDKGIKJ(Singleton<BNDNAEHHCIL>.Instance.EEBOBBCFABK(BBADBPKMNDA) == dataById.IHCHOJFOAAJ);
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		OGGABLMKIKB.MHEEICBDOEE();
		MBAPJNBDGKN.MHEEICBDOEE();
		DEIAPPONLNP.PNIJEOPHBEE();
		PNKKHICJCKH.PNIJEOPHBEE();
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			FJCKKPPFOEF.get_Item(i).MHEEICBDOEE();
		}
		FJCKKPPFOEF.Clear();
		base.FALCDMCOLAO();
	}

	private void KMEKKLACHNL()
	{
		MBAPJNBDGKN.AGHHMENBCAK(IDJOLHPECMD: true);
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		EEILNMDAJDC item = (EEILNMDAJDC)(OIAPNLFMIFI.DMLAAAJAFLL = new EEILNMDAJDC(OIAPNLFMIFI.HEBBAPGFALO));
		FJCKKPPFOEF.Add(item);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		OGGABLMKIKB.BIAOPJMJOEO(null);
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
	}

	public OAPDKMBDAJH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is DPIDDDDFAOF dPIDDDDFAOF)
		{
			BBADBPKMNDA = dPIDDDDFAOF.BBADBPKMNDA;
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		OGGABLMKIKB.BIAOPJMJOEO(KMEKKLACHNL);
		JBOBDDPIHMG.FNDPOPNPFMI = GKLOCCJHCMN;
		JBOBDDPIHMG.PLPAJEHLGFB = LONFKADMIAH;
	}

	protected override void ALOHINJCNFG()
	{
		JBOBDDPIHMG.OOBMAFNFHCM();
		int jFDBEBMJNEE = 0;
		for (int i = 0; i < GHFCLDDMBHP.Count; i++)
		{
			if (GHFCLDDMBHP.get_Item(i) == Singleton<BNDNAEHHCIL>.Instance.EEBOBBCFABK(BBADBPKMNDA))
			{
				jFDBEBMJNEE = i;
				break;
			}
		}
		JBOBDDPIHMG.CHMBEHKCGJE(jFDBEBMJNEE);
		base.ALOHINJCNFG();
	}

	private void MGABOLIJOPJ(uint JGCHJNDCACB, uint GLMHFKJLMDP)
	{
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			DLFHAGFCLPB.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.AFMGAJCPLGL);
			uint mGNODHKCFCA = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(GLMHFKJLMDP)?.GNJKHHNHNDO?.IKFEJIEOGIP ?? 0;
			MBAPJNBDGKN.GDCNKCFENBG(mGNODHKCFCA);
			OGGABLMKIKB.ILPPGLBPLAA(dataById.IHCHOJFOAAJ);
			uint num = HFKAEGCLGKO.ONBIKANFAGH(JGCHJNDCACB, dataById.IHCHOJFOAAJ);
			if (num != 0)
			{
				AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num);
				OKPDPCGGKGI.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				OJHIINFELKE.text = dataById2.JNKJGPLPKNN.EFBNCCHMFCE;
			}
			else
			{
				OKPDPCGGKGI.text = "[Debug]没有buff";
				OJHIINFELKE.text = $"[Debug]期数{JGCHJNDCACB}和人形{GLMHFKJLMDP}无法获得有效buff，请检查配置";
			}
		}
	}
}
