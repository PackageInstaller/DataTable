using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMAAGFEGPAC
{
	private Transform CGALHNDBCOK;

	private Text DCLHIBHKHKB;

	private static string GCOMKOMBKCD = "e84a49";

	public Transform EEICGDNBCHC => CGALHNDBCOK;

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		float num;
		if (!AMFOGCOALCN)
		{
			num = 1f;
			CGALHNDBCOK.localScale = Vector3.one * num;
			return;
		}
		float num2 = Math.Abs(1.5f - NKAPEHMHMDB.transform.position.y);
		if (num2 < 1f)
		{
			num2 = 1f;
		}
		num = 12f / num2;
		if ((double)num > 1.1)
		{
			num = 1.1f;
		}
		else if ((double)num < 0.9)
		{
			num = 0.9f;
		}
		CGALHNDBCOK.localScale = Vector3.one * num;
	}

	public void OINEFCMHPIM(string LOFOELMBDBM)
	{
		CGALHNDBCOK.name = LOFOELMBDBM;
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF, bool GJNONNLBMBE)
	{
		if (CGALHNDBCOK.gameObject.activeSelf != JMIBAFKJDJF)
		{
			CGALHNDBCOK.gameObject.SetActive(JMIBAFKJDJF);
		}
	}

	public HMAAGFEGPAC(Transform PPJGFEAOAKE)
	{
		CGALHNDBCOK = PPJGFEAOAKE;
		LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		DCLHIBHKHKB.color = OGHFECDKBND.JPDCCPKBBJJ(GCOMKOMBKCD);
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void CGANCIBEJML(bool JMIBAFKJDJF)
	{
	}
}
