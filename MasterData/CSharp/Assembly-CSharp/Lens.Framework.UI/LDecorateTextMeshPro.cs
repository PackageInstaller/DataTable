using System;
using System.Text;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Framework.UI;

[Obsolete("Please use LStaticDecorateTxt Component!!")]
[RequireComponent(typeof(LTextMeshProUGUI))]
public class LDecorateTextMeshPro : MonoBehaviour
{
	public LTextMeshProUGUI targetText;

	public bool bottomResize;

	public float SingleSpaceWidth = 2f;

	public bool AdjustSymmetry;

	[ContextMenu("Start")]
	public void Start()
	{
		LTextMeshProUGUI component = GetComponent<LTextMeshProUGUI>();
		string value = TDUiDecorateTable.GetValue(targetText.text);
		value = (string.IsNullOrEmpty(value) ? "DEFAULT" : value);
		if (bottomResize)
		{
			value = RecalculateString(component, value);
		}
		component.text = value;
	}

	public string RecalculateString(LTextMeshProUGUI txt, string str)
	{
		StringBuilder stringBuilder = new StringBuilder();
		float preferredWidth = targetText.preferredWidth;
		int length = str.Length;
		int num = length / 2;
		if (AdjustSymmetry && length % 2 == 1)
		{
			num++;
		}
		float num2 = SingleSpaceWidth * txt.pixelsPerUnit;
		stringBuilder.Append(str.Substring(0, num));
		for (int i = 0; (float)i < preferredWidth / num2 + 1f; i++)
		{
			stringBuilder.Append(" ");
		}
		stringBuilder.Append(str.Substring(num, length - num));
		if (AdjustSymmetry && length % 2 == 1)
		{
			stringBuilder.Append("A");
		}
		return stringBuilder.ToString();
	}
}
