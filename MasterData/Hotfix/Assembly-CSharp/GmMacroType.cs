using System;
using GF2.GM;
using UnityEngine;
using UnityEngine.UI;

public sealed class GmMacroType : MonoBehaviour
{
	[SerializeField]
	private Button _button;

	[SerializeField]
	private Text _txtMacroType;

	private Action<string> LCFOKDFLPPJ;

	public void KFEHMMKEJLO(Action<string> JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	public void LPGHBBNLIFA(string PAPJDGEPNMB)
	{
		_txtMacroType.text = PAPJDGEPNMB;
		_button.onClick.AddListener(PCDBCFPBPPH);
		gameObject.SetActive(value: true);
	}

	private void OBBPEIDDDJD()
	{
		ExcelGmPanel.Intance.IPAOIGGKCGA(_txtMacroType.text);
	}

	private void PCDBCFPBPPH()
	{
		LCFOKDFLPPJ?.Invoke(_txtMacroType.text);
	}

	public GmMacroType()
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

	public void JHPAPPNHABH(string IMPANHNACCG)
	{
		_txtMacroType.text = IMPANHNACCG;
		_button.onClick.AddListener(OBBPEIDDDJD);
		gameObject.SetActive(value: true);
	}
}
