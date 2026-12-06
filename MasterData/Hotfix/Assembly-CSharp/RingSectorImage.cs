using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

[AddComponentMenu("UI/Ring Sector Image", 12)]
public class RingSectorImage : MaskableGraphic
{
	private static readonly Vector4 CPCCKLAJHNL = new Vector4(0f, 0f, 1f, 1f);

	[SerializeField]
	private Sprite m_Sprite;

	[SerializeField]
	[Range(1f, 360f)]
	private int segment = 60;

	[SerializeField]
	[Range(0f, 360f)]
	private float angle = 90f;

	[SerializeField]
	[Range(0f, 360f)]
	private float startAngle;

	[SerializeField]
	private bool clockwise = true;

	[SerializeField]
	[Range(0f, 1f)]
	private float radius = 0.5f;

	[Range(0f, 1f)]
	[SerializeField]
	private float width = 0.5f;

	public Sprite CMDEJGAGEPA
	{
		get
		{
			return m_Sprite;
		}
		set
		{
			if (!(m_Sprite == value))
			{
				m_Sprite = value;
				SetAllDirty();
			}
		}
	}

	public int PMMLALJJHCH
	{
		get
		{
			return segment;
		}
		set
		{
			EGMLBGLCEHD(value);
		}
	}

	public float IONGNCKDGBP
	{
		get
		{
			return angle;
		}
		set
		{
			MGHDDJJGMBG(ref angle, Mathf.Clamp(value, 0f, 360f));
		}
	}

	public float LNBDABIOCJF
	{
		get
		{
			return startAngle;
		}
		set
		{
			MGHDDJJGMBG(ref startAngle, Mathf.Clamp(value, 0f, 360f));
		}
	}

	public bool PHKFEIBKNBF
	{
		get
		{
			return clockwise;
		}
		set
		{
			HOFNHGOGACB(ref clockwise, value);
		}
	}

	public float EAEOCKOMKAO
	{
		get
		{
			return radius;
		}
		set
		{
			MGHDDJJGMBG(ref radius, Mathf.Clamp01(value));
		}
	}

	public float HBGMFPIEBEO
	{
		get
		{
			return width;
		}
		set
		{
			MGHDDJJGMBG(ref width, Mathf.Clamp01(value));
		}
	}

	public override Texture KNKENEMLPFD
	{
		get
		{
			if (!(m_Sprite != null))
			{
				return Graphic.s_WhiteTexture;
			}
			return m_Sprite.texture;
		}
	}

	private float PPMMJDNBLCM
	{
		get
		{
			float num = ((m_Sprite != null) ? m_Sprite.pixelsPerUnit : 100f);
			float num2 = ((canvas != null) ? canvas.referencePixelsPerUnit : 100f);
			return num / num2;
		}
	}

	private void JLMFMPLFJFL(ref int JGKAHBPHPFO, int IMBDBDFDNLH)
	{
		if (KFAKNOAFKPL(ref JGKAHBPHPFO, IMBDBDFDNLH))
		{
			SetVerticesDirty();
		}
	}

	private void MGHDDJJGMBG(ref float JGKAHBPHPFO, float IMBDBDFDNLH)
	{
		if (DHPNKOMCCEO(ref JGKAHBPHPFO, IMBDBDFDNLH))
		{
			SetVerticesDirty();
		}
	}

	public void DNBBCHIDMBF(float LHKEIALHLAM, float PABMBEGHALP, float AMJICAIODDB, float FNJIDGIMNGD, int HBACAJNDKNE, bool GMLOEMGOMCE)
	{
		if ((0u | (DHPNKOMCCEO(ref startAngle, Mathf.Clamp(LHKEIALHLAM, 0f, 360f)) ? 1u : 0u) | (DHPNKOMCCEO(ref angle, Mathf.Clamp(PABMBEGHALP, 0f, 360f)) ? 1u : 0u) | (DHPNKOMCCEO(ref radius, Mathf.Clamp01(AMJICAIODDB)) ? 1u : 0u) | (DHPNKOMCCEO(ref width, Mathf.Clamp01(FNJIDGIMNGD)) ? 1u : 0u) | (KFAKNOAFKPL(ref segment, Mathf.Max(1, HBACAJNDKNE)) ? 1u : 0u) | (PJJEDDBJNNB(ref clockwise, GMLOEMGOMCE) ? 1u : 0u)) != 0)
		{
			SetVerticesDirty();
		}
	}

	private void HOFNHGOGACB(ref bool JGKAHBPHPFO, bool IMBDBDFDNLH)
	{
		if (PJJEDDBJNNB(ref JGKAHBPHPFO, IMBDBDFDNLH))
		{
			SetVerticesDirty();
		}
	}

