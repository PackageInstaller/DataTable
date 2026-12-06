using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NJHEFILLPKA
{
	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public Text DCLHIBHKHKB;

	public Text ALECGJNLLNK;

	public RectTransform MKLLFHOCHEB;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	public NJHEFILLPKA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FJCKNDEFDKB(string LOFOELMBDBM, string IMBDBDFDNLH)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		ALECGJNLLNK.text = IMBDBDFDNLH;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public void GEDICHJCIBN(bool KGLHBNLBMMA)
	{
		MKLLFHOCHEB.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
