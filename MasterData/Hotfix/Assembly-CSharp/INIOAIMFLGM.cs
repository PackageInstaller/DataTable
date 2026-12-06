using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class INIOAIMFLGM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		GAPBBEOBNKF.text = EFAOABPGIJN;
	}

	public void FJCKNDEFDKB()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
	}

	public void BNMIMODLHDJ()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public INIOAIMFLGM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MEGBENKDIPG(string.Empty);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
