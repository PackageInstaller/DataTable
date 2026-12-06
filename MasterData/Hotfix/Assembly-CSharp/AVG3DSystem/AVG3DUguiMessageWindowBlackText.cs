using UnityEngine;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindowBlackText : AVG3DUguiMessageWindow
{
	[SerializeField]
	private AVG3DTextMeshProNovelText textPro;

	[SerializeField]
	private AVG3DTextMeshProNovelText nameTextPro;

	private AVG3DUguiTextFadeTMP GOBMNMAAKJH;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BIIPPGBBICM;

	public AVG3DTextMeshProNovelText FLGBPINEHEA => textPro;

	public AVG3DTextMeshProNovelText PINICLFFDGJ => nameTextPro;

	public override void DMAAPFIIJJJ(bool FJMLGHGOJAE)
	{
		DOGHIDEMFJP = FJMLGHGOJAE;
	}

	protected override void BCEKAAGLJID()
	{
		if (DOGHIDEMFJP && AFCNKFAELJK.CAEHMHJDEHC.OFCHBADIANN == AVG3DUguiManager.OFJFAOGFNBD.Default && AFCNKFAELJK.CAEHMHJDEHC.ILIAOPELLPH && (bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.FGCFICIFPEG = AFCNKFAELJK.HFHHKHIGFJG.CGCGNAAIPCI;
		}
	}

	protected override void OFDHBJLHMGL(AVG3DPage LHKIBIICEFP)
	{
		if (!FLGBPINEHEA)
		{
			return;
		}
		if (GOBMNMAAKJH == null)
		{
			GOBMNMAAKJH = FLGBPINEHEA.gameObject.GetComponent<AVG3DUguiTextFadeTMP>();
		}
		if (GOBMNMAAKJH != null && LHKIBIICEFP.ILEMEAMLAIK)
		{
			FLGBPINEHEA.DDEJBFGDKLL();
			FLGBPINEHEA.JGHIKIBDKHL();
			if ((bool)PINICLFFDGJ)
			{
				PINICLFFDGJ.DDEJBFGDKLL();
				PINICLFFDGJ.JGHIKIBDKHL();
			}
			GOBMNMAAKJH.HBBBCLOIDPP();
		}
	}

	public override void EPAEMFLAKDN()
	{
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
	}

	public override void NIJCKENBIHJ()
	{
		base.NIJCKENBIHJ();
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.NIJCKENBIHJ();
		}
		if ((bool)PINICLFFDGJ)
		{
			PINICLFFDGJ.NIJCKENBIHJ();
		}
		if (!gameObject.name.Equals(AVG3DMessageWindowManager.defaultWindowName) && rootChildren != null)
		{
			rootChildren.SetActive(value: false);
		}
		FGEKIDFIMBE = false;
	}

	public override void BABMPDNKPJF(bool JLDANEKNAAH)
	{
		IGGOPKPLDMH = () =>
		{
		};
		base.BABMPDNKPJF(JLDANEKNAAH);
		if (JLDANEKNAAH)
		{
			if (FLGBPINEHEA != null && FLGBPINEHEA.gameObject.activeInHierarchy)
			{
				FLGBPINEHEA.MEGBENKDIPG("");
				FLGBPINEHEA.JGHIKIBDKHL(FEPNJMNBFFD: true);
			}
			if (PINICLFFDGJ != null && PINICLFFDGJ.gameObject.activeInHierarchy)
			{
				PINICLFFDGJ.MEGBENKDIPG("");
				PINICLFFDGJ.JGHIKIBDKHL(FEPNJMNBFFD: true);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = gameObject.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BIIPPGBBICM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AVG3DBlackText");
	}

	public override void FANBMNGPLKC()
	{
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.FANBMNGPLKC();
		}
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.EKELMLFAEFL();
		}
	}

	public override void FAGHHFMMNLH(AVG3DMessageWindowManager CJDHCHDNDEG)
	{
		base.FAGHHFMMNLH(CJDHCHDNDEG);
		if ((bool)FLGBPINEHEA)
		{
			NBKJLOJDEAA = FLGBPINEHEA.LFPLAOOIIHC;
		}
		if ((bool)PINICLFFDGJ)
		{
			GGMFDFEMGBK = PINICLFFDGJ.LFPLAOOIIHC;
		}
		CABFAEFNFJI();
		CPDJGDLPEBI = BIIPPGBBICM;
		NIJCKENBIHJ();
	}

	public override void JMKFLBPPBNB(PJKAAPKBLLK CMGLDOCGDEA, float FBCEBIKDDKE = 0f)
	{
		if ((bool)FLGBPINEHEA)
		{
			FLGBPINEHEA.AEEJFHGELBC(CMGLDOCGDEA.ODABMLGKIBL, FBCEBIKDDKE);
			if (GOBMNMAAKJH == null)
			{
				GOBMNMAAKJH = FLGBPINEHEA.gameObject.GetComponent<AVG3DUguiTextFadeTMP>();
			}
			if (GOBMNMAAKJH != null)
			{
				GOBMNMAAKJH.OMPKOFAEFDO = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG();
			}
		}
		if ((bool)PINICLFFDGJ)
		{
			PINICLFFDGJ.NCLCMIPCIAI((CMGLDOCGDEA.IDBHMFEEAAF == "###") ? "" : CMGLDOCGDEA.IDBHMFEEAAF, FBCEBIKDDKE);
		}
		JIBFIJMGOII jIBFIJMGOII = readColorMode;
		if (jIBFIJMGOII != JIBFIJMGOII.None && jIBFIJMGOII == JIBFIJMGOII.Change)
		{
			if ((bool)FLGBPINEHEA)
			{
				FLGBPINEHEA.LFPLAOOIIHC = (AFCNKFAELJK.HFHHKHIGFJG.LHEMLGHEDHP() ? readColor : NBKJLOJDEAA);
			}
			if ((bool)PINICLFFDGJ)
			{
				PINICLFFDGJ.LFPLAOOIIHC = (AFCNKFAELJK.HFHHKHIGFJG.LHEMLGHEDHP() ? readColor : GGMFDFEMGBK);
			}
		}
	}
}
