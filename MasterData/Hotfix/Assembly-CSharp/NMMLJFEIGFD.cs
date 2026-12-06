using TMPro;
using UnityEngine;
using XLua.LuaUiBind;

public class NMMLJFEIGFD
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private TextMeshProUGUI MDPHBEDHNFI;

	private TextMeshProUGUI BLMIMJDJCPA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Title");
		BLMIMJDJCPA = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mTextFit_Details");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public TextMeshProUGUI EMBLPBIDCMJ()
	{
		return MDPHBEDHNFI;
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public NMMLJFEIGFD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public TextMeshProUGUI HOOAGFHDCNF()
	{
		return BLMIMJDJCPA;
	}
}
