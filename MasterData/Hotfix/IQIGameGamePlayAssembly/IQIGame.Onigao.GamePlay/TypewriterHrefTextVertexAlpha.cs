using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class TypewriterHrefTextVertexAlpha : ExText, IPointerClickHandler, IEventSystemHandler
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

	private const string HrefStartTag = "<href";

	private const string HrefEndTag = "</href>";

	private static readonly Vector2 SolidColorUv = new Vector2(-1f, -1f);

	[SerializeField]
	public float speed = 10f;

	[SerializeField]
	public bool useAutoSize;

	[SerializeField]
	public int fontWidth = 36;

	[SerializeField]
	public int fontHeight = 45;

	[SerializeField]
	public int lineFontNum = 25;

	[SerializeField]
	public float stepWaitTime = 1f;

	private readonly List<HrefSegment> _hrefSegments = new List<HrefSegment>();

	private readonly List<UIVertex> _meshVertices = new List<UIVertex>();

	private readonly List<int> _stepLength = new List<int>();

	private readonly UIVertex[] _tempVerts = new UIVertex[4];

	private readonly TextGenerator _textGenerator = new TextGenerator();

	private readonly TextGenerator _layoutTextGenerator = new TextGenerator();

	private readonly StringBuilder _tempSb = new StringBuilder();

	private string _rawSource;

	private string _parsedSourceFromParser;

	private string _parsedSource;

	private string _unformattedParsedText = string.Empty;

	private string _parsedText = string.Empty;

	private string _targetText;

	private int _visibleCharacterCount;

	private int _totalCharacterCount;

	private int _playIndex;

	private bool _waitNext;

	private bool _auto;

	private bool _hasTargetText;

	private float _time;

	private Action _onContentComplete;

	private AutoResetUniTaskCompletionSource _uniTaskCompletionSource;

	private float fontTime
	{
		get
		{
			if (!(speed <= 0f))
			{
				return 1f / speed;
			}
			return float.PositiveInfinity;
		}
	}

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
				_hasTargetText = false;
				_targetText = value;
				_visibleCharacterCount = _totalCharacterCount;
				SetParsedTextDirty();
			}
		}
	}

	public virtual string targetText
	{
		get
		{
			return _targetText;
		}
		set
		{
			_stepLength.Clear();
			SetTargetText(value ?? string.Empty);
			_stepLength.Add(_totalCharacterCount);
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

	public virtual bool isPlaying
	{
		get
		{
			if (_uniTaskCompletionSource == null)
			{
				return _visibleCharacterCount < _totalCharacterCount;
			}
			return true;
		}
	}

	private event Action<TypewriterHrefTextVertexAlpha, int, string, Vector2> _selfClickEvent;

	private event Func<string, TypewriterHrefTextVertexAlpha, string> _selfHrefParser;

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

	public virtual void SetTargetTextList(string[] list)
	{
		_stepLength.Clear();
		_tempSb.Clear();
		int num = 0;
		if (list != null)
		{
			for (int i = 0; i < list.Length; i++)
			{
				string value = list[i] ?? string.Empty;
				_tempSb.Append(value);
				string value2 = NormalizeLineEndings(GetParsedSourceText(value));
				num += CountVisibleCharacters(value2);
				_stepLength.Add(num);
			}
		}
		SetTargetText(_tempSb.ToString());
		for (int j = 0; j < _stepLength.Count; j++)
		{
			_stepLength.set_Item(j, GetFormattedVisibleCharacterCount(_stepLength.get_Item(j)));
		}
		if (_stepLength.Count > 0)
		{
			_stepLength.set_Item(_stepLength.Count - 1, _totalCharacterCount);
		}
	}

	public virtual void SetAuto(bool auto)
	{
		_auto = auto;
	}

	public virtual UniTask ToUniTask()
	{
		if (_uniTaskCompletionSource != null)
		{
			return _uniTaskCompletionSource.Task;
		}
		_uniTaskCompletionSource = AutoResetUniTaskCompletionSource.Create();
		return _uniTaskCompletionSource.Task;
	}

	public virtual bool NextStep(bool bAutoNextStep = true)
	{
		_time = 0f;
		if (isPlaying && _stepLength.Count > 0)
		{
			int currentStepLength = GetCurrentStepLength();
			if (_visibleCharacterCount < currentStepLength)
			{
				SetVisibleCharacterCount(currentStepLength);
				if (_visibleCharacterCount < _totalCharacterCount)
				{
					_waitNext = true;
				}
				return true;
			}
			if (bAutoNextStep)
			{
				_playIndex++;
				if (_playIndex < _stepLength.Count)
				{
					_waitNext = false;
					return true;
				}
				Skip();
				return false;
			}
		}
		bool result = isPlaying;
		Skip();
		return result;
	}

	public virtual void Skip()
	{
		if (isPlaying)
		{
			SetVisibleCharacterCount(_totalCharacterCount);
			_onContentComplete?.Invoke();
		}
		CompleteTask();
	}

	public virtual void RegisterOnContentComplete(Action onContentComplete)
	{
		_onContentComplete = onContentComplete;
		if (!isPlaying)
		{
			_onContentComplete?.Invoke();
		}
	}

	public virtual void UnRegisterOnContentComplete()
	{
		_onContentComplete = null;
	}

	public virtual void OnUpdate(float deltaTime)
	{
		if (!isPlaying || string.IsNullOrEmpty(_targetText) || (_waitNext && !_auto))
		{
			return;
		}
		_time += deltaTime;
		if (_waitNext)
		{
			if (_time > stepWaitTime)
			{
				NextStep();
			}
		}
		else if (!(_time < fontTime))
		{
			_time -= fontTime;
			int currentStepLength = GetCurrentStepLength();
			if (_visibleCharacterCount < currentStepLength - 1)
			{
				SetVisibleCharacterCount(_visibleCharacterCount + 1);
			}
			else
			{
				NextStep(bAutoNextStep: false);
			}
		}
	}

	public void AddClickListener(Action<TypewriterHrefTextVertexAlpha, int, string, Vector2> action)
	{
		_selfClickEvent += action;
	}

	public void RemoveClickListener(Action<TypewriterHrefTextVertexAlpha, int, string, Vector2> action)
	{
		_selfClickEvent -= action;
	}

	public void ClearClickListeners()
	{
		_selfClickEvent = null;
	}

	public void AddHrefParser(Func<string, TypewriterHrefTextVertexAlpha, string> parser)
	{
		if (parser != null)
		{
			_selfHrefParser += parser;
			SetParsedTextDirty();
			RefreshTypewriterCount();
		}
	}

	public void RemoveHrefParser(Func<string, TypewriterHrefTextVertexAlpha, string> parser)
	{
		if (parser != null)
		{
			_selfHrefParser -= parser;
			SetParsedTextDirty();
			RefreshTypewriterCount();
		}
	}

	public void ClearHrefParser()
	{
		_selfHrefParser = null;
		SetParsedTextDirty();
		RefreshTypewriterCount();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint);
		for (int i = 0; i < _hrefSegments.Count; i++)
		{
			HrefSegment hrefSegment = _hrefSegments.get_Item(i);
			for (int j = 0; j < hrefSegment.ClickRects.Count; j++)
			{
				if (hrefSegment.ClickRects.get_Item(j).Contains(localPoint))
				{
					if (_selfClickEvent != null)
					{
						_selfClickEvent?.Invoke(this, hrefSegment.type, hrefSegment.Param, eventData.position);
					}
					else
					{
						ExHrefText.ClickEvent?.Invoke(this, hrefSegment.type, hrefSegment.Param, eventData.position);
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
		int currentVisibleVertexCount = GetCurrentVisibleVertexCount();
		ApplyTypewriterAlpha(toFill, currentVisibleVertexCount);
		BuildClickRects(toFill, currentVisibleVertexCount);
		AddUnderlineQuads(toFill);
	}

	private void SetTargetText(string value)
	{
		_waitNext = false;
		_playIndex = 0;
		string text = value ?? string.Empty;
		if (!isPlaying || text != _targetText)
		{
			_time = 0f;
			_targetText = text;
			_hasTargetText = true;
			m_Text = text;
			SetParsedTextDirty();
			EnsureParsedText();
			_totalCharacterCount = CountVisibleCharacters(_parsedText);
			SetVisibleCharacterCount(0);
			if (useAutoSize)
			{
				int totalCharacterCount = _totalCharacterCount;
				int num = Math.Min(totalCharacterCount, lineFontNum) * fontWidth;
				int num2 = (totalCharacterCount / lineFontNum + 1) * fontHeight;
				rectTransform.sizeDelta = new Vector2(num, num2);
			}
			SetVerticesDirty();
		}
		CompleteTask();
		_waitNext = false;
	}

	private void RefreshTypewriterCount()
	{
		if (_hasTargetText)
		{
			EnsureParsedText();
			_totalCharacterCount = CountVisibleCharacters(_parsedText);
			_visibleCharacterCount = Mathf.Clamp(_visibleCharacterCount, 0, _totalCharacterCount);
			SetVerticesDirty();
		}
	}

	private int GetCurrentStepLength()
	{
		if (_stepLength.Count == 0)
		{
			return _totalCharacterCount;
		}
		if (_playIndex < _stepLength.Count)
		{
			return _stepLength.get_Item(_playIndex);
		}
		return _stepLength.get_Item(_stepLength.Count - 1);
	}

	private void SetVisibleCharacterCount(int value)
	{
		int num = Mathf.Clamp(value, 0, _totalCharacterCount);
		if (_visibleCharacterCount != num)
		{
			_visibleCharacterCount = num;
			SetVerticesDirty();
		}
	}

	private void CompleteTask()
	{
		if (_uniTaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource uniTaskCompletionSource = _uniTaskCompletionSource;
			_uniTaskCompletionSource = null;
			uniTaskCompletionSource.TrySetResult();
		}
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
		_parsedSourceFromParser = ExHrefText.HrefParser?.Invoke(value, this) ?? value;
		return _parsedSourceFromParser;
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
			_unformattedParsedText = string.Empty;
			_parsedText = string.Empty;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(parsedSourceText.Length);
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
				AccumulateVertexCharacters(showText, ref vertexCharacterCount);
				num = nextIndex;
			}
			else if (ExUGUIExtension.TryReadRichTextTag(parsedSourceText, num, out endIndex))
			{
				stringBuilder.Append(parsedSourceText, num, endIndex - num + 1);
				num = endIndex + 1;
			}
			else
			{
				char c = parsedSourceText.get_Chars(num++);
				stringBuilder.Append(c);
				if (HasTextVertex(c))
				{
					vertexCharacterCount++;
				}
			}
		}
		_unformattedParsedText = NormalizeLineEndings(stringBuilder.ToString());
		_parsedText = this.FormationPunctuationInLine(_unformattedParsedText, _layoutTextGenerator);
	}

	private int GetFormattedVisibleCharacterCount(int unformattedVisibleCharacterCount)
	{
		int index = 0;
		int index2 = 0;
		int num = 0;
		int num2 = 0;
		while (num < unformattedVisibleCharacterCount && index2 < _parsedText.Length)
		{
			SkipRichTextTags(_unformattedParsedText, ref index);
			SkipRichTextTags(_parsedText, ref index2);
			if (index >= _unformattedParsedText.Length || index2 >= _parsedText.Length)
			{
				break;
			}
			if (_parsedText.get_Chars(index2) == '\n' && _unformattedParsedText.get_Chars(index) != '\n')
			{
				index2++;
				num2++;
				continue;
			}
			index++;
			index2++;
			num++;
			num2++;
		}
		return num2;
	}

	private static void SkipRichTextTags(string value, ref int index)
	{
		int endIndex;
		while (index < value.Length && ExUGUIExtension.TryReadRichTextTag(value, index, out endIndex))
		{
			index = endIndex + 1;
		}
	}

	private static string NormalizeLineEndings(string value)
	{
		return (value ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
	}

	private void PopulateTextMesh(VertexHelper toFill)
	{
		if (font == null)
		{
			toFill.Clear();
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
		Vector2 vector = new Vector2(verts.get_Item(0).position.x, verts.get_Item(0).position.y) * num;
		vector = PixelAdjustPoint(vector) - vector;
		toFill.Clear();
		for (int i = 0; i < count; i++)
		{
			int num2 = i & 3;
			_tempVerts[num2] = verts.get_Item(i);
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

	private int GetCurrentVisibleVertexCount()
	{
		if (!_hasTargetText || _visibleCharacterCount >= _totalCharacterCount)
		{
			return int.MaxValue;
		}
		return CountVertexCharacters(_parsedText, _visibleCharacterCount);
	}

	private void ApplyTypewriterAlpha(VertexHelper toFill, int visibleVertexCount)
	{
		if (!_hasTargetText || visibleVertexCount == int.MaxValue)
		{
			return;
		}
		int num = toFill.currentVertCount / 4;
		UIVertex vertex = default;
		for (int i = visibleVertexCount; i < num; i++)
		{
			int num2 = i * 4;
			for (int j = 0; j < 4; j++)
			{
				toFill.PopulateUIVertex(ref vertex, num2 + j);
				Color32 color = vertex.color;
				color.a = 0;
				vertex.color = color;
				toFill.SetUIVertex(vertex, num2 + j);
			}
		}
	}

	private void BuildClickRects(VertexHelper vh, int visibleVertexCount)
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
			HrefSegment hrefSegment = _hrefSegments.get_Item(j);
			hrefSegment.ClickRects.Clear();
			hrefSegment.UnderlineColors.Clear();
			int num = hrefSegment.VertexLength;
			if (visibleVertexCount != int.MaxValue)
			{
				num = Mathf.Clamp(visibleVertexCount - hrefSegment.VertexStart, 0, hrefSegment.VertexLength);
			}
			int num2 = hrefSegment.VertexStart * 4;
			int num3 = num2 + num * 4 - 1;
			if (num <= 0 || num2 < 0 || num3 >= _meshVertices.Count)
			{
				continue;
			}
			Bounds bounds = GetCharacterBounds(num2);
			Bounds bounds2 = bounds;
			Color32 item = _meshVertices.get_Item(num2).color;
			for (int k = 1; k < num; k++)
			{
				int num4 = num2 + k * 4;
				Bounds characterBounds = GetCharacterBounds(num4);
				if (characterBounds.min.x <= bounds2.min.x)
				{
					hrefSegment.ClickRects.Add(new Rect(bounds.min, bounds.size));
					hrefSegment.UnderlineColors.Add(item);
					bounds = characterBounds;
					item = _meshVertices.get_Item(num4).color;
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
		Bounds result = new Bounds(_meshVertices.get_Item(firstVertexIndex).position, Vector3.zero);
		for (int i = 1; i < 4; i++)
		{
			result.Encapsulate(_meshVertices.get_Item(firstVertexIndex + i).position);
		}
		return result;
	}

	private void AddUnderlineQuads(VertexHelper vh)
	{
		float height = Mathf.Max(2f / pixelsPerUnit, (float)fontSize * 0.1f);
		float num = 0f - Mathf.Max(1f / pixelsPerUnit, (float)fontSize * 0.02f);
		for (int i = 0; i < _hrefSegments.Count; i++)
		{
			HrefSegment hrefSegment = _hrefSegments.get_Item(i);
			for (int j = 0; j < hrefSegment.ClickRects.Count; j++)
			{
				Rect rect = hrefSegment.ClickRects.get_Item(j);
				if (!(rect.width <= 0f) && !(rect.height <= 0f))
				{
					Color32 underlineColor = color;
					if (j < hrefSegment.UnderlineColors.Count)
					{
						underlineColor = hrefSegment.UnderlineColors.get_Item(j);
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
			if (char.ToLowerInvariant(value.get_Chars(index + i)) != "<href".get_Chars(i))
			{
				return false;
			}
		}
		int num = index + "<href".Length;
		if (num < value.Length && value.get_Chars(num) != '>')
		{
			return char.IsWhiteSpace(value.get_Chars(num));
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
			for (; i < tagContent.Length && char.IsWhiteSpace(tagContent.get_Chars(i)); i++)
			{
			}
			int num = i;
			for (; i < tagContent.Length && !char.IsWhiteSpace(tagContent.get_Chars(i)) && tagContent.get_Chars(i) != '='; i++)
			{
			}
			if (num == i)
			{
				i++;
				continue;
			}
			string a = tagContent.Substring(num, i - num);
			for (; i < tagContent.Length && char.IsWhiteSpace(tagContent.get_Chars(i)); i++)
			{
			}
			if (i >= tagContent.Length || tagContent.get_Chars(i) != '=')
			{
				continue;
			}
			for (i++; i < tagContent.Length && char.IsWhiteSpace(tagContent.get_Chars(i)); i++)
			{
			}
			if (i >= tagContent.Length)
			{
				break;
			}
			string result;
			if (tagContent.get_Chars(i) == '"' || tagContent.get_Chars(i) == '\'')
			{
				char value = tagContent.get_Chars(i++);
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
				for (; i < tagContent.Length && !char.IsWhiteSpace(tagContent.get_Chars(i)); i++)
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

	private static int CountVisibleCharacters(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		while (num2 < value.Length)
		{
			int endIndex;
			if (IsHrefStart(value, num2) && TryParseHref(value, num2, out var nextIndex, out var showText, out var _, out var _))
			{
				num += CountVisibleCharacters(showText);
				num2 = nextIndex;
			}
			else if (ExUGUIExtension.TryReadRichTextTag(value, num2, out endIndex))
			{
				num2 = endIndex + 1;
			}
			else
			{
				num++;
				num2++;
			}
		}
		return num;
	}

	private static int CountVertexCharacters(string value)
	{
		return CountVertexCharacters(value, int.MaxValue);
	}

	private static int CountVertexCharacters(string value, int visibleCharacterLimit)
	{
		int vertexCharacterCount = 0;
		int visibleCharacterCount = 0;
		AccumulateVertexCharacters(value, ref vertexCharacterCount, ref visibleCharacterCount, visibleCharacterLimit);
		return vertexCharacterCount;
	}

	private static void AccumulateVertexCharacters(string value, ref int vertexCharacterCount)
	{
		int visibleCharacterCount = 0;
		AccumulateVertexCharacters(value, ref vertexCharacterCount, ref visibleCharacterCount, int.MaxValue);
	}

	private static void AccumulateVertexCharacters(string value, ref int vertexCharacterCount, ref int visibleCharacterCount, int visibleCharacterLimit)
	{
		int num = 0;
		while (num < value.Length && visibleCharacterCount < visibleCharacterLimit)
		{
			if (ExUGUIExtension.TryReadRichTextTag(value, num, out var endIndex))
			{
				num = endIndex + 1;
				continue;
			}
			if (HasTextVertex(value.get_Chars(num)))
			{
				vertexCharacterCount++;
			}
			visibleCharacterCount++;
			num++;
		}
	}

	private static bool HasTextVertex(char c)
	{
		return !char.IsWhiteSpace(c);
	}
}
