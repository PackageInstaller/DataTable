using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBLJEEFFPIE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image AEIEEMMGPFA;

	private Text DCLHIBHKHKB;

	private Text JNIFLDMOINM;

	private RectTransform LBJAMBJGDIO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(uint INOOHKKLAAB)
	{
		CENFLCBEMEH dataById = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(INOOHKKLAAB);
		MNBCNOONEKO dataById2 = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(dataById.DGOKKNPPEGN);
		DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		AEIEEMMGPFA.sprite = APCFNMEIDEM.IDCLFCHCJHK("WeaponPart", dataById2.HOLIGFLIEDK);
		EEEDIEHKNPC hEPFGNFKAMD = new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L);
		string text = EOICOPLMKAL.JGDNDCLHBNO(dataById2.APBCANINJON.First().Value, null, hEPFGNFKAMD);
		JNIFLDMOINM.text = text;
	}

	public PBLJEEFFPIE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEIEEMMGPFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeponPart");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
	}
}
