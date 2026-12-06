using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POEMABMJIJO : DBNIBECPPNB
{
	public sealed class NCKPLNNOKDH
	{
		public class DLBFJMDCCPA
		{
			public CCLGCLMGAPO EMCJAECHMIJ;

			public uint BJHIGAPDGBP;

			public int DLNMMODBIIJ;

			public DLBFJMDCCPA()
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
		private IEnumerable<DLBFJMDCCPA> JCMEDFOGCGM__BackingField;

		public IEnumerable<DLBFJMDCCPA> EPJIGFKIIOD
		{
			[CompilerGenerated]
			get
			{
				return JCMEDFOGCGM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JCMEDFOGCGM__BackingField = value;
			}
		}

		public NCKPLNNOKDH(IEnumerable<DLBFJMDCCPA> BBDDJFOGABC)
		{
			EPJIGFKIIOD = BBDDJFOGABC;
		}
	}

	private class BIBCHNGCBDI : global::IEHFMHJIOKH<NCKPLNNOKDH.DLBFJMDCCPA>
	{
		private GFButton OMFJJBPOKFD;

		private Image AAMMGKIIPJE;

		private Text MDPHBEDHNFI;

		private Text EGGFMCMCMOK;

		public override void OOBMAFNFHCM()
		{
			NCKPLNNOKDH.DLBFJMDCCPA jPCDKDEOKMG = JPCDKDEOKMG;
			if (jPCDKDEOKMG == null)
			{
				return;
			}
			switch (jPCDKDEOKMG.EMCJAECHMIJ)
			{
			case CCLGCLMGAPO.RogueChipItem:
			{
				uint bJHIGAPDGBP2 = jPCDKDEOKMG.BJHIGAPDGBP;
				BJCCDKFBOBG dataById3 = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(bJHIGAPDGBP2);
				if (dataById3 != null)
				{
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381026L).NHIJNFCHPLL.EFBNCCHMFCE;
					EGGFMCMCMOK.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
					EGGFMCMCMOK.color = APCFNMEIDEM.ONJGAEDNGAH((int)dataById3.IILPPJKCLIO);
					AAMMGKIIPJE.DMDCAAIMKDO(IAGMCJFLOIF.DFCKHGADHHJ(dataById3));
				}
				break;
			}
			case CCLGCLMGAPO.CommonItem:
			{
				uint bJHIGAPDGBP3 = jPCDKDEOKMG.BJHIGAPDGBP;
				OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(bJHIGAPDGBP3);
				if (dataById4 != null)
				{
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381027L).NHIJNFCHPLL.EFBNCCHMFCE;
					EGGFMCMCMOK.text = $"{dataById4.LOFOELMBDBM.EFBNCCHMFCE}×{jPCDKDEOKMG.DLNMMODBIIJ}";
					EGGFMCMCMOK.color = APCFNMEIDEM.ONJGAEDNGAH(dataById4.IILPPJKCLIO);
					AAMMGKIIPJE.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById4.IHCHOJFOAAJ));
				}
				break;
			}
			case CCLGCLMGAPO.GunItem:
			{
				uint bJHIGAPDGBP = jPCDKDEOKMG.BJHIGAPDGBP;
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(bJHIGAPDGBP);
				if (dataById != null)
				{
					Sprite sprite = null;
					if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.NCCIHGAFLKP(bJHIGAPDGBP, out var KDABDJKFIPN) && KDABDJKFIPN.OKKOOLHAJIJ != 0)
					{
						OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(KDABDJKFIPN.OKKOOLHAJIJ);
						sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById2.CLPIBAHMDDP);
					}
					else
					{
						sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
					}
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381109L).NHIJNFCHPLL.EFBNCCHMFCE;
					EGGFMCMCMOK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
					EGGFMCMCMOK.color = APCFNMEIDEM.ONJGAEDNGAH(dataById.IILPPJKCLIO);
					AAMMGKIIPJE.DMDCAAIMKDO(sprite);
				}
				break;
			}
			}
		}

		public float ALFDKEJFAJO()
		{
			return (float)OMFJJBPOKFD.GGIKAPJFCNL<Animator>().JKJOPJLNFIP("Ani_RogueStoreTip_FadeIn");
		}

		public BIBCHNGCBDI(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			OMFJJBPOKFD = componentInChildren.GMBACJEEACH<GFButton>("mBtn_RogueStoreTipItem");
			AAMMGKIIPJE = componentInChildren.GMBACJEEACH<Image>("mImage_icon");
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			EGGFMCMCMOK = componentInChildren.GMBACJEEACH<Text>("mText_Content");
		}
	}

	public enum CCLGCLMGAPO
	{
		RogueChipItem,
		CommonItem,
		GunItem,
		ChipEmptyChange,
		GunEmptyChange
	}

	private ScrollListChild ECLEIHIPCCI;

	private List<BIBCHNGCBDI> MPAIJBFMNMM = new List<BIBCHNGCBDI>();

	[CompilerGenerated]
	private void LEMPCJGILGN(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	public POEMABMJIJO(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Rogue/RogueStoreTips.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		component.localPosition = Vector3.zero;
		component.anchorMax = Vector2.one;
		component.anchorMin = Vector2.zero;
		component.sizeDelta = Vector2.zero;
		LuaBindingNew componentInChildren = HKHNLOMKDMN.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ECLEIHIPCCI = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Layout");
	}

	public override void BCHALHMDDGC()
	{
		List<NCKPLNNOKDH.DLBFJMDCCPA> list = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.MKIHGGEICGG();
		float num = 0f;
		foreach (NCKPLNNOKDH.DLBFJMDCCPA item in list)
		{
			switch (item.EMCJAECHMIJ)
			{
			case CCLGCLMGAPO.ChipEmptyChange:
				PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(381115));
				continue;
			case CCLGCLMGAPO.GunEmptyChange:
				PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(381116));
				continue;
			}
			BIBCHNGCBDI bIBCHNGCBDI = new BIBCHNGCBDI(ECLEIHIPCCI.AGKMMNILDEP());
			bIBCHNGCBDI.PKBKGFGNFBL(item);
			bIBCHNGCBDI.OOBMAFNFHCM();
			MPAIJBFMNMM.Add(bIBCHNGCBDI);
			num = Mathf.Max(num, bIBCHNGCBDI.ALFDKEJFAJO());
		}
		list.Clear();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF4*/;
		});
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MPAIJBFMNMM.HIBOLFFMMNI();
	}

	protected override void IGMJLLLLIGG()
	{
		base.IGMJLLLLIGG();
		foreach (BIBCHNGCBDI item in MPAIJBFMNMM)
		{
			item.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
	}
}
