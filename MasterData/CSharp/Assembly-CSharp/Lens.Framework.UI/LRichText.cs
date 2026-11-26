using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI.Events;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LRichText", 10)]
[ExecuteAlways]
public class LRichText : LText, IPointerClickHandler, IEventSystemHandler
{
	public enum RubyShowType
	{
		RUBY_ALIGNMENT,
		BASE_ALIGNMENT
	}

	[Serializable]
	public class RubyData
	{
		public int fontSize = 10;

		public float yOffset = 5f;

		public Color color = Color.white;

		public RubyShowType showType;

		public LTextStyle textStyle;

		public LTextColorStyle colorStyle;

		public string styleName;
	}

	[Serializable]
	public class SubFontData
	{
		public string styleName;

		public LTextStyle textStyle;

		public LTextColorStyle colorStyle;

		public float yOffset;
	}

	[Serializable]
	public class RichTextHrefEvent : UnityEvent2<string>
	{
	}

	public delegate GameObject GetPrefab(string path);

	public delegate void ReleasePrefab(GameObject go);

	public enum LineAlignment
	{
		Down,
		Mid,
		Up
	}

	private class HrefTagInfo
	{
		public int startIndex;

		public int overrideStartIndex;

		public int endIndex;

		public int overrideEndIndex;

		public string param;

		public List<Rect> boxes;
	}

	private class PrefabTagInfo
	{
		public int startIndex;

		public int overrideStartIndex;

		public string path;

		public float width;

		public float height;

		public float scale;

		public Vector3 pos;

		public bool used;

		public float showHeight => height * scale;
	}

	public class RubyTagInfo
	{
		public int startIndex;

		public int endIndex;

		public int startIndexWithoutRichTag;

		public string str;

		public bool dontClearMark;
	}

	public class SubFontTagInfo
	{
		public int startIndex;

		public int endIndex;

		public string content;

		public float width;

		public float height;

		public float mainHeight;
	}

	[TextArea(3, 10)]
	[SerializeField]
	private string m_RichText;

	private StringBuilder m_TextBuilder = new StringBuilder();

	private UIVertex m_TempVertex = UIVertex.simpleVert;

	[SerializeField]
	private RubyData m_RubyData = new RubyData();

	[SerializeField]
	private SubFontData m_SubFontData = new SubFontData();

	private bool m_NeedDrawRuby;

	private bool m_NeedDrawSubFont;

	private TextGenerationSettings m_RubyTGSetting;

	private TextGenerationSettings m_SubFontTGSetting;

	private List<LText> m_RubyTextList = new List<LText>();

	private List<int> m_LineStartIndex = new List<int>();

	private List<LText> m_SubFontTextList = new List<LText>();

	private List<ITextEffect> m_selfTextEffectList = new List<ITextEffect>();

	private bool m_selfHasTextWriter;

	private List<ITextEffect> m_tempTextEffectCache = new List<ITextEffect>();

	private const string ColorRichTagFormat = "<color=#ffffff></color>";

	[SerializeField]
	private RichTextHrefEvent m_OnClick = new RichTextHrefEvent();

	private Dictionary<int, float> m_dicLineBottomPos = new Dictionary<int, float>();

	[SerializeField]
	private bool m_Dirty;

	public static GetPrefab OnGetPrefab;

	protected static readonly GetPrefab OnGetPrefabDefault = (string path) =>
	{
		if (string.IsNullOrEmpty(path))
		{
			return (GameObject)null;
		}
		if (!path.EndsWith(".prefab"))
		{
			path += ".prefab";
		}
		GameObject gameObject = null;
		return Application.isPlaying ? PrefabManager.Instance.Instantiate(path, EAssetOperationModule.UI) : gameObject;
	};

	public static ReleasePrefab OnReleasePrefab;

