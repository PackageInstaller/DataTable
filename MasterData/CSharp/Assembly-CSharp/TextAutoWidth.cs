using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LText))]
public class TextAutoWidth : MonoBehaviour
{
	private Vector2 initOffestMin = Vector2.zero;

	private Vector2 initOffestMax = Vector2.zero;

	private Vector2 currentOffestMin = Vector2.zero;

	private Vector2 currentOffestMax = Vector2.zero;

	private LText text;

	private bool isInit;

	public float canvasWidth;

	private void Init()
	{
		isInit = true;
		text = GetComponent<LText>();
		initOffestMin = text.rectTransform.offsetMin;
		initOffestMax = text.rectTransform.offsetMax;
		currentOffestMin = initOffestMin;
		currentOffestMax = initOffestMax;
	}

	public void UpdateTextWidth(string maxStr)
	{
		if (text == null)
		{
			Init();
		}
		text.rectTransform.offsetMin = initOffestMin;
		text.rectTransform.offsetMax = initOffestMax;
		float num = CalcTextWidth(text, maxStr);
		float width = text.rectTransform.rect.width;
		if (num < width)
		{
			float num2 = (canvasWidth - num) / 2f;
			currentOffestMin.x = num2;
			currentOffestMax.x = 0f - num2;
			text.rectTransform.offsetMin = currentOffestMin;
			text.rectTransform.offsetMax = currentOffestMax;
		}
	}

	private float CalcTextWidth(Text text, string str)
	{
		TextGenerator cachedTextGeneratorForLayout = text.cachedTextGeneratorForLayout;
		TextGenerationSettings generationSettings = text.GetGenerationSettings(Vector2.zero);
		return cachedTextGeneratorForLayout.GetPreferredWidth(str, generationSettings) / text.pixelsPerUnit;
	}
}
