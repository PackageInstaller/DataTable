using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMOFDEMNNGB : JJJIPEBLKII
{
	public UICountdown DBGJIKMPGNC;

	public Text KHDOMIMNGLK;

	public Text EFIOENINICL;

	public Image ILHKIKJJNFD;

	public Image NOKBBHCOGNM;

	public Button CMILKNCHINC;

	public Text KECKIJHFKCI;

	public Transform KAKOIKJEPLK;

	public Button LGOEHNGANKB;

	public Text AHHDHEBBOPE;

	public Text JJCJCCHOBHL;

	public Text PKCPIBKLOBC;

	public Text LJJADJFKFKM;

	public RectTransform GNKMDMIOKIA;

	public ScrollListChild KEEDGEOLHLF;

	public Button HOIHEDLCLBL;

	public Transform CHAFLJFKPPA;

	public Button EIKAJBFHOLJ;

	public Text ILMBLEKAPLD;

	public Text OFJLKNFGIMH;

	public Transform PKFNGNINLIH;

	public Button KJDJOLEKNMP;

	public Transform KILPOOAHJOH;

	public Button CLBNEAHKKOF;

	public Transform FBGAJDMFIEB;

	public UICountdown APKMODOBDAM;

	public Transform OPDLKGPNMEL;

	public Button CMCOFKBEPBN;

	public RectTransform BLOOEGLPLMI;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		LuaBindingNew component = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTrans_Normal").GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<UICountdown>("mText_ResetTime", out DBGJIKMPGNC);
		component.DEEGNNPPAOH<Button>("Btn_Switch", out CMILKNCHINC);
		component.DEEGNNPPAOH<Text>("Text_Difficulty", out KECKIJHFKCI);
		component.DEEGNNPPAOH<Text>("Text_RewardProgress", out AHHDHEBBOPE);
		component.DEEGNNPPAOH<Button>("Btn_Reward", out LGOEHNGANKB);
		component.DEEGNNPPAOH<Text>("Text_ExploreLevel", out KHDOMIMNGLK);
		component.DEEGNNPPAOH<Transform>("RedPoint_Difficulty", out KAKOIKJEPLK);
		component.DEEGNNPPAOH<Image>("BgDifficulty_Image", out NOKBBHCOGNM);
		component.DEEGNNPPAOH<Text>("MaxLevel_Text", out EFIOENINICL);
		component.DEEGNNPPAOH<Text>("RewardNormal_Text", out JJCJCCHOBHL);
		component.DEEGNNPPAOH<Text>("RewardGreat_Text", out LJJADJFKFKM);
		component.DEEGNNPPAOH<Text>("RewardBatter_Text", out PKCPIBKLOBC);
		component.DEEGNNPPAOH<Image>("SearchLevelProgress", out ILHKIKJJNFD);
		component.DEEGNNPPAOH<Button>("Btn_Talent", out HOIHEDLCLBL);
		component.DEEGNNPPAOH<Transform>("RedPoint_Talent", out CHAFLJFKPPA);
		component.DEEGNNPPAOH<Button>("Btn_Delegate", out EIKAJBFHOLJ);
		component.DEEGNNPPAOH<Text>("Text_DelegateTotalNum", out ILMBLEKAPLD);
		component.DEEGNNPPAOH<Text>("Text_DelegateFinishNum", out OFJLKNFGIMH);
		component.DEEGNNPPAOH<Transform>("RedPoint_Dispatch", out PKFNGNINLIH);
		component.DEEGNNPPAOH<Button>("Btn_Dispatch", out KJDJOLEKNMP);
		KILPOOAHJOH = KJDJOLEKNMP.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_RedPoint");
		component.DEEGNNPPAOH<Button>("Btn_Start", out CLBNEAHKKOF);
		component.DEEGNNPPAOH<Transform>("Cd_Trans", out FBGAJDMFIEB);
		component.DEEGNNPPAOH<UICountdown>("Cd_Text", out APKMODOBDAM);
		component.DEEGNNPPAOH<Transform>("Complete_Trans", out OPDLKGPNMEL);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Info", out GNKMDMIOKIA);
		component.DEEGNNPPAOH<ScrollListChild>("mListInfo", out KEEDGEOLHLF);
		component.DEEGNNPPAOH<Button>("mBtn_WeaponPartSetting", out CMCOFKBEPBN);
		component.DEEGNNPPAOH<RectTransform>("mTrans_WeaponPartSettingRedPoint", out BLOOEGLPLMI);
	}
}
