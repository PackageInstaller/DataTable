using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiCgGalleryItem")]
public class UtageUguiCgGalleryItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PKPJLCKANPO
	{
		public Action<UtageUguiCgGalleryItem> ButtonClickedEvent;

		public UtageUguiCgGalleryItem _003C_003E4__this;

		internal void PDBCHIGAAGO()
		{
			ButtonClickedEvent(_003C_003E4__this);
		}

		public PKPJLCKANPO()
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

	public AdvUguiLoadGraphicFile texture;

	public Text count;

	private AdvCgGalleryData DMLAAAJAFLL;

	public AdvCgGalleryData MDOEPDEILIN => DMLAAAJAFLL;

	public UtageUguiCgGalleryItem()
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

	public virtual void LPGHBBNLIFA(AdvCgGalleryData DMLAAAJAFLL, Action<UtageUguiCgGalleryItem> NHDKOLJELPL)
	{
		PKPJLCKANPO CS_0024_003C_003E8__locals4 = new PKPJLCKANPO();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		Button component = GetComponent<Button>();
		component.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
		if (component.interactable = DMLAAAJAFLL.NumOpen > 0)
		{
			texture.gameObject.SetActive(value: true);
			texture.LoadTextureFile(DMLAAAJAFLL.ThumbnailPath);
			count.text = $"{DMLAAAJAFLL.NumOpen,2}/{DMLAAAJAFLL.NumTotal,2}";
		}
		else
		{
			texture.gameObject.SetActive(value: false);
			count.text = "";
		}
	}
}
