using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class GBLIKJEFNMK
{
	[CompilerGenerated]
	private sealed class GLKDELMMKKN
	{
		public Action<string> onSubmitted;

		public GLKDELMMKKN()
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

		internal void BEKNEFJGLLP(string v)
		{
			onSubmitted(v);
		}
	}

	[CompilerGenerated]
	private sealed class FLPOCGCEJLK
	{
		public GameObject checkGo;

		public Action<bool> onChanged;

		internal void MMMIHKANLBJ(bool v)
		{
			onChanged(v);
		}

		internal void HOHJGJIBAAG(bool v)
		{
			checkGo.SetActive(v);
		}

		public FLPOCGCEJLK()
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

	[CompilerGenerated]
	private sealed class PHGKFOGDDOJ
	{
		public Action<float> onChanged;

		public PHGKFOGDDOJ()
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

		internal void OMBICHFPOGO(float v)
		{
			onChanged(v);
		}
	}

	private static readonly Color DLADGJBBLPK = new Color(1f, 1f, 1f, 0.1f);

	private static readonly Color PBKIKJLAKJK = new Color(0f, 1f, 0f, 1f);

	public static Slider MBGAKCOIGPA(RectTransform NMMILDIJDLE, float AHODKMPDNEP, float HIDMHKCBMGC, float IMBDBDFDNLH, Action<float> JBFIEGDMDHP)
	{
		PHGKFOGDDOJ CS_0024_003C_003E8__locals3 = new PHGKFOGDDOJ();
		CS_0024_003C_003E8__locals3.onChanged = JBFIEGDMDHP;
		GameObject gameObject = new GameObject("Slider", typeof(RectTransform));
		gameObject.layer = NMMILDIJDLE.gameObject.layer;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		GameObject gameObject2 = new GameObject("Background", typeof(RectTransform))
		{
			layer = gameObject.layer
		};
		RectTransform rectTransform2 = (RectTransform)gameObject2.transform;
		rectTransform2.SetParent(rectTransform, worldPositionStays: false);
		rectTransform2.anchorMin = new Vector2(0f, 0.5f);
		rectTransform2.anchorMax = new Vector2(1f, 0.5f);
		rectTransform2.pivot = new Vector2(0.5f, 0.5f);
		rectTransform2.offsetMin = new Vector2(0f, -2f);
		rectTransform2.offsetMax = new Vector2(0f, 2f);
		Image image = gameObject2.AddComponent<Image>();
		image.sprite = ABLHLILHKPO.GAGGMDLIAHO(2, 0, DLADGJBBLPK, DLADGJBBLPK);
		image.type = Image.Type.Sliced;
		image.color = Color.white;
		RectTransform rectTransform3 = (RectTransform)new GameObject("Fill Area", typeof(RectTransform))
		{
			layer = gameObject.layer
		}.transform;
		rectTransform3.SetParent(rectTransform, worldPositionStays: false);
		rectTransform3.anchorMin = new Vector2(0f, 0.5f);
		rectTransform3.anchorMax = new Vector2(1f, 0.5f);
		rectTransform3.pivot = new Vector2(0.5f, 0.5f);
		rectTransform3.offsetMin = new Vector2(6f, -2f);
		rectTransform3.offsetMax = new Vector2(-6f, 2f);
		GameObject gameObject3 = new GameObject("Fill", typeof(RectTransform))
		{
			layer = gameObject.layer
		};
		RectTransform rectTransform4 = (RectTransform)gameObject3.transform;
		rectTransform4.SetParent(rectTransform3, worldPositionStays: false);
		rectTransform4.anchorMin = Vector2.zero;
		rectTransform4.anchorMax = Vector2.one;
		rectTransform4.offsetMin = Vector2.zero;
		rectTransform4.offsetMax = Vector2.zero;
		Image image2 = gameObject3.AddComponent<Image>();
		image2.sprite = ABLHLILHKPO.GAGGMDLIAHO(2, 0, GFHFGNBNGKC.EGMKEHBDOOF, GFHFGNBNGKC.EGMKEHBDOOF);
		image2.type = Image.Type.Sliced;
		image2.color = Color.white;
		RectTransform rectTransform5 = (RectTransform)new GameObject("Handle Slide Area", typeof(RectTransform))
		{
			layer = gameObject.layer
		}.transform;
		rectTransform5.SetParent(rectTransform, worldPositionStays: false);
		rectTransform5.anchorMin = new Vector2(0f, 0.5f);
		rectTransform5.anchorMax = new Vector2(1f, 0.5f);
		rectTransform5.pivot = new Vector2(0.5f, 0.5f);
		rectTransform5.offsetMin = new Vector2(6f, -6f);
		rectTransform5.offsetMax = new Vector2(-6f, 6f);
		GameObject gameObject4 = new GameObject("Handle", typeof(RectTransform))
		{
			layer = gameObject.layer
		};
		RectTransform rectTransform6 = (RectTransform)gameObject4.transform;
		rectTransform6.SetParent(rectTransform5, worldPositionStays: false);
		Vector2 anchorMin = (rectTransform6.anchorMax = new Vector2(0f, 0.5f));
		rectTransform6.anchorMin = anchorMin;
		rectTransform6.pivot = new Vector2(0.5f, 0.5f);
		rectTransform6.sizeDelta = new Vector2(12f, 12f);
		Image image3 = gameObject4.AddComponent<Image>();
		image3.sprite = ABLHLILHKPO.GAGGMDLIAHO(6, 1, GFHFGNBNGKC.ODABMLGKIBL, GFHFGNBNGKC.CDMJDHGJKLE);
		image3.type = Image.Type.Sliced;
		image3.color = Color.white;
		Slider slider = gameObject.AddComponent<Slider>();
		slider.fillRect = rectTransform4;
		slider.handleRect = rectTransform6;
		slider.targetGraphic = image3;
		slider.direction = Slider.Direction.LeftToRight;
		slider.minValue = AHODKMPDNEP;
		slider.maxValue = HIDMHKCBMGC;
		slider.value = Mathf.Clamp(IMBDBDFDNLH, AHODKMPDNEP, HIDMHKCBMGC);
		if (CS_0024_003C_003E8__locals3.onChanged != null)
		{
			slider.onValueChanged.AddListener((float v) =>
			{
				CS_0024_003C_003E8__locals3.onChanged(v);
			});
		}
		return slider;
	}

	public static Image MDMKFIGNCGK(RectTransform NMMILDIJDLE, Color IPPLJAEKFGE, Color EICEKGEDHDH, int KKLLNAOJDIL, bool DJIOLGHPPHJ = true)
	{
		Image image = PJLLCOJNIKA(NMMILDIJDLE, DJIOLGHPPHJ);
		image.sprite = ABLHLILHKPO.GAGGMDLIAHO(KKLLNAOJDIL, 1, IPPLJAEKFGE, EICEKGEDHDH);
		image.type = Image.Type.Sliced;
		return image;
	}

	public static Toggle ODGIMKIEMDE(RectTransform NMMILDIJDLE, string NKBLLIDEIHL, bool KAMOOMIPGHD, Color PADPLDBOLMH, int JANPGDKKKIN, Action<bool> JBFIEGDMDHP)
	{
		FLPOCGCEJLK CS_0024_003C_003E8__locals9 = new FLPOCGCEJLK();
		CS_0024_003C_003E8__locals9.onChanged = JBFIEGDMDHP;
		GameObject gameObject = new GameObject("Toggle", typeof(RectTransform));
		gameObject.layer = NMMILDIJDLE.gameObject.layer;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		GameObject gameObject2 = new GameObject("Box", typeof(RectTransform))
		{
			layer = gameObject.layer
		};
		RectTransform rectTransform2 = (RectTransform)gameObject2.transform;
		rectTransform2.SetParent(rectTransform, worldPositionStays: false);
		Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0f, 0.5f));
		rectTransform2.anchorMin = anchorMin;
		rectTransform2.pivot = new Vector2(0f, 0.5f);
		rectTransform2.anchoredPosition = new Vector2(2f, 0f);
		rectTransform2.sizeDelta = new Vector2(16f, 16f);
		Image image = gameObject2.AddComponent<Image>();
		image.sprite = ABLHLILHKPO.GAGGMDLIAHO(3, 1, DLADGJBBLPK, GFHFGNBNGKC.CDMJDHGJKLE);
		image.type = Image.Type.Sliced;
		image.color = Color.white;
		CS_0024_003C_003E8__locals9.checkGo = new GameObject("Checkmark", typeof(RectTransform));
		CS_0024_003C_003E8__locals9.checkGo.layer = gameObject.layer;
		RectTransform rectTransform3 = (RectTransform)CS_0024_003C_003E8__locals9.checkGo.transform;
		rectTransform3.SetParent(rectTransform2, worldPositionStays: false);
		rectTransform3.anchorMin = Vector2.zero;
		rectTransform3.anchorMax = Vector2.one;
		rectTransform3.offsetMin = new Vector2(1f, 1f);
		rectTransform3.offsetMax = new Vector2(-1f, -1f);
		Image image2 = CS_0024_003C_003E8__locals9.checkGo.AddComponent<Image>();
		image2.sprite = ABLHLILHKPO.CJNEMGPODCK(24);
		image2.color = PBKIKJLAKJK;
		image2.type = Image.Type.Simple;
		image2.raycastTarget = false;
		TextMeshProUGUI textMeshProUGUI = PKDAKJPLAOJ("Label", rectTransform, PADPLDBOLMH, JANPGDKKKIN);
		textMeshProUGUI.text = NKBLLIDEIHL;
		textMeshProUGUI.alignment = TextAlignmentOptions.Left;
		textMeshProUGUI.rectTransform.offsetMin = new Vector2(22f, 0f);
		Toggle toggle = gameObject.AddComponent<Toggle>();
		toggle.targetGraphic = image;
		CS_0024_003C_003E8__locals9.checkGo.SetActive(KAMOOMIPGHD);
		toggle.isOn = KAMOOMIPGHD;
		toggle.onValueChanged.AddListener((bool v) =>
		{
			CS_0024_003C_003E8__locals9.checkGo.SetActive(v);
		});
		if (CS_0024_003C_003E8__locals9.onChanged != null)
		{
			toggle.onValueChanged.AddListener((bool v) =>
			{
				CS_0024_003C_003E8__locals9.onChanged(v);
			});
		}
		return toggle;
	}

	public static TextMeshProUGUI PKDAKJPLAOJ(string LOFOELMBDBM, RectTransform NMMILDIJDLE, Color DEMILDDLMBN, int JANPGDKKKIN)
	{
		GameObject gameObject = new GameObject(LOFOELMBDBM, typeof(RectTransform))
		{
			layer = NMMILDIJDLE.gameObject.layer
		};
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		TextMeshProUGUI textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
		LLHKMIBMNEK.KHHAIAPMDAF(textMeshProUGUI);
		textMeshProUGUI.fontSize = JANPGDKKKIN;
		textMeshProUGUI.color = DEMILDDLMBN;
		textMeshProUGUI.alignment = TextAlignmentOptions.Left;
		textMeshProUGUI.enableWordWrapping = false;
		textMeshProUGUI.richText = true;
		textMeshProUGUI.raycastTarget = false;
		return textMeshProUGUI;
	}

	public static Image PJLLCOJNIKA(RectTransform NMMILDIJDLE, bool DJIOLGHPPHJ = true)
	{
		GameObject gameObject = new GameObject("Image", typeof(RectTransform))
		{
			layer = NMMILDIJDLE.gameObject.layer
		};
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		Image image = gameObject.AddComponent<Image>();
		image.type = Image.Type.Simple;
		image.color = Color.white;
		image.raycastTarget = DJIOLGHPPHJ;
		return image;
	}

	public static TMP_InputField BLBJIGAMKKL(RectTransform NMMILDIJDLE, string IMBDBDFDNLH, Color PADPLDBOLMH, int JANPGDKKKIN, Action<string> HFKLDPGBDIK, string LPFCFCPOCMH = null, bool NBLHLBOKNHI = false)
	{
		GLKDELMMKKN CS_0024_003C_003E8__locals3 = new GLKDELMMKKN();
		CS_0024_003C_003E8__locals3.onSubmitted = HFKLDPGBDIK;
		GameObject gameObject = new GameObject("InputField", typeof(RectTransform));
		gameObject.layer = NMMILDIJDLE.gameObject.layer;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		Image image = gameObject.AddComponent<Image>();
		image.sprite = ABLHLILHKPO.GAGGMDLIAHO(5, 1, DLADGJBBLPK, GFHFGNBNGKC.CDMJDHGJKLE);
		image.type = Image.Type.Sliced;
		image.color = Color.white;
		GameObject gameObject2 = new GameObject("Text Area", typeof(RectTransform))
		{
			layer = gameObject.layer
		};
		RectTransform rectTransform2 = (RectTransform)gameObject2.transform;
		rectTransform2.SetParent(rectTransform, worldPositionStays: false);
		rectTransform2.anchorMin = Vector2.zero;
		rectTransform2.anchorMax = Vector2.one;
		rectTransform2.offsetMin = new Vector2(6f, 2f);
		rectTransform2.offsetMax = new Vector2(-6f, -2f);
		gameObject2.AddComponent<RectMask2D>();
		TextMeshProUGUI textComponent = PKDAKJPLAOJ("Text", rectTransform2, PADPLDBOLMH, JANPGDKKKIN);
		TextMeshProUGUI textMeshProUGUI = PKDAKJPLAOJ("Placeholder", rectTransform2, new Color(PADPLDBOLMH.r, PADPLDBOLMH.g, PADPLDBOLMH.b, 0.35f), JANPGDKKKIN);
		textMeshProUGUI.text = LPFCFCPOCMH ?? string.Empty;
		TMP_InputField tMP_InputField = gameObject.AddComponent<TMP_InputField>();
		tMP_InputField.targetGraphic = image;
		tMP_InputField.textViewport = rectTransform2;
		tMP_InputField.textComponent = textComponent;
		tMP_InputField.placeholder = textMeshProUGUI;
		tMP_InputField.lineType = TMP_InputField.LineType.SingleLine;
		tMP_InputField.contentType = (NBLHLBOKNHI ? TMP_InputField.ContentType.DecimalNumber : TMP_InputField.ContentType.IntegerNumber);
		tMP_InputField.text = IMBDBDFDNLH ?? string.Empty;
		if (CS_0024_003C_003E8__locals3.onSubmitted != null)
		{
			tMP_InputField.onSubmit.AddListener((string v) =>
			{
				CS_0024_003C_003E8__locals3.onSubmitted(v);
			});
		}
		return tMP_InputField;
	}
}
