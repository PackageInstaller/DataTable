using System;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GF2.GM;

public sealed class GmMacroSlot : MonoBehaviour
{
	[SerializeField]
	private Button _button;

	[SerializeField]
	private TMP_Text _txtMacroName;

	private uint BKMOADKGHPN;

	private Action BIFACKGDONA;

	public GmMacroSlot()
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

	private void ONFIEELFANB(int FKIIPJDABHC)
	{
		if (FKIIPJDABHC != -1000001)
		{
			Debug.LogError("<color=red>GM命令失败!!!</color>");
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("执行<" + _txtMacroName.text + ">命令！");
			Debug.LogError("<color=red>执行<" + _txtMacroName.text + ">命令！[Server]</color>");
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		}
	}

	public void LPGHBBNLIFA(uint FHMAACMNENN, string IMPANHNACCG, Action OBCBPFPFOEO)
	{
		BKMOADKGHPN = FHMAACMNENN;
		_txtMacroName.text = IMPANHNACCG;
		BIFACKGDONA = OBCBPFPFOEO;
		_button.onClick.AddListener(PCDBCFPBPPH);
		gameObject.SetActive(value: true);
	}

	private void PCDBCFPBPPH()
	{
		if (BIFACKGDONA != null)
		{
			BIFACKGDONA();
		}
		else if (BKMOADKGHPN != 0)
		{
			JKONGOLJKAG dataById = LKPKEOCIFAI.NHGDHOPCPEA.GetDataById(BKMOADKGHPN);
			if (!string.IsNullOrWhiteSpace(dataById.CAOFBOCOPKF))
			{
				ECNFMICNNBG.CGOLMBEAJIA(dataById.CAOFBOCOPKF);
				PDOCNHDPILG.DLPJCGHFIBL("执行<" + _txtMacroName.text + ">命令！");
				Debug.LogError("<color=red>执行<" + _txtMacroName.text + ">命令！[Client]</color>");
			}
			if (!string.IsNullOrWhiteSpace(dataById.MCIGDBDIPKC))
			{
				ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
				{
					ABNGALLPOIF = BKMOADKGHPN
				}, ONFIEELFANB));
			}
		}
	}
}
