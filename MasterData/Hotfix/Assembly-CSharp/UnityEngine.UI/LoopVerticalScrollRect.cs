using System;

namespace UnityEngine.UI;

[DisallowMultipleComponent]
public class LoopVerticalScrollRect : LoopScrollRect
{
	protected override float CKIPGMNGDMH(Vector2 KABIAPCDDHC)
	{
		return KABIAPCDDHC.y;
	}

	public LoopVerticalScrollRect()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	protected override Vector2 OEDODBGHECJ(float IMBDBDFDNLH)
	{
		return new Vector2(0f, IMBDBDFDNLH);
	}

	protected override float PGCMAAPABCK(RectTransform OIAPNLFMIFI)
	{
		float num = AHBIGIMIJEA;
		if (PAAKPCJAKFA != null)
		{
			return num + PAAKPCJAKFA.cellSize.y;
		}
		return num + LayoutUtility.GetPreferredHeight(OIAPNLFMIFI);
	}

	protected override void LKHFPFKDMME(Vector2 OPADFCOKLIM)
	{
		if (!EBIJOMFBNKF)
		{
			OPADFCOKLIM.x = FCMKJABEDAA.anchoredPosition.x;
		}
		if (!LOAIICGOGCJ)
		{
			OPADFCOKLIM.y = FCMKJABEDAA.anchoredPosition.y;
		}
		if ((!LOAIICGOGCJ || !(Math.Abs(FCMKJABEDAA.anchoredPosition.y - OPADFCOKLIM.y) < 0.01f)) && OPADFCOKLIM != FCMKJABEDAA.anchoredPosition)
		{
			FCMKJABEDAA.anchoredPosition = OPADFCOKLIM;
			KIPEKCGDNHB(MNPOIOFACKA: true);
		}
	}

	protected override bool BLBEOKAFLGD(Bounds BKNBFELGHNJ, Bounds MLGLGFODBGK)
	{
		bool result = false;
		if (BKNBFELGHNJ.min.y < MLGLGFODBGK.min.y)
		{
			float num = LKDLIPCIBPO();
			float num2 = num;
			while (num > 0f && BKNBFELGHNJ.min.y < MLGLGFODBGK.min.y - num2)
			{
				num = LKDLIPCIBPO();
				num2 += num;
			}
			if (num2 > 0f)
			{
				result = true;
			}
		}
		else if (BKNBFELGHNJ.min.y > MLGLGFODBGK.min.y + FFJNBOFAEKN)
		{
			float num3 = OGEBCIBKCPE();
			float num4 = num3;
			while (num3 > 0f && BKNBFELGHNJ.min.y > MLGLGFODBGK.min.y + FFJNBOFAEKN + num4)
			{
				num3 = OGEBCIBKCPE();
				num4 += num3;
			}
			if (num4 > 0f)
			{
				result = true;
			}
		}
		if (BKNBFELGHNJ.max.y > MLGLGFODBGK.max.y)
		{
			float num5 = OINOJINNADE();
			float num6 = num5;
			while (num5 > 0f && BKNBFELGHNJ.max.y > MLGLGFODBGK.max.y + num6)
			{
				num5 = OINOJINNADE();
				num6 += num5;
			}
			if (num6 > 0f)
			{
				result = true;
			}
		}
		else if (BKNBFELGHNJ.max.y < MLGLGFODBGK.max.y - FFJNBOFAEKN)
		{
			float num7 = KILLGAICNCE();
			float num8 = num7;
			while (num7 > 0f && BKNBFELGHNJ.max.y < MLGLGFODBGK.max.y - FFJNBOFAEKN - num8)
			{
				num7 = KILLGAICNCE();
				num8 += num7;
			}
			if (num8 > 0f)
			{
				result = true;
			}
		}
		return result;
	}

	protected override void Awake()
	{
		base.Awake();
		JAPJDGJCPNM = -1;
		GridLayoutGroup component = FCMKJABEDAA.GetComponent<GridLayoutGroup>();
		if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedColumnCount)
		{
			Debug.LogError("[LoopHorizontalScrollRect] unsupported GridLayoutGroup constraint");
		}
	}
}
