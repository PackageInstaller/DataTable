using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

namespace DarkSpace.AVG;

public class DzAdvUguiSelectionTMP : DzAdvUguiSelection
{
	[CompilerGenerated]
	private sealed class PKFDJNAMFNE
	{
		public Action<DzAdvUguiSelection> ButtonClickedEvent;

		public DzAdvUguiSelectionTMP _003C_003E4__this;

		internal void PDBCHIGAAGO()
		{
			ButtonClickedEvent(_003C_003E4__this);
		}

		public PKFDJNAMFNE()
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

	public TextMeshProNovelText textMeshPro;

	public override void LPGHBBNLIFA(JCIAMGCFHOD DMLAAAJAFLL, Action<DzAdvUguiSelection> NHDKOLJELPL)
	{
		PKFDJNAMFNE CS_0024_003C_003E8__locals4 = new PKFDJNAMFNE();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		base.DMLAAAJAFLL = DMLAAAJAFLL;
		textMeshPro.SetText(DMLAAAJAFLL.ODABMLGKIBL);
		GetComponent<Button>().onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
	}

	public override void OnInitSelected(Color DEMILDDLMBN)
	{
		textMeshPro.Color = DEMILDDLMBN;
	}
}
