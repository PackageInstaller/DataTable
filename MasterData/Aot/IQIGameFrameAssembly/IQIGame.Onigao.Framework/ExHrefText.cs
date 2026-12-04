using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExHrefText : ExText, IPointerClickHandler, IEventSystemHandler
{
	private class HrefSegment
	{
		public int type;

		public string Param;

		public int VertexStart;

		public int VertexLength;

		public readonly List<Rect> ClickRects = new List<Rect>();

		public readonly List<Color32> UnderlineColors = new List<Color32>();
	}

	public static Func<string, ExText, string> HrefParser;

	public static Action<ExText, int, string, Vector2> ClickEvent;

	private const string HrefStartTag = "<href";

	private const string HrefEndTag = "</href>";

	private static readonly Vector2 SolidColorUv = new Vector2(-1f, -1f);

	private readonly List<HrefSegment> _hrefSegments = new List<HrefSegment>();

	private readonly List<UIVertex> _meshVertices = new List<UIVertex>();

	private readonly UIVertex[] _tempVerts = new UIVertex[4];

	private readonly TextGenerator _textGenerator = new TextGenerator();

	private readonly TextGenerator _layoutTextGenerator = new TextGenerator();

	private string _rawSource;

	private string _parsedSourceFromParser;

	private string _parsedSource;

	private string _parsedText = string.Empty;

	public override string text
	{
		get
		{
			return base.text;
		}
		set
		{
			value = value ?? string.Empty;
			if (!(m_Text == value))
			{
				m_Text = value;
				SetParsedTextDirty();
			}
		}
	}

	public override float preferredWidth
	{
		get
		{
			EnsureParsedText();
			TextGenerationSettings generationSettings = GetGenerationSettings(Vector2.zero);
			return _layoutTextGenerator.GetPreferredWidth(_parsedText, generationSettings) / pixelsPerUnit;
		}
	}

	public override float preferredHeight
	{
		get
		{
			EnsureParsedText();
			TextGenerationSettings generationSettings = GetGenerationSettings(new Vector2(GetPixelAdjustedRect().size.x, 0f));
			return _layoutTextGenerator.GetPreferredHeight(_parsedText, generationSettings) / pixelsPerUnit;
		}
	}

	private event Action<ExHrefText, int, string, Vector2> _selfClickEvent;

	private event Func<string, ExHrefText, string> _selfHrefParser;

	protected override void Awake()
	{
		base.Awake();
		raycastTarget = true;
	}

	protected override void OnEnable()
	{
		_textGenerator.Invalidate();
		_layoutTextGenerator.Invalidate();
		base.OnEnable();
		Font.textureRebuilt += OnFontTextureRebuilt;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		Font.textureRebuilt -= OnFontTextureRebuilt;
	}

	private void OnFontTextureRebuilt(Font rebuiltFont)
	{
		if (rebuiltFont != font || m_DisableFontTextureRebuiltCallback)
		{
			return;
		}
		_textGenerator.Invalidate();
		_layoutTextGenerator.Invalidate();
		if (IsActive())
		{
			if (CanvasUpdateRegistry.IsRebuildingGraphics() || CanvasUpdateRegistry.IsRebuildingLayout())
			{
				UpdateGeometry();
			}
			else
			{
				SetAllDirty();
			}
		}
	}

	public void AddClickListener(Action<ExHrefText, int, string, Vector2> action)
	{
		_selfClickEvent += action;
	}

	public void RemoveClickListener(Action<ExHrefText, int, string, Vector2> action)
	{
		_selfClickEvent -= action;
	}

	public void ClearClickListeners()
	{
		_selfClickEvent = null;
	}

	public void AddHrefParser(Func<string, ExHrefText, string> parser)
	{
		if (parser != null)
		{
			_selfHrefParser += parser;
			SetParsedTextDirty();
		}
	}

	public void RemoveHrefParser(Func<string, ExHrefText, string> parser)
	{
		if (parser != null)
		{
			_selfHrefParser -= parser;
			SetParsedTextDirty();
		}
	}

	public void ClearHrefParser()
	{
		_selfHrefParser = null;
		SetParsedTextDirty();
	}

	private void SetParsedTextDirty()
	{
		_rawSource = null;
		_parsedSourceFromParser = null;
		_parsedSource = null;
		SetVerticesDirty();
		SetLayoutDirty();
	}

	private string GetParsedSourceText(string value)
	{
		value = value ?? string.Empty;
		if (_rawSource == value && _parsedSourceFromParser != null)
		{
			return _parsedSourceFromParser;
		}
		_rawSource = value;
		if (_selfHrefParser != null)
		{
			_parsedSourceFromParser = _selfHrefParser(value, this) ?? value;
			return _parsedSourceFromParser;
		}
		_parsedSourceFromParser = HrefParser?.Invoke(value, this) ?? value;
		return _parsedSourceFromParser;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint);
		for (int i = 0; i < _hrefSegments.Count; i++)
		{
			HrefSegment hrefSegment = _hrefSegments[i];
			for (int j = 0; j < hrefSegment.ClickRects.Count; j++)
			{
				if (hrefSegment.ClickRects[j].Contains(localPoint))
				{
					if (_selfClickEvent != null)
					{
						_selfClickEvent?.Invoke(this, hrefSegment.type, hrefSegment.Param, eventData.position);
					}
					else
					{
						ClickEvent?.Invoke(this, hrefSegment.type, hrefSegment.Param, eventData.position);
					}
					return;
				}
			}
		}
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		EnsureParsedText();
		PopulateTextMesh(toFill);
		BuildClickRects(toFill);
		AddUnderlineQuads(toFill);
	}

	private void EnsureParsedText()
	{
		string parsedSourceText = GetParsedSourceText(m_Text);
		if (_parsedSource == parsedSourceText)
		{
			return;
		}
		_parsedSource = parsedSourceText;
		_hrefSegments.Clear();
		if (string.IsNullOrEmpty(parsedSourceText))
		{
			_parsedText = string.Empty;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(parsedSourceText.Length);
		int visibleCount = 0;
		int newLineCount = 0;
		int vertexCharacterCount = 0;
		int num = 0;
		while (num < parsedSourceText.Length)
		{
			int endIndex;
			if (IsHrefStart(parsedSourceText, num) && TryParseHref(parsedSourceText, num, out var nextIndex, out var showText, out var type, out var param))
			{
				HrefSegment item = new HrefSegment
				{
					type = type,
					Param = param,
					VertexStart = vertexCharacterCount,
					VertexLength = CountVertexCharacters(showText)
				};
				_hrefSegments.Add(item);
				stringBuilder.Append(showText);
				AccumulateVisible(showText, ref visibleCount, ref newLineCount);
				AccumulateVertexCharacters(showText, ref vertexCharacterCount);
				num = nextIndex;
			}
			else if (TryReadRichTextTag(parsedSourceText, num, out endIndex))
			{
				stringBuilder.Append(parsedSourceText, num, endIndex - num + 1);
				num = endIndex + 1;
			}
			else
			{
				char c = parsedSourceText[num++];
				stringBuilder.Append(c);
				visibleCount++;
				if (c == '\n')
				{
					newLineCount++;
				}
				if (HasTextVertex(c))
				{
					vertexCharacterCount++;
				}
			}
		}
		_parsedText = stringBuilder.ToString();
	}

	private void PopulateTextMesh(VertexHelper toFill)
	{
		if (font == null)
		{
			return;
		}
		m_DisableFontTextureRebuiltCallback = true;
		TextGenerationSettings generationSettings = GetGenerationSettings(rectTransform.rect.size);
		_textGenerator.PopulateWithErrors(_parsedText, generationSettings, gameObject);
		IList<UIVertex> verts = _textGenerator.verts;
		float num = 1f / pixelsPerUnit;
		int count = verts.Count;
		if (count <= 0)
		{
			toFill.Clear();
			m_DisableFontTextureRebuiltCallback = false;
			return;
		}
		Vector2 vector = new Vector2(verts[0].position.x, verts[0].position.y) * num;
		vector = PixelAdjustPoint(vector) - vector;
		toFill.Clear();
		for (int i = 0; i < count; i++)
		{
			int num2 = i & 3;
			_tempVerts[num2] = verts[i];
			_tempVerts[num2].position *= num;
			_tempVerts[num2].position.x += vector.x;
			_tempVerts[num2].position.y += vector.y;
			if (num2 == 3)
			{
				toFill.AddUIVertexQuad(_tempVerts);
			}
		}
		m_DisableFontTextureRebuiltCallback = false;
	}

	private void BuildClickRects(VertexHelper vh)
	{
		_meshVertices.Clear();
		if (_meshVertices.Capacity < vh.currentVertCount)
		{
			_meshVertices.Capacity = vh.currentVertCount;
		}
		UIVertex vertex = default;
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			vh.PopulateUIVertex(ref vertex, i);
			_meshVertices.Add(vertex);
		}
		for (int j = 0; j < _hrefSegments.Count; j++)
		{
			HrefSegment hrefSegment = _hrefSegments[j];
			hrefSegment.ClickRects.Clear();
			hrefSegment.UnderlineColors.Clear();
			int num = hrefSegment.VertexStart * 4;
			int num2 = num + hrefSegment.VertexLength * 4 - 1;
			if (hrefSegment.VertexLength <= 0 || num < 0 || num2 >= _meshVertices.Count)
			{
				continue;
			}
			Bounds bounds = GetCharacterBounds(num);
			Bounds bounds2 = bounds;
			Color32 item = _meshVertices[num].color;
			for (int k = 1; k < hrefSegment.VertexLength; k++)
			{
				int num3 = num + k * 4;
				Bounds characterBounds = GetCharacterBounds(num3);
				if (characterBounds.min.x <= bounds2.min.x)
				{
					hrefSegment.ClickRects.Add(new Rect(bounds.min, bounds.size));
					hrefSegment.UnderlineColors.Add(item);
					bounds = characterBounds;
					item = _meshVertices[num3].color;
				}
				else
				{
					bounds.Encapsulate(characterBounds.min);
					bounds.Encapsulate(characterBounds.max);
				}
				bounds2 = characterBounds;
			}
			hrefSegment.ClickRects.Add(new Rect(bounds.min, bounds.size));
			hrefSegment.UnderlineColors.Add(item);
		}
	}

	private Bounds GetCharacterBounds(int firstVertexIndex)
	{
		Bounds result = new Bounds(_meshVertices[firstVertexIndex].position, Vector3.zero);
		for (int i = 1; i < 4; i++)
		{
			result.Encapsulate(_meshVertices[firstVertexIndex + i].position);
		}
		return result;
	}

	private void AddUnderlineQuads(VertexHelper vh)
	{
		float height = Mathf.Max(2f / pixelsPerUnit, (float)fontSize * 0.1f);
		float num = 0f - Mathf.Max(1f / pixelsPerUnit, (float)fontSize * 0.02f);
		for (int i = 0; i < _hrefSegments.Count; i++)
		{
			HrefSegment hrefSegment = _hrefSegments[i];
			for (int j = 0; j < hrefSegment.ClickRects.Count; j++)
			{
				Rect rect = hrefSegment.ClickRects[j];
				if (!(rect.width <= 0f) && !(rect.height <= 0f))
				{
					Color32 underlineColor = color;
					if (j < hrefSegment.UnderlineColors.Count)
					{
						underlineColor = hrefSegment.UnderlineColors[j];
					}
					AddUnderlineQuad(vh, rect.xMin, rect.xMax, rect.yMin + num, height, underlineColor);
				}
			}
		}
	}

	private static void AddUnderlineQuad(VertexHelper vh, float xMin, float xMax, float yMin, float height, Color32 underlineColor)
	{
		float y = yMin + height;
		int currentVertCount = vh.currentVertCount;
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.color = underlineColor;
		simpleVert.uv0 = SolidColorUv;
		simpleVert.position = new Vector3(xMin, yMin, 0f);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(xMin, y, 0f);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(xMax, y, 0f);
		vh.AddVert(simpleVert);
		simpleVert.position = new Vector3(xMax, yMin, 0f);
		vh.AddVert(simpleVert);
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		vh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	private static bool IsHrefStart(string value, int index)
	{
		if (index + "<href".Length > value.Length)
		{
			return false;
		}
		for (int i = 0; i < "<href".Length; i++)
		{
			if (char.ToLowerInvariant(value[index + i]) != "<href"[i])
			{
				return false;
			}
		}
		int num = index + "<href".Length;
		if (num < value.Length && value[num] != '>')
		{
			return char.IsWhiteSpace(value[num]);
		}
		return true;
	}

	private static bool TryParseHref(string value, int startIndex, out int nextIndex, out string showText, out int type, out string param)
	{
		nextIndex = startIndex;
		showText = string.Empty;
		type = 0;
		param = string.Empty;
		int num = value.IndexOf('>', startIndex);
		if (num < 0)
		{
			return false;
		}
		int num2 = num + 1;
		int num3 = value.IndexOf("</href>", num2, StringComparison.OrdinalIgnoreCase);
		if (num3 < 0)
		{
			return false;
		}
		string tagContent = value.Substring(startIndex + "<href".Length, num - startIndex - "<href".Length);
		if (!int.TryParse(GetAttributeValue(tagContent, "type"), out type))
		{
			return false;
		}
		param = GetAttributeValue(tagContent, "param") ?? string.Empty;
		showText = value.Substring(num2, num3 - num2);
		nextIndex = num3 + "</href>".Length;
		return true;
	}

	private static string GetAttributeValue(string tagContent, string attributeName)
	{
		int i = 0;
		while (i < tagContent.Length)
		{
			for (; i < tagContent.Length && char.IsWhiteSpace(tagContent[i]); i++)
			{
			}
			int num = i;
			for (; i < tagContent.Length && !char.IsWhiteSpace(tagContent[i]) && tagContent[i] != '='; i++)
			{
			}
			if (num == i)
			{
				i++;
				continue;
			}
			string a = tagContent.Substring(num, i - num);
			for (; i < tagContent.Length && char.IsWhiteSpace(tagContent[i]); i++)
			{
			}
			if (i >= tagContent.Length || tagContent[i] != '=')
			{
				continue;
			}
			for (i++; i < tagContent.Length && char.IsWhiteSpace(tagContent[i]); i++)
			{
			}
			if (i >= tagContent.Length)
			{
				break;
			}
			string result;
			if (tagContent[i] == '"' || tagContent[i] == '\'')
			{
				char value = tagContent[i++];
				int num2 = i;
				int num3 = tagContent.IndexOf(value, num2);
				if (num3 < 0)
				{
					return null;
				}
				result = tagContent.Substring(num2, num3 - num2);
				i = num3 + 1;
			}
			else
			{
				int num4 = i;
				for (; i < tagContent.Length && !char.IsWhiteSpace(tagContent[i]); i++)
				{
				}
				result = tagContent.Substring(num4, i - num4);
			}
			if (!string.Equals(a, attributeName, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			return result;
		}
		return null;
	}

	public static bool TryReadRichTextTag(string value, int startIndex, out int endIndex)
	{
		endIndex = -1;
		if (string.IsNullOrEmpty(value) || startIndex < 0 || startIndex >= value.Length || value[startIndex] != '<')
		{
			return false;
		}
		int num = value.IndexOf('>', startIndex + 1);
		if (num < 0)
		{
			return false;
		}
		for (int i = startIndex + 1; i < num; i++)
		{
			if (value[i] == '<')
			{
				return false;
			}
		}
		int num2 = startIndex + 1;
		bool flag = num2 < num && value[num2] == '/';
		if (flag)
		{
			num2++;
		}
		int num3 = value.IndexOf('=', num2, num - num2);
		bool flag2 = num3 >= 0;
		int length = (flag2 ? num3 : num) - num2;
		bool num4 = MatchesName(value, num2, length, "b") || MatchesName(value, num2, length, "i");
		bool flag3 = MatchesName(value, num2, length, "size") || MatchesName(value, num2, length, "color") || MatchesName(value, num2, length, "material");
		bool num5;
		if (!num4)
		{
			if (!flag3)
			{
				goto IL_0105;
			}
			num5 = flag2 != flag;
		}
		else
		{
			num5 = !flag2;
		}
		if (num5)
		{
			endIndex = num;
			return true;
		}
		goto IL_0105;
		IL_0105:
		return false;
	}

	private static bool MatchesName(string value, int startIndex, int length, string name)
	{
		if (length == name.Length)
		{
			return string.Compare(value, startIndex, name, 0, length, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	private static void AccumulateVisible(string value, ref int visibleCount, ref int newLineCount)
	{
		int num = 0;
		while (num < value.Length)
		{
			if (TryReadRichTextTag(value, num, out var endIndex))
			{
				num = endIndex + 1;
				continue;
			}
			if (value[num] == '\n')
			{
				newLineCount++;
			}
			visibleCount++;
			num++;
		}
	}

	private static int CountVertexCharacters(string value)
	{
		int vertexCharacterCount = 0;
		AccumulateVertexCharacters(value, ref vertexCharacterCount);
		return vertexCharacterCount;
	}

	private static void AccumulateVertexCharacters(string value, ref int vertexCharacterCount)
	{
		int num = 0;
		while (num < value.Length)
		{
			if (TryReadRichTextTag(value, num, out var endIndex))
			{
				num = endIndex + 1;
				continue;
			}
			if (HasTextVertex(value[num]))
			{
				vertexCharacterCount++;
			}
			num++;
		}
	}

	private static bool HasTextVertex(char c)
	{
		return !char.IsWhiteSpace(c);
	}
}
