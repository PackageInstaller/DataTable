using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLNFAJLEPKB
{
	public class MAMBCHEPAPO
	{
		public PGHHLLCJJJH NAHEPDAHGII;

		public int IDCFAPAGDEP = -1;

		public int AKCLPGOAGCC;

		public string MOLMKCBPIAH = "";

		public string BHGANFAFHLI = "";

		public ulong GFDOANFMECB;

		public MAMBCHEPAPO(PGHHLLCJJJH DBFNPPNBMAB, int MAACDEHLOCN, int MAAAEGGLGON, string LOFOELMBDBM, string ILCEACJBHLC, ulong AIJFCOCOIDE)
		{
			NAHEPDAHGII = DBFNPPNBMAB;
			IDCFAPAGDEP = MAACDEHLOCN;
			AKCLPGOAGCC = MAAAEGGLGON;
			MOLMKCBPIAH = LOFOELMBDBM;
			BHGANFAFHLI = ILCEACJBHLC;
			GFDOANFMECB = AIJFCOCOIDE;
		}
	}

	private MAMBCHEPAPO KIPDKCPBAFF;

	private string AMAMJPOEIAO = "";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Text BMNONKNFOAH;

	private Text LMMGFFFBFMN;

	private Image JLAOPHIJGLJ;

	private RectTransform BPDGHOFIINI;

	private RectTransform ODHNGOMKKPK;

	private RectTransform KBDCDEJHOMJ;

	private RectTransform GEJIOLIJAMM;

	private RectTransform OPCEJFLOAIO;

	private RectTransform DDBKHPPLKLN;

	private Animator KNLOEPNJDIK;

	private Image DHAIJNHGOKM;

	private Image EMHBFJNHNHC;

	private Image BAIHPPDLJLD;

	private Image BPPGMBNAPJJ;

	private Image OEILEIACMGG;

	private Image ALFNHLGJNDK;

	private Image NDMGANGNDGC;

	private Image LMOJAIEHJMC;

	private RectTransform FILNDCCBOKL;

	private void MKPDPABGMMJ()
	{
		DHAIJNHGOKM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemBg");
		EMHBFJNHNHC.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemDeco");
		BAIHPPDLJLD.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemNumBg3");
		BPPGMBNAPJJ.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemNumBg3");
		OEILEIACMGG.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemNumBg1");
		ALFNHLGJNDK.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemNumBg2");
		NDMGANGNDGC.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Img_LobbyPartyRecordPanel_ItemNumBg2");
		LMOJAIEHJMC.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/Icon_LobbyPartyRecordPanel");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void DMHEMJAENAE(bool KGHPEMADGFE)
	{
		if (KIPDKCPBAFF.IDCFAPAGDEP == -1)
		{
			FILNDCCBOKL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			FILNDCCBOKL.KJKHOEOBEPE(KGHPEMADGFE);
		}
	}

	private void KCLOHDDEHDF()
	{
		if (!(KIPDKCPBAFF.BHGANFAFHLI == "") && !(KIPDKCPBAFF.MOLMKCBPIAH == ""))
		{
			uint num = uint.Parse(KIPDKCPBAFF.BHGANFAFHLI.Split(':')[0]);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.LOOJIMMPAKK);
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Avatar_Whole_" + dataById2.CLPIBAHMDDP);
		}
	}

	[CompilerGenerated]
	private void FKKOGHLBBNA(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Invalid metadata token*/;
	}

	[CompilerGenerated]
	private void AKPPICJKPNN(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Invalid metadata token*/;
	}

	[CompilerGenerated]
	private void JLDJDJCCIJC(object BPHHALPPCME)
	{
		KNLOEPNJDIK.SetBool("Bool", value: true);
	}

	private void FGGEABAEABB()
	{
		BALPIFAECBK.text = KIPDKCPBAFF.MOLMKCBPIAH;
		LMMGFFFBFMN.text = KIPDKCPBAFF.GFDOANFMECB.ToString();
	}

	public void MHEEICBDOEE()
	{
	}

	private void BHBEALHHEFB()
	{
		if (KIPDKCPBAFF.IDCFAPAGDEP == -1)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Invalid metadata token*/;
			});
			DDBKHPPLKLN.KJKHOEOBEPE(JLDANEKNAAH: false);
			GEJIOLIJAMM.KJKHOEOBEPE(JLDANEKNAAH: true);
			BPDGHOFIINI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (KIPDKCPBAFF.IDCFAPAGDEP == KIPDKCPBAFF.AKCLPGOAGCC)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Invalid metadata token*/;
			});
			DDBKHPPLKLN.KJKHOEOBEPE(JLDANEKNAAH: true);
			GEJIOLIJAMM.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPDGHOFIINI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				KNLOEPNJDIK.SetBool("Bool", value: true);
			});
			DDBKHPPLKLN.KJKHOEOBEPE(JLDANEKNAAH: true);
			GEJIOLIJAMM.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPDGHOFIINI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		BMNONKNFOAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_Info");
		LMMGFFFBFMN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_Result");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		BPDGHOFIINI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCheck_Des");
		ODHNGOMKKPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock_Info");
		KBDCDEJHOMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNum_Unknown");
		GEJIOLIJAMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unknown");
		OPCEJFLOAIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock_Result");
		DDBKHPPLKLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Result");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		EMHBFJNHNHC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDeco");
		BAIHPPDLJLD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg_1");
		BPPGMBNAPJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLock");
		OEILEIACMGG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg_2");
		ALFNHLGJNDK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg_3");
		NDMGANGNDGC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLock_1");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		FILNDCCBOKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Advantage");
	}

	public GLNFAJLEPKB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(MAMBCHEPAPO BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null)
		{
			KIPDKCPBAFF = BLBAOLKJKLI;
			AMAMJPOEIAO = KIPDKCPBAFF.NAHEPDAHGII.DJHKCIMONGH;
			KCLOHDDEHDF();
			MKPDPABGMMJ();
			FGGEABAEABB();
			BHBEALHHEFB();
		}
	}
}
