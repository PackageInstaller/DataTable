using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace DarkSpace.AVG;

[AddComponentMenu("Utage/ADV/DzAdvUguiSelection")]
public class DzAdvUguiSelection : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class HLDHGNBGHCA
	{
		public Action<DzAdvUguiSelection> ButtonClickedEvent;

		public DzAdvUguiSelection _003C_003E4__this;

		public HLDHGNBGHCA()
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

		internal void PDBCHIGAAGO()
		{
			ButtonClickedEvent(_003C_003E4__this);
		}
	}

	public Text text;

	protected JCIAMGCFHOD DMLAAAJAFLL;

	public JCIAMGCFHOD MDOEPDEILIN => DMLAAAJAFLL;

	public virtual void OnInitSelected(Color DEMILDDLMBN)
	{
		text.color = DEMILDDLMBN;
	}

	public virtual void LPGHBBNLIFA(JCIAMGCFHOD DMLAAAJAFLL, Action<DzAdvUguiSelection> NHDKOLJELPL)
	{
		HLDHGNBGHCA CS_0024_003C_003E8__locals4 = new HLDHGNBGHCA();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		text.text = DMLAAAJAFLL.ODABMLGKIBL;
		GetComponent<Button>().onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
	}

	public DzAdvUguiSelection()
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
}