	private void LBDLFMAMGDN(out float BGHHAFCNBNP, out float JPENMMEHMMN, out float BNKBCEEOBJC, out float MHJBOJIOJKA)
	{
		Vector4 vector = ((m_Sprite != null) ? DataUtility.GetOuterUV(m_Sprite) : CPCCKLAJHNL);
		BGHHAFCNBNP = vector.x;
		JPENMMEHMMN = vector.y;
		BNKBCEEOBJC = vector.z;
		MHJBOJIOJKA = vector.w;
	}

	private static bool PJJEDDBJNNB(ref bool JGKAHBPHPFO, bool IMBDBDFDNLH)
	{
		if (JGKAHBPHPFO == IMBDBDFDNLH)
		{
			return false;
		}
		JGKAHBPHPFO = IMBDBDFDNLH;
		return true;
	}

	private static bool DHPNKOMCCEO(ref float JGKAHBPHPFO, float IMBDBDFDNLH)
	{
		if (Mathf.Approximately(JGKAHBPHPFO, IMBDBDFDNLH))
		{
			return false;
		}
		JGKAHBPHPFO = IMBDBDFDNLH;
		return true;
	}

	private void EGMLBGLCEHD(int IMBDBDFDNLH)
	{
		JLMFMPLFJFL(ref segment, Mathf.Max(1, IMBDBDFDNLH));
	}

	public void PEEGMFNOGNF()
	{
		if (!(m_Sprite == null))
		{
			Rect rect = m_Sprite.rect;
			float num = PPMMJDNBLCM;
			rectTransform.anchorMax = rectTransform.anchorMin;
			rectTransform.sizeDelta = new Vector2(rect.width / num, rect.height / num);
			SetAllDirty();
		}
	}

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		IMKMEEMFBJP.Clear();
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		float num = Mathf.Min(pixelAdjustedRect.width, pixelAdjustedRect.height);
		float num2 = Mathf.Clamp01(radius);
		float num3 = Mathf.Clamp01(width);
		float num4 = Mathf.Clamp01(num2 + num3);
		if (!(num4 <= 0f) && !(angle <= 0f) && !(num <= 0f))
		{
			int num5 = Mathf.Max(1, segment);
			float f = startAngle * ((float)Math.PI / 180f);
			float f2 = (clockwise ? (0f - angle) : angle) * ((float)Math.PI / 180f) / (float)num5;
			float num6 = Mathf.Cos(f2);
			float num7 = Mathf.Sin(f2);
			float num8 = Mathf.Cos(f);
			float num9 = Mathf.Sin(f);
			float num10 = num * num2 * 0.5f;
			float num11 = num * num4 * 0.5f;
			float x = pixelAdjustedRect.center.x;
			float y = pixelAdjustedRect.center.y;
			LBDLFMAMGDN(out var BGHHAFCNBNP, out var JPENMMEHMMN, out var BNKBCEEOBJC, out var MHJBOJIOJKA);
			UIVertex simpleVert = UIVertex.simpleVert;
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert.color = color;
			simpleVert2.color = color;
			float num12 = 1f / (float)num5;
			for (int i = 0; i <= num5; i++)
			{
				float x2 = Mathf.Lerp(BGHHAFCNBNP, BNKBCEEOBJC, (float)i * num12);
				simpleVert.position = new Vector2(x + num8 * num11, y + num9 * num11);
				simpleVert.uv0 = new Vector2(x2, MHJBOJIOJKA);
				IMKMEEMFBJP.AddVert(simpleVert);
				simpleVert2.position = new Vector2(x + num8 * num10, y + num9 * num10);
				simpleVert2.uv0 = new Vector2(x2, JPENMMEHMMN);
				IMKMEEMFBJP.AddVert(simpleVert2);
				float num13 = num8 * num6 - num9 * num7;
				float num14 = num9 * num6 + num8 * num7;
				num8 = num13;
				num9 = num14;
			}
			for (int j = 0; j < num5; j++)
			{
				int num15 = j * 2;
				IMKMEEMFBJP.AddTriangle(num15, num15 + 2, num15 + 1);
				IMKMEEMFBJP.AddTriangle(num15 + 2, num15 + 3, num15 + 1);
			}
		}
	}

	private static bool KFAKNOAFKPL(ref int JGKAHBPHPFO, int IMBDBDFDNLH)
	{
		if (JGKAHBPHPFO == IMBDBDFDNLH)
		{
			return false;
		}
		JGKAHBPHPFO = IMBDBDFDNLH;
		return true;
	}
}
