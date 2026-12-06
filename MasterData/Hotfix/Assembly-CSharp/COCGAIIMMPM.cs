using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COCGAIIMMPM
{
	private RectTransform ECKKFNNPDFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton KIDDOPIOFLH;

	private GFButton GDAFPBPJKPG;

	private RectTransform JLFMKANJOLI;

	public RectTransform MJNHLHOIFMD
	{
		get
		{
			if (ECKKFNNPDFE == null)
			{
				ECKKFNNPDFE = IIOABMACGMK.GetComponent<RectTransform>();
			}
			return ECKKFNNPDFE;
		}
	}

	public void LLDCOAPMJCI(bool IDJOLHPECMD)
	{
		GDAFPBPJKPG.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public COCGAIIMMPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GOFECCKNCBK(UnityAction JJKNCOLEFOO)
	{
		GDAFPBPJKPG.ABKMCKCGHPF(JJKNCOLEFOO);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KIDDOPIOFLH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Handmade_SculptureEdititem");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		JLFMKANJOLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Handmade");
	}

	public void EADEJGFFEEP(Vector2Int AIGIHCNDCGL)
	{
		JLFMKANJOLI.sizeDelta = new Vector2((float)AIGIHCNDCGL.x * 50f, (float)AIGIHCNDCGL.y * 50f);
	}
}
