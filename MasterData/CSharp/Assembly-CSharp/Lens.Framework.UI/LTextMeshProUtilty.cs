using System.Text;
using Azur.Gameplay.Table;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public static class LTextMeshProUtilty
{
	public static bool IsUnicodeWhite(char ch, int level)
	{
		return TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().IsUnicodeWhite(ch, level);
	}

	public static bool IsUnicodeWhite(string text, int level = 0)
	{
		for (int i = 0; i < text.Length; i++)
		{
			if (!IsUnicodeWhite(text.get_Chars(i), level))
			{
				return false;
			}
		}
		return true;
	}

	public static string UnicodeWhiteFilter(string text, int level = 0)
	{
		if (IsUnicodeWhite(text, level))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			if (IsUnicodeWhite(text.get_Chars(i), level))
			{
				stringBuilder.Append(text.get_Chars(i));
			}
		}
		return stringBuilder.ToString();
	}

	public static string UnicodeWhiteFilterWithFullWidthLength(string text, int maxLength, int level = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		for (int i = 0; i < text.Length; i++)
		{
			char c = text.get_Chars(i);
			if (IsUnicodeWhite(c, level))
			{
				num += ((!IsFullWidthChar(c)) ? 1 : 2);
				if (num <= maxLength)
				{
					stringBuilder.Append(c);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static bool IsFullWidthChar(char ch)
	{
		if ((ch < 'ᄀ' || ch > 'ᅟ') && (ch < '⺀' || ch > '〾') && (ch < 'ぁ' || ch > '㏿') && (ch < '㐀' || ch > '䶿') && (ch < '一' || ch > '鿿') && (ch < 'ꥠ' || ch > '\ua97f') && (ch < '가' || ch > '힣') && (ch < '豈' || ch > '\ufaff') && (ch < '︰' || ch > '\ufe4f') && (ch < '！' || ch > '｠'))
		{
			if (ch >= '￠')
			{
				return ch <= '￦';
			}
			return false;
		}
		return true;
	}

	public static void SetCharacterAlpha(TMP_TextInfo textInfo, int index, float alpha)
	{
		TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[index];
		if (tMP_CharacterInfo.isVisible)
		{
			int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
			int vertexIndex = tMP_CharacterInfo.vertexIndex;
			Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
			for (int i = vertexIndex; i < vertexIndex + 4; i++)
			{
				Color color = colors[i];
				color.a = alpha;
				colors[i] = color;
			}
		}
	}

	public static void SetAllCharactersAlpha(this LTextMeshProUGUI tmp, byte alpha, bool submit = true)
	{
		if (tmp == null)
		{
			return;
		}
		TMP_TextInfo textInfo = tmp.textInfo;
		int characterCount = textInfo.characterCount;
		for (int i = 0; i < characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (tMP_CharacterInfo.isVisible)
			{
				int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
				Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
				for (int j = 0; j < colors.Length; j++)
				{
					Color color = colors[j];
					color.a = (int)alpha;
					colors[j] = color;
				}
			}
		}
		if (submit)
		{
			tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}
	}

	public static void RecalculateLayoutHeightByRenderedBounds(this LTextMeshProUGUI tmp)
	{
		tmp.ForceMeshUpdate(ignoreActiveState: true);
		if (tmp.TryGetComponent<LayoutElement>(out var component))
		{
			float num = ((tmp.textInfo.lineCount > 0) ? (tmp.GetRenderedValues().y + Mathf.Max(0f, tmp.margin.y) + Mathf.Max(0f, tmp.margin.w)) : 0f);
			component.preferredHeight = Mathf.Ceil(num * 100f) / 100f;
			LayoutRebuilder.ForceRebuildLayoutImmediate(tmp.rectTransform);
		}
	}
}
