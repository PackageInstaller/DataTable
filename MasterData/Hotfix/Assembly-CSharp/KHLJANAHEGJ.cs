using UnityEngine;
using XLua.LuaUiBind;

public class KHLJANAHEGJ
{
	private RectTransform OIBCGBEALHF;

	private Vector2 PPKIGPIGBBO = new Vector2(0f, 50f);

	public bool AOJLKMGGJCD = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public void MHEEICBDOEE()
	{
		AOJLKMGGJCD = false;
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
	}

	public void FADKNEGGNHE(RectTransform AMLENMNDHHA)
	{
		if (AOJLKMGGJCD)
		{
			OIBCGBEALHF.anchoredPosition = AMLENMNDHHA.anchoredPosition + PPKIGPIGBBO;
		}
	}

	public KHLJANAHEGJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OIBCGBEALHF = IIOABMACGMK.GetComponent<RectTransform>();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		AOJLKMGGJCD = IDJOLHPECMD;
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
