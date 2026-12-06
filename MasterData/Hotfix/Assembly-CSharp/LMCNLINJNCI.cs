using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LMCNLINJNCI : JJJIPEBLKII
{
	public const int BBDFEAJMMJH = 390;

	private const float DELDIGKKPPD = 0.4f;

	public ScrollRect JCDPLPCPPDA;

	public RectTransform KDEPKECOCBC;

	public RectTransform DINDAOHBCBO;

	public RectTransform MNHIJJIIIKO;

	public GFButton BABCJLMOMFP;

	public LineMeshImage EBFGBBDDEIN;

	private int PJNJJOHKGHN;

	public void PBBHCANBLJG()
	{
		if (KDEPKECOCBC.localPosition.x != 0f)
		{
			UITweenManager.LCEIHKKFAJM(KDEPKECOCBC, KDEPKECOCBC.localPosition, Vector3.zero, 0.4f);
		}
	}

	public void BMFCILIFHEM()
	{
		if (KDEPKECOCBC.localPosition.x > -390f)
		{
			UITweenManager.LCEIHKKFAJM(KDEPKECOCBC, KDEPKECOCBC.localPosition, Vector3.left * 390f, 0.4f);
		}
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JCDPLPCPPDA = JFECKPKINIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		KDEPKECOCBC = JFECKPKINIC.GMBACJEEACH<RectTransform>("mViewPort");
		DINDAOHBCBO = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransPool");
		MNHIJJIIIKO = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransContent");
		BABCJLMOMFP = JFECKPKINIC.GMBACJEEACH<GFButton>("mBtnCancelDetail");
		EBFGBBDDEIN = JFECKPKINIC.GMBACJEEACH<LineMeshImage>("mImg_Lines");
	}

	public void AFOLDBNILBC(bool OIJLMOBCFBF, bool EPHDGMPGDKG)
	{
		if (OIJLMOBCFBF)
		{
			if (Mathf.Abs(MNHIJJIIIKO.sizeDelta.x - (float)PJNJJOHKGHN) > 1f)
			{
				KKANKPOCELI.PADJHECFOCO(JCDPLPCPPDA, RectTransform.Axis.Horizontal, PJNJJOHKGHN, 0.4f, EPHDGMPGDKG);
			}
		}
		else if (Mathf.Abs(MNHIJJIIIKO.sizeDelta.x - (float)PJNJJOHKGHN - 390f) > 1f)
		{
			KKANKPOCELI.PADJHECFOCO(JCDPLPCPPDA, RectTransform.Axis.Horizontal, PJNJJOHKGHN + 390, 0.4f, EPHDGMPGDKG);
		}
	}

	public void HCDOEMAJJKD(int MICLJJNHJEA)
	{
		PJNJJOHKGHN = MICLJJNHJEA;
		MNHIJJIIIKO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, MICLJJNHJEA);
	}
}
