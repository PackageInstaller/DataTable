using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MainBuffDetaiItem : MonoBehaviour
{
	private GameObject CEEEGLOJAJM;

	public Image Icon;

	private Text NKNPLCAILPH;

	private Text ONCKJFFEBII;

	private Text AHFGCOFKGJM;

	private Text JOJHNELJKJN;

	private GameObject BNHJFJNDFOE;

	public void MHEEICBDOEE()
	{
		Object.Destroy(CEEEGLOJAJM);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BNHJFJNDFOE);
	}

	public void PKBKGFGNFBL(FPJOLKOMCBK OCHPJOOGPJG)
	{
		Icon.sprite = APCFNMEIDEM.EDNEPIAHFOO(OCHPJOOGPJG.KGHCBLOMOJM.LOKLNIFDLHI);
		NKNPLCAILPH.text = JPKBLHJDOAI.MEKONCAOKFG(OCHPJOOGPJG.KGHCBLOMOJM.LOFOELMBDBM);
		ONCKJFFEBII.text = OCHPJOOGPJG.NGPABPFGPOL.ToString();
		float num = Mathf.Ceil(OCHPJOOGPJG.ECPHDCOPOIK / OCHPJOOGPJG.OOFNHKBPKHK.PEGAOEDGLLN);
		string text = ((OCHPJOOGPJG.ECPHDCOPOIK > 0) ? num.ToString() : HOMJKCMHFCE.OEFJKLGKDEC(80060));
		AHFGCOFKGJM.text = text;
		JOJHNELJKJN.text = JPKBLHJDOAI.MEKONCAOKFG(OCHPJOOGPJG.KGHCBLOMOJM.JNKJGPLPKNN);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		CEEEGLOJAJM.SetActive(JLDANEKNAAH);
	}

	public MainBuffDetaiItem(Transform NMMILDIJDLE)
	{
		BNHJFJNDFOE = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/CombatMainBuffDetailItem.prefab", MOAEJIFDJCF: false);
		CEEEGLOJAJM = Object.Instantiate(BNHJFJNDFOE, NMMILDIJDLE, worldPositionStays: false);
		LuaBindingNew component = CEEEGLOJAJM.GetComponent<LuaBindingNew>();
		Icon = component.GMBACJEEACH<Image>("mIcon");
		NKNPLCAILPH = component.GMBACJEEACH<Text>("mTxtName");
		ONCKJFFEBII = component.GMBACJEEACH<Text>("mTxtNum");
		AHFGCOFKGJM = component.GMBACJEEACH<Text>("mTxtRound");
		JOJHNELJKJN = component.GMBACJEEACH<TextFit>("mTxtDes");
	}
}
