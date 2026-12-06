using System.Collections.Generic;
using UnityEngine;

public class KMFDKAKKFGD
{
	public class DHOOHEKFIMB
	{
		public List<GUIContent> FJCKKPPFOEF = new List<GUIContent>();

		public int AEGBDPPNNHC = -1;

		public float OMFONDIMILK = 30f;

		public float HEPIDKPJLIO = 150f;

		public Vector2 LKDIBEEKPLO = new Vector2(0f, 0f);

		public bool PCLAMOFNEKH;
	}

	public static readonly GUIContent LFFGIEPCPFN;

	public static readonly GUIContent GNJBHKFNNFN;

	public static readonly GUIContent LNINOFDKJAN;

	public static readonly GUIContent HELPBNIHPLK;

	public static Color PADPLDBOLMH;

	public static Color KDOHOPNJKBG;

	public static Vector2 GOPFALFKAPA;

	public static Vector2 BIOCKGJNEOP;

	public static GUISkin IJANCPEJPBA;

	private static readonly int MFJOLDKFHOF;

	private static readonly GUIContent FMIIHLNICJO;

	private static Texture2D DAPPHODPINM;

	private static Texture2D GPHGHJFNFBJ;

	private static Texture2D NNGKELABPAO;

	private static Texture2D JFDDOJPGMNP;

	private static Texture2D ALGIJBBGLJF;

	private static Texture2D PIBIPDNGALJ;

	public static Texture2D PMCMEMPGGBF(Color DEMILDDLMBN, int FGCMPAFPBJP, int KLCPEBDGJAM, int[] DMLAAAJAFLL)
	{
		Texture2D texture2D = new Texture2D(FGCMPAFPBJP, KLCPEBDGJAM, TextureFormat.RGBA32, mipChain: false);
		for (int i = 0; i < KLCPEBDGJAM; i++)
		{
			int j = 0;
			for (int num = Mathf.Min(FGCMPAFPBJP, 32); j < num; j++)
			{
				texture2D.SetPixel(j, i, ((DMLAAAJAFLL[i] & (1 << j)) != 0) ? DEMILDDLMBN : Color.clear);
			}
		}
		texture2D.Apply();
		texture2D.hideFlags = HideFlags.HideAndDontSave;
		return texture2D;
	}

