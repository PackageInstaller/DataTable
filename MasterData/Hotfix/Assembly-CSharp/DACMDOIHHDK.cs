using System;
using System.Runtime.CompilerServices;
using LogEngine;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class DACMDOIHHDK
{
	[CompilerGenerated]
	private sealed class OILLFJKHALN
	{
		public Action<int> onConfirmClick;

		internal void GJMAGMJDGLE(int index)
		{
			onConfirmClick?.Invoke(index);
			ENGADFKMDHK();
		}

		public OILLFJKHALN()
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

	private static PLLBHGGGBJL MOPKDNJKDOD;

	public DACMDOIHHDK()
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

	public static void FJCKNDEFDKB(string ONJMHCDOFGK, string BPLJKLFOGAL, string OGILELNBMAJ, Action<int> CAEMJOJBBLP, int OAFFHIBOMCD = 1)
	{
		OILLFJKHALN CS_0024_003C_003E8__locals2 = new OILLFJKHALN();
		CS_0024_003C_003E8__locals2.onConfirmClick = CAEMJOJBBLP;
		GameObject gameObject = Resources.Load("InnerRes/VoiceSelectionDialog") as GameObject;
		if (gameObject == null)
		{
			LoggerHelper.Error("找不到VoiceSelectionDialog资源！");
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
		Canvas canvas = gameObject2.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 110;
		CanvasScaler canvasScaler = gameObject2.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1280f, 720f);
		canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		canvasScaler.referencePixelsPerUnit = 100f;
		gameObject2.AddComponent<UICanvasAdapter>();
		gameObject2.AddComponent<GraphicRaycaster>();
		if (MOPKDNJKDOD == null)
		{
			MOPKDNJKDOD = new PLLBHGGGBJL(gameObject2);
		}
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(125L);
		string lBAGFFMFJLC = LanguageDataManager.Instance.GetLanguageStringContent(149L).Replace("\\n", "\n");
		string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(150L);
		string languageStringContent3 = LanguageDataManager.Instance.GetLanguageStringContent(129L);
		MOPKDNJKDOD.BECGLGNGOJH(ONJMHCDOFGK, BPLJKLFOGAL, OGILELNBMAJ, languageStringContent, lBAGFFMFJLC, languageStringContent2, languageStringContent3, (int index) =>
		{
			CS_0024_003C_003E8__locals2.onConfirmClick?.Invoke(index);
			ENGADFKMDHK();
		});
		MOPKDNJKDOD.KDAKDFPOBIP(OAFFHIBOMCD);
		MOPKDNJKDOD.FMNPIBMJGPF();
	}

	public static void ENGADFKMDHK()
	{
		if (MOPKDNJKDOD != null)
		{
			MOPKDNJKDOD.ENGADFKMDHK();
			MOPKDNJKDOD = null;
		}
	}
}
