using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
[RequireComponent(typeof(Text))]
[DisallowMultipleComponent]
public class LTextUnderline : BaseMeshEffect
{
	public class UnderlineTagInfo
	{
		public int startIndex;

		public int endIndex;

		public int realIndex;

		public int mainbodyIndex;

		public int offset;

		public UnderlineTagInfo(UnderlineTagInfo data)
		{
			startIndex = data.startIndex;
			endIndex = data.endIndex;
			realIndex = data.realIndex;
			mainbodyIndex = data.mainbodyIndex;
			offset = data.offset;
		}

		public UnderlineTagInfo()
		{
			startIndex = 0;
			endIndex = 0;
			realIndex = 0;
			mainbodyIndex = 0;
			offset = 0;
		}
	}

	[TextArea(3, 10)]
	[SerializeField]
	private string m_TaggedText = string.Empty;

	[Header("下划线是否忽略换行符")]
	public bool ignoreBreakSign = true;

	[Header("下划线宽度")]
	[Range(0f, 100f)]
	[SerializeField]
	private float _lineHeight = 1.5f;

	private float _lineHeightHalf = 0.75f;

	[Header("行高是否两端扩展,否则向下扩展")]
	public bool lineHeightJustify = true;

	public float lineOffset;

	[Header("是否使用自定义颜色，否则跟随文字颜色")]
	public bool useCustomLineColor;

	public Color32 lineColor = Color.white;

	[Header("横线对齐到行的上下中间")]
	public bool lineAlignToMiddle;

	[Header("是否使用<u></u>来作为显示线的起止依据，否则是全文字段显示")]
	public bool useUnderlineTag = true;

	private List<UnderlineTagInfo> m_customLineIndexArray = new List<UnderlineTagInfo>();

	private Text m_text;

	private UICharInfo[] m_characters;

	private UILineInfo[] m_lines;

	private char[] m_textChars;

	private List<UIVertex> m_stream;

	private int m_characterCountVisible;

	private UIVertex[] m_underlineUIVertexs = new UIVertex[6];

	[SerializeField]
	private Stack<UnderlineTagInfo> m_UnderlineParamStack = new Stack<UnderlineTagInfo>();

	private List<UnderlineTagInfo> m_UnderlineTagInfos = new List<UnderlineTagInfo>();

	private StringBuilder m_TextBuilder = new StringBuilder();

