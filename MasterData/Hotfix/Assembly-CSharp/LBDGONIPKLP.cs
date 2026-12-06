using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBDGONIPKLP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Text ALECGJNLLNK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(uint IKINDMLGBGA, uint LALKNDJHFJA)
	{
		KFCFAKPNHCD dataById = LKPKEOCIFAI.MIAOCKOGLPP.GetDataById(LALKNDJHFJA);
		if (dataById != null)
		{
			BALPIFAECBK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		EGAEFMHBKFJ eGAEFMHBKFJ = Singleton<CCIBFPNNJGO>.Instance.PKBHFINDGGO(IKINDMLGBGA);
		if (eGAEFMHBKFJ != null)
		{
			switch (LALKNDJHFJA)
			{
			case 39u:
				ALECGJNLLNK.text = Singleton<IKLGPGLPCHM>.Instance.DKHFKJDMNIM(eGAEFMHBKFJ.IMMJDDPMPDO);
				break;
			case 7u:
				ALECGJNLLNK.text = Singleton<IKLGPGLPCHM>.Instance.FEDPANHGHNG(eGAEFMHBKFJ.IMMJDDPMPDO).ToString();
				break;
			default:
			{
				float f = eGAEFMHBKFJ.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG((OAHBCEPFCAL)LALKNDJHFJA);
				ALECGJNLLNK.text = Mathf.RoundToInt(f).ToString();
				break;
			}
			}
		}
	}

	public LBDGONIPKLP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
