using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using XLua.LuaUiBind;

public class MFCGABBDLED
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private UIRichText BALPIFAECBK;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Des");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MFCGABBDLED(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint KFHKDLHKMLC, uint GLMHFKJLMDP, uint CJMOHNKPPKA)
	{
		if (!(BALPIFAECBK == null))
		{
			OILNKGPJIBE dataById = LKPKEOCIFAI.MENOFIGCNCJ.GetDataById(KFHKDLHKMLC, ignoreEmpty: true);
			string text = ((dataById?.ICBMOLFPHOF != null) ? dataById.ICBMOLFPHOF.EFBNCCHMFCE : string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				BALPIFAECBK.text = string.Empty;
			}
			else if (KFHKDLHKMLC == 4 || KFHKDLHKMLC == 6)
			{
				string arg = MHJIIPMGNOD.DHJJLAPENIP(GLMHFKJLMDP, CJMOHNKPPKA);
				BALPIFAECBK.text = string.Format(text, arg);
			}
			else
			{
				BALPIFAECBK.text = text;
			}
		}
	}
}
