using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKILADIJJOL
{
	private Transform ANNODICGOOG;

	private Text HMLPJCEMENG;

	private Text CKEDDLDMIKI;

	private Text ODGBOOADJAA;

	private Transform EMKEFNHDHLD;

	private Text PDFMLOAFJOJ;

	private CMNMBFLLOEL KNKEFLJCLKK;

	public void AFKPNNBBFNP(bool IDJOLHPECMD, FMFIMPKJNHH LKALAAJENMF = null, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		if (LKALAAJENMF == null)
		{
			IDJOLHPECMD = false;
		}
		if (KNKEFLJCLKK == null)
		{
			KNKEFLJCLKK = new CMNMBFLLOEL(ANNODICGOOG.gameObject, BNNFHJFCMOF: false);
		}
		if (IDJOLHPECMD)
		{
			KNKEFLJCLKK.FJCKNDEFDKB(HFHBKAIPEHN);
		}
		else
		{
			KNKEFLJCLKK.AKPGFBCHOBE(GJNONNLBMBE);
		}
		if (LKALAAJENMF != null && LKALAAJENMF.JKDMMMKNMEF != null && LKALAAJENMF.JKDMMMKNMEF.OJPMAGHMKCH != null)
		{
			DNKEIPBGLHF dataById = LKPKEOCIFAI.KMDCDIKJBJO.GetDataById(LKALAAJENMF.JKDMMMKNMEF.OJPMAGHMKCH.AGIJNBHAPMJ);
			if (dataById != null)
			{
				HMLPJCEMENG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(dataById.GFDNJKLMELG).EIMFKKINHMG);
				CKEDDLDMIKI.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(dataById.DHMFJLPJPFC).EIMFKKINHMG);
			}
		}
	}

	public IKILADIJJOL(GameObject INHIAHGFODG, Transform NKHNOBNKIEO)
	{
		ANNODICGOOG = Object.Instantiate(INHIAHGFODG, NKHNOBNKIEO, worldPositionStays: false).transform;
		LuaBindingNew component = ANNODICGOOG.GetComponent<LuaBindingNew>();
		HMLPJCEMENG = component.GMBACJEEACH<Text>("mText_Name");
		CKEDDLDMIKI = component.GMBACJEEACH<Text>("mText_Des");
		ODGBOOADJAA = component.GMBACJEEACH<Text>("mText_Type");
		ANNODICGOOG.gameObject.SetActive(value: false);
		ODGBOOADJAA.gameObject.SetActive(value: false);
	}

	public void NKHMEOPGCDC(bool IDJOLHPECMD, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		if (KNKEFLJCLKK == null)
		{
			KNKEFLJCLKK = new CMNMBFLLOEL(ANNODICGOOG.gameObject, BNNFHJFCMOF: false);
		}
		if (IDJOLHPECMD)
		{
			KNKEFLJCLKK.FJCKNDEFDKB(HFHBKAIPEHN);
		}
		else
		{
			KNKEFLJCLKK.AKPGFBCHOBE(GJNONNLBMBE);
		}
	}
}
