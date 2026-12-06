using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TextSpeceReplace : MonoBehaviour
{
	private Text GPCFJIJNAOP;

	private const string FLBMLAHHEEL = "\u00a0";

	private void Awake()
	{
		if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.CN || GameRoot.Instance.LanguageType == DMKMMCGGAKC.ZH_TC || GameRoot.Instance.LanguageType == DMKMMCGGAKC.KO_KR || GameRoot.Instance.LanguageType == DMKMMCGGAKC.TH_TH || GameRoot.Instance.LanguageType == DMKMMCGGAKC.JA_JP)
		{
			if (GPCFJIJNAOP == null)
			{
				GPCFJIJNAOP = GetComponent<Text>();
			}
			EOLFOEAEOGI();
			GPCFJIJNAOP.RegisterDirtyVerticesCallback(EOLFOEAEOGI);
		}
	}

	public TextSpeceReplace()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void EOLFOEAEOGI()
	{
		if (GPCFJIJNAOP.text.Contains(" "))
		{
			GPCFJIJNAOP.text = GPCFJIJNAOP.text.Replace(" ", "\u00a0");
		}
	}
}
