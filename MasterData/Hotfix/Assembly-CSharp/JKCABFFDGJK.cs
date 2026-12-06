using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKCABFFDGJK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FKEHFCFGFNK
	{
		public uint KDABBICNPDJ;

		public uint NAJIIMOICOE;

		public FKEHFCFGFNK(uint DNFIFPEJNHB, uint HNGJKJBCFFE)
		{
			KDABBICNPDJ = DNFIFPEJNHB;
			NAJIIMOICOE = HNGJKJBCFFE;
		}
	}

	[CompilerGenerated]
	private sealed class JBILNODCJCE
	{
		public ECBFEHIABAI curMissionData;

		public JKCABFFDGJK _003C_003E4__this;

		public JBILNODCJCE()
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

		internal bool LOLAHEANDMD(LCEEHEILKCH i)
		{
			return i.KCIPJFKDOHH == curMissionData.BELBBODPENA;
		}
	}

	[CompilerGenerated]
	private sealed class IDKMBKKDCKE
	{
		public int rankType;

		public JBILNODCJCE CS_0024_003C_003E8__locals1;

		internal void KOHEGLBKOPG()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.MNKPKLOHMFI(rankType);
		}

		public IDKMBKKDCKE()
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

	[CompilerGenerated]
	private sealed class KDBCMMBEFIA
	{
		public uint time;

		public KDBCMMBEFIA()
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

		internal bool BACACBNOJHN(LCEEHEILKCH data)
		{
			return time >= data.PBCLAAODMFO;
		}
	}

	private uint KDABBICNPDJ;

	private uint NAJIIMOICOE;

	private List<HFKKPGABIDC> KMMFAPHPICP = new List<HFKKPGABIDC>();

	private HFKKPGABIDC NKBCKFJKFLG;

	private List<DEPHOBFOHLE> JHJNOMGIKLC;

	private int JBMEBNKDADL;

	private OLDEEANKNNL KAPPPNFJGGM;

	private IOrderedEnumerable<LCEEHEILKCH> CLKKKINCMJF;

	private List<MaskableGraphic> PIKHCINCEBC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NLJCMMAKFEF;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform ABDALNLHEPI;

	private Text PCGBIFIJDPB;

	private RectTransform EOLIMCPDDGH;

	private ScrollListChild PKEPNPFENMG;

	private RectTransform OOMFNDCEKIO;

	private Image HOGCFPHKAKH;

	private Image NALGFEGIOJM;

	private RectTransform GOFNDIFHDHM;

	private RectTransform OGLEMLINAKL;

	private RectTransform ILEDIKNELEM;

	private Image NEPLAJLHOIK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLJCMMAKFEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankingBg");
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		PCGBIFIJDPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextEmpty");
		EOLIMCPDDGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MyEmpty");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		HOGCFPHKAKH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Shadow");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		GOFNDIFHDHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLineLeft");
		OGLEMLINAKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRating");
		ILEDIKNELEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRanking");
		NEPLAJLHOIK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgMask");
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void MNKPKLOHMFI(int JFDBEBMJNEE)
	{
		if (NKBCKFJKFLG != null)
		{
			NKBCKFJKFLG.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		NKBCKFJKFLG = KMMFAPHPICP.get_Item(JFDBEBMJNEE);
		NKBCKFJKFLG.NKKEJDKGIKJ(GFDABLKFBKG: true);
		JBMEBNKDADL = JFDBEBMJNEE;
		if (JFDBEBMJNEE == 1 && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			ILEDIKNELEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMKMNMPAKDE.NDHGHLJMJKB = 0;
			PCGBIFIJDPB.text = HOMJKCMHFCE.OEFJKLGKDEC(410511);
		}
		else
		{
			ILEDIKNELEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			Singleton<JEJFJPOIEMN>.Instance.OAAFNHIJOHH(KDABBICNPDJ, JBMEBNKDADL);
		}
	}

	private void EJKCAFNNNMK(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < JHJNOMGIKLC.Count && OIAPNLFMIFI.DMLAAAJAFLL is DHNGENCJKEL dHNGENCJKEL)
		{
			DEPHOBFOHLE mFOIFFNKLPH = JHJNOMGIKLC.get_Item(JFDBEBMJNEE);
			dHNGENCJKEL.PKBKGFGNFBL(this, JBMEBNKDADL, mFOIFFNKLPH, JFDBEBMJNEE + 1);
		}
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void JBOBHGHLGLE(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new DHNGENCJKEL(OIAPNLFMIFI.HEBBAPGFALO);
	}

	public LCEEHEILKCH AEFKNBEOIDJ(uint LMPKNNDBFFF)
	{
		KDBCMMBEFIA CS_0024_003C_003E8__locals2 = new KDBCMMBEFIA();
		CS_0024_003C_003E8__locals2.time = LMPKNNDBFFF;
		return CLKKKINCMJF.LastOrDefault((LCEEHEILKCH data) => CS_0024_003C_003E8__locals2.time >= data.PBCLAAODMFO);
	}

	protected override void FAGHHFMMNLH()
	{
		JBILNODCJCE CS_0024_003C_003E8__locals7 = new JBILNODCJCE();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is FKEHFCFGFNK fKEHFCFGFNK))
		{
			return;
		}
		KDABBICNPDJ = fKEHFCFGFNK.KDABBICNPDJ;
		NAJIIMOICOE = fKEHFCFGFNK.NAJIIMOICOE;
		MLMKNPCIAIB(POIPEEKKLBO.OnRefreshTpsShootRank, PNIAFMLNFNP);
		PIKHCINCEBC = GOFNDIFHDHM.GetComponentsInChildren<MaskableGraphic>().ToList();
		PIKHCINCEBC.Add(NEPLAJLHOIK);
		CS_0024_003C_003E8__locals7.curMissionData = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(NAJIIMOICOE);
		CLKKKINCMJF = from i in LKPKEOCIFAI.NFAOEKGKGCA.GetList()
			where i.KCIPJFKDOHH == CS_0024_003C_003E8__locals7.curMissionData.BELBBODPENA
			orderby i.PBCLAAODMFO
			select i;
		for (int num = 0; num < 2; num++)
		{
			IDKMBKKDCKE CS_0024_003C_003E8__locals9 = new IDKMBKKDCKE();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals7;
			HFKKPGABIDC hFKKPGABIDC = new HFKKPGABIDC(FAALMOIFKAC.JBJILGPFMHJ());
			CS_0024_003C_003E8__locals9.rankType = num;
			hFKKPGABIDC.GGLDDBIDDID(num, () =>
			{
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.MNKPKLOHMFI(CS_0024_003C_003E8__locals9.rankType);
			});
			KMMFAPHPICP.Add(hFKKPGABIDC);
		}
		if (KMMFAPHPICP.Count > 0)
		{
			KMMFAPHPICP.get_Item(0).KMFLKEDKBHN();
		}
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(JBOBHGHLGLE));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(EJKCAFNNNMK));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IEAKLHOONGL()
	{
		JHJNOMGIKLC = Singleton<JEJFJPOIEMN>.Instance.HKFMGHEMMND(JBMEBNKDADL);
		if (JHJNOMGIKLC == null || JHJNOMGIKLC.Count == 0)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			CMKMNMPAKDE.NDHGHLJMJKB = 0;
			PCGBIFIJDPB.text = HOMJKCMHFCE.OEFJKLGKDEC(410509);
		}
		else
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMKMNMPAKDE.NDHGHLJMJKB = JHJNOMGIKLC.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	public JKCABFFDGJK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PNIAFMLNFNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NKBDCNOMNKC();
		IEAKLHOONGL();
	}

	private void NKBDCNOMNKC()
	{
		int num = Singleton<JEJFJPOIEMN>.Instance.FLMKGJKCFIM(JBMEBNKDADL);
		if (num >= 0)
		{
			GNKBGIIPLIC.text = (num + 1).ToString("D2");
			NLJCMMAKFEF.text = (num + 1).ToString("D2");
			EOLIMCPDDGH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			GNKBGIIPLIC.text = "";
			NLJCMMAKFEF.text = "";
			EOLIMCPDDGH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		int lLHOLOLDGHL = num + 1;
		JEDOLDGHLKB(PIKHCINCEBC, lLHOLOLDGHL);
		if (KAPPPNFJGGM == null)
		{
			KAPPPNFJGGM = new OLDEEANKNNL(PKEPNPFENMG.GHHMGPGKEBD());
		}
		KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: false);
		KAPPPNFJGGM.PKBKGFGNFBL(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
		DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		DEPHOBFOHLE dEPHOBFOHLE = Singleton<JEJFJPOIEMN>.Instance.JJDPKHDIBEP(JBMEBNKDADL);
		if (dEPHOBFOHLE != null)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(dEPHOBFOHLE.OOPCDMFNNIE);
			string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			AEAEMNGPIFA.text = text;
			LCEEHEILKCH lCEEHEILKCH = AEFKNBEOIDJ(dEPHOBFOHLE.OOPCDMFNNIE);
			if (lCEEHEILKCH != null)
			{
				OGLEMLINAKL.KJKHOEOBEPE(JLDANEKNAAH: true);
				LAAOOEIGHKJ.EGLKJCPBMCJ(NALGFEGIOJM, HOGCFPHKAKH, lCEEHEILKCH.LLHOLOLDGHL);
			}
			else
			{
				OGLEMLINAKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			AEAEMNGPIFA.text = "00:00";
			OGLEMLINAKL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void JEDOLDGHLKB(List<MaskableGraphic> PIKHCINCEBC, int LLHOLOLDGHL)
	{
		Color color = LLHOLOLDGHL switch
		{
			1 => "e13a3a".AHNBGHIEPGF(), 
			2 => "e19c3a".AHNBGHIEPGF(), 
			3 => "3a89e1".AHNBGHIEPGF(), 
			_ => "31383a".AHNBGHIEPGF(), 
		};
		foreach (MaskableGraphic item in PIKHCINCEBC)
		{
			item.color = new Color(color.r, color.g, color.b, item.color.a);
		}
	}
}
