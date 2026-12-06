using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NEKIOFDBNBC
{
	public Transform IIOABMACGMK;

	private Text BALPIFAECBK;

	public void AGHHMENBCAK(bool JMIBAFKJDJF)
	{
		IIOABMACGMK.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	private void AMNNGGBBCAD()
	{
		BALPIFAECBK = IIOABMACGMK.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Des");
	}

	public NEKIOFDBNBC(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		AMNNGGBBCAD();
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(string FCMKJABEDAA)
	{
		BALPIFAECBK.text = FCMKJABEDAA;
	}
}
