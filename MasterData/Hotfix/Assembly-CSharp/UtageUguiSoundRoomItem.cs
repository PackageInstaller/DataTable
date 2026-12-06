using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiSoundRoomItem")]
public class UtageUguiSoundRoomItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CHPHIMAGNBB
	{
		public Action<UtageUguiSoundRoomItem> ButtonClickedEvent;

		public UtageUguiSoundRoomItem _003C_003E4__this;

		internal void PDBCHIGAAGO()
		{
			ButtonClickedEvent(_003C_003E4__this);
		}

		public CHPHIMAGNBB()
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

	public Text title;

	protected AdvSoundSettingData DMLAAAJAFLL;

	public AdvSoundSettingData MDOEPDEILIN => DMLAAAJAFLL;

	public virtual void LPGHBBNLIFA(AdvSoundSettingData DMLAAAJAFLL, Action<UtageUguiSoundRoomItem> NHDKOLJELPL, int JFDBEBMJNEE)
	{
		CHPHIMAGNBB CS_0024_003C_003E8__locals4 = new CHPHIMAGNBB();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		title.text = DMLAAAJAFLL.Title;
		GetComponent<Button>().onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
	}

	public UtageUguiSoundRoomItem()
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
