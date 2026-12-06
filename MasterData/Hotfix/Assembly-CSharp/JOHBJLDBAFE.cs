using UnityEngine;
using XLua.LuaUiBind;

public class JOHBJLDBAFE
{
	public enum INNEMLMMAOL
	{
		None,
		Valid,
		Invalid,
		Disable,
		CanIn
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private TextImgColorList KIOLLLEIBEM;

	private RectTransform EMLPHFCIFHD;

	private RectTransform DPEBNIECPMO;

	public JOHBJLDBAFE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LPPAJJGAGKC(INNEMLMMAOL.None);
	}

	public void MHEEICBDOEE()
	{
	}

	public RectTransform CDKMICPOBLN()
	{
		return IIOABMACGMK.GetComponent<RectTransform>();
	}

	public void LPPAJJGAGKC(INNEMLMMAOL ILNNHDBMNMF)
	{
		EMLPHFCIFHD.KJKHOEOBEPE(ILNNHDBMNMF == INNEMLMMAOL.Disable);
		KIOLLLEIBEM.KJKHOEOBEPE(INNEMLMMAOL.Invalid == ILNNHDBMNMF || INNEMLMMAOL.Valid == ILNNHDBMNMF);
		KIOLLLEIBEM.JPMGGLICMPB((ILNNHDBMNMF == INNEMLMMAOL.Invalid) ? 1 : 0);
		DPEBNIECPMO.KJKHOEOBEPE(ILNNHDBMNMF == INNEMLMMAOL.CanIn);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KIOLLLEIBEM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ESSelTipMask");
		EMLPHFCIFHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ESSelTipBlack");
		DPEBNIECPMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ESSelTargetMask");
	}
}
