using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPBGLIHLOCK
{
	private Transform BDPENFDOCPE;

	private LuaBindingNew GBHFPGOGBNO;

	private Transform KIPJNKJNOFM;

	private Transform EDFAHEHHLAG;

	private Image PJFJBPBMIKK;

	private Image EOKJNCEAJNN;

	private TextImgColorList ONBFGENMEHO;

	private TextImgColorList MNJBHPFJBJK;

	public void PKBKGFGNFBL(DJPFBGFCPHG.LIKPMHEOGHO PAPJDGEPNMB)
	{
		Sprite sprite = APCFNMEIDEM.GNJPECGNGKP(Singleton<DJPFBGFCPHG>.Instance.JGELNMPEDIB(PAPJDGEPNMB));
		PJFJBPBMIKK.sprite = sprite;
		bool flag = PAPJDGEPNMB == DJPFBGFCPHG.LIKPMHEOGHO.Monster;
		PJFJBPBMIKK.color = ONBFGENMEHO.ImageColor.get_Item((!flag) ? 1 : 0);
		EOKJNCEAJNN.color = MNJBHPFJBJK.ImageColor.get_Item((!flag) ? 1 : 0);
	}

	public void PJLLJJMAMCD(bool JJGCJDLBELD)
	{
		EOKJNCEAJNN.KJKHOEOBEPE(JJGCJDLBELD);
	}

	public EPBGLIHLOCK(Transform PPJGFEAOAKE)
	{
		BDPENFDOCPE = PPJGFEAOAKE;
		AMNNGGBBCAD();
		PJLLJJMAMCD(JJGCJDLBELD: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void AMNNGGBBCAD()
	{
		GBHFPGOGBNO = BDPENFDOCPE.GetComponent<LuaBindingNew>();
		KIPJNKJNOFM = GBHFPGOGBNO.GMBACJEEACH<RectTransform>("mTrans_Resource");
		EDFAHEHHLAG = GBHFPGOGBNO.GMBACJEEACH<RectTransform>("mTrans_IconUp");
		PJFJBPBMIKK = KIPJNKJNOFM.GetComponent<Image>();
		EOKJNCEAJNN = EDFAHEHHLAG.GetComponent<Image>();
		ONBFGENMEHO = KIPJNKJNOFM.GetComponent<TextImgColorList>();
		MNJBHPFJBJK = EDFAHEHHLAG.GetComponent<TextImgColorList>();
	}

	public void NALMLFBHNBK()
	{
		if ((bool)BDPENFDOCPE)
		{
			Object.Destroy(BDPENFDOCPE.gameObject);
		}
	}
}