	protected static readonly ReleasePrefab OnReleasePrefabDefault = (GameObject go) =>
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(go);
		}
	};

	[SerializeField]
	private LineAlignment m_LineAlignment;

	[SerializeField]
	private Stack<string> m_HrefParamStack = new Stack<string>();

	[SerializeField]
	private List<HrefTagInfo> m_HrefTagInfos = new List<HrefTagInfo>();

	[SerializeField]
	private Stack<RubyTagInfo> m_RubyParamStack = new Stack<RubyTagInfo>();

	[SerializeField]
	private List<RubyTagInfo> m_RubyTagInfos = new List<RubyTagInfo>();

	[SerializeField]
	private List<PrefabTagInfo> m_PrefabTagInfos = new List<PrefabTagInfo>();

	[SerializeField]
	private List<GameObject> m_ShowPrefabs = new List<GameObject>();

	[SerializeField]
	private Stack<SubFontTagInfo> m_SubFontParamStack = new Stack<SubFontTagInfo>();

	[SerializeField]
	private List<SubFontTagInfo> m_SubFontTagInfos = new List<SubFontTagInfo>();

	private UIVertex[] m_TempVerts = new UIVertex[4];

	public RubyData rubyData
	{
		get
		{
			return m_RubyData;
		}
		set
		{
			m_RubyData = value;
		}
	}

	public SubFontData subFontData
	{
		get
		{
			return m_SubFontData;
		}
		set
		{
			m_SubFontData = value;
		}
	}

	public RichTextHrefEvent onClick
	{
		get
		{
			return m_OnClick;
		}
		set
		{
			m_OnClick = value;
		}
	}

	public LineAlignment lineAlignment
	{
		get
		{
			return m_LineAlignment;
		}
		set
		{
			if (m_LineAlignment != value)
			{
				m_LineAlignment = value;
				SetVerticesDirty();
				SetLayoutDirty();
			}
		}
	}

	public string richText
	{
		get
		{
			return m_RichText;
		}
		set
		{
			isSetText = true;
			m_StaticTextKey = string.Empty;
			bool flag = m_RichText != value;
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(m_Text))
				{
					return;
				}
				m_Text = "";
				SetVerticesDirty();
			}
			else if (flag)
			{
				m_Text = Parse(I18NManager.FinalizeLangText(value));
				SetVerticesDirty();
				SetLayoutDirty();
			}
			m_RichText = value;
		}
	}

	protected override void Set(float value)
	{
		base.Set(value);
		richText = text;
	}

	protected override void OnEnable()
	{
		GetComponents(m_selfTextEffectList);
		m_selfHasTextWriter = false;
		foreach (ITextEffect selfTextEffect in m_selfTextEffectList)
		{
			if (selfTextEffect is ITextWriter)
			{
				m_selfHasTextWriter = true;
				break;
			}
		}
		supportRichText = true;
		alignByGeometry = true;
		for (int num = m_ShowPrefabs.Count - 1; num >= 0; num--)
		{
			m_ShowPrefabs.get_Item(num).SetActive(value: true);
		}
		m_Text = Parse(I18NManager.FinalizeLangText(m_RichText), clearRubyText: false);
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		for (int num = m_ShowPrefabs.Count - 1; num >= 0; num--)
		{
			m_ShowPrefabs.get_Item(num).SetActive(value: false);
		}
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		m_OnClick?.RemoveAllListeners();
		ClearPrefabInstances();
		base.OnDestroy();
	}

	private void Update()
	{
		DrawTag();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint);
		foreach (HrefTagInfo hrefTagInfo in m_HrefTagInfos)
		{
			List<Rect> boxes = hrefTagInfo.boxes;
			if (hrefTagInfo.boxes == null)
			{
				continue;
			}
			for (int i = 0; i < boxes.Count; i++)
			{
				if (boxes.get_Item(i).Contains(localPoint))
				{
					OnClickHrefRect(hrefTagInfo.param);
					return;
				}
			}
		}
	}

	private string Parse(string sourceString, bool clearRubyText = true)
	{
		TextGenerationSettings generationSettings = GetGenerationSettings(Vector2.zero);
		m_RubyTGSetting = InitTGSetting(m_RubyTGSetting);
		m_SubFontTGSetting = InitTGSetting(m_SubFontTGSetting);
		m_HrefParamStack.Clear();
		m_HrefTagInfos.Clear();
		m_RubyTagInfos.Clear();
		m_SubFontTagInfos.Clear();
		m_PrefabTagInfos.Clear();
		m_TextBuilder.Clear();
		UpdateRubyTGSetting();
		UpdateSubFontTGSetting();
		if (string.IsNullOrEmpty(sourceString))
		{
			return "";
		}
		int validTagCnt = 0;
		bool flag = TextTagUtility.AllCustomTagValid(sourceString, "href", ref validTagCnt);
		int validTagCnt2 = 0;
		bool flag2 = TextTagUtility.AllCustomTagValid(sourceString, "ruby", ref validTagCnt2);
		int validTagCnt3 = 0;
		bool flag3 = TextTagUtility.AllCustomTagValid(sourceString, "subfont", ref validTagCnt3);
		TryClearRubyText(clearRubyText || !flag2);
		TryClearSubFontText();
		float num = cachedTextGeneratorForLayout.GetPreferredHeight("1", generationSettings);
		m_NeedDrawRuby = flag2;
		m_NeedDrawSubFont = flag3;
		int num2 = 0;
		float num3 = cachedTextGeneratorForLayout.GetPreferredWidth(" ", generationSettings);
		for (int i = 0; i < sourceString.Length; i++)
		{
			char c = sourceString.get_Chars(i);
			int startIndex = 0;
			if (c != '<')
			{
				continue;
			}
			if (TextTagUtility.IsTagName(sourceString, "<href=", i, ref startIndex) & flag)
			{
				int closeIndex = 0;
				string param = "";
				if (TextTagUtility.CloseOfHrefStartTag(sourceString, startIndex, ref closeIndex, ref param))
				{
					string value = sourceString.Substring(num2, i - num2);
					if (m_HrefParamStack.Count == 0)
					{
						m_TextBuilder.Append(value);
						m_HrefParamStack.Push(param);
					}
					else
					{
						HrefTagInfo hrefTagInfo = new HrefTagInfo();
						hrefTagInfo.startIndex = m_TextBuilder.Length * 4;
						m_TextBuilder.Append(value);
						hrefTagInfo.endIndex = m_TextBuilder.Length * 4 - 1;
						hrefTagInfo.param = m_HrefParamStack.Peek();
						m_HrefTagInfos.Add(hrefTagInfo);
						m_HrefParamStack.Push(param);
					}
					i = closeIndex;
					num2 = i + 1;
				}
			}
			else if ((TextTagUtility.IsTagName(sourceString, "</href>", i, ref startIndex) & flag) && m_HrefParamStack.Count > 0)
			{
				string value2 = sourceString.Substring(num2, i - num2);
				string param2 = m_HrefParamStack.Pop();
				HrefTagInfo hrefTagInfo2 = new HrefTagInfo();
				hrefTagInfo2.startIndex = m_TextBuilder.Length * 4;
				m_TextBuilder.Append(value2);
				hrefTagInfo2.endIndex = m_TextBuilder.Length * 4 - 1;
				hrefTagInfo2.param = param2;
				m_HrefTagInfos.Add(hrefTagInfo2);
				i += 6;
				num2 = i + 1;
			}
			else if (TextTagUtility.IsTagName(sourceString, "<ruby=", i, ref startIndex) & flag2)
			{
				int closeIndex2 = 0;
				string param3 = "";
				if (TextTagUtility.CloseOfHrefStartTag(sourceString, startIndex, ref closeIndex2, ref param3))
				{
					string value3 = sourceString.Substring(num2, i - num2);
					m_TextBuilder.Append(value3);
					i = closeIndex2;
					num2 = i + 1;
					RubyTagInfo rubyTagInfo = new RubyTagInfo();
					rubyTagInfo.str = param3;
					m_RubyParamStack.Push(rubyTagInfo);
				}
			}
			else if (TextTagUtility.IsTagName(sourceString, "<subfont=", i, ref startIndex) & flag3)
			{
				int closeIndex3 = 0;
				string param4 = "";
				if (TextTagUtility.CloseOfHrefStartTag(sourceString, startIndex, ref closeIndex3, ref param4))
				{
					string value4 = sourceString.Substring(num2, i - num2);
					i = closeIndex3;
					num2 = i + 1;
					SubFontTagInfo subFontTagInfo = new SubFontTagInfo();
					m_TextBuilder.Append(value4);
					m_SubFontParamStack.Push(subFontTagInfo);
				}
			}
			else if ((TextTagUtility.IsTagName(sourceString, "</ruby>", i, ref startIndex) & flag2) && m_RubyParamStack.Count > 0)
			{
				string text = sourceString.Substring(num2, i - num2);
				RubyTagInfo rubyTagInfo2 = m_RubyParamStack.Pop();
				text = text.Trim();
				int num4 = text.Length;
				float num5 = cachedTextGeneratorForLayout.GetPreferredWidth(text, generationSettings);
				if (m_RubyData.showType == RubyShowType.BASE_ALIGNMENT)
				{
					m_TextBuilder.Append(text);
				}
				else if (m_RubyData.showType == RubyShowType.RUBY_ALIGNMENT)
				{
					float num6 = cachedTextGeneratorForLayout.GetPreferredWidth(rubyTagInfo2.str, m_RubyTGSetting) - num5;
					if (num6 > 0f)
					{
						int num7 = (int)Math.Ceiling(num6 / num3 / 2f);
						for (int j = 1; j < num7; j++)
						{
							m_TextBuilder.Append("\u00a0");
							num4++;
						}
						m_TextBuilder.Append(text);
						for (int k = 1; k < num7; k++)
						{
							m_TextBuilder.Append("\u00a0");
							num4++;
						}
					}
					else
					{
						m_TextBuilder.Append(text);
					}
				}
				rubyTagInfo2.endIndex = m_TextBuilder.Length;
				int num8 = CalcRichTagLength(m_TextBuilder.ToString());
				rubyTagInfo2.startIndexWithoutRichTag = rubyTagInfo2.endIndex - num4 - num8;
				rubyTagInfo2.startIndex = rubyTagInfo2.endIndex - num4;
				i += 6;
				num2 = i + 1;
				if (!clearRubyText)
				{
					rubyTagInfo2.dontClearMark = true;
				}
				m_RubyTagInfos.Add(rubyTagInfo2);
			}
			else if ((TextTagUtility.IsTagName(sourceString, "</subfont>", i, ref startIndex) & flag3) && m_SubFontParamStack.Count > 0)
			{
				string text2 = sourceString.Substring(num2, i - num2);
				SubFontTagInfo subFontTagInfo2 = m_SubFontParamStack.Pop();
				text2 = text2.Trim();
				int num9 = 0;
				float num10 = (subFontTagInfo2.width = cachedTextGeneratorForLayout.GetPreferredWidth(text2, m_SubFontTGSetting));
				subFontTagInfo2.height = cachedTextGeneratorForLayout.GetPreferredHeight(text2, m_SubFontTGSetting);
				subFontTagInfo2.mainHeight = num / 2f;
				if (num10 > 0f)
				{
					int num11 = (int)Math.Ceiling(num10 / num3);
					for (int l = 1; l < num11; l++)
					{
						m_TextBuilder.Append("\u00a0");
						num9++;
					}
				}
				subFontTagInfo2.content = text2;
				subFontTagInfo2.endIndex = m_TextBuilder.Length;
				subFontTagInfo2.startIndex = subFontTagInfo2.endIndex - num9;
				i += "</subfont>".Length - 1;
				num2 = i + 1;
				m_SubFontTagInfos.Add(subFontTagInfo2);
			}
			else
			{
				if (!TextTagUtility.IsTagName(sourceString, "<p=", i, ref startIndex))
				{
					continue;
				}
				int closeIndex4 = 0;
				if (!PrefabTagClose(sourceString, startIndex, ref closeIndex4))
				{
					continue;
				}
				string path = "";
				float width = 0f;
				float height = 0f;
				float scale = 0f;
				if (GetPrefabParams(sourceString, startIndex - 3, closeIndex4, ref path, ref width, ref height, ref scale))
				{
					string value5 = sourceString.Substring(num2, i - num2);
					bool flag4 = m_HrefParamStack.Count > 0;
					if (flag4)
					{
						HrefTagInfo hrefTagInfo3 = new HrefTagInfo
						{
							startIndex = m_TextBuilder.Length * 4
						};
						m_TextBuilder.Append(value5);
						hrefTagInfo3.endIndex = m_TextBuilder.Length * 4 - 1;
						hrefTagInfo3.param = m_HrefParamStack.Peek();
						m_HrefTagInfos.Add(hrefTagInfo3);
					}
					else
					{
						m_TextBuilder.Append(value5);
					}
					string value6 = $"<quad size={(height * scale).ToString()} width={(width / height).ToString()}/>";
					PrefabTagInfo prefabTagInfo = new PrefabTagInfo
					{
						startIndex = m_TextBuilder.Length * 4
					};
					m_TextBuilder.Append(value6);
					prefabTagInfo.path = path;
					prefabTagInfo.width = width;
					prefabTagInfo.height = height;
					prefabTagInfo.scale = scale;
					m_PrefabTagInfos.Add(prefabTagInfo);
					if (flag4)
					{
						HrefTagInfo hrefTagInfo4 = new HrefTagInfo();
						hrefTagInfo4.startIndex = prefabTagInfo.startIndex;
						hrefTagInfo4.endIndex = m_TextBuilder.Length * 4 - 1;
						hrefTagInfo4.param = m_HrefParamStack.Peek();
						m_HrefTagInfos.Add(hrefTagInfo4);
					}
					i = closeIndex4;
					num2 = i + 1;
				}
			}
		}
		if (num2 < sourceString.Length)
		{
			m_TextBuilder.Append(sourceString.Substring(num2));
		}
		return m_TextBuilder.ToString();
	}

	private bool PrefabTagClose(string text, int index, ref int closeIndex)
	{
		closeIndex = 0;
		for (int i = index; i < text.Length - 1; i++)
		{
			if (text.get_Chars(i) == '/' && text.get_Chars(i + 1) == '>')
			{
				closeIndex = i + 1;
				return true;
			}
		}
		return false;
	}

	private bool GetPrefabParams(string text, int startIndex, int endIndex, ref string name, ref float width, ref float height, ref float scale)
	{
		name = "";
		width = fontSize;
		height = fontSize;
		scale = 1f;
		string text2 = text.Substring(startIndex, endIndex - startIndex - 1);
		bool result = true;
		for (int i = 0; i < text2.Length; i++)
		{
			switch (char.ToLower(text2.get_Chars(i)))
			{
			case 'p':
			{
				int closeIndex3 = 0;
				if (!CheckPrefabTag(text2, "p=", i, ref closeIndex3, ref name))
				{
					result = false;
					break;
				}
				i = closeIndex3;
				continue;
			}
			case 'w':
			{
				int closeIndex2 = 0;
				if (!CheckPrefabSubTag(text2, "w=", i, ref closeIndex2, ref width))
				{
					result = false;
					break;
				}
				i = closeIndex2;
				continue;
			}
			case 'h':
			{
				int closeIndex4 = 0;
				if (!CheckPrefabSubTag(text2, "h=", i, ref closeIndex4, ref height))
				{
					result = false;
					break;
				}
				i = closeIndex4;
				continue;
			}
			case 's':
			{
				int closeIndex = 0;
				if (!CheckPrefabSubTag(text2, "s=", i, ref closeIndex, ref scale))
				{
					result = false;
					break;
				}
				i = closeIndex;
				continue;
			}
			default:
				continue;
			}
			break;
		}
		return result;
	}

	private bool CheckPrefabTag(string tag, string check, int index, ref int closeIndex, ref string value)
	{
		int startIndex = 0;
		closeIndex = 0;
		bool result = true;
		if (TextTagUtility.IsTagName(tag, check, index, ref startIndex))
		{
			string text = PrefabSubTagClose(tag, startIndex, ref closeIndex);
			if (string.IsNullOrEmpty(text))
			{
				result = false;
			}
			else
			{
				value = text;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	private bool CheckPrefabSubTag(string tag, string check, int index, ref int closeIndex, ref float value)
	{
		int startIndex = 0;
		closeIndex = 0;
		bool result = true;
		if (TextTagUtility.IsTagName(tag, check, index, ref startIndex))
		{
			string text = PrefabSubTagClose(tag, startIndex, ref closeIndex);
			if (string.IsNullOrEmpty(text))
			{
				result = false;
			}
			else if (!float.TryParse(text, out value))
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	private string PrefabSubTagClose(string sourceString, int index, ref int closeIndex)
	{
		for (int i = index; i < sourceString.Length; i++)
		{
			if (sourceString.get_Chars(i) == ' ')
			{
				string result = sourceString.Substring(index, i - index);
				closeIndex = i;
				return result;
			}
		}
		closeIndex = sourceString.Length - 1;
		return sourceString.Substring(index);
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (font == null)
		{
			return;
		}
		m_DisableFontTextureRebuiltCallback = true;
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		cachedTextGenerator.PopulateWithErrors(text, generationSettings, gameObject);
		List<UIVertex> list = new List<UIVertex>();
		cachedTextGenerator.GetVertices(list);
		List<UILineInfo> list2 = new List<UILineInfo>();
		cachedTextGenerator.GetLines(list2);
		float num = 1f / pixelsPerUnit;
		int count = list.Count;
		if (count <= 0)
		{
			toFill.Clear();
		}
		if (count > 0)
		{
			SetLineStartIndex();
			SetPrefabTagValid(count);
			if (HideRichVertex())
			{
				DealTagOverrideIndex();
			}
			bool num2 = m_LineAlignment != LineAlignment.Down && !AllPrefabInvalid();
			Vector2 vector = new Vector2(list.get_Item(0).position.x, list.get_Item(0).position.y) * num;
			vector = PixelAdjustPoint(vector) - vector;
			toFill.Clear();
			if (num2)
			{
				AdjustVertexHeight(list, toFill, num, vector);
			}
			else if (vector != Vector2.zero)
			{
				for (int i = 0; i < count; i++)
				{
					int num3 = i & 3;
					m_TempVerts[num3] = list.get_Item(i);
					m_TempVerts[num3].position *= num;
					m_TempVerts[num3].position.x += vector.x;
					m_TempVerts[num3].position.y += vector.y;
					if (num3 == 3)
					{
						toFill.AddUIVertexQuad(m_TempVerts);
					}
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					int num4 = j & 3;
					m_TempVerts[num4] = list.get_Item(j);
					m_TempVerts[num4].position *= num;
					if (num4 == 3)
					{
						toFill.AddUIVertexQuad(m_TempVerts);
					}
				}
			}
		}
		InitLineBottom(list, list2);
		DealPrefabTagInfo(toFill);
		DealHrefTagInfo(list, toFill);
		m_Dirty = true;
		m_DisableFontTextureRebuiltCallback = false;
		if (fontOutline || m_LetterSpacing != 0f)
		{
			toFill.GetUIVertexStream(m_VetexList);
			if (m_LetterSpacing != 0f)
			{
				ProcessSpacingVertices(toFill);
			}
			if (fontOutline)
			{
				ProcessOutlineVertices();
			}
			toFill.Clear();
			toFill.AddUIVertexTriangleStream(m_VetexList);
		}
	}

	private void InitLineBottom(List<UIVertex> vertexs, List<UILineInfo> lineInfos)
	{
		m_dicLineBottomPos.Clear();
		for (int i = 0; i < lineInfos.Count; i++)
		{
			int num = vertexs.Count;
			if (i + 1 < lineInfos.Count)
			{
				num = lineInfos.get_Item(i + 1).startCharIdx - 1;
			}
			float num2 = float.MaxValue;
			for (int j = lineInfos.get_Item(i).startCharIdx; j < num && j < vertexs.Count; j++)
			{
				num2 = Mathf.Min(vertexs.get_Item(j).position.y, num2);
			}
			m_dicLineBottomPos.Add(i, num2 / pixelsPerUnit);
		}
	}

	private void DealTagOverrideIndex()
	{
		List<UICharInfo> list = new List<UICharInfo>();
		cachedTextGenerator.GetCharacters(list);
		int startIndex = 0;
		int overrideIndex = 0;
		for (int i = 0; i < m_PrefabTagInfos.Count; i++)
		{
			PrefabTagInfo prefabTagInfo = m_PrefabTagInfos.get_Item(i);
			int startIndex2 = prefabTagInfo.startIndex;
			prefabTagInfo.overrideStartIndex = GetOverrideIndex(list, startIndex, startIndex2, overrideIndex);
			startIndex = startIndex2;
			overrideIndex = prefabTagInfo.overrideStartIndex;
		}
		int startIndex3 = 0;
		int overrideIndex2 = 0;
		int startIndex4 = 0;
		int overrideIndex3 = 0;
		for (int j = 0; j < m_HrefTagInfos.Count; j++)
		{
			HrefTagInfo hrefTagInfo = m_HrefTagInfos.get_Item(j);
			int startIndex5 = hrefTagInfo.startIndex;
			hrefTagInfo.overrideStartIndex = GetOverrideIndex(list, startIndex3, startIndex5, overrideIndex2);
			startIndex3 = startIndex5;
			overrideIndex2 = hrefTagInfo.overrideStartIndex;
			int num = hrefTagInfo.endIndex + 1;
			hrefTagInfo.overrideEndIndex = GetOverrideIndex(list, startIndex4, num, overrideIndex3) - 1;
			startIndex4 = num;
			overrideIndex3 = hrefTagInfo.overrideEndIndex + 1;
		}
	}

	private int GetOverrideIndex(List<UICharInfo> charInfos, int startIndex, int index, int overrideIndex)
	{
		int num = startIndex / 4;
		for (int i = startIndex; i < index; i++)
		{
			if ((i & 3) == 0)
			{
				if (charInfos.get_Item(num).charWidth != 0f && text.get_Chars(num) != ' ')
				{
					overrideIndex += 4;
				}
				num++;
			}
		}
		return overrideIndex;
	}

	private void AdjustVertexHeight(IList<UIVertex> verts, VertexHelper toFill, float unitsPerPixel, Vector2 roundingOffset)
	{
		PrefabTagInfo prefabTag = null;
		List<PrefabTagInfo> list = new List<PrefabTagInfo>();
		float num = float.MinValue;
		float num2 = float.MaxValue;
		int num3 = -1;
		bool flag = false;
		bool flag2 = false;
		int lastStartIndex = 0;
		for (int i = 0; i < verts.Count; i += 2)
		{
			m_TempVertex = verts.get_Item(i);
			int num4 = i & 3;
			if (num4 == 0)
			{
				int line = GetLine(i);
				if (num3 != line)
				{
					flag = true;
					num3 = line;
				}
			}
			if (flag)
			{
				DealVertex(verts, toFill, num, num2, list, lastStartIndex, i, unitsPerPixel, roundingOffset);
				flag = false;
				prefabTag = null;
				list.Clear();
				num = float.MinValue;
				num2 = float.MaxValue;
				lastStartIndex = i;
				i -= 2;
				continue;
			}
			switch (num4)
			{
			case 0:
				flag2 = IsQuadIndex(i, ref prefabTag);
				if (flag2)
				{
					list.Add(prefabTag);
				}
				else
				{
					num = ((m_TempVertex.position.y > num) ? m_TempVertex.position.y : num);
				}
				break;
			case 2:
				if (!flag2)
				{
					num2 = ((m_TempVertex.position.y < num2) ? m_TempVertex.position.y : num2);
				}
				break;
			}
		}
		DealVertex(verts, toFill, num, num2, list, lastStartIndex, verts.Count, unitsPerPixel, roundingOffset);
	}

	private void DealVertex(IList<UIVertex> verts, VertexHelper toFill, float heightUp, float heightBottom, List<PrefabTagInfo> infoList, int lastStartIndex, int curIndex, float unitsPerPixel, Vector2 roundingOffset)
	{
		if (curIndex <= 0)
		{
			return;
		}
		if (infoList.Count > 0)
		{
			infoList.Sort((PrefabTagInfo a, PrefabTagInfo b) =>
			{
				if (a.showHeight > b.showHeight)
				{
					return -1;
				}
				return (a.showHeight != b.showHeight) ? 1 : 0;
			});
		}
		float num = ((infoList.Count > 0) ? infoList.get_Item(0).showHeight : 0f);
		float num2 = 0f;
		if (heightUp != float.MinValue && heightBottom != float.MaxValue)
		{
			num2 = (heightUp - heightBottom) * unitsPerPixel;
		}
		if (num > num2)
		{
			float num3 = ((m_LineAlignment == LineAlignment.Mid) ? ((num - num2) / 2f) : (num - num2));
			for (int num4 = lastStartIndex; num4 < curIndex; num4++)
			{
				int num5 = num4 & 3;
				m_TempVerts[num5] = verts.get_Item(num4);
				if (roundingOffset != Vector2.zero)
				{
					m_TempVerts[num5].position *= unitsPerPixel;
					m_TempVerts[num5].position.x += roundingOffset.x;
					m_TempVerts[num5].position.y += roundingOffset.y;
				}
				else
				{
					m_TempVerts[num5].position *= unitsPerPixel;
				}
				m_TempVerts[num5].position.y += num3;
				if (num5 == 3)
				{
					toFill.AddUIVertexQuad(m_TempVerts);
				}
			}
			HideRichVertex();
			for (int num6 = 0; num6 < infoList.Count; num6++)
			{
				PrefabTagInfo prefabTagInfo = infoList.get_Item(num6);
				float num7 = ((m_LineAlignment == LineAlignment.Mid) ? ((num - prefabTagInfo.showHeight) / 2f) : (num - prefabTagInfo.showHeight));
				int num8 = (HideRichVertex() ? prefabTagInfo.overrideStartIndex : prefabTagInfo.startIndex);
				for (int num9 = 0; num9 < 4; num9++)
				{
					toFill.PopulateUIVertex(ref m_TempVertex, num8 + num9);
					m_TempVertex.position.y = m_TempVertex.position.y - num3 + num7;
					toFill.SetUIVertex(m_TempVertex, num8 + num9);
				}
			}
			return;
		}
		HideRichVertex();
		for (int num10 = 0; num10 < infoList.Count; num10++)
		{
			PrefabTagInfo prefabTagInfo2 = infoList.get_Item(num10);
			float num11 = ((m_LineAlignment == LineAlignment.Mid) ? ((num2 - prefabTagInfo2.showHeight) / 2f) : (num2 - prefabTagInfo2.showHeight));
			if (num11 > 0f)
			{
				int num12 = (HideRichVertex() ? prefabTagInfo2.overrideStartIndex : prefabTagInfo2.startIndex);
				float num13 = 0f;
				m_TempVertex = verts.get_Item(num12 + 2);
				num13 = m_TempVertex.position.y - heightBottom;
				for (int num14 = 0; num14 < 4; num14++)
				{
					m_TempVertex = verts.get_Item(num12 + num14);
					m_TempVertex.position.y = m_TempVertex.position.y + num11 - num13;
					verts.set_Item(num12 + num14, m_TempVertex);
				}
			}
		}
		for (int num15 = lastStartIndex; num15 < curIndex; num15++)
		{
			int num16 = num15 & 3;
			m_TempVerts[num16] = verts.get_Item(num15);
			if (roundingOffset != Vector2.zero)
			{
				m_TempVerts[num16].position *= unitsPerPixel;
				m_TempVerts[num16].position.x += roundingOffset.x;
				m_TempVerts[num16].position.y += roundingOffset.y;
			}
			else
			{
				m_TempVerts[num16].position *= unitsPerPixel;
			}
			if (num16 == 3)
			{
				toFill.AddUIVertexQuad(m_TempVerts);
			}
		}
	}

	private void DealPrefabTagInfo(VertexHelper toFill)
	{
		int num = -1;
		for (int i = 0; i < m_PrefabTagInfos.Count; i++)
		{
			PrefabTagInfo prefabTagInfo = m_PrefabTagInfos.get_Item(i);
			if (prefabTagInfo.used)
			{
				num = (HideRichVertex() ? prefabTagInfo.overrideStartIndex : prefabTagInfo.startIndex);
				prefabTagInfo.used = true;
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				if (lineAlignment == LineAlignment.Down)
				{
					int line = GetLine(num);
					float num5 = m_dicLineBottomPos.get_Item(line);
					toFill.PopulateUIVertex(ref m_TempVertex, num + 2);
					num4 = num5 - m_TempVertex.position.y;
				}
				for (int j = num; j < num + 4; j++)
				{
					toFill.PopulateUIVertex(ref m_TempVertex, j);
					m_TempVertex.position.y += num4;
					m_TempVertex.uv0 = Vector2.zero;
					num2 += m_TempVertex.position.x;
					num3 += m_TempVertex.position.y;
					toFill.SetUIVertex(m_TempVertex, j);
				}
				prefabTagInfo.pos = new Vector3(num2 / 4f, num3 / 4f, 0f);
			}
		}
	}

	private void SetPrefabTagValid(int verCount)
	{
		for (int i = 0; i < m_PrefabTagInfos.Count; i++)
		{
			PrefabTagInfo prefabTagInfo = m_PrefabTagInfos.get_Item(i);
			if ((HideRichVertex() ? prefabTagInfo.overrideStartIndex : prefabTagInfo.startIndex) + 4 <= verCount)
			{
				prefabTagInfo.used = true;
			}
			else
			{
				prefabTagInfo.used = false;
			}
		}
	}

	private bool AllPrefabInvalid()
	{
		for (int i = 0; i < m_PrefabTagInfos.Count; i++)
		{
			if (m_PrefabTagInfos.get_Item(i).used)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsQuadIndex(int index, ref PrefabTagInfo prefabTag)
	{
		bool result = false;
		for (int i = 0; i < m_PrefabTagInfos.Count; i++)
		{
			PrefabTagInfo prefabTagInfo = m_PrefabTagInfos.get_Item(i);
			int num = (HideRichVertex() ? prefabTagInfo.overrideStartIndex : prefabTagInfo.startIndex);
			if (index == num)
			{
				result = true;
				prefabTag = prefabTagInfo;
				break;
			}
		}
		return result;
	}

	private void DealHrefTagInfo(IList<UIVertex> verts, VertexHelper toFill)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < m_HrefTagInfos.Count; i++)
		{
			HrefTagInfo hrefTagInfo = m_HrefTagInfos.get_Item(i);
			hrefTagInfo.boxes = new List<Rect>();
			num = (HideRichVertex() ? hrefTagInfo.overrideStartIndex : hrefTagInfo.startIndex);
			num2 = (HideRichVertex() ? hrefTagInfo.overrideEndIndex : hrefTagInfo.endIndex);
			if (num2 < num || num >= verts.Count)
			{
				continue;
			}
			toFill.PopulateUIVertex(ref m_TempVertex, num);
			toFill.SetUIVertex(m_TempVertex, num);
			Vector3 position = m_TempVertex.position;
			Bounds bounds = new Bounds(position, Vector3.zero);
			int num3 = GetLine(num);
			bool flag = false;
			for (int j = num + 1; j <= num2 && j < toFill.currentVertCount; j++)
			{
				if ((j & 3) == 0)
				{
					int line = GetLine(j);
					if (num3 != line)
					{
						flag = true;
						num3 = line;
					}
				}
				toFill.PopulateUIVertex(ref m_TempVertex, j);
				position = m_TempVertex.position;
				if (flag)
				{
					flag = false;
					hrefTagInfo.boxes.Add(new Rect(bounds.min, bounds.size));
					bounds = new Bounds(position, Vector3.zero);
				}
				else
				{
					bounds.Encapsulate(position);
				}
				toFill.SetUIVertex(m_TempVertex, j);
			}
			hrefTagInfo.boxes.Add(new Rect(bounds.min, bounds.size));
		}
	}

	private int GetLine(int vertexIndex)
	{
		if (m_LineStartIndex.Count <= 1)
		{
			return 0;
		}
		for (int i = 0; i < m_LineStartIndex.Count - 1; i++)
		{
			if (vertexIndex >= m_LineStartIndex.get_Item(i) && vertexIndex < m_LineStartIndex.get_Item(i + 1))
			{
				return i;
			}
		}
		return m_LineStartIndex.Count - 1;
	}

	private void SetLineStartIndex()
	{
		bool flag = HideRichVertex();
		List<UILineInfo> list = new List<UILineInfo>();
		cachedTextGenerator.GetLines(list);
		if (list.Count <= 0)
		{
			return;
		}
		m_LineStartIndex.Clear();
		if (!flag)
		{
			foreach (UILineInfo item in list)
			{
				m_LineStartIndex.Add(item.startCharIdx * 4);
			}
			return;
		}
		List<UICharInfo> list2 = new List<UICharInfo>();
		cachedTextGenerator.GetCharacters(list2);
		int startIndex = 0;
		int overrideIndex = 0;
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i).startCharIdx * 4;
			int overrideIndex2 = GetOverrideIndex(list2, startIndex, num, overrideIndex);
			m_LineStartIndex.Add(overrideIndex2);
			startIndex = num;
			overrideIndex = overrideIndex2;
		}
	}

	private bool HideRichVertex()
	{
		if (cachedTextGenerator.vertexCount <= 0)
		{
			return false;
		}
		return cachedTextGenerator.characterCount * 4 != cachedTextGenerator.vertexCount;
	}

	private GameObject GetRubyNode()
	{
		GameObject gameObject = transform.Find("ruby")?.gameObject;
		if (gameObject == null)
		{
			gameObject = new GameObject("ruby");
			gameObject.transform.SetParent(transform);
			gameObject.AddComponent<RectTransform>();
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
		}
		return gameObject;
	}

	private GameObject GetSubFontNode()
	{
		GameObject gameObject = transform.Find("subfont")?.gameObject;
		if (gameObject == null)
		{
			gameObject = new GameObject("subfont");
			gameObject.transform.SetParent(transform);
			gameObject.AddComponent<RectTransform>();
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
		}
		else
		{
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
		}
		return gameObject;
	}

	private void PlaceRuby(float x, float y, RubyTagInfo tagInfo, int index)
	{
		GameObject rubyNode = GetRubyNode();
		List<LText> rubyTextList = m_RubyTextList;
		LText lText;
		GameObject gameObject;
		if (rubyTextList != null && rubyTextList.Count > index)
		{
			lText = m_RubyTextList.get_Item(index);
			gameObject = lText.gameObject;
			gameObject.name = tagInfo.str;
			gameObject.GetComponents(m_tempTextEffectCache);
		}
		else
		{
			gameObject = new GameObject(tagInfo.str);
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(rubyNode.transform);
			lText = gameObject.AddComponent<LText>();
			m_tempTextEffectCache.Clear();
			foreach (ITextEffect selfTextEffect in m_selfTextEffectList)
			{
				MonoBehaviour monoBehaviour = selfTextEffect?.ThisMono;
				if ((bool)monoBehaviour && monoBehaviour.enabled)
				{
					ITextEffect item = gameObject.AddComponent(monoBehaviour.GetType()) as ITextEffect;
					m_tempTextEffectCache.Add(item);
				}
			}
			m_RubyTextList?.Add(lText);
		}
		foreach (ITextEffect item2 in m_tempTextEffectCache)
		{
			item2?.Stop();
		}
		RectTransform obj = gameObject.transform as RectTransform;
		obj.anchoredPosition3D = new Vector3(x, y, 0f);
		obj.localScale = Vector3.one;
		obj.sizeDelta = Vector2.zero;
		if (m_selfHasTextWriter && Application.isPlaying)
		{
			if (tagInfo.dontClearMark)
			{
				tagInfo.dontClearMark = false;
			}
			else
			{
				lText.text = "";
			}
		}
		else
		{
			lText.text = tagInfo.str;
		}
		lText.horizontalOverflow = HorizontalWrapMode.Overflow;
		lText.verticalOverflow = VerticalWrapMode.Overflow;
		lText.alignment = TextAnchor.MiddleCenter;
		lText.font = ((m_RubyData.textStyle != null) ? m_RubyData.textStyle.font : font);
		lText.fontSize = ((m_RubyData.textStyle != null) ? m_RubyData.textStyle.fontSize : m_RubyData.fontSize);
		lText.color = ((m_RubyData.colorStyle != null) ? m_RubyData.colorStyle.Color : m_RubyData.color);
		lText.m_StyleName = ((m_RubyData.textStyle != null) ? m_RubyData.textStyle.name : string.Empty);
		if (m_RubyData.textStyle != null && m_RubyData.textStyle.fontOutLine)
		{
			lText.style = m_RubyData.textStyle;
			lText.fontOutline = m_RubyData.textStyle.fontOutLine;
			lText.fontOutlineColor = m_RubyData.textStyle.fontOutLineColor;
			lText.fontOutlineWidth = m_RubyData.textStyle.fontOutLineWidth;
		}
	}

	private void PlaceSubFont(float x, float y, SubFontTagInfo tagInfo, int index)
	{
		GameObject subFontNode = GetSubFontNode();
		List<LText> subFontTextList = m_SubFontTextList;
		LText lText;
		GameObject gameObject;
		if (subFontTextList != null && subFontTextList.Count > index)
		{
			lText = m_SubFontTextList.get_Item(index);
			gameObject = lText.gameObject;
			gameObject.name = tagInfo.content;
			gameObject.GetComponents(m_tempTextEffectCache);
		}
		else
		{
			gameObject = new GameObject(tagInfo.content);
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(subFontNode.transform);
			lText = gameObject.AddComponent<LText>();
			m_tempTextEffectCache.Clear();
			foreach (ITextEffect selfTextEffect in m_selfTextEffectList)
			{
				MonoBehaviour monoBehaviour = selfTextEffect?.ThisMono;
				if ((bool)monoBehaviour && monoBehaviour.enabled)
				{
					ITextEffect item = gameObject.AddComponent(monoBehaviour.GetType()) as ITextEffect;
					m_tempTextEffectCache.Add(item);
				}
			}
			m_SubFontTextList?.Add(lText);
		}
		foreach (ITextEffect item2 in m_tempTextEffectCache)
		{
			item2?.Stop();
		}
		RectTransform obj = gameObject.transform as RectTransform;
		obj.anchoredPosition3D = new Vector3(x, y - tagInfo.mainHeight + m_SubFontData.yOffset, 0f);
		obj.localScale = Vector3.one;
		obj.sizeDelta = new Vector2(tagInfo.width, tagInfo.height);
		lText.text = tagInfo.content;
		lText.horizontalOverflow = HorizontalWrapMode.Overflow;
		lText.verticalOverflow = VerticalWrapMode.Overflow;
		lText.alignment = TextAnchor.MiddleLeft;
		if (m_SubFontData.textStyle != null)
		{
			lText.style = m_SubFontData.textStyle;
		}
		else
		{
			lText.style = null;
			if ((bool)style)
			{
				lText.style = style;
			}
			else
			{
				lText.font = font;
				lText.fontSize = fontSize;
			}
		}
		if (m_SubFontData.colorStyle != null)
		{
			m_SubFontData.colorStyle.Apply(lText);
		}
		else
		{
			lText.color = color;
		}
	}

	public void DrawSubFont()
	{
		if (!m_NeedDrawSubFont)
		{
			if (string.IsNullOrEmpty(text))
			{
				TryClearSubFontText();
			}
			return;
		}
		m_NeedDrawSubFont = false;
		UICharInfo[] charactersArray = cachedTextGenerator.GetCharactersArray();
		int count = m_SubFontTagInfos.Count;
		GameObject subFontNode = GetSubFontNode();
		for (int num = subFontNode.transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = subFontNode.transform.GetChild(num).gameObject;
			LText component = gameObject.GetComponent<LText>();
			if (!m_SubFontTextList.Contains(component))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(gameObject);
				}
			}
		}
		TryClearSubFontText();
		for (int i = 0; i < count; i++)
		{
			SubFontTagInfo subFontTagInfo = m_SubFontTagInfos.get_Item(i);
			int num2 = charactersArray.Length;
			if (num2 <= subFontTagInfo.startIndex || num2 <= subFontTagInfo.endIndex)
			{
				continue;
			}
			Vector2 cursorPos = charactersArray[subFontTagInfo.startIndex].cursorPos;
			Vector2 cursorPos2 = charactersArray[subFontTagInfo.endIndex].cursorPos;
			for (int j = 0; j < (subFontTagInfo.startIndex + subFontTagInfo.endIndex) / 2; j++)
			{
				if (Math.Abs(cursorPos2.y - cursorPos.y) < 0.1f)
				{
					break;
				}
				cursorPos2 = charactersArray[subFontTagInfo.endIndex - j].cursorPos;
				cursorPos = charactersArray[subFontTagInfo.startIndex + j].cursorPos;
			}
			PlaceSubFont((cursorPos2.x + cursorPos.x) / (2f * pixelsPerUnit), cursorPos2.y / pixelsPerUnit, subFontTagInfo, i);
		}
	}

	public void DrawRuby()
	{
		if (!m_NeedDrawRuby)
		{
			if (string.IsNullOrEmpty(text))
			{
				TryClearRubyText(force: true);
			}
			return;
		}
		m_NeedDrawRuby = false;
		UICharInfo[] charactersArray = cachedTextGenerator.GetCharactersArray();
		int count = m_RubyTagInfos.Count;
		GameObject rubyNode = GetRubyNode();
		for (int num = rubyNode.transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = rubyNode.transform.GetChild(num).gameObject;
			LText component = gameObject.GetComponent<LText>();
			if (!m_RubyTextList.Contains(component))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(gameObject);
				}
			}
		}
		TryClearRubyText(force: false);
		for (int i = 0; i < count; i++)
		{
			RubyTagInfo rubyTagInfo = m_RubyTagInfos.get_Item(i);
			int num2 = charactersArray.Length;
			if (num2 <= rubyTagInfo.startIndex || num2 <= rubyTagInfo.endIndex)
			{
				continue;
			}
			Vector2 cursorPos = charactersArray[rubyTagInfo.startIndex].cursorPos;
			Vector2 cursorPos2 = charactersArray[rubyTagInfo.endIndex].cursorPos;
			for (int j = 0; j < (rubyTagInfo.startIndex + rubyTagInfo.endIndex) / 2; j++)
			{
				if (Math.Abs(cursorPos2.y - cursorPos.y) < 0.1f)
				{
					break;
				}
				cursorPos2 = charactersArray[rubyTagInfo.endIndex - j].cursorPos;
				cursorPos = charactersArray[rubyTagInfo.startIndex + j].cursorPos;
			}
			PlaceRuby((cursorPos2.x + cursorPos.x) / (2f * pixelsPerUnit), cursorPos2.y / pixelsPerUnit + m_RubyData.yOffset, rubyTagInfo, i);
		}
	}

	private TextGenerationSettings InitTGSetting(TextGenerationSettings settings)
	{
		settings.generationExtents = Vector2.zero;
		settings.textAnchor = TextAnchor.MiddleCenter;
		settings.alignByGeometry = false;
		settings.scaleFactor = pixelsPerUnit;
		settings.resizeTextForBestFit = false;
		settings.updateBounds = false;
		settings.horizontalOverflow = HorizontalWrapMode.Overflow;
		settings.verticalOverflow = VerticalWrapMode.Overflow;
		return settings;
	}

	private void UpdateRubyTGSetting()
	{
		m_RubyTGSetting.fontSize = m_RubyData.fontSize;
		m_RubyTGSetting.font = font;
	}

	private void UpdateSubFontTGSetting()
	{
		if (m_SubFontData.textStyle != null)
		{
			m_SubFontTGSetting.font = m_SubFontData.textStyle.font;
			m_SubFontTGSetting.fontSize = m_SubFontData.textStyle.fontSize;
		}
		else
		{
			m_SubFontTGSetting.fontSize = fontSize;
			m_SubFontTGSetting.font = font;
		}
	}

	private void TryClearRubyText(bool force)
	{
		if (m_RubyTextList != null)
		{
			for (int i = 0; i < m_RubyTextList.Count; i++)
			{
				LText lText = m_RubyTextList.get_Item(i);
				if (lText != null && ((m_RubyTagInfos.Count > i) | force) && (force || !m_RubyTagInfos.get_Item(i).dontClearMark))
				{
					lText.GetComponent<LText>().text = "";
				}
			}
		}
		else
		{
			m_RubyTextList = new List<LText>();
		}
	}

	private void TryClearSubFontText()
	{
		if (m_SubFontTextList != null)
		{
			for (int i = 0; i < m_SubFontTextList.Count; i++)
			{
				LText lText = m_SubFontTextList.get_Item(i);
				if (lText != null && m_SubFontTextList.Count > i)
				{
					lText.GetComponent<LText>().text = "";
				}
			}
		}
		else
		{
			m_SubFontTextList = new List<LText>();
		}
	}

	public bool PlayRubyTextByIndex(int index)
	{
		if (m_RubyTextList.Count > index)
		{
			m_RubyTextList.get_Item(index).GetComponents(m_tempTextEffectCache);
			foreach (ITextEffect item in m_tempTextEffectCache)
			{
				item.Stop();
				if (item is ITextWriter textWriter)
				{
					textWriter.PlayText(m_RubyTagInfos.get_Item(index)?.str);
				}
				else
				{
					item.Play();
				}
			}
			m_tempTextEffectCache.Clear();
			return true;
		}
		return false;
	}

	public void ClearRubyTextByIndex(int index)
	{
		if (m_RubyTextList.Count > index)
		{
			m_RubyTextList.get_Item(index).GetComponent<LText>().text = "";
			m_RubyTagInfos.get_Item(index).dontClearMark = true;
		}
	}

	public List<RubyTagInfo> GetRubyTagInfos()
	{
		return m_RubyTagInfos;
	}

	public void DrawTag()
	{
		if (m_Dirty)
		{
			DrawPrefab();
			DrawRuby();
			DrawSubFont();
			m_Dirty = false;
		}
	}

	private void DrawPrefab()
	{
		ClearPrefabInstances();
		for (int i = 0; i < m_PrefabTagInfos.Count; i++)
		{
			PrefabTagInfo prefabTagInfo = m_PrefabTagInfos.get_Item(i);
			if (!prefabTagInfo.used)
			{
				continue;
			}
			GameObject gameObject = ((OnGetPrefab != null) ? OnGetPrefab(prefabTagInfo.path) : OnGetPrefabDefault(prefabTagInfo.path));
			if ((bool)gameObject)
			{
				RectTransform rectTransform = gameObject.transform as RectTransform;
				if ((bool)rectTransform)
				{
					rectTransform.SetParent(transform);
					rectTransform.localScale = Vector3.one * prefabTagInfo.scale;
					rectTransform.localRotation = Quaternion.identity;
					rectTransform.pivot = new Vector2(0.5f, 0.5f);
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.zero;
					rectTransform.sizeDelta = new Vector2(prefabTagInfo.width, prefabTagInfo.height);
					rectTransform.localPosition = prefabTagInfo.pos;
				}
				gameObject.hideFlags = HideFlags.NotEditable;
				m_ShowPrefabs.Add(gameObject);
			}
		}
	}

	private void ClearPrefabInstances()
	{
		for (int num = m_ShowPrefabs.Count - 1; num >= 0; num--)
		{
			GameObject go = m_ShowPrefabs.get_Item(num);
			if (OnReleasePrefab != null)
			{
				OnReleasePrefab(go);
			}
			else
			{
				OnReleasePrefabDefault(go);
			}
		}
		m_ShowPrefabs.Clear();
	}

	private void OnClickHrefRect(string param)
	{
		m_OnClick.Invoke(param);
	}

	private int CalcRichTagLength(string str)
	{
		int validTagCnt = 0;
		TextTagUtility.AllCustomTagValid(str, "color", ref validTagCnt);
		return validTagCnt * "<color=#ffffff></color>".Length;
	}
}
