using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHBCNOEABNB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ODJHIHKOCLP
	{
		[CompilerGenerated]
		private uint LAHMGMEMOIL__BackingField;

		[CompilerGenerated]
		private uint LKFOIGDCKFG__BackingField;

		[CompilerGenerated]
		private uint BLOKELDANLN__BackingField;

		public uint AFCKCGOPEPP
		{
			[CompilerGenerated]
			get
			{
				return LAHMGMEMOIL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LAHMGMEMOIL__BackingField = value;
			}
		}

		public uint IFBNAPHAPGF
		{
			[CompilerGenerated]
			get
			{
				return LKFOIGDCKFG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LKFOIGDCKFG__BackingField = value;
			}
		}

		public uint BAOANCPGBEK
		{
			[CompilerGenerated]
			get
			{
				return BLOKELDANLN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BLOKELDANLN__BackingField = value;
			}
		}

		public ODJHIHKOCLP(uint MDBGKGEPCJF, uint FLFGOJGALIK, uint OLKFALNNNGH = 0u)
		{
			AFCKCGOPEPP = MDBGKGEPCJF;
			BAOANCPGBEK = FLFGOJGALIK;
			IFBNAPHAPGF = OLKFALNNNGH;
		}
	}

	[CompilerGenerated]
	private sealed class PFGOKMKJLEP
	{
		public EBKDDIEBKNH buildInfoData;

		public uint num;

		public PFGOKMKJLEP()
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

		internal void NJLMJHEOFHF()
		{
			KNEHALIANMH.PGGIPMNNIKI(buildInfoData.BJHIGAPDGBP, num, KNEHALIANMH.INHCNKDPMLP.NeedValue);
		}
	}

	private ODJHIHKOCLP DMLAAAJAFLL;

	private bool GPHLPJOMMJK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private Button JJANDLPLIGB;

	private Text DBAAMKABCKA;

	private ScrollListChild JLACFCJMLCO;

	private RectTransform JKOHDPMFACP;

	private RectTransform OEPILFIMIKF;

	private Text PHHEGGMFMHM;

	private ScrollListChild GBCEBDOMDOI;

	private Image GBPKIOJKBPO;

	private RectTransform GNINJDJFAND;

	private Text MDJJJFOPKKN;

	private Text PPAFBAFJHKH;

	private ScrollListChild LLMFDLAMDPM;

	private ScrollListChild LFIEPECGMNA;

	private Animator IIELBLPBLKC;

	private Text KPPJMBJHOID;

	public LHBCNOEABNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JJANDLPLIGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Comfirm");
		DBAAMKABCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActiveTitle");
		JLACFCJMLCO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Active");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		OEPILFIMIKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Next");
		PHHEGGMFMHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextTitle");
		GBCEBDOMDOI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Next");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		GNINJDJFAND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Active");
		MDJJJFOPKKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuildName");
		PPAFBAFJHKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuildType");
		LLMFDLAMDPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSchildChildList_BuildReachPoint");
		LFIEPECGMNA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BuildNextPoint");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		KPPJMBJHOID = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextTitle");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AGAKLCLLJEN.IBMAIAPBOFM(JJANDLPLIGB, GPHNFJHIPEF);
		DMLAAAJAFLL = (ODJHIHKOCLP)MMCIMBBDCPD.CEGOMBCLFEM;
		if (DMLAAAJAFLL.BAOANCPGBEK != 0)
		{
			LDLKICPHKIN(DMLAAAJAFLL);
		}
		else if (DMLAAAJAFLL.IFBNAPHAPGF != 0)
		{
			AMDEDIMOOJE(DMLAAAJAFLL);
		}
	}

	protected override void FALCDMCOLAO()
	{
		GBCEBDOMDOI.PNIJEOPHBEE();
		JLACFCJMLCO.PNIJEOPHBEE();
		IPKAGPABCDJ.MFBLNIKNOND = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(41616u, null);
		AGAKLCLLJEN.IHDPIKDLLLP(JJANDLPLIGB, GPHNFJHIPEF);
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void NPKFKIDCGHD(object BPHHALPPCME)
	{
		AMDEDIMOOJE(DMLAAAJAFLL);
	}

	private void IDLAAMHLAIK(Transform JBMGLMIFHMB, EBKDDIEBKNH HGLCDIOLHCD, Color CJAADLOLOBO, uint INBEPFFJIJG)
	{
		PFGOKMKJLEP CS_0024_003C_003E8__locals6 = new PFGOKMKJLEP();
		CS_0024_003C_003E8__locals6.buildInfoData = HGLCDIOLHCD;
		CS_0024_003C_003E8__locals6.num = INBEPFFJIJG;
		LuaBindingNew component = JBMGLMIFHMB.GetComponent<LuaBindingNew>();
		Text text = component.GMBACJEEACH<Text>("mText_Point");
		Image image = component.GMBACJEEACH<Image>("mImg_Bg");
		Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImg_Icon");
		GFButton gFButton = component.GMBACJEEACH<GFButton>("mBtn_Self");
		text.text = CS_0024_003C_003E8__locals6.num.ToString();
		image.color = CJAADLOLOBO;
		aAKDAINNPBB.NOKAKOLECDM(MCMDOCNFDEG.HDIKOIFJKPI(CS_0024_003C_003E8__locals6.buildInfoData.IHCHOJFOAAJ));
		if (gFButton != null)
		{
			gFButton.ABKMCKCGHPF(() =>
			{
				KNEHALIANMH.PGGIPMNNIKI(CS_0024_003C_003E8__locals6.buildInfoData.BJHIGAPDGBP, CS_0024_003C_003E8__locals6.num, KNEHALIANMH.INHCNKDPMLP.NeedValue);
			});
		}
	}

	private void LDLKICPHKIN(ODJHIHKOCLP DMLAAAJAFLL)
	{
		uint num = DMLAAAJAFLL.AFCKCGOPEPP;
		uint num2 = DMLAAAJAFLL.BAOANCPGBEK;
		KPPJMBJHOID.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382154));
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(num);
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, dataById.FGEANDDHBBM.EFBNCCHMFCE);
		AGAKLCLLJEN.JCDBOJLIDBB(GBPKIOJKBPO, APCFNMEIDEM.INFDKHBCLGO(dataById.FDJLJFDKHPI));
		AGAKLCLLJEN.MEGBENKDIPG(MDJJJFOPKKN, dataById.FGEANDDHBBM.EFBNCCHMFCE);
		PPAFBAFJHKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		List<int> list = null;
		bool flag = false;
		int jFDBEBMJNEE = 0;
		uint num3 = 0u;
		for (int i = 0; i < dataById.KAPIAFCKDFL.Count; i++)
		{
			uint num4 = dataById.KAPIAFCKDFL[i];
			if (num2 < num4)
			{
				flag = true;
				num3 = num4;
				jFDBEBMJNEE = i;
				break;
			}
			if (list == null)
			{
				list = new List<int>();
			}
			list.Add(i);
		}
		bool flag2 = list != null;
		AGAKLCLLJEN.FPNPPHIPMGF(GNINJDJFAND, flag2);
		if (flag2)
		{
			string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(flag ? 382104 : 382106), num2);
			LLMFDLAMDPM.PNIJEOPHBEE();
			Transform jBMGLMIFHMB = LLMFDLAMDPM.JBJILGPFMHJ();
			Color cJAADLOLOBO = MCMDOCNFDEG.LJJHMIGICJE(dataById.IHCHOJFOAAJ);
			IDLAAMHLAIK(jBMGLMIFHMB, dataById, cJAADLOLOBO, num2);
			AGAKLCLLJEN.MEGBENKDIPG(DBAAMKABCKA, iHIJNGMLPPK);
			int count = list.Count;
			int num5 = count - 1;
			for (int num6 = count - 1; num6 >= 0; num6--)
			{
				if (!flag || num6 == num5)
				{
					Transform iIHMKDNGOAA = JLACFCJMLCO.JBJILGPFMHJ();
					(string, string, string) tuple = LGFAIDCGEPJ.EAOFFIFFGIE(dataById, num6);
					EEOCEBOGIFJ eEOCEBOGIFJ = new EEOCEBOGIFJ(iIHMKDNGOAA);
					eEOCEBOGIFJ.EHHDIGMOFAA(tuple.Item1, tuple.Item2, tuple.Item3, !flag && num6 == count - 1);
					if (num6 == num5)
					{
						eEOCEBOGIFJ.JHCLDGJNNAJ(1);
					}
					else
					{
						eEOCEBOGIFJ.JHCLDGJNNAJ(0);
					}
				}
			}
		}
		AGAKLCLLJEN.FPNPPHIPMGF(JKOHDPMFACP, flag);
		AGAKLCLLJEN.FPNPPHIPMGF(OEPILFIMIKF, flag);
		if (flag)
		{
			string iHIJNGMLPPK2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382105), num2, num3);
			AGAKLCLLJEN.MEGBENKDIPG(PHHEGGMFMHM, iHIJNGMLPPK2);
			LFIEPECGMNA.PNIJEOPHBEE();
			Transform iIHMKDNGOAA2 = GBCEBDOMDOI.JBJILGPFMHJ();
			(string, string, string) tuple2 = LGFAIDCGEPJ.EAOFFIFFGIE(dataById, jFDBEBMJNEE);
			EEOCEBOGIFJ eEOCEBOGIFJ2 = new EEOCEBOGIFJ(iIHMKDNGOAA2);
			eEOCEBOGIFJ2.EHHDIGMOFAA(tuple2.Item1, tuple2.Item2, tuple2.Item3);
			eEOCEBOGIFJ2.JHCLDGJNNAJ(2);
		}
	}

	private void GPHNFJHIPEF()
	{
		if (DMLAAAJAFLL.IFBNAPHAPGF != 0 && !GPHLPJOMMJK)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				AMDEDIMOOJE(DMLAAAJAFLL);
			});
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	public static void PGGIPMNNIKI(uint MDBGKGEPCJF, uint FLFGOJGALIK, uint OLKFALNNNGH = 0u, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2BuffUpDialog, new ODJHIHKOCLP(MDBGKGEPCJF, FLFGOJGALIK, OLKFALNNNGH), 0u, EPCAPMFKLCA);
	}

	private void AMDEDIMOOJE(ODJHIHKOCLP DMLAAAJAFLL)
	{
		GPHLPJOMMJK = true;
		KPPJMBJHOID.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(382162));
		KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
		uint num = kFBGFGGEFOE.HOGIJJNNCAM;
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(num);
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, dataById.FGEANDDHBBM.EFBNCCHMFCE);
		AGAKLCLLJEN.JCDBOJLIDBB(GBPKIOJKBPO, APCFNMEIDEM.INFDKHBCLGO(dataById.FDJLJFDKHPI));
		AGAKLCLLJEN.MEGBENKDIPG(MDJJJFOPKKN, dataById.FGEANDDHBBM.EFBNCCHMFCE);
		PPAFBAFJHKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < dataById.IFBNAPHAPGF.Count; i++)
		{
			uint num2 = dataById.IFBNAPHAPGF[i];
			if (num2 != DMLAAAJAFLL.IFBNAPHAPGF)
			{
				continue;
			}
			List<KeyValuePair<uint, uint>> list = kFBGFGGEFOE.BEAKADDOIEF(num2, kFBGFGGEFOE.HOGIJJNNCAM);
			LLMFDLAMDPM.PNIJEOPHBEE();
			foreach (KeyValuePair<uint, uint> item in list)
			{
				string iHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382104));
				Transform jBMGLMIFHMB = LLMFDLAMDPM.JBJILGPFMHJ();
				Color cJAADLOLOBO = MCMDOCNFDEG.LJJHMIGICJE(item.Key);
				EBKDDIEBKNH dataById2 = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(item.Key);
				IDLAAMHLAIK(jBMGLMIFHMB, dataById2, cJAADLOLOBO, item.Value);
				AGAKLCLLJEN.MEGBENKDIPG(DBAAMKABCKA, iHIJNGMLPPK);
			}
			JLACFCJMLCO.PNIJEOPHBEE();
			Transform iIHMKDNGOAA = JLACFCJMLCO.JBJILGPFMHJ();
			(string, string, string) tuple = LGFAIDCGEPJ.OPGGAPLPMAL(dataById, i);
			EEOCEBOGIFJ eEOCEBOGIFJ = new EEOCEBOGIFJ(iIHMKDNGOAA);
			eEOCEBOGIFJ.EHHDIGMOFAA(tuple.Item1, tuple.Item2, tuple.Item3);
			eEOCEBOGIFJ.JHCLDGJNNAJ(1);
		}
		AGAKLCLLJEN.FPNPPHIPMGF(JKOHDPMFACP, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(OEPILFIMIKF, ECACABAAFDJ: false);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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
}
