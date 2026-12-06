using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class CMMCFDOENDA
{
	[CompilerGenerated]
	private sealed class IJCKPEIMLLH
	{
		public Action<string> onConfirmClick;

		internal void GJMAGMJDGLE(string name)
		{
			onConfirmClick?.Invoke(name);
			ENGADFKMDHK();
		}

		public IJCKPEIMLLH()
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

	private static JCBCDGINEAC MOPKDNJKDOD;

	public CMMCFDOENDA()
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

	public static void FJCKNDEFDKB(Dictionary<string, string> MMIPANBAMNL, string KAGPOFLMBLL, Action<string> CAEMJOJBBLP)
	{
		IJCKPEIMLLH CS_0024_003C_003E8__locals2 = new IJCKPEIMLLH();
		CS_0024_003C_003E8__locals2.onConfirmClick = CAEMJOJBBLP;
		GameObject gameObject = Resources.Load("InnerRes/ServerSelectionDialog") as GameObject;
		if (gameObject == null)
		{
			LoggerHelper.Error("找不到ServerSelectionDialog资源！");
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
			MOPKDNJKDOD = new JCBCDGINEAC(gameObject2);
		}
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(131L);
		string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(129L);
		MOPKDNJKDOD.BECGLGNGOJH(languageStringContent, languageStringContent2, MMIPANBAMNL, KAGPOFLMBLL, (string name) =>
		{
			CS_0024_003C_003E8__locals2.onConfirmClick?.Invoke(name);
			ENGADFKMDHK();
		}, () =>
		{
			ENGADFKMDHK();
		});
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
