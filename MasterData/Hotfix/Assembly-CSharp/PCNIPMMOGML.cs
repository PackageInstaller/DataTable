using UnityEngine;
using XLua.LuaUiBind;

public class PCNIPMMOGML
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform FAAIFEOOCOG;

	private RectTransform DGAABEDEKJC;

	private RectTransform FCCGHLCGEBF;

	private RectTransform PHGGEODEFHL;

	private RectTransform CJGCKPGHMJH;

	private RectTransform DHJBJDFDGGO;

	private RectTransform FNMOEOJHBFC;

	private RectTransform FKFJFMBHEML;

	private RectTransform GECOEHONMFC;

	private RectTransform CPIOKAJCCIB;

	private RectTransform JKGFPEAMHJH;

	private RectTransform OKAMIDHGEDE;

	private GFPSNavigableGrid FNCHDFLMKFB;

	public RectTransform IPMANPEHFHB => FAAIFEOOCOG;

	public RectTransform OGNMENKIENP => DGAABEDEKJC;

	public RectTransform INODEPNDANC => FCCGHLCGEBF;

	public RectTransform POBIIJJBFAN => PHGGEODEFHL;

	public RectTransform JAIEIDKCBCO => CJGCKPGHMJH;

	public RectTransform NIDDBGMIHNL => DHJBJDFDGGO;

	public RectTransform LKKFBJMLGOL => FNMOEOJHBFC;

	public RectTransform CBOKEEKHNJB => FKFJFMBHEML;

	public RectTransform GEHCOJGOIJE => GECOEHONMFC;

	public RectTransform BMFJJPHDPPN => CPIOKAJCCIB;

	public RectTransform NDAAGABNOLK => JKGFPEAMHJH;

	public RectTransform CPAJDHMFDJP => OKAMIDHGEDE;

	public GFPSNavigableGrid FLCPHOFCEGM => FNCHDFLMKFB;

	public void EPCECPPLHCO(NDLPBGGFIIO.BMIKAFKBLKO GDOKHMHOCKH)
	{
		FLCPHOFCEGM.focusMode = GDOKHMHOCKH;
	}

	public void PJEMKGCDFIG()
	{
		FLCPHOFCEGM.PJEMKGCDFIG();
	}

	public void HPLJKFPDDLE(Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		FLCPHOFCEGM.BPJPIHBMKKP(CKFNLEDBAAG, MJCHDMEICGH);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void DOOGIMJCHOP(NDLPBGGFIIO.APACANAFENH NKLIJLGKFLE)
	{
		FLCPHOFCEGM.DOOGIMJCHOP(NKLIJLGKFLE);
	}

	public PCNIPMMOGML(Transform IIHMKDNGOAA)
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
		FAAIFEOOCOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mComSlotOne");
		DGAABEDEKJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mComSlotTwo");
		FCCGHLCGEBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mComSlotThree");
		PHGGEODEFHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mShareSlotOne");
		CJGCKPGHMJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mShareSlotTwo");
		DHJBJDFDGGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mShareSlotThree");
		FNMOEOJHBFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mExtraSlot");
		FKFJFMBHEML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDot");
		GECOEHONMFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnEmpty");
		CPIOKAJCCIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon1");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
		OKAMIDHGEDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mLoveSlot");
		FNCHDFLMKFB = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpSet");
	}
}
