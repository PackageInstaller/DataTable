using UnityEngine;
using UnityEngine.UI;

namespace FloatingTextSystem;

public class FloatingTextView : MonoBehaviour
{
	[SerializeField]
	private RectTransform m_RectTransform;

	[SerializeField]
	private Text m_Text;

	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	[SerializeField]
	private Outline m_Outline;

	private FloatingTextPreset IFINBJEMINP;

	private FloatingTextEmitter ELGHNKANILH;

	private float JHAPPEPODDK;

	private Vector2 CLOPLHEEMGA;

	private bool DGAMLHPNBJM;

	private FloatingTextEmitterSample APPMFNDGDJE;

	private float DNONPNGDEHA;

	private void KAEAKCBELDO()
	{
		float num = Mathf.Max(0.01f, DNONPNGDEHA);
		float aDMNLHCIEIB = Mathf.Clamp01(JHAPPEPODDK / num);
		Vector2 vector = ELGHNKANILH.CDMAKEPGHCO(APPMFNDGDJE, JHAPPEPODDK);
		m_RectTransform.anchoredPosition = CLOPLHEEMGA + (vector - APPMFNDGDJE.startOffset);
		float num2 = ELGHNKANILH.MCMMBOGGIIF(APPMFNDGDJE, aDMNLHCIEIB);
		m_RectTransform.localScale = Vector3.one * num2;
		float alpha = ELGHNKANILH.DOBCNHFCLLN(aDMNLHCIEIB);
		m_CanvasGroup.alpha = alpha;
		if (JHAPPEPODDK >= num)
		{
			Object.Destroy(gameObject);
		}
	}

	public FloatingTextView()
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

	private void IIGIEMEPFGI(string FCMKJABEDAA)
	{
		if (m_Text == null || IFINBJEMINP == null)
		{
			return;
		}
		m_Text.text = FCMKJABEDAA;
		m_Text.color = IFINBJEMINP.textColor;
		m_Text.font = ((IFINBJEMINP.font != null) ? IFINBJEMINP.font : Resources.GetBuiltinResource<Font>("Arial.ttf"));
		if (m_Outline != null)
		{
			if (IFINBJEMINP.useOutline)
			{
				m_Outline.enabled = true;
				m_Outline.effectColor = IFINBJEMINP.outlineColor;
				m_Outline.effectDistance = new Vector2(IFINBJEMINP.outlineWidth, IFINBJEMINP.outlineWidth);
			}
			else
			{
				m_Outline.enabled = false;
			}
		}
	}

	public void PADJHECFOCO(FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII, string EFAOABPGIJN, Vector2 MNJIFEKAMHN)
	{
		if (AIHIBIFENJL == null || LJOMPOBEGII == null)
		{
			Debug.LogWarning("FloatingTextView: Preset or animation preset is null.");
			Object.Destroy(gameObject);
			return;
		}
		PCJMLHAEHCO();
		if (m_RectTransform == null || m_Text == null || m_CanvasGroup == null)
		{
			Debug.LogWarning("FloatingTextView: Required UI components are missing.");
			Object.Destroy(gameObject);
			return;
		}
		IFINBJEMINP = AIHIBIFENJL;
		ELGHNKANILH = LJOMPOBEGII;
		JHAPPEPODDK = 0f;
		DGAMLHPNBJM = true;
		IIGIEMEPFGI(EFAOABPGIJN);
		APPMFNDGDJE = ELGHNKANILH.NJBNENLKOPO();
		DNONPNGDEHA = Mathf.Max(0.01f, APPMFNDGDJE.lifeTime);
		CLOPLHEEMGA = MNJIFEKAMHN + APPMFNDGDJE.startOffset;
		m_RectTransform.anchoredPosition = CLOPLHEEMGA;
		m_RectTransform.localScale = Vector3.one * ELGHNKANILH.MCMMBOGGIIF(APPMFNDGDJE, 0f);
		m_CanvasGroup.alpha = ELGHNKANILH.DOBCNHFCLLN(0f);
	}

	private void PCJMLHAEHCO()
	{
		if (m_RectTransform == null)
		{
			m_RectTransform = transform as RectTransform;
		}
		if (m_Text == null)
		{
			m_Text = GetComponentInChildren<Text>();
		}
		if (m_CanvasGroup == null)
		{
			m_CanvasGroup = GetComponent<CanvasGroup>();
			if (m_CanvasGroup == null)
			{
				m_CanvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
		}
		if (m_Outline == null)
		{
			m_Outline = GetComponentInChildren<Outline>();
		}
	}

	private void Update()
	{
		if (DGAMLHPNBJM && IFINBJEMINP != null && ELGHNKANILH != null)
		{
			JHAPPEPODDK += Time.deltaTime;
			KAEAKCBELDO();
		}
	}

	public static FloatingTextView CPHAJOBJLKL(Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject("FloatingText")
		{
			layer = NMMILDIJDLE.gameObject.layer
		};
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.sizeDelta = new Vector2(300f, 100f);
		CanvasGroup canvasGroup = gameObject.AddComponent<CanvasGroup>();
		Text text = gameObject.AddComponent<Text>();
		text.alignment = TextAnchor.MiddleCenter;
		text.raycastTarget = false;
		text.text = "0";
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		Outline outline = gameObject.AddComponent<Outline>();
		outline.enabled = false;
		FloatingTextView floatingTextView = gameObject.AddComponent<FloatingTextView>();
		floatingTextView.m_RectTransform = rectTransform;
		floatingTextView.m_Text = text;
		floatingTextView.m_CanvasGroup = canvasGroup;
		floatingTextView.m_Outline = outline;
		return floatingTextView;
	}
}