	public string taggedText
	{
		get
		{
			return m_TaggedText;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(m_TaggedText))
				{
					m_TaggedText = "";
					OnTaggedTextChanged();
				}
			}
			else if (m_TaggedText != value)
			{
				m_TaggedText = value;
				OnTaggedTextChanged();
			}
		}
	}

	public float lineHeight
	{
		get
		{
			return _lineHeight;
		}
		set
		{
			_lineHeight = value;
			_lineHeightHalf = value * 0.5f;
		}
	}

	protected override void Awake()
	{
		m_text = GetComponent<Text>();
		if (!(m_text == null))
		{
			m_text.RegisterDirtyMaterialCallback(OnFontMaterialChanged);
		}
	}

	protected override void OnDestroy()
	{
		m_text.UnregisterDirtyMaterialCallback(OnFontMaterialChanged);
		base.OnDestroy();
	}

	private void OnTaggedTextChanged()
	{
		if (m_text == null)
		{
			return;
		}
		m_UnderlineTagInfos.Clear();
		m_UnderlineParamStack.Clear();
		m_TextBuilder.Clear();
		int validTagCnt = 0;
		bool flag = TextTagUtility.AllCustomTagValid(m_TaggedText, "u", ref validTagCnt, withParams: false);
		int num = 0;
		string text = "<u";
		string text2 = "</u>";
		for (int i = 0; i < m_TaggedText.Length; i++)
		{
			char c = m_TaggedText.get_Chars(i);
			int startIndex = 0;
			if (c != '<')
			{
				continue;
			}
			if (TextTagUtility.IsTagName(m_TaggedText, text, i, ref startIndex) & flag)
			{
				int closeIndex = 0;
				string param = "";
				if (TextTagUtility.CloseOfHrefStartTag(m_TaggedText, startIndex, ref closeIndex, ref param))
				{
					string value = m_TaggedText.Substring(num, i - num);
					UnderlineTagInfo underlineTagInfo = new UnderlineTagInfo();
					m_TextBuilder.Append(value);
					underlineTagInfo.startIndex = m_TextBuilder.Length;
					m_UnderlineParamStack.Push(underlineTagInfo);
					i = closeIndex;
					num = i + 1;
				}
			}
			else if ((TextTagUtility.IsTagName(m_TaggedText, text2, i, ref startIndex) & flag) && m_UnderlineParamStack.Count > 0)
			{
				string value2 = m_TaggedText.Substring(num, i - num);
				UnderlineTagInfo underlineTagInfo2 = m_UnderlineParamStack.Pop();
				string input = Regex.Replace(m_TextBuilder.ToString(), "\n", "");
				input = Regex.Replace(input, " ", "");
				underlineTagInfo2.mainbodyIndex = Regex.Replace(input, "<[^>]*>", "").Length + 1;
				m_TextBuilder.Append(value2);
				underlineTagInfo2.endIndex = m_TextBuilder.Length - 1;
				underlineTagInfo2.realIndex = num;
				m_UnderlineTagInfos.Add(underlineTagInfo2);
				i += text2.Length - 1;
				num = i + 1;
			}
		}
		if (num < m_TaggedText.Length)
		{
			m_TextBuilder.Append(m_TaggedText.Substring(num));
		}
		string text3 = m_TextBuilder.ToString();
		m_text.text = text3;
		m_text.SetMaterialDirty();
	}

	private void SetCustomLineIndexArray()
	{
		m_customLineIndexArray.Clear();
		m_characters = m_text.cachedTextGenerator.GetCharactersArray();
		for (int i = 0; i < m_UnderlineTagInfos.Count; i++)
		{
			int num = 0;
			for (int j = m_UnderlineTagInfos.get_Item(i).startIndex; j < m_UnderlineTagInfos.get_Item(i).endIndex; j++)
			{
				UnderlineTagInfo underlineTagInfo = new UnderlineTagInfo(m_UnderlineTagInfos.get_Item(i));
				underlineTagInfo.startIndex = j;
				underlineTagInfo.endIndex = underlineTagInfo.startIndex + 1;
				underlineTagInfo.offset = num;
				if (m_characters.Length > j && m_characters[j].charWidth > 0f && j > m_UnderlineTagInfos.get_Item(i).startIndex)
				{
					num++;
				}
				m_customLineIndexArray.Add(underlineTagInfo);
			}
			if (m_UnderlineTagInfos.get_Item(i).startIndex == m_UnderlineTagInfos.get_Item(i).endIndex)
			{
				UnderlineTagInfo underlineTagInfo2 = new UnderlineTagInfo(m_UnderlineTagInfos.get_Item(i));
				underlineTagInfo2.startIndex = m_UnderlineTagInfos.get_Item(i).startIndex;
				underlineTagInfo2.endIndex = underlineTagInfo2.startIndex;
				underlineTagInfo2.offset = num;
				int startIndex = m_UnderlineTagInfos.get_Item(i).startIndex;
				if (m_characters.Length > startIndex && m_characters[startIndex].charWidth > 0f)
				{
					num++;
				}
				m_customLineIndexArray.Add(underlineTagInfo2);
			}
		}
	}

	private void OnFontMaterialChanged()
	{
		m_text.font.RequestCharactersInTexture("*", m_text.fontSize, m_text.fontStyle);
	}

	private Vector2 GetUnderlineCharUV()
	{
		if (m_text.font.GetCharacterInfo('*', out var info, m_text.fontSize, m_text.fontStyle))
		{
			return (info.uvBottomLeft + info.uvBottomRight + info.uvTopLeft + info.uvTopRight) * 0.25f;
		}
		return Vector2.zero;
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (IsActive())
		{
			m_characters = m_text.cachedTextGenerator.GetCharactersArray();
			m_lines = m_text.cachedTextGenerator.GetLinesArray();
			if (ignoreBreakSign)
			{
				m_textChars = m_text.text.ToCharArray();
			}
			m_characterCountVisible = m_text.cachedTextGenerator.characterCountVisible;
			m_stream = new List<UIVertex>();
			vh.GetUIVertexStream(m_stream);
			vh.Clear();
			SetCustomLineIndexArray();
			if (useUnderlineTag)
			{
				DrawCustomLine(vh);
			}
			else
			{
				DrawAllLinesLine(vh);
			}
			vh.AddUIVertexTriangleStream(m_stream);
		}
	}

	private int GetCharInLineIndex(int charIndex)
	{
		int num = m_lines.Length - 1;
		for (int i = 0; i < num; i++)
		{
			UILineInfo uILineInfo = m_lines[i];
			if (charIndex >= uILineInfo.startCharIdx && charIndex < m_lines[i + 1].startCharIdx)
			{
				return i;
			}
		}
		if (charIndex >= m_lines[num].startCharIdx && charIndex < m_characters.Length)
		{
			return num;
		}
		return -1;
	}

	private void DrawAllLinesLine(VertexHelper vh)
	{
		Vector2 underlineCharUV = GetUnderlineCharUV();
		UIVertex[] verticesArray = m_text.cachedTextGenerator.GetVerticesArray();
		for (int i = 0; i < m_lines.Length; i++)
		{
			UILineInfo uILineInfo = m_lines[i];
			int num = 0;
			if (i + 1 < m_lines.Length)
			{
				int startCharIdx = m_lines[i + 1].startCharIdx;
				if (startCharIdx == m_lines[i].startCharIdx)
				{
					continue;
				}
				num = startCharIdx - 1;
			}
			else
			{
				if (m_characterCountVisible == 0)
				{
					continue;
				}
				num = m_characterCountVisible - 1;
			}
			float lineBottomY = GetLineBottomY(i);
			AddUnderlineVertTriangle(vh, uILineInfo.startCharIdx, num, uILineInfo.startCharIdx, uILineInfo.startCharIdx, 0, 0f, lineBottomY, underlineCharUV, verticesArray);
		}
	}

	private void DrawCustomLine(VertexHelper vh)
	{
		Vector2 underlineCharUV = GetUnderlineCharUV();
		int num = m_characterCountVisible - 1;
		m_text.text.ToCharArray();
		UIVertex[] verticesArray = m_text.cachedTextGenerator.GetVerticesArray();
		for (int i = 0; i < m_customLineIndexArray.Count; i++)
		{
			UnderlineTagInfo underlineTagInfo = m_customLineIndexArray.get_Item(i);
			int num2 = underlineTagInfo.startIndex;
			int num3 = underlineTagInfo.endIndex;
			int realIndex = underlineTagInfo.realIndex;
			int mainbodyIndex = underlineTagInfo.mainbodyIndex;
			if (num3 < num2)
			{
				num2 = underlineTagInfo.endIndex;
				num3 = underlineTagInfo.startIndex;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num3 > num)
			{
				num3 = num;
			}
			if (num2 >= m_characterCountVisible)
			{
				continue;
			}
			int charInLineIndex = GetCharInLineIndex(num2);
			int charInLineIndex2 = GetCharInLineIndex(num3);
			if (charInLineIndex != charInLineIndex2)
			{
				for (int j = charInLineIndex; j <= charInLineIndex2; j++)
				{
					float lineBottomY = GetLineBottomY(j);
					int startIndex = num2;
					int endIndex = num3;
					if (j == charInLineIndex)
					{
						endIndex = m_lines[j + 1].startCharIdx - 1;
					}
					else if (j == charInLineIndex2)
					{
						startIndex = m_lines[j].startCharIdx;
					}
					else
					{
						startIndex = m_lines[j].startCharIdx;
						endIndex = m_lines[j + 1].startCharIdx - 1;
					}
					AddUnderlineVertTriangle(vh, startIndex, endIndex, realIndex, mainbodyIndex, underlineTagInfo.offset, 0f, lineBottomY, underlineCharUV, verticesArray);
				}
			}
			else
			{
				float lineBottomY2 = GetLineBottomY(charInLineIndex);
				AddUnderlineVertTriangle(vh, num2, num3, realIndex, mainbodyIndex, underlineTagInfo.offset, 0f, lineBottomY2, underlineCharUV, verticesArray);
			}
		}
	}

	private float GetLineBottomY(int lineIndex)
	{
		UILineInfo uILineInfo = m_lines[lineIndex];
		return (uILineInfo.topY - (lineAlignToMiddle ? ((float)uILineInfo.height * 0.5f) : ((float)uILineInfo.height)) - lineOffset) / m_text.pixelsPerUnit;
	}

	private Vector2 GetCharCursorPos(int charIdx, float firstCharOff)
	{
		return m_characters[charIdx].cursorPos / m_text.pixelsPerUnit;
	}

	private void AddUnderlineVertTriangle(VertexHelper vh, int startIndex, int endIndex, int realIndex, int mainbodyIndex, int offset, float firstCharOff, float bottomY, Vector2 uv0, UIVertex[] uiVertices)
	{
		if (ignoreBreakSign && m_textChars[endIndex] == '\n')
		{
			endIndex--;
		}
		if (endIndex >= startIndex)
		{
			Vector3 position = new Vector3(GetCharCursorPos(startIndex, firstCharOff).x, bottomY + (lineHeightJustify ? _lineHeightHalf : 0f), 0f);
			Vector3 position2 = new Vector3(position.x, position.y - lineHeight, 0f);
			Vector3 position3 = new Vector3(GetCharCursorPos(endIndex, firstCharOff).x + m_characters[endIndex].charWidth / m_text.pixelsPerUnit, position2.y, 0f);
			Vector3 position4 = new Vector3(position3.x, position.y, 0f);
			UIVertex simpleVert = UIVertex.simpleVert;
			m_text.text.ToCharArray();
			if (useCustomLineColor)
			{
				simpleVert.color = lineColor;
			}
			else if (uiVertices.Length > (mainbodyIndex + offset) * 4 - 1)
			{
				simpleVert.color = uiVertices[(mainbodyIndex + offset) * 4 - 1].color;
			}
			else
			{
				simpleVert.color = uiVertices[^1].color;
			}
			simpleVert.uv0 = uv0;
			simpleVert.position = position;
			m_underlineUIVertexs[0] = simpleVert;
			m_underlineUIVertexs[3] = simpleVert;
			simpleVert.position = position2;
			m_underlineUIVertexs[5] = simpleVert;
			simpleVert.position = position3;
			m_underlineUIVertexs[2] = simpleVert;
			m_underlineUIVertexs[4] = simpleVert;
			simpleVert.position = position4;
			m_underlineUIVertexs[1] = simpleVert;
			m_stream.AddRange(m_underlineUIVertexs);
		}
	}
}
