using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBBNPIFIJHJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class OCPPJIALKAO
	{
		public LBBNPIFIJHJ _003C_003E4__this;

		public int index;

		public Action<object> _003C_003E9__1;

		internal void FECLOMDCGOG()
		{
			_003C_003E4__this.DAJCDMAMFBD?.OFCHJEBIIKP();
			_003C_003E4__this.DAJCDMAMFBD = null;
			_003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object obj) =>
			{
				_003C_003E4__this.CFHIPHDPNFF(index);
			});
		}

		public OCPPJIALKAO()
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

		internal void CFDALOPONPB(object obj)
		{
			_003C_003E4__this.CFHIPHDPNFF(index);
		}
	}

	[CompilerGenerated]
	private sealed class GCBPOBIGDAC
	{
		public LoopGridViewItem item;

		public LBBNPIFIJHJ _003C_003E4__this;

		public int index;

		internal void OJOJKFCMAPF(object obj)
		{
			item = _003C_003E4__this.IGBLNABFKPG.LKJODPPBHEN(index);
			if (item != null)
			{
				_003C_003E4__this.DMLJOMMPIMF = item.DMLAAAJAFLL as COCAFHBMANJ;
				_003C_003E4__this.DMLJOMMPIMF.GHFBIPNAGJM(FMDHHEJLPML: false);
			}
		}

		public GCBPOBIGDAC()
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

	private IEDCOPPPLFJ IEHJGDFOIFB;

	private List<uint> JNFKHHJOLHK = new List<uint>();

	private COCAFHBMANJ DMLJOMMPIMF;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private AJKNCHEJGEA LAGPEOCBOIK;

	private int EOIDIEEBECM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button EBKJPOHGDOK;

	private Button MAMDEAANJID;

	private SuperGridScrollerController IGBLNABFKPG;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private Image MFKJAPBBBAB;

	private Text ICEKGLMILEA;

	private Text PALFNLIKGEH;

	private Text DCMBJCNLOPN;

	private Image EPKOJGCOCJN;

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		COCAFHBMANJ iMBDBDFDNLH = new COCAFHBMANJ(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public LBBNPIFIJHJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as IEDCOPPPLFJ;
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE)
	{
		GCBPOBIGDAC CS_0024_003C_003E8__locals15 = new GCBPOBIGDAC();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.index = JFDBEBMJNEE;
		List<LoopGridViewItem> list = IGBLNABFKPG.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			(list.get_Item(i).DMLAAAJAFLL as COCAFHBMANJ).GHFBIPNAGJM(FMDHHEJLPML: true);
		}
		CS_0024_003C_003E8__locals15.item = IGBLNABFKPG.LKJODPPBHEN(CS_0024_003C_003E8__locals15.index);
		if (CS_0024_003C_003E8__locals15.item == null)
		{
			LAGPEOCBOIK?.OFCHJEBIIKP();
			LAGPEOCBOIK = null;
			LAGPEOCBOIK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object obj) =>
			{
				CS_0024_003C_003E8__locals15.item = CS_0024_003C_003E8__locals15._003C_003E4__this.IGBLNABFKPG.LKJODPPBHEN(CS_0024_003C_003E8__locals15.index);
				if (CS_0024_003C_003E8__locals15.item != null)
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.DMLJOMMPIMF = CS_0024_003C_003E8__locals15.item.DMLAAAJAFLL as COCAFHBMANJ;
					CS_0024_003C_003E8__locals15._003C_003E4__this.DMLJOMMPIMF.GHFBIPNAGJM(FMDHHEJLPML: false);
				}
			});
		}
		else
		{
			DMLJOMMPIMF = IGBLNABFKPG.LKJODPPBHEN(CS_0024_003C_003E8__locals15.index).DMLAAAJAFLL as COCAFHBMANJ;
			DMLJOMMPIMF.GHFBIPNAGJM(FMDHHEJLPML: false);
		}
		EOIDIEEBECM = CS_0024_003C_003E8__locals15.index;
		IKFNAJOIBDO(JNFKHHJOLHK.get_Item(CS_0024_003C_003E8__locals15.index));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		MAMDEAANJID = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_GrpClose");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		ICEKGLMILEA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextQuantity");
		PALFNLIKGEH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextGet");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		EPKOJGCOCJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon2");
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IKFNAJOIBDO(uint OEFOFOENJAE)
	{
		FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(OEFOFOENJAE);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
		EPKOJGCOCJN.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		POLLHGLNHMB.text = dataById.LOLMNEAPMIO.EFBNCCHMFCE;
		MFKJAPBBBAB.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById.MFMILBNKCPM);
		if (Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA.TryGetValue(OEFOFOENJAE, out var value))
		{
			ICEKGLMILEA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399281), value.DLNMMODBIIJ);
			string text = DateTimeOffset.FromUnixTimeSeconds(value.BFAHKDOHBHA).DateTime.ToString("yyyy.MM.dd");
			KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(value.EEKPIJAHOFK);
			string text2 = value.MOLMKCBPIAH;
			if (kFJCEKBMONE != null)
			{
				FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(kFJCEKBMONE.JBGLLFEKJMH);
				if (fAKAOGGEFPN != null)
				{
					text2 = fAKAOGGEFPN.MOLMKCBPIAH;
				}
			}
			PALFNLIKGEH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399282), text2 + " " + text);
		}
		DCMBJCNLOPN.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
	}

	protected override void HEIOIBOCHLK()
	{
		OCPPJIALKAO CS_0024_003C_003E8__locals10 = new OCPPJIALKAO();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		base.HEIOIBOCHLK();
		JNFKHHJOLHK = Singleton<DJPFBGFCPHG>.Instance.NPGHOFPJJEH(Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA);
		IGBLNABFKPG.NDHGHLJMJKB = JNFKHHJOLHK.Count;
		IGBLNABFKPG.OOBMAFNFHCM();
		CS_0024_003C_003E8__locals10.index = JNFKHHJOLHK.IndexOf(IEHJGDFOIFB.MMABGJHKGAM);
		if (CS_0024_003C_003E8__locals10.index < 0)
		{
			CS_0024_003C_003E8__locals10.index = 0;
		}
		IGBLNABFKPG.CHMBEHKCGJE(CS_0024_003C_003E8__locals10.index, IBNEEGGFFAD: true, () =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.DAJCDMAMFBD?.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals10._003C_003E4__this.DAJCDMAMFBD = null;
			CS_0024_003C_003E8__locals10._003C_003E4__this.DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object obj) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals10.index);
			});
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MAMDEAANJID).onClick = ELNDJNFKFON;
		IGBLNABFKPG.FNDPOPNPFMI = GKLOCCJHCMN;
		IGBLNABFKPG.PLPAJEHLGFB = LONFKADMIAH;
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		COCAFHBMANJ cOCAFHBMANJ = BPNAMLNEDMJ.DMLAAAJAFLL as COCAFHBMANJ;
		cOCAFHBMANJ.PBGMGGFDEEJ(JNFKHHJOLHK.get_Item(JFDBEBMJNEE));
		if (Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA.TryGetValue(JNFKHHJOLHK.get_Item(JFDBEBMJNEE), out var value))
		{
			cOCAFHBMANJ.CBHNBBGNINH(value.DLNMMODBIIJ);
			cOCAFHBMANJ.GGHHALOKJPF(IDJOLHPECMD: false);
			cOCAFHBMANJ.GHFBIPNAGJM(EOIDIEEBECM != JFDBEBMJNEE);
		}
		cOCAFHBMANJ.BBHKCMPPLOE(JFDBEBMJNEE, CFHIPHDPNFF);
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DAJCDMAMFBD?.OFCHJEBIIKP();
		DAJCDMAMFBD = null;
		LAGPEOCBOIK?.OFCHJEBIIKP();
		LAGPEOCBOIK = null;
	}
}
