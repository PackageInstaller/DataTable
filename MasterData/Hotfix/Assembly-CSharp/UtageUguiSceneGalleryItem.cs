using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiSceneGalleryItem")]
public class UtageUguiSceneGalleryItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MADINEBLFAH
	{
		public Action<UtageUguiSceneGalleryItem> ButtonClickedEvent;

		public UtageUguiSceneGalleryItem _003C_003E4__this;

		public MADINEBLFAH()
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

	public AdvUguiLoadGraphicFile texture;

	public Text title;

	protected AdvSceneGallerySettingData DMLAAAJAFLL;

	public AdvSceneGallerySettingData MDOEPDEILIN => DMLAAAJAFLL;

	public UtageUguiSceneGalleryItem()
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

	public virtual void LPGHBBNLIFA(AdvSceneGallerySettingData DMLAAAJAFLL, Action<UtageUguiSceneGalleryItem> NHDKOLJELPL, AdvSystemSaveData EBOIAHKFCNG)
	{
		MADINEBLFAH CS_0024_003C_003E8__locals4 = new MADINEBLFAH();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		Button component = GetComponent<Button>();
		component.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
		if (!(component.interactable = EBOIAHKFCNG.GalleryData.CheckSceneLabels(DMLAAAJAFLL.ScenarioLabel)))
		{
			texture.gameObject.SetActive(value: false);
			if ((bool)title)
			{
				title.text = "";
			}
			return;
		}
		texture.gameObject.SetActive(value: true);
		texture.LoadTextureFile(DMLAAAJAFLL.ThumbnailPath);
		if ((bool)title)
		{
			title.text = DMLAAAJAFLL.LocalizedTitle;
		}
	}
}
