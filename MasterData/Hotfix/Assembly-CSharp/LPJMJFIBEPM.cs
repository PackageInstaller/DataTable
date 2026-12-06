using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPJMJFIBEPM
{
	[CompilerGenerated]
	private sealed class CAJEICJDJHJ
	{
		public Action action;

		internal void BGJEEKCAHIN()
		{
			action?.Invoke();
		}

		public CAJEICJDJHJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private GFButton NIALENCKBPJ;

	private Text HEKKHOILICA;

	private Transform BDPENFDOCPE;

	public void MHEEICBDOEE()
	{
	}

	public void OCJHPGDFPFE(bool FMDHHEJLPML)
	{
		NIALENCKBPJ.interactable = !FMDHHEJLPML;
	}

	public void BBMFFFNGJKJ(Action EKKHGACDHMG)
	{
		CAJEICJDJHJ CS_0024_003C_003E8__locals2 = new CAJEICJDJHJ();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		NIALENCKBPJ.LIBEDOBEFKF();
		NIALENCKBPJ.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals2.action?.Invoke();
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NIALENCKBPJ = component.GMBACJEEACH<GFButton>("mBtn_Root");
		HEKKHOILICA = component.GMBACJEEACH<Text>("mText_Name");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(45001);
			break;
		case 1:
			HEKKHOILICA.text = HOMJKCMHFCE.OEFJKLGKDEC(45002);
			break;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public LPJMJFIBEPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
