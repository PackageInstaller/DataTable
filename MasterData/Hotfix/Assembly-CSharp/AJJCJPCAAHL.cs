using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJJCJPCAAHL : DBNIBECPPNB
{
	private class PFNAAABGPOB : global::IEHFMHJIOKH<CJLNMHCKGKD.BNMPOGAJIGB>
	{
		private GFButton OMFJJBPOKFD;

		private Image AAMMGKIIPJE;

		private Text MDPHBEDHNFI;

		private Text EGGFMCMCMOK;

		private Image JACADCHOLAN;

		public float ALFDKEJFAJO()
		{
			double num = OMFJJBPOKFD.GGIKAPJFCNL<Animator>().JKJOPJLNFIP("Ani_RogueStoreTip_FadeIn");
			return (float)((num == 0.0) ? 2.0 : num);
		}

		public PFNAAABGPOB(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			OMFJJBPOKFD = componentInChildren.GMBACJEEACH<GFButton>("mBtn_RogueStoreTipItem");
			AAMMGKIIPJE = componentInChildren.GMBACJEEACH<Image>("mImage_icon");
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			EGGFMCMCMOK = componentInChildren.GMBACJEEACH<Text>("mText_Content");
			JACADCHOLAN = componentInChildren.GMBACJEEACH<Image>("mImg_Rank");
		}

		public override void OOBMAFNFHCM()
		{
			CJLNMHCKGKD.BNMPOGAJIGB jPCDKDEOKMG = JPCDKDEOKMG;
			if (jPCDKDEOKMG == null)
			{
				return;
			}
			switch (jPCDKDEOKMG.EMCJAECHMIJ)
			{
			case CGLHCCMKIMN.RogueChipItem:
			{
				uint bJHIGAPDGBP2 = jPCDKDEOKMG.BJHIGAPDGBP;
				CFDCFBABLGI dataById3 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(bJHIGAPDGBP2);
				if (dataById3 != null)
				{
					OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById3.CICBJAGANKJ);
					int num2 = ((jPCDKDEOKMG.DLNMMODBIIJ > 0) ? 382113 : 382117);
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num2).NHIJNFCHPLL.EFBNCCHMFCE;
					MDPHBEDHNFI.color = ((jPCDKDEOKMG.DLNMMODBIIJ > 0) ? Color.white : Color.grey);
					EGGFMCMCMOK.text = $"{dataById4.LOFOELMBDBM.EFBNCCHMFCE}×{Mathf.Abs(jPCDKDEOKMG.DLNMMODBIIJ)}";
					Color color2 = APCFNMEIDEM.ONJGAEDNGAH(dataById4.IILPPJKCLIO);
					EGGFMCMCMOK.color = color2;
					JACADCHOLAN.color = color2;
					AAMMGKIIPJE.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById4.IHCHOJFOAAJ));
				}
				break;
			}
			case CGLHCCMKIMN.RoguePreciousItem:
			{
				uint bJHIGAPDGBP4 = jPCDKDEOKMG.BJHIGAPDGBP;
				OKIMLLFDIBM dataById6 = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(bJHIGAPDGBP4);
				if (dataById6 != null)
				{
					OIJFLKHENML dataById7 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById6.CICBJAGANKJ);
					int num3 = ((jPCDKDEOKMG.DLNMMODBIIJ > 0) ? 382114 : 382118);
					MDPHBEDHNFI.color = ((jPCDKDEOKMG.DLNMMODBIIJ > 0) ? Color.white : Color.grey);
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num3).NHIJNFCHPLL.EFBNCCHMFCE;
					EGGFMCMCMOK.text = $"{dataById7.LOFOELMBDBM.EFBNCCHMFCE}×{Mathf.Abs(jPCDKDEOKMG.DLNMMODBIIJ)}";
					Color color4 = APCFNMEIDEM.ONJGAEDNGAH(dataById7.IILPPJKCLIO);
					EGGFMCMCMOK.color = color4;
					JACADCHOLAN.color = color4;
					AAMMGKIIPJE.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById7.IHCHOJFOAAJ));
				}
				break;
			}
			case CGLHCCMKIMN.RogueCoinItem:
			case CGLHCCMKIMN.RogueGradePoint:
			{
				uint bJHIGAPDGBP3 = jPCDKDEOKMG.BJHIGAPDGBP;
				OIJFLKHENML dataById5 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(bJHIGAPDGBP3);
				if (dataById5 != null)
				{
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(382112L).NHIJNFCHPLL.EFBNCCHMFCE;
					EGGFMCMCMOK.text = $"{dataById5.LOFOELMBDBM.EFBNCCHMFCE}×{Mathf.Abs(jPCDKDEOKMG.DLNMMODBIIJ)}";
					MDPHBEDHNFI.color = ((jPCDKDEOKMG.DLNMMODBIIJ > 0) ? Color.white : Color.grey);
					Color color3 = APCFNMEIDEM.ONJGAEDNGAH(dataById5.IILPPJKCLIO);
					EGGFMCMCMOK.color = color3;
					JACADCHOLAN.color = color3;
					AAMMGKIIPJE.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(dataById5.IHCHOJFOAAJ));
				}
				break;
			}
			case CGLHCCMKIMN.GunItem:
			{
				uint bJHIGAPDGBP = jPCDKDEOKMG.BJHIGAPDGBP;
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(bJHIGAPDGBP);
				if (dataById != null)
				{
					Sprite sprite = null;
					if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NCCIHGAFLKP(bJHIGAPDGBP, out var KDABDJKFIPN) && KDABDJKFIPN.OKKOOLHAJIJ != 0)
					{
						OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(KDABDJKFIPN.OKKOOLHAJIJ);
						sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById2.CLPIBAHMDDP);
						MDPHBEDHNFI.color = ((!KDABDJKFIPN.PDEJHGJAKKO) ? Color.white : Color.grey);
					}
					else
					{
						sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
					}
					int num = 382115;
					MDPHBEDHNFI.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num).NHIJNFCHPLL.EFBNCCHMFCE;
					EGGFMCMCMOK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
					Color color = APCFNMEIDEM.ONJGAEDNGAH(dataById.IILPPJKCLIO);
					EGGFMCMCMOK.color = color;
					JACADCHOLAN.color = color;
					AAMMGKIIPJE.DMDCAAIMKDO(sprite);
				}
				break;
			}
			}
		}
	}

	public sealed class CJLNMHCKGKD
	{
		public class BNMPOGAJIGB
		{
			public CGLHCCMKIMN EMCJAECHMIJ;

			public uint BJHIGAPDGBP;

			public int DLNMMODBIIJ;

			public BNMPOGAJIGB()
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
		private IEnumerable<BNMPOGAJIGB> JCMEDFOGCGM__BackingField;

		public IEnumerable<BNMPOGAJIGB> EPJIGFKIIOD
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

		public CJLNMHCKGKD(IEnumerable<BNMPOGAJIGB> BBDDJFOGABC)
		{
			EPJIGFKIIOD = BBDDJFOGABC;
		}
	}

	public enum CGLHCCMKIMN
	{
		RogueChipItem,
		RoguePreciousItem,
		RogueCoinItem,
		RogueGradePoint,
		GunItem,
		ChipEmptyChange,
		GunEmptyChange
	}

	private ScrollListChild ECLEIHIPCCI;

	private List<PFNAAABGPOB> MPAIJBFMNMM = new List<PFNAAABGPOB>();

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Rogue2/Rogue2StoreTips.prefab";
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
		List<CJLNMHCKGKD.BNMPOGAJIGB> list = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.MKIHGGEICGG();
		float pBJNMIALFIJ = 0f;
		IPKAGPABCDJ.MFBLNIKNOND = true;
		foreach (CJLNMHCKGKD.BNMPOGAJIGB item in list)
		{
			switch (item.EMCJAECHMIJ)
			{
			case CGLHCCMKIMN.ChipEmptyChange:
				PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(381115));
				continue;
			case CGLHCCMKIMN.GunEmptyChange:
				PDOCNHDPILG.LMKOMGKCLJH(HOMJKCMHFCE.OEFJKLGKDEC(381116));
				continue;
			}
			PFNAAABGPOB pFNAAABGPOB = new PFNAAABGPOB(ECLEIHIPCCI.AGKMMNILDEP());
			pFNAAABGPOB.PKBKGFGNFBL(item);
			pFNAAABGPOB.OOBMAFNFHCM();
			MPAIJBFMNMM.Add(pFNAAABGPOB);
			pBJNMIALFIJ = 2f;
		}
		list.Clear();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
		{
			IGMJLLLLIGG();
			IPKAGPABCDJ.MFBLNIKNOND = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(41616u, null);
		});
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MPAIJBFMNMM.HIBOLFFMMNI();
	}

	public AJJCJPCAAHL(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void IGMJLLLLIGG()
	{
		base.IGMJLLLLIGG();
		foreach (PFNAAABGPOB item in MPAIJBFMNMM)
		{
			item.FCHGPGONDMM(KGLHBNLBMMA: false);
		}
	}

	[CompilerGenerated]
	private void LEMPCJGILGN(object BPHHALPPCME)
	{
		IGMJLLLLIGG();
		IPKAGPABCDJ.MFBLNIKNOND = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(41616u, null);
	}
}
