using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NHBFPJODFKN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class CLDPFEOFAPE
	{
		[CompilerGenerated]
		private uint MLJJMNGIDJM__BackingField;

		public uint NEHAAJCANMG
		{
			[CompilerGenerated]
			get
			{
				return MLJJMNGIDJM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MLJJMNGIDJM__BackingField = value;
			}
		}

		public CLDPFEOFAPE(uint ACOMAGONNML)
		{
			NEHAAJCANMG = ACOMAGONNML;
		}
	}

	public class JCHDGAIDFJP : NMLFELCLBME
	{
		private Text DCLHIBHKHKB;

		private RectTransform NGAHDLCHJLE;

		private RectTransform MKLLFHOCHEB;

		private RectTransform HDNOCBKKKCH;

		private bool ODONCIPLDJA;

		[CompilerGenerated]
		private JGOOBIJNDNJ IGFACIHNPMN__BackingField;

		public JGOOBIJNDNJ MDOEPDEILIN
		{
			[CompilerGenerated]
			get
			{
				return IGFACIHNPMN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IGFACIHNPMN__BackingField = value;
			}
		}

		public bool FNLGCMJABCJ => PBHNNFLPLEH.GMBACJEEACH().DENLNAFEICO(MDOEPDEILIN?.PLDOCPIKIBF ?? 0);

		public override void OOBMAFNFHCM()
		{
			if (MDOEPDEILIN != null)
			{
				DCLHIBHKHKB.text = MDOEPDEILIN.OKNBDCMAOKF.EFBNCCHMFCE;
				NGAHDLCHJLE?.gameObject.KLCJCELOAKB(!FNLGCMJABCJ);
				ODONCIPLDJA = PBHNNFLPLEH.GMBACJEEACH().CCLDKKGEMGJ(MDOEPDEILIN.PLDOCPIKIBF);
				HDNOCBKKKCH?.gameObject.SetActive(ODONCIPLDJA);
			}
		}

		public void PKBKGFGNFBL(JGOOBIJNDNJ DMLAAAJAFLL)
		{
			MDOEPDEILIN = DMLAAAJAFLL;
			if (JGHOMMNALCB == 0)
			{
				MKLLFHOCHEB.gameObject.SetActive(value: false);
			}
		}

		protected override void IBFLLHDMMKE()
		{
		}

		public JCHDGAIDFJP(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			NGAHDLCHJLE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Locked");
			MKLLFHOCHEB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Line");
			HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		}

		protected override void FGHJMIMGFCH(bool GFDABLKFBKG)
		{
			if (ODONCIPLDJA)
			{
				ODONCIPLDJA = false;
				HDNOCBKKKCH?.gameObject.SetActive(ODONCIPLDJA);
				PBHNNFLPLEH.GMBACJEEACH().HIOGNKEMIEC(MDOEPDEILIN.PLDOCPIKIBF);
			}
		}
	}

	private Text MDPHBEDHNFI;

	private Text HKBFFCPCLEB;

	private Text OAPOIJFHLBH;

	private Text KBBJCPBGDJG;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Button LKCDBAIEFKO;

	private Text GFICEGJNMAA;

	private RectTransform FOOKMECADEC;

	private ScrollListChild PMNCIEIPNME;

	private IHBNPFJGMGN JPBMALEENOM;

	private BNECDMNDHBF MJPGHMECBDF;

	private int MEJDFMJAJDC()
	{
		uint num = PBHNNFLPLEH.GMBACJEEACH().NJMIDEOHLHO();
		for (int i = 0; i < MJPGHMECBDF.COAHHEFIFAA.Count; i++)
		{
			if (MJPGHMECBDF.COAHHEFIFAA.get_Item(i) is JCHDGAIDFJP jCHDGAIDFJP && jCHDGAIDFJP.MDOEPDEILIN.PLDOCPIKIBF == num)
			{
				return i;
			}
		}
		return 0;
	}

	private void OEJHMDJKJDP()
	{
		foreach (JGOOBIJNDNJ item in PBHNNFLPLEH.GMBACJEEACH().BFJFPDPKMMF())
		{
			if (item.KHBDCFOGJML != 1 || !PBHNNFLPLEH.GMBACJEEACH().DGEEDAJNEEC(item.PLDOCPIKIBF))
			{
				JCHDGAIDFJP jCHDGAIDFJP = new JCHDGAIDFJP(PMNCIEIPNME.AGKMMNILDEP());
				jCHDGAIDFJP.PKBKGFGNFBL(item);
				jCHDGAIDFJP.OOBMAFNFHCM();
				MJPGHMECBDF.EFODBKIKGHK(jCHDGAIDFJP);
			}
		}
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void LCIGKMELKOO(GameObject PJIBLJBPEAO)
	{
		if (!(MJPGHMECBDF.HNFHNEMOLBF is JCHDGAIDFJP jCHDGAIDFJP))
		{
			return;
		}
		PBHNNFLPLEH.PBLMNABPNML(jCHDGAIDFJP.MDOEPDEILIN.PLDOCPIKIBF, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
	}

	private void KGMHJCIFOMP()
	{
		MJPGHMECBDF.FGMLKOAKNFA();
	}

	public NHBFPJODFKN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void HMMELOLBFJC(int JLILOHMHILB, int MAAAEGGLGON)
	{
		JCHDGAIDFJP jCHDGAIDFJP = MJPGHMECBDF.CLFKLDPMKCE<JCHDGAIDFJP>(MAAAEGGLGON);
		if (jCHDGAIDFJP == null)
		{
			return;
		}
		if (!jCHDGAIDFJP.FNLGCMJABCJ)
		{
			MJPGHMECBDF.MLOGMAKDOEA(JLILOHMHILB);
			PDOCNHDPILG.LMNJKPJOPIG(381100);
			return;
		}
		JPBMALEENOM.OKNNKCNEFCA(jCHDGAIDFJP.JGHOMMNALCB != 0);
		if (MAAAEGGLGON < MJPGHMECBDF.PLOJGEPEHHL - 1 && MJPGHMECBDF.CLFKLDPMKCE<JCHDGAIDFJP>(MAAAEGGLGON + 1).FNLGCMJABCJ)
		{
			JPBMALEENOM.BPLDFJKIHIP(jCHDGAIDFJP.JGHOMMNALCB != MJPGHMECBDF.PLOJGEPEHHL - 1);
		}
		else
		{
			JPBMALEENOM.BPLDFJKIHIP(KGLHBNLBMMA: false);
		}
		MDPHBEDHNFI.text = jCHDGAIDFJP.MDOEPDEILIN.OKNBDCMAOKF.EFBNCCHMFCE;
		HKBFFCPCLEB.text = jCHDGAIDFJP.MDOEPDEILIN.HIFFMPDPOHD.EFBNCCHMFCE;
		KBBJCPBGDJG.text = $"+{jCHDGAIDFJP.MDOEPDEILIN.KKMMIFGPHDN}%";
		OAPOIJFHLBH.text = $"+{jCHDGAIDFJP.MDOEPDEILIN.KKMMIFGPHDN}%";
		bool flag = jCHDGAIDFJP.MDOEPDEILIN.PLDOCPIKIBF == PBHNNFLPLEH.GMBACJEEACH().NJMIDEOHLHO();
		string text = HOMJKCMHFCE.OEFJKLGKDEC(flag ? 381071 : 381070);
		GFICEGJNMAA.text = text;
		LKCDBAIEFKO.interactable = !flag;
	}

	private void AEFFCPOCIBL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void GKIFPBIANGC()
	{
		MJPGHMECBDF.AHPFMHFMMJD();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	[CompilerGenerated]
	private void PNBFONLGJPK(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = component.GMBACJEEACH<Text>("mText_Title");
		HKBFFCPCLEB = component.GMBACJEEACH<Text>("mText_Detail");
		OAPOIJFHLBH = component.GMBACJEEACH<Text>("mText_RightValue");
		KBBJCPBGDJG = component.GMBACJEEACH<Text>("mText_LeftValue");
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = component.GMBACJEEACH<Button>("mBtn_Close1");
		LKCDBAIEFKO = component.GMBACJEEACH<Button>("mBtn_Start");
		GFICEGJNMAA = LKCDBAIEFKO.GetComponent<UITemplate>().Texts[0];
		FOOKMECADEC = component.GMBACJEEACH<RectTransform>("mObj_ViewSwitch");
		PMNCIEIPNME = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopTab");
		JPBMALEENOM = new IHBNPFJGMGN(FOOKMECADEC);
		JPBMALEENOM.EDPDJGIADKN(KGMHJCIFOMP);
		JPBMALEENOM.GKBIDJLDNNP(GKIFPBIANGC);
		MJPGHMECBDF = new BNECDMNDHBF();
		MJPGHMECBDF.LFGFNNMLBCC(HMMELOLBFJC);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = AEFFCPOCIBL;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = LCIGKMELKOO;
		OEJHMDJKJDP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
		int jFDBEBMJNEE = MEJDFMJAJDC();
		MJPGHMECBDF.MLOGMAKDOEA(jFDBEBMJNEE);
	}
}
