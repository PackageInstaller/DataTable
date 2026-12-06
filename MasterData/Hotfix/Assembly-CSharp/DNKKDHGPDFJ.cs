using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNKKDHGPDFJ
{
	private Transform IIHMKDNGOAA;

	private Text PNDCIAEAIHM;

	public DNKKDHGPDFJ(Transform IIHMKDNGOAA)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PNDCIAEAIHM = component.GMBACJEEACH<Text>("mText_Tip");
	}

	public void OJBAKEJKNIO(string EFAOABPGIJN)
	{
		AGAKLCLLJEN.MEGBENKDIPG(PNDCIAEAIHM, EFAOABPGIJN);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIHMKDNGOAA);
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(IIHMKDNGOAA, ECACABAAFDJ);
	}
}
