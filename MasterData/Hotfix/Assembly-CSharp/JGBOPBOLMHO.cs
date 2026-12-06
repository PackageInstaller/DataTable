using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JGBOPBOLMHO
{
	private uint LNELHJPOFHG;

	private uint CELGGOOGADF;

	private bool NKHFFHGNOHA;

	private Text[] DCLHIBHKHKB = new Text[3];

	private RectTransform[] COGKGGDJPIL = new RectTransform[3];

	private Image[] JJOAJDAKJGN = new Image[3];

	private Image[] HFKLNDLMGFM = new Image[3];

	private AJKNCHEJGEA FJDOPBCEMOH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NILJOMJJKHL;

	private Text PKFKHBDEMNG;

	private Text OALFBEMDMLE;

	private RectTransform DFODDFAEHAK;

	private RectTransform LIAGOPPBGKN;

	private RectTransform HMLPPFGLHJK;

	private Image HCPLENPPCOP;

	private Image GBCILJDHGEI;

	private Image FFLGCLOCGAA;

	private Image ONJCEEJHCMH;

	private Image FBHJADMBBIN;

	private Image HPDKCLJEJCD;

	private RectTransform GNAENNIEAPG;

	private RectTransform BIKDNDBOLHC;

	private Text CIBNNELGDJO;

	private Text LKOGHKFKBAD;

	public void NBOILJEKBNC()
	{
		for (int i = 0; i < 3; i++)
		{
			COGKGGDJPIL[i].KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void LLMMMGADMFI(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		BLNADMDHGNK();
		NKHFFHGNOHA = true;
		PCIKKIOHMNI();
	}

	[CompilerGenerated]
	private void CIFADMKOGNC(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			OCNBCIADBHH();
		}
	}

	private void CHPJIJFHAPI()
	{
		ELGLELLDFOG();
		Singleton<BNDNAEHHCIL>.Instance.GJBDFLIKACE(LNELHJPOFHG, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				OCNBCIADBHH();
			}
		});
		BLNADMDHGNK();
	}

	public void BLNADMDHGNK()
	{
		if (!NKHFFHGNOHA)
		{
			OCNBCIADBHH();
			BNLLNCMJLDG();
		}
	}

	public JGBOPBOLMHO(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DCLHIBHKHKB[0] = PKFKHBDEMNG;
		DCLHIBHKHKB[1] = NILJOMJJKHL;
		DCLHIBHKHKB[2] = OALFBEMDMLE;
		COGKGGDJPIL[0] = LIAGOPPBGKN;
		COGKGGDJPIL[1] = DFODDFAEHAK;
		COGKGGDJPIL[2] = HMLPPFGLHJK;
		JJOAJDAKJGN[0] = FFLGCLOCGAA;
		JJOAJDAKJGN[1] = HCPLENPPCOP;
		JJOAJDAKJGN[2] = FBHJADMBBIN;
		HFKLNDLMGFM[0] = ONJCEEJHCMH;
		HFKLNDLMGFM[1] = GBCILJDHGEI;
		HFKLNDLMGFM[2] = HPDKCLJEJCD;
		LNELHJPOFHG = BBADBPKMNDA;
		CELGGOOGADF = HFKAEGCLGKO.HBECPFFJHJI(LNELHJPOFHG)?.IHCHOJFOAAJ ?? 0;
		if ((bool)CIBNNELGDJO)
		{
			CIBNNELGDJO.text = BNDNAEHHCIL.FFHNAOGDKJL();
		}
		if ((bool)LKOGHKFKBAD)
		{
			LKOGHKFKBAD.text = BNDNAEHHCIL.FFHNAOGDKJL();
		}
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		NBOILJEKBNC();
		CHPJIJFHAPI();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		OALFBEMDMLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_3");
		DFODDFAEHAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelfTip2");
		LIAGOPPBGKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelfTip1");
		HMLPPFGLHJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelfTip3");
		HCPLENPPCOP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar2_1");
		GBCILJDHGEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar2_2");
		FFLGCLOCGAA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar1_1");
		ONJCEEJHCMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar1_2");
		FBHJADMBBIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar3_1");
		HPDKCLJEJCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar3_2");
		GNAENNIEAPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Load");
		BIKDNDBOLHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvatar");
		CIBNNELGDJO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NoneTip");
		LKOGHKFKBAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NonePlaceholderLT");
	}

	private void PCIKKIOHMNI()
	{
		FJDOPBCEMOH?.OFCHJEBIIKP();
		FJDOPBCEMOH = null;
	}

	[CompilerGenerated]
	private void EOBNCCJGLAL(object BPHHALPPCME)
	{
		ELGLELLDFOG();
	}

	public void BNLLNCMJLDG()
	{
		if (Singleton<BNDNAEHHCIL>.Instance.FKPBPHFOMCJ() <= 0)
		{
			BIKDNDBOLHC.KJKHOEOBEPE(JLDANEKNAAH: false);
			GNAENNIEAPG.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		BIKDNDBOLHC.KJKHOEOBEPE(JLDANEKNAAH: true);
		GNAENNIEAPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < 3; i++)
		{
			uint num = Singleton<BNDNAEHHCIL>.Instance.KHMAMGMIHJD((uint)(i + 1));
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
			if (dataById != null)
			{
				DCLHIBHKHKB[i].IADCEMBKBHK(Regex.Replace(dataById.KDOFGHLOOCC.EFBNCCHMFCE, "[a-z]+", (Match match) => match.Value.ToUpper()));
				JJOAJDAKJGN[i].NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.CNJGJPDCCGG));
				HFKLNDLMGFM[i].NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.CNJGJPDCCGG));
			}
		}
	}

	[CompilerGenerated]
	private void AMEFDOPAMBN()
	{
		LLMMMGADMFI();
	}

	private void ELGLELLDFOG()
	{
		if (NKHFFHGNOHA)
		{
			PCIKKIOHMNI();
			return;
		}
		Singleton<BNDNAEHHCIL>.Instance.JFBALIPCJAF(LNELHJPOFHG, () =>
		{
			LLMMMGADMFI();
		});
		PCIKKIOHMNI();
		FJDOPBCEMOH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, (object BPHHALPPCME) =>
		{
			ELGLELLDFOG();
		});
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		PCIKKIOHMNI();
	}

	public void OCNBCIADBHH()
	{
		for (int i = 0; i < 3; i++)
		{
			COGKGGDJPIL[i].KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		if (num != 0 && Singleton<BNDNAEHHCIL>.Instance.FKPBPHFOMCJ() > 0)
		{
			uint num2 = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(num);
			if (num2 != 0 && num2 <= 3)
			{
				COGKGGDJPIL[num2 - 1].KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}
}
