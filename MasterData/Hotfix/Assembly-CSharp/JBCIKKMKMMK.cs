using UnityEngine;
using XLua.LuaUiBind;

public class JBCIKKMKMMK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform JODMNCLGLJF;

	public JBCIKKMKMMK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(Vector3 ACCPPFCJFKG)
	{
		IIOABMACGMK.localPosition = ACCPPFCJFKG * 260f;
		float num = Vector3.SignedAngle(Vector3.right, ACCPPFCJFKG, Vector3.forward);
		JODMNCLGLJF.localEulerAngles = new Vector3(0f, 0f, num + 90f);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JODMNCLGLJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpArrow");
	}
}
