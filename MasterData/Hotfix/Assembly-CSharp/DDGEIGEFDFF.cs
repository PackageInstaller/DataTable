using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DDGEIGEFDFF
{
	private LuaBindingNew JMAFLPHDLFI;

	private Button FJIMAGJIKED;

	private Button LBLBJNNJIAD;

	private readonly Action ABNDHBLEHFF;

	private readonly Action JMLGAFBKDHH;

	public Transform IIOABMACGMK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		JMAFLPHDLFI = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FJIMAGJIKED = JMAFLPHDLFI.GMBACJEEACH<Button>("mBtn_Cancel");
		LBLBJNNJIAD = JMAFLPHDLFI.GMBACJEEACH<Button>("mBtn_Confirm");
		FJIMAGJIKED.ABKMCKCGHPF(() =>
		{
			JMLGAFBKDHH?.Invoke();
		});
		LBLBJNNJIAD.ABKMCKCGHPF(() =>
		{
			ABNDHBLEHFF?.Invoke();
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public DDGEIGEFDFF(Transform IIHMKDNGOAA, Action FFEFOLFDGBN, Action GIGPFOJDCLM)
	{
		ABNDHBLEHFF = FFEFOLFDGBN;
		JMLGAFBKDHH = GIGPFOJDCLM;
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void BCCLMGOLECO()
	{
		JMLGAFBKDHH?.Invoke();
	}

	[CompilerGenerated]
	private void LCHACBAPAMG()
	{
		ABNDHBLEHFF?.Invoke();
	}
}
