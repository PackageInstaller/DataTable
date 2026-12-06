using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class ACIBCKBEFJB
{
	[CompilerGenerated]
	private sealed class LEDKMLADBHK
	{
		public ScrollRect scrollView;

		public LEDKMLADBHK()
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

		internal Vector2 GKKHFFGFADA()
		{
			return scrollView.normalizedPosition;
		}

		internal void FMAIDACDDHL(Vector2 x)
		{
			scrollView.normalizedPosition = x;
		}
	}

	public static Vector2 JBPKHAOKDEN(this ScrollRect KKJJIMFFJOC, RectTransform OIAPNLFMIFI, float GPOGOMPBCJO = 0f)
	{
		Vector2 vector = new Vector2(OIAPNLFMIFI.rect.center.x, OIAPNLFMIFI.rect.yMax);
		Vector2 vector2 = KKJJIMFFJOC.content.InverseTransformPoint(OIAPNLFMIFI.transform.TransformPoint(vector));
		vector2.y += GPOGOMPBCJO;
		Vector2 size = KKJJIMFFJOC.content.rect.size;
		size.Scale(KKJJIMFFJOC.content.pivot);
		return KKJJIMFFJOC.GGPMECEGIKG(vector2 + size, new Vector2(0.5f, 1f));
	}

	public static void FCIDLIGNAAA(this ScrollRect KKJJIMFFJOC, RectTransform OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null))
		{
			KKJJIMFFJOC.normalizedPosition = KKJJIMFFJOC.JPBKMIMBDIP(OIAPNLFMIFI);
		}
	}

	public static Vector2 JPBKMIMBDIP(this ScrollRect KKJJIMFFJOC, Vector2 HFCNIHLPFDL)
	{
		Vector2 size = KKJJIMFFJOC.content.rect.size;
		Vector2 size2 = ((RectTransform)KKJJIMFFJOC.content.parent).rect.size;
		Vector2 scale = KKJJIMFFJOC.content.localScale;
		size.Scale(scale);
		HFCNIHLPFDL.Scale(scale);
		Vector2 normalizedPosition = KKJJIMFFJOC.normalizedPosition;
		if (KKJJIMFFJOC.horizontal && size.x > size2.x)
		{
			normalizedPosition.x = Mathf.Clamp01((HFCNIHLPFDL.x - size2.x * 0.5f) / (size.x - size2.x));
		}
		if (KKJJIMFFJOC.vertical && size.y > size2.y)
		{
			normalizedPosition.y = Mathf.Clamp01((HFCNIHLPFDL.y - size2.y * 0.5f) / (size.y - size2.y));
		}
		return normalizedPosition;
	}

	public static Vector2 JPBKMIMBDIP(this ScrollRect KKJJIMFFJOC, RectTransform OIAPNLFMIFI)
	{
		Vector2 vector = KKJJIMFFJOC.content.InverseTransformPoint(OIAPNLFMIFI.transform.TransformPoint(OIAPNLFMIFI.rect.center));
		Vector2 size = KKJJIMFFJOC.content.rect.size;
		size.Scale(KKJJIMFFJOC.content.pivot);
		return KKJJIMFFJOC.JPBKMIMBDIP(vector + size);
	}

	public static float AEJJFEKGPAA(NDLPBGGFIIO.AMPBGAJFEGK NLKCIKONAAH, bool LOAIICGOGCJ, float MFGHJPOKMGN = 1f)
	{
		float num = 0f;
		switch (NLKCIKONAAH)
		{
		case NDLPBGGFIIO.AMPBGAJFEGK.L3_R3:
			if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3))
			{
				num += 0f - MFGHJPOKMGN;
			}
			else if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3))
			{
				num += MFGHJPOKMGN;
			}
			break;
		case NDLPBGGFIIO.AMPBGAJFEGK.LB_RB:
			if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB))
			{
				num += 0f - MFGHJPOKMGN;
			}
			else if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB))
			{
				num += MFGHJPOKMGN;
			}
			break;
		case NDLPBGGFIIO.AMPBGAJFEGK.LT_RT:
			if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT))
			{
				num += 0f - MFGHJPOKMGN;
			}
			else if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT))
			{
				num += MFGHJPOKMGN;
			}
			break;
		case NDLPBGGFIIO.AMPBGAJFEGK.RightStick:
		{
			Vector2 vector2 = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick);
			num = ((!LOAIICGOGCJ) ? (num + vector2.x) : (num + vector2.y));
			break;
		}
		case NDLPBGGFIIO.AMPBGAJFEGK.LeftStick:
		{
			Vector2 vector = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
			num = ((!LOAIICGOGCJ) ? (num + vector.x) : (num + vector.y));
			break;
		}
		}
		return num;
	}

	public static bool LECJLDPOIPP(ScrollRect DGDEAALIDFK, float MFFPMCGLOIO)
	{
		if (DGDEAALIDFK == null)
		{
			return false;
		}
		RectTransform content = DGDEAALIDFK.content;
		float y = content.sizeDelta.y;
		float y2 = content.anchoredPosition.y;
		_ = DGDEAALIDFK.viewport.rect.height;
		return y - y2 <= MFFPMCGLOIO;
	}

	public static Tweener EDLFLACPALK(this ScrollRect KKJJIMFFJOC, RectTransform OIAPNLFMIFI, float LMPKNNDBFFF)
	{
		LEDKMLADBHK CS_0024_003C_003E8__locals4 = new LEDKMLADBHK();
		CS_0024_003C_003E8__locals4.scrollView = KKJJIMFFJOC;
		if (OIAPNLFMIFI == null)
		{
			return null;
		}
		Vector2 endValue = CS_0024_003C_003E8__locals4.scrollView.JPBKMIMBDIP(OIAPNLFMIFI);
		return DOTween.To(() => CS_0024_003C_003E8__locals4.scrollView.normalizedPosition, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.scrollView.normalizedPosition = x;
		}, endValue, LMPKNNDBFFF).SetEase(Ease.Linear).SetAutoKill()
			.Play();
	}

	public static void EPKEGPFBHBM(this ScrollRect KKJJIMFFJOC, Vector2 HFCNIHLPFDL)
	{
		KKJJIMFFJOC.normalizedPosition = KKJJIMFFJOC.JPBKMIMBDIP(HFCNIHLPFDL);
	}

	public static Vector2 GGPMECEGIKG(this ScrollRect KKJJIMFFJOC, Vector2 HFCNIHLPFDL, Vector2 HGDFBCJNAME)
	{
		Vector2 size = KKJJIMFFJOC.content.rect.size;
		Vector2 size2 = ((RectTransform)KKJJIMFFJOC.content.parent).rect.size;
		Vector2 scale = KKJJIMFFJOC.content.localScale;
		size.Scale(scale);
		HFCNIHLPFDL.Scale(scale);
		Vector2 normalizedPosition = KKJJIMFFJOC.normalizedPosition;
		if (KKJJIMFFJOC.horizontal && size.x > size2.x)
		{
			float num = size2.x * HGDFBCJNAME.x;
			normalizedPosition.x = Mathf.Clamp01((HFCNIHLPFDL.x - num) / (size.x - size2.x));
		}
		if (KKJJIMFFJOC.vertical && size.y > size2.y)
		{
			float num2 = size2.y * HGDFBCJNAME.y;
			normalizedPosition.y = Mathf.Clamp01((HFCNIHLPFDL.y - num2) / (size.y - size2.y));
		}
		return normalizedPosition;
	}

	public static void LAMKHKIBFAM(this ScrollRect KKJJIMFFJOC, RectTransform OIAPNLFMIFI, Rect GGLHEPMFNOF)
	{
		if (!(OIAPNLFMIFI == null))
		{
			Vector2 vector = KKJJIMFFJOC.content.InverseTransformPoint(OIAPNLFMIFI.transform.TransformPoint(GGLHEPMFNOF.center));
			Vector2 size = KKJJIMFFJOC.content.rect.size;
			size.Scale(KKJJIMFFJOC.content.pivot);
			KKJJIMFFJOC.normalizedPosition = KKJJIMFFJOC.JPBKMIMBDIP(vector + size);
		}
	}

	public static void LAMKHKIBFAM(this ScrollRect KKJJIMFFJOC, RectTransform OIAPNLFMIFI, Vector3 OEKBDIEELED)
	{
		if (!(OIAPNLFMIFI == null))
		{
			Vector2 vector = KKJJIMFFJOC.content.InverseTransformPoint(OIAPNLFMIFI.transform.TransformPoint(OEKBDIEELED));
			Vector2 size = KKJJIMFFJOC.content.rect.size;
			size.Scale(KKJJIMFFJOC.content.pivot);
			KKJJIMFFJOC.normalizedPosition = KKJJIMFFJOC.JPBKMIMBDIP(vector + size);
		}
	}

	public static void CPKMPFHDBDO(this ScrollRect DGDEAALIDFK, float HBKIONFJDOI, float KDNDAFFEELL)
	{
		RectTransform viewport = DGDEAALIDFK.viewport;
		RectTransform content = DGDEAALIDFK.content;
		if (viewport == null || content == null)
		{
			return;
		}
		float height = content.rect.height;
		float height2 = viewport.rect.height;
		float num = height - height2;
		if (num > 0f)
		{
			float num2 = HBKIONFJDOI * 600f * KDNDAFFEELL * Time.unscaledDeltaTime / num;
			float num3 = DGDEAALIDFK.verticalNormalizedPosition + num2;
			if (num3 < 0f)
			{
				num3 = Mathf.Max(num3, 0f - Mathf.Abs(HBKIONFJDOI) * 100f / num);
			}
			else if (num3 > 1f)
			{
				num3 = Mathf.Min(num3, 1f + Mathf.Abs(HBKIONFJDOI) * 100f / num);
			}
			DGDEAALIDFK.verticalNormalizedPosition = num3;
		}
	}
}
