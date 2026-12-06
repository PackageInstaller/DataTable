using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public abstract class DNBNOHPAEAN : NFCBKKLGEIJ
{
	protected PFEJOJFDBCN APGOKKJEBPC;

	private Dictionary<int, GameObject> LDEIFDJAFMC = new Dictionary<int, GameObject>();

	public PFEJOJFDBCN KEEGEAMBALG()
	{
		return APGOKKJEBPC;
	}

	protected abstract RectTransform[] DEKGJKGEPMJ();

	private void DKKBOOKHMLP(int FGGOFDJBDKM, Rect ODKMBEEDKME, DGKGADOHDMJ GLIIBAEAADG)
	{
		if (!(APGOKKJEBPC.CNNILNJDAAB == null))
		{
			int num = (int)GLIIBAEAADG.OFDHGCNOHGB;
			if (num != 5 && num != 8)
			{
				GameObject gameObject = AGAKLCLLJEN.KELFAFLJCMA(APGOKKJEBPC.CNNILNJDAAB.childItem.gameObject, APGOKKJEBPC.CNNILNJDAAB.transform);
				gameObject.SetActive(value: true);
				RectTransform component = gameObject.GetComponent<RectTransform>();
				Vector2 size = component.GetComponentInChildren<Image>().rectTransform.rect.size;
				Vector2 vector = new Vector2(2f, -2f);
				component.anchoredPosition = ODKMBEEDKME.position + new Vector2(ODKMBEEDKME.size.x - size.x / 2f, size.y / 2f) + vector;
				AGAKLCLLJEN.DEEGNNPPAOH<Text>(gameObject.GetComponent<LuaBindingNew>(), "mText_Text", out var LFMBGFBHEBI);
				LFMBGFBHEBI.text = FGGOFDJBDKM.ToString();
			}
		}
	}

	public abstract void FAOGKFLDJHC(Sprite HLNCALGHOBG);

	public void DIBFLMCFEBD(List<Rect> ENJHKCKALCP)
	{
		foreach (GameObject value in LDEIFDJAFMC.Values)
		{
			Object.Destroy(value);
		}
		LDEIFDJAFMC.Clear();
		for (int i = 0; i < ENJHKCKALCP.Count; i++)
		{
			Rect oDKMBEEDKME = ENJHKCKALCP.get_Item(i);
			int num = i + 1;
			if (DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(num, out var FDDMBOMMIPI))
			{
				if (FDDMBOMMIPI.GOCMJDDJPGB != 0 || DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic)
				{
					GameObject gameObject = null;
					GameObject gameObject2 = Object.Instantiate(FDDMBOMMIPI.JDPAIHJNFMI switch
					{
						KCBFBENBHFM.CBIDPAJAEFK.PNBKLFIKNBK.EnterState => APGOKKJEBPC.JHAKMLJMHBF.gameObject, 
						KCBFBENBHFM.CBIDPAJAEFK.PNBKLFIKNBK.EndState => APGOKKJEBPC.PECJBDHOELE.gameObject, 
						_ => APGOKKJEBPC.BLMMKICKGCM.gameObject, 
					}, APGOKKJEBPC.PEAFBEMGLIF);
					gameObject2.SetActive(value: true);
					RectTransform component = gameObject2.GetComponent<RectTransform>();
					component.sizeDelta = oDKMBEEDKME.size;
					component.anchoredPosition = oDKMBEEDKME.position;
					LDEIFDJAFMC.set_Item(num, gameObject2);
				}
				DKKBOOKHMLP(num, oDKMBEEDKME, FDDMBOMMIPI);
			}
		}
	}

	public RectTransform FALIBKKCAOD(uint GBFCHHLJPMM)
	{
		if (APGOKKJEBPC == null)
		{
			return null;
		}
		RectTransform[] array = DEKGJKGEPMJ();
		int num = Mathf.Clamp((int)(GBFCHHLJPMM - 1), 0, array.Length - 1);
		return array[num];
	}

	public abstract RectTransform LMNODPHBPNB();

	public void CKGAFAEECGE(PFEJOJFDBCN HKJJCBCNLNA)
	{
		APGOKKJEBPC = HKJJCBCNLNA;
	}
}
