using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNKGJMBHHJP
{
	public Transform LONJMJOHFOB;

	public Transform KFEAKALMNOP;

	public uint GICFPAGICGE;

	private static readonly int AEKKIFDNCHB = Animator.StringToHash("Locked");

	private const string NDLPGCBHKBJ = "Assets/_UI/UIRes/Atlas/Lobby/Room/{0}.png";

	public static readonly string CBPOALDBDBN = "Assets/_UI/UIRes/Atlas/Lobby/Icon_LobbyPlotSelectDetails_MiniGame.png";

	public static readonly string NGJFPIFDGBG = "Assets/_UI/UIRes/Atlas/Lobby/Icon_LobbyPlotSelectDetails_MiniGame_S.png";

	public static readonly string KNDJJCIILIA = "Assets/_UI/UIRes/Atlas/Lobby/Icon_LobbyPlotSelectDetails_Plot.png";

	public static readonly string DDAPMHDBNFG = "Assets/_UI/UIRes/Atlas/Lobby/Icon_LobbyPlotSelectDetails_Plot_S.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text PCDAIGGMDHP;

	private GFButton DCMEPEFMGCI;

	private Image FOBCCEGPHCE;

	private RectTransform ABFJBFIIGFE;

	private Text DCLHIBHKHKB;

	private RectTransform AKCPCHHJHAO;

	private RectTransform JOHALNGGNLA;

	private RectTransform OPFAAAFGDKL;

	private RectTransform HINBBJPKEDO;

	private RectTransform DMPNJHNNOCI;

	private RectTransform PDPLGBKOJHA;

	private Animator MDGDFGFLIIG;

	private CanvasGroup HJIMJMKOGDP;

	private Image GHFJLOEMJCG;

	private Image PBALBMEPFML;

	public void CMOAPHLBAJD(bool FGHPJNKLJLD, uint PAPNJOHELJJ, int JFDBEBMJNEE, bool DNDFJKJPPMP)
	{
		ALECGJNLLNK.text = JFDBEBMJNEE.ToString("D2");
		MDGDFGFLIIG.SetBool(AEKKIFDNCHB, !FGHPJNKLJLD);
		LONJMJOHFOB = AKCPCHHJHAO;
		KFEAKALMNOP = JOHALNGGNLA;
		LONJMJOHFOB.KJKHOEOBEPE(JLDANEKNAAH: true);
		KFEAKALMNOP.KJKHOEOBEPE(JLDANEKNAAH: true);
		HINBBJPKEDO.KJKHOEOBEPE(FGHPJNKLJLD);
		OPFAAAFGDKL.KJKHOEOBEPE(!FGHPJNKLJLD);
		PDPLGBKOJHA.KJKHOEOBEPE(DNDFJKJPPMP);
		DMPNJHNNOCI.KJKHOEOBEPE(!DNDFJKJPPMP);
		HJMOHGOFPAN dataById = LKPKEOCIFAI.OOADFNOPMBA.GetDataById(PAPNJOHELJJ);
		FOBCCEGPHCE.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/Lobby/Room/{dataById.AOADCNPBNJH}.png"));
		DCLHIBHKHKB.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
		bool flag = Singleton<BMJJNJKOHMM>.Instance.DNEBAMBOAPE(PAPNJOHELJJ);
		GHFJLOEMJCG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(flag ? CBPOALDBDBN : KNDJJCIILIA));
		PBALBMEPFML.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(flag ? NGJFPIFDGBG : DDAPMHDBNFG));
		GICFPAGICGE = PAPNJOHELJJ;
		NKKEJDKGIKJ(GFDABLKFBKG: false);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		HJIMJMKOGDP.alpha = (GFDABLKFBKG ? 1 : 0);
		DCMEPEFMGCI.interactable = !GFDABLKFBKG;
	}

	public BNKGJMBHHJP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		DCMEPEFMGCI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyPlotDetailsListItemL");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AKCPCHHJHAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDotL");
		JOHALNGGNLA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDotR");
		OPFAAAFGDKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormalL");
		HINBBJPKEDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLightL");
		DMPNJHNNOCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormalR");
		PDPLGBKOJHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLightR");
		MDGDFGFLIIG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyPlotDetailsListItemL");
		HJIMJMKOGDP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpSel");
		GHFJLOEMJCG = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_LockIcon");
		PBALBMEPFML = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_SmallIcon");
	}
}
