using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKJCBLLPJKL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image IFJAPIDJFEP;

	private GFButton GPFFHNKNCMF;

	public AKJCBLLPJKL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GPFFHNKNCMF.interactable = false;
	}

	public void NEKNJFDNGGJ(uint JDIOPLGDMBD)
	{
		ANADPOOBMNK dataById = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(JDIOPLGDMBD);
		if (dataById != null)
		{
			IFJAPIDJFEP.sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById.HJANMMINPGN);
		}
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IFJAPIDJFEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Buff");
		GPFFHNKNCMF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GuildWarWorldQuestBuffItem");
	}
}
