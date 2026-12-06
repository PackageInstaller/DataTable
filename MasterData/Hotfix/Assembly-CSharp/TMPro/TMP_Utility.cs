using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace TMPro;

public static class TMP_Utility
{
	public static Vector2 CalculateTextSize(string content, float fontSize, float lineSpacing, TMP_FontAsset font, float maxWidth)
	{
		if (string.IsNullOrEmpty(content) || font == null)
		{
			return Vector2.zero;
		}
		float scale = fontSize / (float)font.faceInfo.pointSize * font.faceInfo.scale;
		float width = 0f;
		float num = 0f;
		float rowWidth = 0f;
		float temp = 0f;
		List<List<int>> lines = new List<List<int>>();
		lines.Add(new List<int>(32));
		int row = 0;
		string text = Regex.Replace(content, "<[^>]*>", "").Replace("|", "\n");
		for (int i = 0; i < text.Length; i++)
		{
			if (text.get_Chars(i) == '\n' || text.get_Chars(i) == '\r')
			{
				NewLine();
				continue;
			}
			if (text.get_Chars(i) == '\\')
			{
				if (i < text.Length - 2 && text.get_Chars(i + 1) == 'n')
				{
					i++;
					NewLine();
				}
				continue;
			}
			char c = text.get_Chars(i);
			if (!FindChar(font, c))
			{
				Debug.LogError($"找不到字符:{text.get_Chars(i)}");
			}
			lines.get_Item(row).Add(c);
		}
		num = font.faceInfo.lineHeight * scale * (float)lines.Count + (float)Mathf.Max(lines.Count - 1, 0) * lineSpacing * fontSize * 0.01f;
		return new Vector2(width.CeilFormat(), num.CeilFormat());
		void AddChar(TMP_Character character)
		{
			float num2 = character.glyph.metrics.horizontalAdvance * scale;
			temp = rowWidth + num2;
			if (temp > maxWidth)
			{
				NewLine();
			}
			rowWidth += num2;
			if (rowWidth > width)
			{
				width = rowWidth;
			}
		}
		bool FindChar(TMP_FontAsset fontAsset, char c2)
		{
			TMP_Character character = null;
			fontAsset.HasCharacter(c2, searchFallbacks: true, tryAddCharacter: true);
			TMP_FontUtilities.SearchForCharacter(fontAsset, c2, out character);
			if (character != null)
			{
				AddChar(character);
				return true;
			}
			return false;
		}
		void NewLine()
		{
			lines.Add(new List<int>(32));
			row++;
			rowWidth = 0f;
		}
	}

	private static float CeilFormat(this float value, int target = 100)
	{
		return (float)Mathf.CeilToInt(value * (float)target) * 1f / (float)target;
	}
}
