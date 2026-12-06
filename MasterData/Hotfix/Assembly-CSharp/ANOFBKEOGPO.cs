using System.Collections.Generic;
using UnityEngine;

public class ANOFBKEOGPO
{
	private ScrollListChild FMLMNOHLFJC;

	private List<FJNJCMMJDMB> FKOLEPHDBKA;

	public void OOBMAFNFHCM(long MGCHOMNCHKJ)
	{
		foreach (FJNJCMMJDMB item in FKOLEPHDBKA)
		{
			if (item.IEBJBCIMBDM == MGCHOMNCHKJ)
			{
				item.OOBMAFNFHCM();
			}
		}
	}

	public ANOFBKEOGPO(ScrollListChild KMJIHGABOMM)
	{
		FMLMNOHLFJC = KMJIHGABOMM;
		FKOLEPHDBKA = new List<FJNJCMMJDMB>();
	}

	public void CPJBEGADIPP()
	{
		foreach (FJNJCMMJDMB item in FKOLEPHDBKA)
		{
			item.OOBMAFNFHCM();
		}
	}

	public void MHEEICBDOEE()
	{
		foreach (FJNJCMMJDMB item in FKOLEPHDBKA)
		{
			item.MHEEICBDOEE();
		}
		FKOLEPHDBKA.Clear();
		FKOLEPHDBKA = null;
	}

	public void OKIKBDFFKDL(IBNMKMMAJFP.MMCLHPNCOOG FHMAHPLLGCK)
	{
		FJNJCMMJDMB item = new FJNJCMMJDMB(Object.Instantiate(FMLMNOHLFJC.childItem.gameObject, FMLMNOHLFJC.transform).transform, FHMAHPLLGCK);
		FKOLEPHDBKA.Add(item);
	}
}
