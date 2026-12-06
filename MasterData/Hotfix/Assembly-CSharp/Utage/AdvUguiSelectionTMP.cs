using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/TMP/UiSelection")]
public class AdvUguiSelectionTMP : AdvUguiSelection
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Action<AdvUguiSelection> ButtonClickedEvent;

		public AdvUguiSelectionTMP _003C_003E4__this;

		public _003C_003Ec__DisplayClass1_0()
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

		internal void _003CInit_003Eb__0()
		{
			ButtonClickedEvent(_003C_003E4__this);
		}
	}

	public TextMeshProNovelText textMeshPro;

	public override void Init(AdvSelection data, Action<AdvUguiSelection> ButtonClickedEvent)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = ButtonClickedEvent;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		base.data = data;
		textMeshPro.SetText(data.Text);
		GetComponent<Button>().onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
	}

	public override void OnInitSelected(Color color)
	{
		textMeshPro.Color = color;
	}
}
