using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindowWeddingDressFinishDialog : AVG3DUguiMessageWindow
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Button GDAFPBPJKPG;

	private GFButton NLHEFBAELJH;

	private Text HFNPHAELKID;

	private Image FOBCCEGPHCE;

	private Text ALGPHGOLOJI;

	private Animator KNLOEPNJDIK;

	private Image GOOPBGDABOI;

	protected override void OFDHBJLHMGL(AVG3DPage LHKIBIICEFP)
	{
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
	}

	public override void EPAEMFLAKDN()
	{
		if (iconBrPage != null)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
	}

	public override void DMAAPFIIJJJ(bool FJMLGHGOJAE)
	{
		DOGHIDEMFJP = FJMLGHGOJAE;
	}

	public override void FAGHHFMMNLH(AVG3DMessageWindowManager CJDHCHDNDEG)
	{
		base.FAGHHFMMNLH(CJDHCHDNDEG);
		CABFAEFNFJI();
		CPDJGDLPEBI = KNLOEPNJDIK;
		NIJCKENBIHJ();
	}

	public override void FANBMNGPLKC()
	{
		base.FANBMNGPLKC();
	}

	public override void JMKFLBPPBNB(PJKAAPKBLLK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
	}

	public void NGMHKDJPCMF()
	{
	}

	public override void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		LoggerHelper.Info("AVG3DUguiMessageWindowWeddingDressFinishDialog.OnChangeActive");
		IGGOPKPLDMH = () =>
		{
		};
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		rootChildren.SetActive(value: false);
	}

	public override void NIJCKENBIHJ()
	{
		base.NIJCKENBIHJ();
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = gameObject.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBack");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		ALGPHGOLOJI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNext");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GOOPBGDABOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Name");
	}

	protected override void BCEKAAGLJID()
	{
		if (DOGHIDEMFJP && AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN == AVG3DUguiManager.OFJFAOGFNBD.Default)
		{
			_ = AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH;
		}
	}
}
