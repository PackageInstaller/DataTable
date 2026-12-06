using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNPJHJNKBOB
{
	private const string KPKNOKNFCNO = "UIRes/Atlas/ES/Setting/";

	[CompilerGenerated]
	private DEGGELNAKJC BPIDOPKGMCK__BackingField;

	private Action<DEGGELNAKJC> ADMKKKHHHOK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	public DEGGELNAKJC BFPDEPBEOAK
	{
		[CompilerGenerated]
		get
		{
			return BPIDOPKGMCK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPIDOPKGMCK__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(DEGGELNAKJC GDOKHMHOCKH, string LOFOELMBDBM, Action<DEGGELNAKJC> FAPMMFAGJFE)
	{
		BFPDEPBEOAK = GDOKHMHOCKH;
		ADMKKKHHHOK = FAPMMFAGJFE;
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM ?? string.Empty;
		}
		OGECLIAFPGD();
	}

	public void MHEEICBDOEE()
	{
		if (!(IIOABMACGMK == null))
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OGECLIAFPGD()
	{
		if (!(GCLAMIDCKEG == null))
		{
			string text = GAKBLIBPPBO(BFPDEPBEOAK);
			if (!string.IsNullOrEmpty(text))
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/ES/Setting/" + text));
			}
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (BHMBNPHKLKN != null)
		{
			BHMBNPHKLKN.interactable = !AEGBDPPNNHC;
		}
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		ADMKKKHHHOK?.Invoke(BFPDEPBEOAK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private static string GAKBLIBPPBO(DEGGELNAKJC GDOKHMHOCKH)
	{
		return GDOKHMHOCKH switch
		{
			DEGGELNAKJC.NoviceMode => "Img_ESSetting_MobileMode_3", 
			DEGGELNAKJC.DefaultMode => "Img_ESSetting_MobileMode_2", 
			DEGGELNAKJC.CustomMode => "Img_ESSetting_MobileMode_1", 
			_ => null, 
		};
	}

	public BNPJHJNKBOB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (BHMBNPHKLKN != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = CJCNLDHHCFA;
		}
	}
}
