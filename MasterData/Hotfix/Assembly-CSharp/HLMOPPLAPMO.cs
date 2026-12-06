using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLMOPPLAPMO
{
	private const uint FNAACGNGMCB = 10u;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private SmoothMask JIOGBBNINNP;

	public HLMOPPLAPMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, string HJANMMINPGN)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.EIPHBBANMOD(HJANMMINPGN);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void HEFNMPNECFI(uint IMBDBDFDNLH)
	{
		IMBDBDFDNLH = math.clamp(IMBDBDFDNLH, 0u, 10u);
		JIOGBBNINNP.FillAmount = 1f * (float)IMBDBDFDNLH / 10f;
	}
}
