using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPKKFNOCILM : AAKMOBMEIBK
{
	public class LHMHGMAOAMI
	{
		public uint EGMMPPMFOHG;

		public uint OMLLHNECHED;

		public LHMHGMAOAMI()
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

	private class PNEOLMFJGEM : global::IEHFMHJIOKH<BCNIJGGMIND>
	{
		private Text MDPHBEDHNFI;

		private Text JLANDIPLNBF;

		private Text ACLHCGKPDJD;

		private GFButton FFMKONOGMHJ;

		private GFButton EKLHLCICAGO;

		private Animator EOBHELMIIEL;

		private Transform BOEJPKGECMD;

		private Transform MNBKLIMKJNE;

		[CompilerGenerated]
		private bool KAEPMBNIEPC__BackingField;

		private Action<PNEOLMFJGEM> JJKNCOLEFOO;

		private Action<PNEOLMFJGEM> OHGNMLCHPAA;

		public bool LNHBGBEAHIP
		{
			[CompilerGenerated]
			get
			{
				return KAEPMBNIEPC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KAEPMBNIEPC__BackingField = value;
			}
		}

		private void NJFFIAJHBEP()
		{
			JJKNCOLEFOO?.Invoke(this);
		}

		public PNEOLMFJGEM(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			JLANDIPLNBF = componentInChildren.GMBACJEEACH<Text>("mText_Info");
			FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
			EKLHLCICAGO = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Confirm");
			EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
			BOEJPKGECMD = componentInChildren.GMBACJEEACH<Transform>("mTrans_Cast");
			ACLHCGKPDJD = componentInChildren.GMBACJEEACH<Text>("mText_OptionDes");
			MNBKLIMKJNE = componentInChildren.GMBACJEEACH<Transform>("mTrans_OptionDes");
			FFMKONOGMHJ.ABKMCKCGHPF(NJFFIAJHBEP);
			EKLHLCICAGO.ABKMCKCGHPF(LCIGKMELKOO);
		}

		public void KFEHMMKEJLO(Action<PNEOLMFJGEM> JJKNCOLEFOO)
		{
			this.JJKNCOLEFOO = JJKNCOLEFOO;
		}

		public override void OOBMAFNFHCM()
		{
			MDPHBEDHNFI.text = JPCDKDEOKMG.GOLAOIABNFD;
			JLANDIPLNBF.text = JPCDKDEOKMG.OMIBMHHMEMM;
			ACLHCGKPDJD.text = JPCDKDEOKMG.EGBNGBAEEGH;
			MNBKLIMKJNE.KJKHOEOBEPE(!string.IsNullOrEmpty(JPCDKDEOKMG.EGBNGBAEEGH));
		}

		public void NEKENOLFAJM(bool OLNJLCGMCGL)
		{
			FFMKONOGMHJ.enabled = false;
			EOBHELMIIEL.SetBool("Lock", OLNJLCGMCGL);
		}

		private void LCIGKMELKOO()
		{
			OHGNMLCHPAA?.Invoke(this);
		}

		public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
		{
			LNHBGBEAHIP = BBIDFCCAKMM;
			FFMKONOGMHJ.enabled = !LNHBGBEAHIP;
			FFMKONOGMHJ.interactable = !LNHBGBEAHIP;
			EKLHLCICAGO.KJKHOEOBEPE(LNHBGBEAHIP);
			BOEJPKGECMD.KJKHOEOBEPE(!BBIDFCCAKMM);
		}

		public void PJECOGDDGCB(Action<PNEOLMFJGEM> JJKNCOLEFOO)
		{
			OHGNMLCHPAA = JJKNCOLEFOO;
		}
	}

	[CompilerGenerated]
	private sealed class NGDMHJNGOMN
	{
		public MPKKFNOCILM _003C_003E4__this;

		public PNEOLMFJGEM uiOptionView;

		public NGDMHJNGOMN()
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

		internal void AINHHCNNHKJ(int o)
		{
			_003C_003E4__this.GDEMIDCANNF = false;
			_003C_003E4__this.EDEHICJEFPD.KHAGAAMPGLA(IOGMOAGOGMP.Talk, JLDANEKNAAH: true, new MFOGIEIFGFG.IJGJGHBLIDD
			{
				JKIMNMBNFFJ = uiOptionView.MDOEPDEILIN.GMEBEJJFBAI
			});
			_003C_003E4__this.EDEHICJEFPD.KHAGAAMPGLA(IOGMOAGOGMP.Event, JLDANEKNAAH: false);
		}
	}

	private Text DCLHIBHKHKB;

	private Text DCMBJCNLOPN;

	private GFButton GDAFPBPJKPG;

	private Image GBPKIOJKBPO;

	private List<ScrollListChild> NJJMMCPMBBA = new List<ScrollListChild>();

	private SuperGridScrollerController CMKMNMPAKDE;

	private readonly List<BCNIJGGMIND> BBDDJFOGABC = new List<BCNIJGGMIND>();

	private List<PNEOLMFJGEM> JJKGGMOBHDA = new List<PNEOLMFJGEM>();

	private KEPPEMGMLGD MIBPEAMAHKI;

	private uint NNOFDHGAFAH;

	private KFJIBJKLGMP EDEHICJEFPD;

	private PNEOLMFJGEM IHDIHLMOOOH;

	private bool GDEMIDCANNF;

	private void DEFKLGJPPFB(PNEOLMFJGEM BGDMHDOPGFC)
	{
		if (!EOMEPEJIIGG(BGDMHDOPGFC.MDOEPDEILIN.GMEBEJJFBAI))
		{
			PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(BGDMHDOPGFC.MDOEPDEILIN.GMEBEJJFBAI);
			ANBOEHADODB dataById2 = LKPKEOCIFAI.KIIFNJAKODL.GetDataById(dataById.FKJOIOICOPO);
			if (dataById2 != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(dataById2.CBJDALBBPGD.EFBNCCHMFCE);
			}
		}
		else
		{
			IHDIHLMOOOH?.NKKEJDKGIKJ(BBIDFCCAKMM: false);
			IHDIHLMOOOH = BGDMHDOPGFC;
			BGDMHDOPGFC.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		}
	}

	private void NLLDIBEHBKP(BCNIJGGMIND DMLAAAJAFLL, ScrollListChild FPHDKBLFAPJ)
	{
		FPHDKBLFAPJ.PNIJEOPHBEE();
		PNEOLMFJGEM pNEOLMFJGEM = new PNEOLMFJGEM(FPHDKBLFAPJ.JBJILGPFMHJ() as RectTransform);
		pNEOLMFJGEM.KFEHMMKEJLO(DEFKLGJPPFB);
		pNEOLMFJGEM.PJECOGDDGCB(MNCLCOKFBCM);
		pNEOLMFJGEM.PKBKGFGNFBL(DMLAAAJAFLL);
		bool flag = EOMEPEJIIGG(DMLAAAJAFLL.GMEBEJJFBAI);
		pNEOLMFJGEM.NEKENOLFAJM(!flag);
		pNEOLMFJGEM.OOBMAFNFHCM();
		JJKGGMOBHDA.Add(pNEOLMFJGEM);
	}

	private void OPEPFDKAEHM()
	{
		EDEHICJEFPD.KHAGAAMPGLA(IOGMOAGOGMP.Talk, JLDANEKNAAH: true);
		EDEHICJEFPD.KHAGAAMPGLA(IOGMOAGOGMP.Event, JLDANEKNAAH: false);
	}

	public override void OHIGNNNJNEK(object BLBAOLKJKLI = null)
	{
		if (!(BLBAOLKJKLI is LHMHGMAOAMI lHMHGMAOAMI))
		{
			return;
		}
		MIBPEAMAHKI = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(lHMHGMAOAMI.EGMMPPMFOHG);
		GBPKIOJKBPO.NOKAKOLECDM(MCMDOCNFDEG.KHNJOJNCBIG(lHMHGMAOAMI.EGMMPPMFOHG));
		NNOFDHGAFAH = lHMHGMAOAMI.OMLLHNECHED;
		base.OHIGNNNJNEK(BLBAOLKJKLI);
		if (MIBPEAMAHKI == null)
		{
			return;
		}
		BBDDJFOGABC.Clear();
		for (int i = 0; i < MIBPEAMAHKI.EGDBNFCGDDA.Count; i++)
		{
			uint num = MIBPEAMAHKI.EGDBNFCGDDA[i];
			PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(num);
			BBDDJFOGABC.Add(new BCNIJGGMIND
			{
				GOLAOIABNFD = MCMDOCNFDEG.FJBCIEPNGJF(dataById),
				OMIBMHHMEMM = MCMDOCNFDEG.OHPFKNONIJL(dataById),
				JGHOMMNALCB = (uint)(i + 1),
				GMEBEJJFBAI = dataById.MCJABGGPMHB,
				EGBNGBAEEGH = dataById.MIOOBIPPLLO.EFBNCCHMFCE
			});
		}
		FFMDFENHDME();
		LKGPHDMOALO dataById2 = LKPKEOCIFAI.PJAKMEMIPBK.GetDataById(MIBPEAMAHKI.PAPJDGEPNMB);
		DCLHIBHKHKB.text = MIBPEAMAHKI.FGEANDDHBBM.EFBNCCHMFCE;
		DCMBJCNLOPN.text = dataById2.HFPBKKEMBMI.EFBNCCHMFCE;
		foreach (PNEOLMFJGEM jJKGGMOBHDum in JJKGGMOBHDA)
		{
			jJKGGMOBHDum.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		}
	}

	protected override void MHEEICBDOEE()
	{
		if (CMKMNMPAKDE != null)
		{
			CMKMNMPAKDE.FNDPOPNPFMI = null;
			CMKMNMPAKDE.PLPAJEHLGFB = null;
		}
	}

	private void MNCLCOKFBCM(PNEOLMFJGEM BGDMHDOPGFC)
	{
		NGDMHJNGOMN CS_0024_003C_003E8__locals8 = new NGDMHJNGOMN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.uiOptionView = BGDMHDOPGFC;
		if (!GDEMIDCANNF)
		{
			GDEMIDCANNF = true;
			if (MCMDOCNFDEG.GPKJOKBGFPJ(CS_0024_003C_003E8__locals8.uiOptionView.MDOEPDEILIN.GMEBEJJFBAI))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(382164));
			}
			OKPECGKGFLA.CPOEDLJEGAH(NNOFDHGAFAH, CS_0024_003C_003E8__locals8.uiOptionView.MDOEPDEILIN.GMEBEJJFBAI, (int o) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.GDEMIDCANNF = false;
				CS_0024_003C_003E8__locals8._003C_003E4__this.EDEHICJEFPD.KHAGAAMPGLA(IOGMOAGOGMP.Talk, JLDANEKNAAH: true, new MFOGIEIFGFG.IJGJGHBLIDD
				{
					JKIMNMBNFFJ = CS_0024_003C_003E8__locals8.uiOptionView.MDOEPDEILIN.GMEBEJJFBAI
				});
				CS_0024_003C_003E8__locals8._003C_003E4__this.EDEHICJEFPD.KHAGAAMPGLA(IOGMOAGOGMP.Event, JLDANEKNAAH: false);
			});
		}
	}

	private void FFMDFENHDME()
	{
		JJKGGMOBHDA.Clear();
		int num = 0;
		foreach (ScrollListChild item in NJJMMCPMBBA)
		{
			if (num <= BBDDJFOGABC.Count)
			{
				NLLDIBEHBKP(BBDDJFOGABC.get_Item(num), item);
			}
			num++;
		}
	}

	public MPKKFNOCILM(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		EDEHICJEFPD = ICGOGCPECCD;
	}

	private bool EOMEPEJIIGG(uint ABPJPIICEOF)
	{
		return IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.EOMEPEJIIGG(ABPJPIICEOF);
	}

	protected override void INBCAKGPCNG()
	{
		ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		LuaBindingNew componentInChildren = component.JBJILGPFMHJ().GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		DCMBJCNLOPN = componentInChildren.GMBACJEEACH<Text>("mText_Desc");
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Close");
		GBPKIOJKBPO = componentInChildren.GMBACJEEACH<Image>("mImg_Bg");
		NJJMMCPMBBA.Add(componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option1"));
		NJJMMCPMBBA.Add(componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option2"));
		NJJMMCPMBBA.Add(componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option3"));
		GDAFPBPJKPG.ABKMCKCGHPF(OPEPFDKAEHM);
	}
}
