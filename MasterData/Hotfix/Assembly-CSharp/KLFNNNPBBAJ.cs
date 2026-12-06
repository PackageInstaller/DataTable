using UnityEngine;
using XLua.LuaUiBind;

public class KLFNNNPBBAJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GNINJDJFAND;

	public KLFNNNPBBAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AKCBOBPONFG(bool ECACABAAFDJ)
	{
		GNINJDJFAND.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNINJDJFAND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Active");
	}
}
