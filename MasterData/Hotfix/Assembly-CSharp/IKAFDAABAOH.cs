using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKAFDAABAOH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	public void PKBKGFGNFBL(int LMOJOLOLOCJ)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ALECGJNLLNK.text = $"{LMOJOLOLOCJ:D2}";
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public IKAFDAABAOH(Transform NMMILDIJDLE)
	{
		Transform transform = Object.Instantiate(NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().childItem);
		CABFAEFNFJI(transform);
		MHCKECCEIAH.AEADHDGMMFL(transform.gameObject, NMMILDIJDLE);
	}
}
