using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/TextMeshPro/Ruby")]
public class TextMeshProRuby : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public float left;

		public _003C_003Ec__DisplayClass23_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CInitVisibleIndexList_003Eb__0(float right)
		{
			return right >= left;
		}
	}

	private TMP_Text textMeshPro;

	[SerializeField]
	private float offsetY;

	private List<int> visivleIndexList = new List<int>();

	public TMP_Text TextMeshPro => LHNGKALMHLN.MCJFCCOOKJM(this, ref textMeshPro);

	public float OffsetY
	{
		get
		{
			return offsetY;
		}
		set
		{
			offsetY = value;
		}
	}

	internal float RubyWidth { get; private set; }

	internal float TextWidth { get; private set; }

	private List<int> VisivleIndexList => visivleIndexList;

	internal void SetColor(Color color)
	{
		TextMeshPro.color = color;
	}

	internal void SetVisibleIndex(int index)
	{
		int maxVisibleCharacters = 0;
		for (int i = 0; i < VisivleIndexList.Count && index >= VisivleIndexList.get_Item(i); i++)
		{
			maxVisibleCharacters = i + 1;
		}
		TextMeshPro.maxVisibleCharacters = maxVisibleCharacters;
	}

	internal void Init(TMP_TextInfo textInfo, TextMeshProRubyInfo rubyInfo, Vector2 pivotOffset)
	{
		MakeRubyText(textInfo, rubyInfo, pivotOffset);
		InitVisibleIndexList(textInfo, rubyInfo);
	}

	internal void MakeRubyText(TMP_TextInfo textInfo, TextMeshProRubyInfo rubyInfo, Vector2 pivotOffset)
	{
		TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[rubyInfo.BeginIndex];
		TMP_CharacterInfo tMP_CharacterInfo2 = textInfo.characterInfo[rubyInfo.EndIndex];
		float x = tMP_CharacterInfo.bottomLeft.x;
		float x2 = tMP_CharacterInfo2.bottomRight.x;
		float num = (x + x2) / 2f;
		float textWidth = x2 - x;
		float num2 = textInfo.lineInfo[tMP_CharacterInfo.lineNumber].ascender + OffsetY;
		MakeRubyText(num + pivotOffset.x, num2 + pivotOffset.y, textWidth, rubyInfo.Ruby, tMP_CharacterInfo.color);
	}

	private void MakeRubyText(float x, float y, float textWidth, string text, Color color)
	{
		TextWidth = textWidth;
		TextMeshPro.rectTransform.pivot = new Vector2(0.5f, 0f);
		TextMeshPro.rectTransform.anchoredPosition = new Vector2(x, y);
		TextMeshPro.text = text;
		TextMeshPro.color = color;
		RubyWidth = TextMeshPro.preferredWidth;
		if (RubyWidth >= TextWidth)
		{
			LHNGKALMHLN.PNKHBCMAHLG(TextMeshPro.rectTransform, RubyWidth);
		}
		else
		{
			LHNGKALMHLN.PNKHBCMAHLG(TextMeshPro.rectTransform, TextWidth);
			float num = (TextWidth - RubyWidth) / (float)text.Length / 2f;
			Vector4 margin = TextMeshPro.margin;
			margin.x = num;
			margin.z = num;
			TextMeshPro.margin = margin;
		}
		TextMeshPro.alignment = TextAlignmentOptions.BottomFlush;
		TextMeshPro.ForceMeshUpdate();
	}

	private void InitVisibleIndexList(TMP_TextInfo textInfo, TextMeshProRubyInfo rubyInfo)
	{
		List<float> list = new List<float>();
		for (int i = rubyInfo.BeginIndex; i <= rubyInfo.EndIndex; i++)
		{
			list.Add(textInfo.characterInfo[i].bottomRight.x);
		}
		VisivleIndexList.Clear();
		float x = TextMeshPro.rectTransform.anchoredPosition.x;
		int characterCount = TextMeshPro.textInfo.characterCount;
		for (int j = 0; j < characterCount; j++)
		{
			_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass23_0();
			CS_0024_003C_003E8__locals2.left = TextMeshPro.textInfo.characterInfo[j].bottomLeft.x + x;
			int num = list.FindIndex((float right) => right >= CS_0024_003C_003E8__locals2.left);
			if (num < 0)
			{
				num = list.Count - 1;
			}
			num += rubyInfo.BeginIndex;
			VisivleIndexList.Add(num);
		}
	}
}
