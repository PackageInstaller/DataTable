using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace AVG3DSystem;

public class AVG3DUguiSelectionTMP : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class OLHCIDLOLDF
	{
		public Action<AVG3DUguiSelectionTMP> ButtonClickedEvent;

		public AVG3DUguiSelectionTMP _003C_003E4__this;

		internal void PDBCHIGAAGO(GameObject go)
		{
			ButtonClickedEvent(_003C_003E4__this);
		}

		public OLHCIDLOLDF()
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

	public Text text;

	protected JCDIBFCJHKA DMLAAAJAFLL;

	public AVG3DTextMeshProNovelText textMeshPro;

	public JCDIBFCJHKA MDOEPDEILIN => DMLAAAJAFLL;

	public AVG3DUguiSelectionTMP()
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

	public void LPGHBBNLIFA(JCDIBFCJHKA DMLAAAJAFLL, Action<AVG3DUguiSelectionTMP> NHDKOLJELPL)
	{
		OLHCIDLOLDF CS_0024_003C_003E8__locals4 = new OLHCIDLOLDF();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		textMeshPro.MEGBENKDIPG(DMLAAAJAFLL.ODABMLGKIBL);
		MHCKECCEIAH.DCCGIKDBLPO(GetComponent<Button>()).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}
}
