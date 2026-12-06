using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CDPMDHEOPBE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LHLAOGDNMDK;

	private RectTransform AOHGEHJBADH;

	private RectTransform HDNOCBKKKCH;

	private GFButton LGIJLGKEHGO;

	public void BFGDLCJNHGK()
	{
		bool flag = Singleton<ELCLECKEIGP>.Instance.PEHFMEODGDJ;
		bool jLDANEKNAAH = Singleton<ELCLECKEIGP>.Instance.MAEHBIDPLCO;
		LHLAOGDNMDK.KJKHOEOBEPE(!flag);
		AOHGEHJBADH.KJKHOEOBEPE(flag);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public CDPMDHEOPBE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = JPLLPPLDEHD;
		BFGDLCJNHGK();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LHLAOGDNMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconNo");
		AOHGEHJBADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconEffect");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JPLLPPLDEHD(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}
}
