using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHLKAJLBPEP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GEIFCKJDGPP;

	private Text IFFIJMAAMDL;

	private Text IGALKHHMKNF;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GEIFCKJDGPP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_InvestigationType");
		IFFIJMAAMDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InvestigationName");
		IGALKHHMKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InvestigationPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BOLDOAELIBI(Sprite HJANMMINPGN, string LOFOELMBDBM, string IMBDBDFDNLH)
	{
		GEIFCKJDGPP.sprite = HJANMMINPGN;
		IFFIJMAAMDL.text = LOFOELMBDBM;
		IGALKHHMKNF.text = IMBDBDFDNLH;
	}

	public void MHEEICBDOEE()
	{
	}

	public OHLKAJLBPEP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
