using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPBADHCHLPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class NPFDDOGKDLF
	{
		public Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> CDGBJPIFIIN;

		public uint OMLLHNECHED;

		public NPFDDOGKDLF(uint LCOENBNFJBE, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
		{
			CDGBJPIFIIN = MLMFBAEMDBM;
			OMLLHNECHED = LCOENBNFJBE;
		}
	}

	private class PAANDJLJHNH : global::IEHFMHJIOKH<BCNIJGGMIND>
	{
		private Text MDPHBEDHNFI;

		private Text JLANDIPLNBF;

		private GFButton FFMKONOGMHJ;

		private GFButton EKLHLCICAGO;

		private ClickResponseComponent GBPKENDEIEE;

		[CompilerGenerated]
		private bool KAEPMBNIEPC__BackingField;

		private Action<PAANDJLJHNH> JJKNCOLEFOO;

		private Action<PAANDJLJHNH> OHGNMLCHPAA;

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

		public override void OOBMAFNFHCM()
		{
			MDPHBEDHNFI.text = JPCDKDEOKMG.GOLAOIABNFD;
			JLANDIPLNBF.text = JPCDKDEOKMG.OMIBMHHMEMM;
		}

		public PAANDJLJHNH(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			JLANDIPLNBF = componentInChildren.GMBACJEEACH<Text>("mText_Info");
			FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
			EKLHLCICAGO = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Confirm");
			GBPKENDEIEE = componentInChildren.GMBACJEEACH<ClickResponseComponent>("mCast");
			FFMKONOGMHJ.onClick.AddListener(NJFFIAJHBEP);
			EKLHLCICAGO.onClick.AddListener(LCIGKMELKOO);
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
			GBPKENDEIEE.enabled = !LNHBGBEAHIP;
			EKLHLCICAGO.KJKHOEOBEPE(LNHBGBEAHIP);
		}

		public void KFEHMMKEJLO(Action<PAANDJLJHNH> JJKNCOLEFOO)
		{
			this.JJKNCOLEFOO = JJKNCOLEFOO;
		}

		public void PJECOGDDGCB(Action<PAANDJLJHNH> JJKNCOLEFOO)
		{
			OHGNMLCHPAA = JJKNCOLEFOO;
		}
	}

	private Text DCLHIBHKHKB;

	private Text DCMBJCNLOPN;

	private List<ScrollListChild> NJJMMCPMBBA = new List<ScrollListChild>();

	private SuperGridScrollerController CMKMNMPAKDE;

	private readonly List<BCNIJGGMIND> BBDDJFOGABC = new List<BCNIJGGMIND>();

	private List<PAANDJLJHNH> JJKGGMOBHDA = new List<PAANDJLJHNH>();

	private NPFDDOGKDLF ADDKIFNONCJ;

	protected override void FALCDMCOLAO()
	{
		if (CMKMNMPAKDE != null)
		{
			CMKMNMPAKDE.FNDPOPNPFMI = null;
			CMKMNMPAKDE.PLPAJEHLGFB = null;
		}
		base.FALCDMCOLAO();
	}

	protected override void CGECMKLPJAO()
	{
		uint num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.BCCALDNDAPM(ADDKIFNONCJ.OMLLHNECHED);
		EIFMIBHHINA dataById = LKPKEOCIFAI.MKJNJEOBGMJ.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		DCLHIBHKHKB.text = dataById.PMMJGAJAOOM.EFBNCCHMFCE;
		DCMBJCNLOPN.text = dataById.OLDKIIDFMDC.EFBNCCHMFCE;
		foreach (PAANDJLJHNH jJKGGMOBHDum in JJKGGMOBHDA)
		{
			jJKGGMOBHDum.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		ADDKIFNONCJ = (NPFDDOGKDLF)MMCIMBBDCPD.CEGOMBCLFEM;
		ADDKIFNONCJ.CDGBJPIFIIN?.Invoke(this);
		List<BCNIJGGMIND> collection = IAGMCJFLOIF.CJMOGIBGNNC(PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.BCCALDNDAPM(ADDKIFNONCJ.OMLLHNECHED));
		BBDDJFOGABC.Clear();
		BBDDJFOGABC.AddRange(collection);
		JJKGGMOBHDA.Clear();
		int num = 0;
		foreach (ScrollListChild item in NJJMMCPMBBA)
		{
			if (num < BBDDJFOGABC.Count)
			{
				NLLDIBEHBKP(BBDDJFOGABC.get_Item(num), item);
			}
			num++;
		}
		base.FAGHHFMMNLH();
	}

	private void MNCLCOKFBCM(PAANDJLJHNH BGDMHDOPGFC)
	{
		FPJNGMHIONI bBMNEBPFMPL = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		PBHNNFLPLEH.EMKKHHABPON(ADDKIFNONCJ.OMLLHNECHED, BGDMHDOPGFC.MDOEPDEILIN.JGHOMMNALCB, 0u, (int netRes) =>
		{
			if (netRes == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueOptionNodesDialog);
			}
		}, bBMNEBPFMPL);
	}

	public JPBADHCHLPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private void NLLDIBEHBKP(BCNIJGGMIND DMLAAAJAFLL, ScrollListChild FPHDKBLFAPJ)
	{
		PAANDJLJHNH pAANDJLJHNH = new PAANDJLJHNH(FPHDKBLFAPJ.JBJILGPFMHJ() as RectTransform);
		pAANDJLJHNH.KFEHMMKEJLO(DEFKLGJPPFB);
		pAANDJLJHNH.PJECOGDDGCB(MNCLCOKFBCM);
		pAANDJLJHNH.PKBKGFGNFBL(DMLAAAJAFLL);
		pAANDJLJHNH.OOBMAFNFHCM();
		JJKGGMOBHDA.Add(pAANDJLJHNH);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		DCMBJCNLOPN = componentInChildren.GMBACJEEACH<Text>("mText_Desc");
		NJJMMCPMBBA.Add(componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option1"));
		NJJMMCPMBBA.Add(componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option2"));
		NJJMMCPMBBA.Add(componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option3"));
	}

	private void DEFKLGJPPFB(PAANDJLJHNH BGDMHDOPGFC)
	{
		foreach (PAANDJLJHNH jJKGGMOBHDum in JJKGGMOBHDA)
		{
			jJKGGMOBHDum.NKKEJDKGIKJ(BGDMHDOPGFC == jJKGGMOBHDum);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}
}
