using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[RequireComponent(typeof(Button))]
[AddComponentMenu("Utage/TemplateUI/UtageUguiSaveLoadItem")]
public class UtageUguiSaveLoadItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NNJLAJDAPMB
	{
		public Action<UtageUguiSaveLoadItem> ButtonClickedEvent;

		public UtageUguiSaveLoadItem _003C_003E4__this;

		public NNJLAJDAPMB()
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

	public Text no;

	public Text date;

	public RawImage captureImage;

	public Texture2D autoSaveIcon;

	public string textEmpty = "Empty";

	protected Button IGFOELMFLOP;

	protected AdvSaveData DMLAAAJAFLL;

	protected int JFDBEBMJNEE;

	protected Color LNNMEEKNGNH;

	public AdvSaveData MDOEPDEILIN => DMLAAAJAFLL;

	public int JGHOMMNALCB => JFDBEBMJNEE;

	public virtual void OOBMAFNFHCM(bool CPIKHNDNKLI)
	{
		no.text = $"No.{JFDBEBMJNEE,3}";
		if (DMLAAAJAFLL.IsSaved)
		{
			if (DMLAAAJAFLL.Type == AdvSaveData.SaveDataType.Auto || DMLAAAJAFLL.Texture == null)
			{
				if (DMLAAAJAFLL.Type == AdvSaveData.SaveDataType.Auto && autoSaveIcon != null)
				{
					captureImage.texture = autoSaveIcon;
					captureImage.color = Color.white;
				}
				else
				{
					captureImage.texture = null;
					captureImage.color = Color.black;
				}
			}
			else
			{
				captureImage.texture = DMLAAAJAFLL.Texture;
				captureImage.color = Color.white;
			}
			text.text = DMLAAAJAFLL.Title;
			date.text = UtageToolKit.DateToStringJp(DMLAAAJAFLL.Date);
			IGFOELMFLOP.interactable = true;
		}
		else
		{
			text.text = textEmpty;
			date.text = "";
			IGFOELMFLOP.interactable = CPIKHNDNKLI;
		}
		if (DMLAAAJAFLL.Type == AdvSaveData.SaveDataType.Auto)
		{
			no.text = "Auto";
			if (CPIKHNDNKLI)
			{
				IGFOELMFLOP.interactable = false;
			}
		}
	}

	protected virtual void OnDestroy()
	{
		if (captureImage != null && captureImage.texture != null)
		{
			captureImage.texture = null;
		}
	}

	public virtual void LPGHBBNLIFA(AdvSaveData DMLAAAJAFLL, Action<UtageUguiSaveLoadItem> NHDKOLJELPL, int JFDBEBMJNEE, bool CPIKHNDNKLI)
	{
		NNJLAJDAPMB CS_0024_003C_003E8__locals4 = new NNJLAJDAPMB();
		CS_0024_003C_003E8__locals4.ButtonClickedEvent = NHDKOLJELPL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		IGFOELMFLOP = GetComponent<Button>();
		IGFOELMFLOP.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.ButtonClickedEvent(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
		OOBMAFNFHCM(CPIKHNDNKLI);
	}
}
