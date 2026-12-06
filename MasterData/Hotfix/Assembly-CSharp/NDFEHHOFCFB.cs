using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDFEHHOFCFB
{
	public class NEIPJHHKEKC
	{
		[CompilerGenerated]
		private sealed class DMFJABEAJCK
		{
			public OIJFLKHENML itemCfg;

			public NEIPJHHKEKC _003C_003E4__this;

			public uint itemId;

			public uint num;

			public DMFJABEAJCK()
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

			internal void IONALCKIEOG(GameObject o)
			{
				if (!MHJIIPMGNOD.CMGHOEPFCMF((LGKMAACCKOO)itemCfg.PAPJDGEPNMB))
				{
					NLMJDPDDGON.JLKLAKGIIAK(itemCfg, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
					return;
				}
				ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
				{
					NGIAFEBEBLH = _003C_003E4__this.AFJHICHHJHH.transform,
					ICEEOKIEEPA = new NJEDNGHNLKB
					{
						LPPNHNIELOA = itemId,
						PLOJGEPEHHL = (int)num
					}
				});
			}
		}

		private GFButton LGIJLGKEHGO;

		private Image IDDEGFINOOH;

		private Text GNEKILMCAMG;

		private Transform AFJHICHHJHH;

		private ALBNDPJILAF AFIJLFEJIAP;

		public void PKBKGFGNFBL(uint KOKKEMABOMA, uint INBEPFFJIJG, bool LDIKKALICGJ, bool KENGOHGLJCN = false)
		{
			DMFJABEAJCK CS_0024_003C_003E8__locals18 = new DMFJABEAJCK();
			CS_0024_003C_003E8__locals18._003C_003E4__this = this;
			CS_0024_003C_003E8__locals18.itemId = KOKKEMABOMA;
			CS_0024_003C_003E8__locals18.num = INBEPFFJIJG;
			if (AFJHICHHJHH == null)
			{
				return;
			}
			AFJHICHHJHH.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals18.itemCfg = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals18.itemId);
			if (CS_0024_003C_003E8__locals18.itemCfg == null)
			{
				return;
			}
			IDDEGFINOOH?.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(CS_0024_003C_003E8__locals18.itemId));
			if (GNEKILMCAMG != null)
			{
				if (KENGOHGLJCN)
				{
					int num = ((AFIJLFEJIAP != null) ? AFIJLFEJIAP.LEMMOOEPCDK(CS_0024_003C_003E8__locals18.itemId) : Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals18.itemId, 0L));
					if (num < CS_0024_003C_003E8__locals18.num)
					{
						GNEKILMCAMG.text = $"<color=#ca280d>{num}</color>/{CS_0024_003C_003E8__locals18.num}";
					}
					else
					{
						GNEKILMCAMG.text = $"{num}/{CS_0024_003C_003E8__locals18.num}";
					}
				}
				else
				{
					GNEKILMCAMG.text = CS_0024_003C_003E8__locals18.num.ToString();
				}
			}
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject o) =>
			{
				if (!MHJIIPMGNOD.CMGHOEPFCMF((LGKMAACCKOO)CS_0024_003C_003E8__locals18.itemCfg.PAPJDGEPNMB))
				{
					NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals18.itemCfg, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
				}
				else
				{
					ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
					{
						NGIAFEBEBLH = CS_0024_003C_003E8__locals18._003C_003E4__this.AFJHICHHJHH.transform,
						ICEEOKIEEPA = new NJEDNGHNLKB
						{
							LPPNHNIELOA = CS_0024_003C_003E8__locals18.itemId,
							PLOJGEPEHHL = (int)CS_0024_003C_003E8__locals18.num
						}
					});
				}
			};
		}

		public void MHEEICBDOEE()
		{
			if (AFJHICHHJHH != null)
			{
				UnityEngine.Object.Destroy(AFJHICHHJHH.gameObject);
			}
		}

		public NEIPJHHKEKC(Transform IIHMKDNGOAA, ALBNDPJILAF AFIJLFEJIAP = null)
		{
			this.AFIJLFEJIAP = AFIJLFEJIAP;
			if (!(IIHMKDNGOAA == null))
			{
				AFJHICHHJHH = IIHMKDNGOAA;
				LGIJLGKEHGO = IIHMKDNGOAA.Find("Btn_Icon")?.GetComponent<GFButton>();
				IDDEGFINOOH = IIHMKDNGOAA.Find("Btn_Icon/Root/Img_Icon")?.GetComponent<Image>();
				GNEKILMCAMG = IIHMKDNGOAA.Find("Text_CostNewNum")?.GetComponent<Text>();
				if (GNEKILMCAMG == null)
				{
					GNEKILMCAMG = IIHMKDNGOAA.Find("Btn_Icon/Root/Text_CostNewNum")?.GetComponent<Text>();
				}
			}
		}
	}

	public enum DIMOHPNAOMJ
	{
		Currency = 1,
		Item
	}

	[CompilerGenerated]
	private sealed class KCIDJIHNOAI
	{
		public NDFEHHOFCFB _003C_003E4__this;

		public Action<uint, NDFEHHOFCFB> onClick;

		public uint goodsId;

		public KCIDJIHNOAI()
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

		internal void IONALCKIEOG(GameObject o)
		{
			_003C_003E4__this.OKDDFIBONLK.EJIOKCJNFOL(JMIBAFKJDJF: false);
			onClick?.Invoke(goodsId, _003C_003E4__this);
		}
	}

	public uint LBDGPDDJFGL;

	public List<NEIPJHHKEKC> GEIHLKLHDGB = new List<NEIPJHHKEKC>();

	private ALBNDPJILAF AFIJLFEJIAP;

	private long EOCHAFELIPE;

	private string HMNPPEPNHJC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text MAEJBIBCOKK;

	private GFButton BENKAJHGPEF;

	private Text IOLBCLBJONE;

	private RectTransform EPHBEJLFKJE;

	private RectTransform DEFCFBIDAHH;

	private RectTransform BIFBDIONEEM;

	private ScrollListChild CILANHFHNIK;

	private Image DEAACEKKILK;

	private RectTransform NIDAEIMAOKK;

	private RectTransform AJCDCKOANLC;

	private RectTransform OKLDBLBAHGG;

	private RectTransform NPKOCJKMMPB;

	private Text GONMJEGIBOA;

	private RectTransform NLFMHDOKNOG;

	private RectTransform OKDDFIBONLK;

	private Text NJLMDELKCFE;

	private RectTransform JBPCBBIDAJG;

	private Text IJBGOAHBDKG;

	private Text EONBGICOCLH;

	private Text PGEJPECHONI;

	private RectTransform BIADDINIJDP;

	private RectTransform FJJGLDDJNEC;

	private TextImgColorList IGLEDGNJFOF;

	private Text CJGPKLOBCGD;

	private Image NMFOIMIPLOG;

	private void JDEJPKFDPIG()
	{
		if (!DNGPEKOHODC.PNLCNPLFCBN(LBDGPDDJFGL, out var KELHCAPDOEJ) || !DNGPEKOHODC.EEJNBAKCHOO(KELHCAPDOEJ.MICLJJNHJEA, out var PIIGNABOKMA))
		{
			FJJGLDDJNEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		FJJGLDDJNEC.KJKHOEOBEPE(JLDANEKNAAH: true);
		int jFDBEBMJNEE = DNGPEKOHODC.DHJJAFMLIAN(PIIGNABOKMA);
		IGLEDGNJFOF.JPMGGLICMPB(jFDBEBMJNEE);
		CJGPKLOBCGD.IADCEMBKBHK(KELHCAPDOEJ.IIMAFFNKDJH.EFBNCCHMFCE);
	}

	public void MHEEICBDOEE()
	{
		EOCHAFELIPE = 0L;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CNMIIGPMJFL()
	{
		EOCHAFELIPE = 0L;
		HMNPPEPNHJC = null;
		EPHBEJLFKJE.EJIOKCJNFOL(JMIBAFKJDJF: false);
		DEFCFBIDAHH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BIFBDIONEEM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NIDAEIMAOKK.EJIOKCJNFOL(JMIBAFKJDJF: false);
		AJCDCKOANLC.EJIOKCJNFOL(JMIBAFKJDJF: false);
		OKLDBLBAHGG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NLFMHDOKNOG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		OKDDFIBONLK.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NPKOCJKMMPB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		JBPCBBIDAJG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		NMFOIMIPLOG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		foreach (NEIPJHHKEKC item in GEIHLKLHDGB)
		{
			item?.MHEEICBDOEE();
		}
		GEIHLKLHDGB.Clear();
	}

	public NDFEHHOFCFB(Transform IIHMKDNGOAA, ALBNDPJILAF AFIJLFEJIAP)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.AFIJLFEJIAP = AFIJLFEJIAP;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MAEJBIBCOKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum");
		BENKAJHGPEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESOutsideStorePanelListItem");
		IOLBCLBJONE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Stock");
		EPHBEJLFKJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStock");
		DEFCFBIDAHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCurrencyCost");
		BIFBDIONEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemCost");
		CILANHFHNIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemCost");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		NIDAEIMAOKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSoldOut");
		AJCDCKOANLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefreshTime");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		NPKOCJKMMPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLimitBuy");
		GONMJEGIBOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiscountNum");
		NLFMHDOKNOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		NJLMDELKCFE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SoldOut");
		JBPCBBIDAJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DiscountBeforeCost");
		IJBGOAHBDKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiscountBeforeNum");
		EONBGICOCLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNew");
		PGEJPECHONI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextRefreshTime");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		FJJGLDDJNEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLottery");
		IGLEDGNJFOF = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mImg_LotteryBg");
		CJGPKLOBCGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LotteryType");
		NMFOIMIPLOG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CurrencyIcon");
	}

	public void PKBKGFGNFBL(uint LBDGPDDJFGL, Action<uint, NDFEHHOFCFB> FAPMMFAGJFE, bool INKLLJLDMCA = false)
	{
		KCIDJIHNOAI CS_0024_003C_003E8__locals12 = new KCIDJIHNOAI();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals12.goodsId = LBDGPDDJFGL;
		this.LBDGPDDJFGL = CS_0024_003C_003E8__locals12.goodsId;
		CNMIIGPMJFL();
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(CS_0024_003C_003E8__locals12.goodsId);
		if (dataById == null || dataById.MBDABOECGJH.OMLJOLDNBOE.Count == 0 || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
		{
			return;
		}
		uint num = AFIJLFEJIAP.KCCCAGHJKEK(CS_0024_003C_003E8__locals12.goodsId);
		uint num2 = dataById.MBDABOECGJH.OMLJOLDNBOE[0];
		uint num3 = dataById.MBDABOECGJH.DNKINNAGKKE[0];
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
		if (dataById2 == null)
		{
			return;
		}
		DCLHIBHKHKB.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE + " ×" + num3;
		DEAACEKKILK.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById2.LLHOLOLDGHL);
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(num2));
		if (dataById.HGDBDGCDPJF == 1)
		{
			uint kOKKEMABOMA = dataById.IDJKLDNOAAA.OMLJOLDNBOE[0];
			uint num4 = MHJIIPMGNOD.IHHBGFCPHOO(dataById.IDJKLDNOAAA.DNKINNAGKKE[0]);
			DEFCFBIDAHH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			if (num4 == 0)
			{
				NMFOIMIPLOG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				MAEJBIBCOKK.text = HOMJKCMHFCE.OEFJKLGKDEC(2010060);
			}
			else
			{
				NMFOIMIPLOG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				if (dataById.CBGNFEICFLJ != null && dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
				{
					uint num5 = MHJIIPMGNOD.IHHBGFCPHOO(dataById.CBGNFEICFLJ.DNKINNAGKKE[0]);
					JBPCBBIDAJG.EJIOKCJNFOL(JMIBAFKJDJF: true);
					MAEJBIBCOKK.text = num5.ToString();
					IJBGOAHBDKG.text = num4.ToString();
				}
				else
				{
					MAEJBIBCOKK.text = num4.ToString();
				}
			}
		}
		else if (dataById.HGDBDGCDPJF == 2)
		{
			BIFBDIONEEM.EJIOKCJNFOL(JMIBAFKJDJF: true);
			for (int i = 0; i < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; i++)
			{
				uint kOKKEMABOMA2 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[i];
				uint iNBEPFFJIJG = dataById.IDJKLDNOAAA.DNKINNAGKKE[i];
				NEIPJHHKEKC nEIPJHHKEKC = new NEIPJHHKEKC(CILANHFHNIK.GHHMGPGKEBD());
				nEIPJHHKEKC.PKBKGFGNFBL(kOKKEMABOMA2, iNBEPFFJIJG, i == 0);
				GEIHLKLHDGB.Add(nEIPJHHKEKC);
			}
		}
		if (dataById.CBGNFEICFLJ != null && dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
		{
			NLFMHDOKNOG.EJIOKCJNFOL(JMIBAFKJDJF: true);
			GONMJEGIBOA.text = string.Format($"-{dataById.DBLDLMFPJNG / 10}%");
		}
		if (dataById.JEOOIECEMAO != 0)
		{
			if (num >= dataById.JEOOIECEMAO)
			{
				NIDAEIMAOKK.EJIOKCJNFOL(JMIBAFKJDJF: true);
				DEFCFBIDAHH.EJIOKCJNFOL(JMIBAFKJDJF: false);
				BIFBDIONEEM.EJIOKCJNFOL(JMIBAFKJDJF: false);
				if (dataById.MANKKAENDCP == 1)
				{
					NJLMDELKCFE.text = HOMJKCMHFCE.OEFJKLGKDEC(2010007);
				}
				else
				{
					NJLMDELKCFE.text = HOMJKCMHFCE.OEFJKLGKDEC(2010006);
				}
			}
			else
			{
				EPHBEJLFKJE.EJIOKCJNFOL(JMIBAFKJDJF: true);
				IOLBCLBJONE.text = HOMJKCMHFCE.OEFJKLGKDEC(2010005, dataById.JEOOIECEMAO - num);
			}
		}
		NPKOCJKMMPB.EJIOKCJNFOL(dataById.MANKKAENDCP == 2);
		OKDDFIBONLK.EJIOKCJNFOL(AFIJLFEJIAP.NDDICFEMDKO(CS_0024_003C_003E8__locals12.goodsId));
		EONBGICOCLH.text = HOMJKCMHFCE.OEFJKLGKDEC(2010054);
		EOCHAFELIPE = AFIJLFEJIAP.JCJGBCIJCKJ(CS_0024_003C_003E8__locals12.goodsId);
		if (EOCHAFELIPE != 0L)
		{
			KEKNJEMAIPK();
		}
		BIADDINIJDP.KJKHOEOBEPE(INKLLJLDMCA);
		JDEJPKFDPIG();
		MHCKECCEIAH.DCCGIKDBLPO(BENKAJHGPEF).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.OKDDFIBONLK.EJIOKCJNFOL(JMIBAFKJDJF: false);
			CS_0024_003C_003E8__locals12.onClick?.Invoke(CS_0024_003C_003E8__locals12.goodsId, CS_0024_003C_003E8__locals12._003C_003E4__this);
		};
	}

	public void LKOLLIOIEBI()
	{
		if (EOCHAFELIPE != 0L)
		{
			KEKNJEMAIPK();
		}
	}

	private void KEKNJEMAIPK()
	{
		if (EOCHAFELIPE == 0L || PGEJPECHONI == null)
		{
			return;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= EOCHAFELIPE)
		{
			EOCHAFELIPE = 0L;
			HMNPPEPNHJC = null;
			PGEJPECHONI.text = string.Empty;
			AJCDCKOANLC.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		string text = NJLJGIPKOMP.OMJAEGCHDKI(EOCHAFELIPE);
		if (!(text == HMNPPEPNHJC))
		{
			HMNPPEPNHJC = text;
			AJCDCKOANLC.EJIOKCJNFOL(JMIBAFKJDJF: true);
			PGEJPECHONI.EJIOKCJNFOL(JMIBAFKJDJF: true);
			PGEJPECHONI.text = text;
		}
	}

	public void OCJHPGDFPFE(bool FMDHHEJLPML)
	{
		BENKAJHGPEF.interactable = !FMDHHEJLPML;
	}
}
