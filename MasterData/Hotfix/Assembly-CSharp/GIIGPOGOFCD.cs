using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIIGPOGOFCD : IOBHBNNDEEP
{
	private Image GCLAMIDCKEG;

	public override string MOLMKCBPIAH => "RollBtn";

	public void HACMGHNIMIE(Sprite HJANMMINPGN)
	{
		if (!(GCLAMIDCKEG == null))
		{
			GCLAMIDCKEG.sprite = HJANMMINPGN;
		}
	}

	public GIIGPOGOFCD(GFButton ILBHDFODPJI)
	{
		ILBHDFODPJI.GetComponent<LuaBindingNew>().DEEGNNPPAOH<Image>("mImg_Icon", out GCLAMIDCKEG);
	}

	public override Type OCJLBJGBANC()
	{
		return typeof(HINMPCMOEGM);
	}

	public override string[] IIPICIKGKGI()
	{
		/*Error: Read out of bounds.*/;
	}
}