	private static Texture2D PMCMEMPGGBF(int FGCMPAFPBJP, int KLCPEBDGJAM, Color DEMILDDLMBN)
	{
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false);
		for (int i = 0; i < KLCPEBDGJAM; i++)
		{
			for (int j = 0; j < FGCMPAFPBJP; j++)
			{
				texture2D.SetPixel(j, i, DEMILDDLMBN);
			}
		}
		texture2D.Apply();
		texture2D.hideFlags = HideFlags.HideAndDontSave;
		return texture2D;
	}

	public static bool EFDKONBCKGP(Rect OPADFCOKLIM, GUIContent NKBLLIDEIHL)
	{
		GUI.contentColor = Color.yellow;
		return GUI.Button(OPADFCOKLIM, NKBLLIDEIHL, IJANCPEJPBA.button);
	}

	public static int BPAFMCOEENE(Rect OPADFCOKLIM, DHOOHEKFIMB DCNCKLOKFJM)
	{
		int result = DCNCKLOKFJM.AEGBDPPNNHC;
		GUIContent content = ((DCNCKLOKFJM.AEGBDPPNNHC >= 0 && DCNCKLOKFJM.AEGBDPPNNHC < DCNCKLOKFJM.FJCKKPPFOEF.Count) ? DCNCKLOKFJM.FJCKKPPFOEF.get_Item(DCNCKLOKFJM.AEGBDPPNNHC) : GUIContent.none);
		if (GUI.Button(OPADFCOKLIM, content, IJANCPEJPBA.GetStyle("dropdown")))
		{
			DCNCKLOKFJM.PCLAMOFNEKH = !DCNCKLOKFJM.PCLAMOFNEKH;
		}
		GUI.Label(OPADFCOKLIM, DCNCKLOKFJM.PCLAMOFNEKH ? LFFGIEPCPFN : GNJBHKFNNFN, IJANCPEJPBA.GetStyle("dropdownbutton"));
		if (DCNCKLOKFJM.PCLAMOFNEKH)
		{
			GUIStyle verticalScrollbar = GUI.skin.verticalScrollbar;
			Rect viewRect = new Rect(0f, 0f, OPADFCOKLIM.width, 0f);
			GUIStyle style = IJANCPEJPBA.GetStyle("dropdownitem");
			bool flag = false;
			for (int i = 0; i < DCNCKLOKFJM.FJCKKPPFOEF.Count; i++)
			{
				viewRect.height += Mathf.Max(style.CalcHeight(DCNCKLOKFJM.FJCKKPPFOEF.get_Item(i), viewRect.width), DCNCKLOKFJM.OMFONDIMILK);
			}
			if (viewRect.height > DCNCKLOKFJM.HEPIDKPJLIO)
			{
				flag = true;
				viewRect.width = OPADFCOKLIM.width - (verticalScrollbar.fixedWidth + (float)verticalScrollbar.margin.left);
				viewRect.height = 0f;
				for (int j = 0; j < DCNCKLOKFJM.FJCKKPPFOEF.Count; j++)
				{
					viewRect.height += Mathf.Max(style.CalcHeight(DCNCKLOKFJM.FJCKKPPFOEF.get_Item(j), viewRect.width), DCNCKLOKFJM.OMFONDIMILK);
				}
			}
			float num = Mathf.Min(viewRect.height, DCNCKLOKFJM.HEPIDKPJLIO);
			Event current = Event.current;
			Rect position = new Rect(OPADFCOKLIM.x, OPADFCOKLIM.y + OPADFCOKLIM.height, OPADFCOKLIM.width, num);
			if (current.rawType == EventType.ScrollWheel && position.Contains(current.mousePosition))
			{
				current.delta = new Vector2(current.delta.x, ((current.delta.y > 0f) ? 1f : (-1f)) * DCNCKLOKFJM.OMFONDIMILK / 20f);
			}
			if (flag)
			{
				Rect position2 = new Rect(position.x + position.width - verticalScrollbar.fixedWidth, position.y, verticalScrollbar.fixedWidth, position.height);
				DCNCKLOKFJM.LKDIBEEKPLO.y = GUI.VerticalScrollbar(position2, DCNCKLOKFJM.LKDIBEEKPLO.y, num, 0f, viewRect.height);
			}
			DCNCKLOKFJM.LKDIBEEKPLO = GUI.BeginScrollView(position, DCNCKLOKFJM.LKDIBEEKPLO, viewRect, GUIStyle.none, GUIStyle.none);
			Vector2 nLFPNCOGDME = new Vector2(DCNCKLOKFJM.LKDIBEEKPLO.y, DCNCKLOKFJM.LKDIBEEKPLO.y + num);
			float num2 = 0f;
			for (int k = 0; k < DCNCKLOKFJM.FJCKKPPFOEF.Count; k++)
			{
				GUIContent gUIContent = DCNCKLOKFJM.FJCKKPPFOEF.get_Item(k);
				float num3 = Mathf.Max(style.CalcHeight(gUIContent, viewRect.width), DCNCKLOKFJM.OMFONDIMILK);
				bool bMOHPPJLGFH = k == DCNCKLOKFJM.AEGBDPPNNHC;
				if (OCIIDMIDDOK(new Rect(0f, num2, viewRect.width, num3), nLFPNCOGDME, gUIContent, bMOHPPJLGFH, style))
				{
					result = k;
					DCNCKLOKFJM.PCLAMOFNEKH = false;
				}
				num2 += num3;
			}
			GUI.EndScrollView(handleScrollWheel: true);
			if ((current.rawType == EventType.MouseUp && !position.Contains(current.mousePosition)) || (current.rawType == EventType.KeyDown && current.keyCode == KeyCode.Escape))
			{
				DCNCKLOKFJM.PCLAMOFNEKH = false;
			}
		}
		return result;
	}

	public KMFDKAKKFGD()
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

	public static void NGKDJOAJPGD(string EFAOABPGIJN, TextAnchor BFJLIJLCNDM)
	{
		FMIIHLNICJO.text = EFAOABPGIJN;
		NGKDJOAJPGD(FMIIHLNICJO, BFJLIJLCNDM);
	}

	private static bool OCIIDMIDDOK(Rect OPADFCOKLIM, Vector2 NLFPNCOGDME, GUIContent FCMKJABEDAA, bool BMOHPPJLGFH, GUIStyle CANCDAMJPBC)
	{
		int controlID = GUIUtility.GetControlID(MFJOLDKFHOF, FocusType.Passive, OPADFCOKLIM);
		float num = Mathf.Max(OPADFCOKLIM.y, NLFPNCOGDME.get_Item(0));
		float num2 = Mathf.Min(OPADFCOKLIM.y + OPADFCOKLIM.height, NLFPNCOGDME.get_Item(1));
		Rect rect = new Rect(OPADFCOKLIM.x, num, OPADFCOKLIM.width, num2 - num);
		bool flag = rect.height > 0f && rect.Contains(Event.current.mousePosition);
		switch (Event.current.GetTypeForControl(controlID))
		{
		case EventType.MouseDown:
			if (flag)
			{
				GUIUtility.hotControl = controlID;
				Event.current.Use();
			}
			break;
		case EventType.MouseDrag:
			if (GUIUtility.hotControl == controlID)
			{
				Event.current.Use();
			}
			break;
		case EventType.MouseUp:
			if (GUIUtility.hotControl == controlID)
			{
				GUIUtility.hotControl = 0;
				Event.current.Use();
				if (flag)
				{
					GUI.changed = true;
					return true;
				}
			}
			break;
		case EventType.Repaint:
			if (rect.height > 0f)
			{
				bool flag2 = GUIUtility.hotControl == controlID;
				CANCDAMJPBC.Draw(OPADFCOKLIM, FCMKJABEDAA, flag && (flag2 || GUIUtility.hotControl == 0), flag2, BMOHPPJLGFH, hasKeyboardFocus: false);
			}
			break;
		}
		return false;
	}

	public static Vector2 BMPKMJAHGJB(Vector2 MICLJJNHJEA, TextAnchor BFJLIJLCNDM)
	{
		Vector2 result = default;
		float x = GOPFALFKAPA.x;
		float x2 = 0.5f * ((float)Screen.width - MICLJJNHJEA.x);
		float x3 = (float)Screen.width - GOPFALFKAPA.x - MICLJJNHJEA.x;
		float y = GOPFALFKAPA.y;
		float y2 = 0.5f * ((float)Screen.height - MICLJJNHJEA.y);
		float y3 = (float)Screen.height - GOPFALFKAPA.y - MICLJJNHJEA.y;
		switch (BFJLIJLCNDM)
		{
		case TextAnchor.UpperLeft:
			result.y = y;
			result.x = x;
			break;
		case TextAnchor.UpperCenter:
			result.y = y;
			result.x = x2;
			break;
		case TextAnchor.UpperRight:
			result.y = y;
			result.x = x3;
			break;
		case TextAnchor.MiddleLeft:
			result.y = y2;
			result.x = x;
			break;
		case TextAnchor.MiddleCenter:
			result.y = y2;
			result.x = x2;
			break;
		case TextAnchor.MiddleRight:
			result.y = y2;
			result.x = x3;
			break;
		case TextAnchor.LowerLeft:
			result.y = y3;
			result.x = x;
			break;
		case TextAnchor.LowerCenter:
			result.y = y3;
			result.x = x2;
			break;
		case TextAnchor.LowerRight:
			result.y = y3;
			result.x = x3;
			break;
		}
		return result;
	}

	static KMFDKAKKFGD()
	{
		LFFGIEPCPFN = new GUIContent(PMCMEMPGGBF(Color.white, 9, 6, new int[6] { 0, 254, 124, 56, 16, 0 }));
		GNJBHKFNNFN = new GUIContent(PMCMEMPGGBF(Color.white, 9, 6, new int[6] { 0, 16, 56, 124, 254, 0 }));
		LNINOFDKJAN = new GUIContent(PMCMEMPGGBF(Color.white, 6, 9, new int[9] { 0, 16, 24, 28, 30, 28, 24, 16, 0 }));
		HELPBNIHPLK = new GUIContent(PMCMEMPGGBF(Color.white, 6, 9, new int[9] { 0, 2, 6, 14, 30, 14, 6, 2, 0 }));
		PADPLDBOLMH = Color.yellow;
		KDOHOPNJKBG = new Color(0f, 0f, 0f, 0.3f);
		GOPFALFKAPA = new Vector2(20f, 20f);
		BIOCKGJNEOP = new Vector2(6f, 6f);
		MFJOLDKFHOF = "DropdownItem".GetHashCode();
		FMIIHLNICJO = new GUIContent();
		DAPPHODPINM = PMCMEMPGGBF(4, 4, KDOHOPNJKBG);
		GPHGHJFNFBJ = PMCMEMPGGBF(4, 4, new Color(0.259f, 0.651f, 0.875f, 0.75f));
		NNGKELABPAO = PMCMEMPGGBF(4, 4, new Color(0.259f, 0.651f, 0.875f, 0.5f));
		JFDDOJPGMNP = PMCMEMPGGBF(4, 4, new Color(0.5f, 0.5f, 0.5f, KDOHOPNJKBG.a));
		ALGIJBBGLJF = PMCMEMPGGBF(4, 4, new Color(0.259f, 0.651f, 0.875f, 0.75f));
		PIBIPDNGALJ = PMCMEMPGGBF(4, 4, new Color(0.259f, 0.651f, 0.875f, 0.5f));
		Font font = Resources.Load<Font>("monospace");
		if (font != null)
		{
			font.material.mainTexture.filterMode = FilterMode.Point;
		}
		if (font == null)
		{
			font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		}
		IJANCPEJPBA = ScriptableObject.CreateInstance<GUISkin>();
		IJANCPEJPBA.customStyles = new GUIStyle[3]
		{
			new GUIStyle
			{
				name = "dropdown",
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(8, 23, 8, 8),
				clipping = TextClipping.Clip,
				normal = new GUIStyleState
				{
					background = DAPPHODPINM,
					textColor = PADPLDBOLMH
				},
				hover = new GUIStyleState
				{
					background = GPHGHJFNFBJ,
					textColor = PADPLDBOLMH
				},
				active = new GUIStyleState
				{
					background = NNGKELABPAO,
					textColor = PADPLDBOLMH
				}
			},
			new GUIStyle
			{
				name = "dropdownitem",
				font = font,
				wordWrap = true,
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(8, 8, 8, 8),
				normal = new GUIStyleState
				{
					background = DAPPHODPINM,
					textColor = PADPLDBOLMH
				},
				hover = new GUIStyleState
				{
					background = GPHGHJFNFBJ,
					textColor = PADPLDBOLMH
				},
				active = new GUIStyleState
				{
					background = NNGKELABPAO,
					textColor = PADPLDBOLMH
				},
				onNormal = new GUIStyleState
				{
					background = JFDDOJPGMNP,
					textColor = PADPLDBOLMH
				},
				onHover = new GUIStyleState
				{
					background = ALGIJBBGLJF,
					textColor = PADPLDBOLMH
				},
				onActive = new GUIStyleState
				{
					background = PIBIPDNGALJ,
					textColor = PADPLDBOLMH
				}
			},
			new GUIStyle
			{
				name = "dropdownbutton",
				alignment = TextAnchor.MiddleRight,
				padding = new RectOffset(8, 8, 8, 8),
				normal = new GUIStyleState
				{
					textColor = PADPLDBOLMH
				}
			}
		};
		IJANCPEJPBA.label = new GUIStyle
		{
			font = font,
			richText = true,
			wordWrap = true,
			padding = new RectOffset(10, 10, 10, 10),
			normal = new GUIStyleState
			{
				background = DAPPHODPINM,
				textColor = PADPLDBOLMH
			}
		};
		IJANCPEJPBA.button = new GUIStyle
		{
			font = font,
			padding = new RectOffset(6, 6, 6, 6),
			alignment = TextAnchor.MiddleCenter,
			normal = new GUIStyleState
			{
				background = DAPPHODPINM,
				textColor = PADPLDBOLMH
			},
			hover = new GUIStyleState
			{
				background = GPHGHJFNFBJ,
				textColor = PADPLDBOLMH
			},
			active = new GUIStyleState
			{
				background = NNGKELABPAO,
				textColor = PADPLDBOLMH
			}
		};
		IJANCPEJPBA.verticalScrollbar = new GUIStyle
		{
			normal = new GUIStyleState
			{
				background = DAPPHODPINM
			},
			fixedWidth = 20f
		};
		IJANCPEJPBA.verticalScrollbarThumb = new GUIStyle
		{
			padding = new RectOffset(0, 0, 10, 10),
			normal = new GUIStyleState
			{
				background = DAPPHODPINM
			},
			hover = new GUIStyleState
			{
				background = GPHGHJFNFBJ
			},
			active = new GUIStyleState
			{
				background = NNGKELABPAO
			}
		};
		IJANCPEJPBA.font = font;
	}

	public static void NGKDJOAJPGD(GUIContent FCMKJABEDAA, TextAnchor BFJLIJLCNDM)
	{
		if (!string.IsNullOrEmpty(FCMKJABEDAA.text) || !(FCMKJABEDAA.image == null))
		{
			Vector2 mICLJJNHJEA = IJANCPEJPBA.label.CalcSize(FCMKJABEDAA);
			Rect position = new Rect(0f, 0f, mICLJJNHJEA.x, mICLJJNHJEA.y);
			position.position = BMPKMJAHGJB(mICLJJNHJEA, BFJLIJLCNDM);
			GUI.Label(position, FCMKJABEDAA, IJANCPEJPBA.label);
		}
	}
}
