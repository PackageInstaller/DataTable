using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMLMBLCBKME : EJFAGBGLCJM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	public override void DBBPPHOCLEC()
	{
		AGHHMENBCAK(HJPAABGGOED == OCIEHHIFJED.GuildQuest);
		if (HJPAABGGOED == OCIEHHIFJED.GuildQuest)
		{
			DHEFFNPAPKL dataById = LKPKEOCIFAI.HFDKJKIIHHK.GetDataById(Singleton<BGOLELMCJCK>.Instance.BJJDGJBHGNC);
			if (dataById != null)
			{
				IOJBJAMMPDH.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.IEELGIJIDAL);
			}
		}
	}

	public JMLMBLCBKME(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public new void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
