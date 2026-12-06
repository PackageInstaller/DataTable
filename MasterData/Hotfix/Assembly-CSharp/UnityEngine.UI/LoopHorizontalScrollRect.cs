namespace UnityEngine.UI;

[DisallowMultipleComponent]
public class LoopHorizontalScrollRect : LoopScrollRect
{
	protected override float CKIPGMNGDMH(Vector2 KABIAPCDDHC)
	{
		return 0f - KABIAPCDDHC.x;
	}

	protected override bool BLBEOKAFLGD(Bounds BKNBFELGHNJ, Bounds MLGLGFODBGK)
	{
		bool result = false;
		if (BKNBFELGHNJ.max.x > MLGLGFODBGK.max.x)
		{
			float num = LKDLIPCIBPO();
			float num2 = num;
			while (num > 0f && BKNBFELGHNJ.max.x > MLGLGFODBGK.max.x + num2)
			{
				num = LKDLIPCIBPO();
				num2 += num;
			}
			if (num2 > 0f)
			{
				result = true;
			}
		}
		else if (BKNBFELGHNJ.max.x < MLGLGFODBGK.max.x - FFJNBOFAEKN)
		{
			float num3 = OGEBCIBKCPE();
			float num4 = num3;
			while (num3 > 0f && BKNBFELGHNJ.max.x < MLGLGFODBGK.max.x - FFJNBOFAEKN - num4)
			{
				num3 = OGEBCIBKCPE();
				num4 += num3;
			}
			if (num4 > 0f)
			{
				result = true;
			}
		}
		if (BKNBFELGHNJ.min.x < MLGLGFODBGK.min.x)
		{
			float num5 = OINOJINNADE();
			float num6 = num5;
			while (num5 > 0f && BKNBFELGHNJ.min.x < MLGLGFODBGK.min.x - num6)
			{
				num5 = OINOJINNADE();
				num6 += num5;
			}
			if (num6 > 0f)
			{
				result = true;
			}
		}
		else if (BKNBFELGHNJ.min.x > MLGLGFODBGK.min.x + FFJNBOFAEKN)
		{
			float num7 = KILLGAICNCE();
			float num8 = num7;
			while (num7 > 0f && BKNBFELGHNJ.min.x > MLGLGFODBGK.min.x + FFJNBOFAEKN + num8)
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
		JAPJDGJCPNM = 1;
		GridLayoutGroup component = FCMKJABEDAA.GetComponent<GridLayoutGroup>();
		if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedRowCount)
		{
			Debug.LogError("[LoopHorizontalScrollRect] unsupported GridLayoutGroup constraint");
		}
	}

	protected override Vector2 OEDODBGHECJ(float IMBDBDFDNLH)
	{
		return new Vector2(0f - IMBDBDFDNLH, 0f);
	}

	public LoopHorizontalScrollRect()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	protected override float PGCMAAPABCK(RectTransform OIAPNLFMIFI)
	{
		float num = AHBIGIMIJEA;
		if (PAAKPCJAKFA != null)
		{
			return num + PAAKPCJAKFA.cellSize.x;
		}
		return num + LayoutUtility.GetPreferredWidth(OIAPNLFMIFI);
	}
}
