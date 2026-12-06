using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPINPAAJELD
{
	public uint JLCDOMLLPCO;

	private Text BKIILIBOOFE;

	public Text NJIJNHMACJJ;

	private Transform BDPENFDOCPE;

	public void MEGBENKDIPG(int CFPDINLKEEA)
	{
		BKIILIBOOFE.text = CFPDINLKEEA.ToString();
		NJIJNHMACJJ.text = CFPDINLKEEA.ToString();
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(BDPENFDOCPE.gameObject);
	}

	public void PKBKGFGNFBL(int CFPDINLKEEA, bool MOECKBFMICD)
	{
		BKIILIBOOFE.text = CFPDINLKEEA.ToString();
		NJIJNHMACJJ.text = CFPDINLKEEA.ToString();
		BKIILIBOOFE.gameObject.SetActive(MOECKBFMICD);
		NJIJNHMACJJ.gameObject.SetActive(!MOECKBFMICD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BKIILIBOOFE = component.GMBACJEEACH<Text>("mText_Text");
		NJIJNHMACJJ = component.GMBACJEEACH<Text>("mText_Text2");
	}

	public GPINPAAJELD(Transform JOKHGFMKLHL, Transform NMMILDIJDLE)
	{
		JLCDOMLLPCO = 0u;
		Transform transform = Object.Instantiate(JOKHGFMKLHL, NMMILDIJDLE);
		CABFAEFNFJI(transform);
		transform.gameObject.SetActive(value: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
