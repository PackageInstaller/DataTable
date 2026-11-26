using System;
using System.Text;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Framework.UI;

[Obsolete("Please use LStaticDecorateTxt Component!!")]
[RequireComponent(typeof(LText))]
public class LDecorateText : MonoBehaviour
{
	public LText targetText;

	public bool bottomResize;

	[ContextMenu("Start")]
	public void Start()
	{
		LText component = GetComponent<LText>();
		string value = TDUiDecorateTable.GetValue(targetText.text);
		value = (string.IsNullOrEmpty(value) ? "DEFAULT" : value);
		if (bottomResize)
		{
			value = RecalculateString(component, value);
		}
		component.text = value;
	}

	public string RecalculateString(LText txt, string str)
	{
		StringBuilder stringBuilder = new StringBuilder();
		float preferredWidth = targetText.preferredWidth;
		int length = str.Length;
		int num = length / 2;
		TextGenerationSettings generationSettings = txt.GetGenerationSettings(Vector2.zero);
		float num2 = txt.cachedTextGeneratorForLayout.GetPreferredWidth(" ", generationSettings) / txt.pixelsPerUnit;
		stringBuilder.Append(str.Substring(0, num));
		for (int i = 0; (float)i < preferredWidth / num2 + 1f; i++)
		{
			stringBuilder.Append(" ");
		}
		stringBuilder.Append(str.Substring(num, length - num));
		return stringBuilder.ToString();
	}
}
