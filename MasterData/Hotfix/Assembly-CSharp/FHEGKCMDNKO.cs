using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FHEGKCMDNKO
{
	private Action ADMKKKHHHOK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LJIEIMLOPEI;

	private Text DCLHIBHKHKB;

	public void BIAOPJMJOEO(Action FAPMMFAGJFE)
	{
		ADMKKKHHHOK = FAPMMFAGJFE;
		if (LJIEIMLOPEI != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(LJIEIMLOPEI).onClick = (GameObject NAPOICNDPCB) =>
			{
				LFOBCGNGCPB();
			};
		}
	}

	public FHEGKCMDNKO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		ADMKKKHHHOK = null;
		if (LJIEIMLOPEI != null)
		{
			ButtonEventTriggerListener component = LJIEIMLOPEI.GetComponent<ButtonEventTriggerListener>();
			if (component != null)
			{
				component.onClick = null;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LJIEIMLOPEI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESPlayerDetailsTabItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		if (LJIEIMLOPEI != null)
		{
			LJIEIMLOPEI.interactable = !JGOFOKFGDKI;
		}
	}

	[CompilerGenerated]
	private void IMCOMAEKJLO(GameObject NAPOICNDPCB)
	{
		LFOBCGNGCPB();
	}

	private void LFOBCGNGCPB()
	{
		ADMKKKHHHOK?.Invoke();
	}
}
