using UnityEngine;
using UnityEngine.UI;

public class BgScrollHelper : MonoBehaviour
{
	public ScrollRect scrollRect;

	public AspectRatioFitter bgFitter;

	private float CFGPBADGPJA = 0.5f;

	private float BGLGFIOOHLK;

	private Vector2 IELCECJECBE;

	private Vector2 LLMIPOFIFOC;

	private bool FBJADMJKLEI;

	private RectTransform ECKKFNNPDFE;

	private float EEFBHNHBLBA;

	public void HPDBDPIAAIJ(bool HNCOOLDLPDC = false)
	{
		if (ECKKFNNPDFE == null)
		{
			return;
		}
		if (HNCOOLDLPDC)
		{
			BGLGFIOOHLK += Time.deltaTime;
			IELCECJECBE = ECKKFNNPDFE.anchoredPosition;
			LLMIPOFIFOC = new Vector2(EEFBHNHBLBA / 2f - Mathf.Clamp01(scrollRect.horizontalNormalizedPosition) * EEFBHNHBLBA, 0f);
			if (EEFBHNHBLBA > 0f)
			{
				ECKKFNNPDFE.anchoredPosition = Vector2.Lerp(IELCECJECBE, LLMIPOFIFOC, BGLGFIOOHLK / CFGPBADGPJA);
			}
			FBJADMJKLEI = BGLGFIOOHLK < CFGPBADGPJA;
			return;
		}
		BGLGFIOOHLK = 0f;
		if (EEFBHNHBLBA > 0f)
		{
			float num = Mathf.Clamp01(scrollRect.horizontalNormalizedPosition);
			float num2 = EEFBHNHBLBA * 0.5f;
			float value = num2 - num * EEFBHNHBLBA;
			value = Mathf.Clamp(value, 0f - num2, num2);
			ECKKFNNPDFE.anchoredPosition = new Vector2(value, 0f);
		}
	}

	private void KHPOMBLNMMK()
	{
		Vector2 vector = new Vector2(1280f, 720f);
		vector = new Vector2(1600f, 900f);
		float num = Screen.width;
		float num2 = Screen.height;
		_ = vector.x / vector.y;
		float num3 = num / num2;
		if (bgFitter != null)
		{
			EEFBHNHBLBA = vector.y * bgFitter.aspectRatio - vector.y * num3;
		}
	}

	public void LPGHBBNLIFA()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}
	}

	private void Start()
	{
		KHPOMBLNMMK();
	}

	private void Awake()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}
	}

	private void Update()
	{
		HPDBDPIAAIJ(FBJADMJKLEI);
	}
}
