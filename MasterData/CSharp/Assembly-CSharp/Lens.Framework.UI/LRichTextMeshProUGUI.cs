using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LRichTextMeshProUGUI", 10)]
[ExecuteAlways]
public class LRichTextMeshProUGUI : LTextMeshProUGUI, IPointerClickHandler, IEventSystemHandler
{
	[Serializable]
	public class RichTextHrefEvent : UnityEvent2<string>
	{
	}

	[Serializable]
	public class RichTextMjsdkEvent : UnityEvent2<int>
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

		public bool isMjsdk;

		public int intParam;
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

	[TextArea(3, 10)]
	[SerializeField]
	private string m_RichText;

	private StringBuilder m_TextBuilder = new StringBuilder();

	private UIVertex m_TempVertex = UIVertex.simpleVert;

	private List<int> m_LineStartIndex = new List<int>();

	private List<ITextEffect> m_selfTextEffectList = new List<ITextEffect>();

	private bool m_selfHasTextWriter;

	private List<ITextEffect> m_tempTextEffectCache = new List<ITextEffect>();

	private const string ColorRichTagFormat = "<color=#ffffff></color>";

	private const string MjsdkColorStartTag = "<color=#1AB7FC>";

	private const string MjsdkColorEndTag = "</color>";

	[SerializeField]
	private RichTextHrefEvent m_OnClick = new RichTextHrefEvent();

	[SerializeField]
	private RichTextMjsdkEvent m_OnClickMjsdk = new RichTextMjsdkEvent();

	private Dictionary<int, float> m_dicLineBottomPos = new Dictionary<int, float>();

	private List<LButton> m_controllerNavTargets = new List<LButton>();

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

	private Stack<int> m_MjsdkParamStack = new Stack<int>();

	[SerializeField]
	private List<HrefTagInfo> m_HrefTagInfos = new List<HrefTagInfo>();

	[SerializeField]
	private List<PrefabTagInfo> m_PrefabTagInfos = new List<PrefabTagInfo>();

	[SerializeField]
	private List<GameObject> m_ShowPrefabs = new List<GameObject>();

	private UIVertex[] m_TempVerts = new UIVertex[4];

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

	public RichTextMjsdkEvent onClickMjsdk
	{
		get
		{
			return m_OnClickMjsdk;
		}
		set
		{
			m_OnClickMjsdk = value;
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

	public new string richText
	{
		get
		{
			return m_RichText;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				text = "";
			}
			else if (m_RichText != value)
			{
				text = Parse(value);
			}
			m_RichText = value;
		}
	}

	public event Action OnNavTargetsInitedDelegate;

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
		for (int num = m_ShowPrefabs.Count - 1; num >= 0; num--)
		{
			m_ShowPrefabs.get_Item(num).SetActive(value: true);
		}
		text = Parse(m_RichText);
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
		m_OnClickMjsdk?.RemoveAllListeners();
		ClearPrefabInstances();
		ClearNavTargets();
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
					OnClickHrefRect(hrefTagInfo);
					return;
				}
			}
		}
	}

	public override bool Raycast(Vector2 sp, Camera eventCamera)
	{
		if (!base.Raycast(sp, eventCamera))
		{
			return false;
		}
		if (m_textInfo == null || m_textInfo.lineCount == 0)
		{
			return true;
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, sp, eventCamera, out var localPoint))
		{
			return false;
		}
		for (int i = 0; i < m_textInfo.lineCount; i++)
		{
			TMP_LineInfo tMP_LineInfo = m_textInfo.lineInfo[i];
			if (tMP_LineInfo.visibleCharacterCount > 0 && localPoint.y >= tMP_LineInfo.descender && localPoint.y <= tMP_LineInfo.ascender)
			{
				return true;
			}
		}
		return false;
	}

	private string Parse(string sourceString)
	{
		m_HrefParamStack.Clear();
		m_MjsdkParamStack.Clear();
		m_HrefTagInfos.Clear();
		m_PrefabTagInfos.Clear();
		m_TextBuilder.Clear();
		ClearNavTargets();
		if (string.IsNullOrEmpty(sourceString))
		{
			return "";
		}
		int validTagCnt = 0;
		bool flag = TextTagUtility.AllCustomTagValid(sourceString, "href", ref validTagCnt);
		int validTagCnt2 = 0;
		bool flag2 = TextTagUtility.AllCustomTagValid(sourceString, "mjsdk", ref validTagCnt2, withParams: false);
		_ = fontSize;
		int num = 0;
		int num2 = 0;
		_ = fontSize;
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
					string text = sourceString.Substring(num2, i - num2);
					if (m_HrefParamStack.Count == 0)
					{
						num += AppendAndCountRenderedText(text);
						m_HrefParamStack.Push(param);
					}
					else
					{
						HrefTagInfo hrefTagInfo = new HrefTagInfo();
						hrefTagInfo.startIndex = num * 4;
						num += AppendAndCountRenderedText(text);
						hrefTagInfo.endIndex = num * 4 - 1;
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
				string text2 = sourceString.Substring(num2, i - num2);
				string param2 = m_HrefParamStack.Pop();
				HrefTagInfo hrefTagInfo2 = new HrefTagInfo();
				hrefTagInfo2.startIndex = num * 4;
				num += AppendAndCountRenderedText(text2);
				hrefTagInfo2.endIndex = num * 4 - 1;
				hrefTagInfo2.param = param2;
				m_HrefTagInfos.Add(hrefTagInfo2);
				i += 6;
				num2 = i + 1;
			}
			else if (TextTagUtility.IsTagName(sourceString, "<mjsdk", i, ref startIndex) & flag2)
			{
				int closeIndex2 = 0;
				int sceneId = 0;
				if (TextTagUtility.CloseOfMjsdkStartTag(sourceString, startIndex, ref closeIndex2, ref sceneId))
				{
					string text3 = sourceString.Substring(num2, i - num2);
					if (m_MjsdkParamStack.Count == 0)
					{
						num += AppendAndCountRenderedText(text3);
						m_MjsdkParamStack.Push(sceneId);
					}
					else
					{
						HrefTagInfo hrefTagInfo3 = new HrefTagInfo();
						hrefTagInfo3.startIndex = num * 4;
						num += AppendAndCountRenderedText(text3);
						hrefTagInfo3.endIndex = num * 4 - 1;
						hrefTagInfo3.isMjsdk = true;
						hrefTagInfo3.intParam = m_MjsdkParamStack.Peek();
						m_HrefTagInfos.Add(hrefTagInfo3);
						m_MjsdkParamStack.Push(sceneId);
					}
					m_TextBuilder.Append("<color=#1AB7FC>");
					i = closeIndex2;
					num2 = i + 1;
				}
			}
			else if ((TextTagUtility.IsTagName(sourceString, "</mjsdk>", i, ref startIndex) & flag2) && m_MjsdkParamStack.Count > 0)
			{
				string text4 = sourceString.Substring(num2, i - num2);
				int intParam = m_MjsdkParamStack.Pop();
				HrefTagInfo hrefTagInfo4 = new HrefTagInfo();
				hrefTagInfo4.startIndex = num * 4;
				num += AppendAndCountRenderedText(text4);
				m_TextBuilder.Append("</color>");
				hrefTagInfo4.endIndex = num * 4 - 1;
				hrefTagInfo4.isMjsdk = true;
				hrefTagInfo4.intParam = intParam;
				m_HrefTagInfos.Add(hrefTagInfo4);
				i += 7;
				num2 = i + 1;
			}
			else
			{
				if (!TextTagUtility.IsTagName(sourceString, "<p=", i, ref startIndex))
				{
					continue;
				}
				int closeIndex3 = 0;
				if (!PrefabTagClose(sourceString, startIndex, ref closeIndex3))
				{
					continue;
				}
				string path = "";
				float width = 0f;
				float height = 0f;
				float scale = 0f;
				if (GetPrefabParams(sourceString, startIndex - 3, closeIndex3, ref path, ref width, ref height, ref scale))
				{
					string text5 = sourceString.Substring(num2, i - num2);
					bool flag3 = m_HrefParamStack.Count > 0;
					if (flag3)
					{
						HrefTagInfo hrefTagInfo5 = new HrefTagInfo
						{
							startIndex = num * 4
						};
						num += AppendAndCountRenderedText(text5);
						hrefTagInfo5.endIndex = num * 4 - 1;
						hrefTagInfo5.param = m_HrefParamStack.Peek();
						m_HrefTagInfos.Add(hrefTagInfo5);
					}
					else
					{
						num += AppendAndCountRenderedText(text5);
					}
					string text6 = $"<quad size={(height * scale).ToString()} width={(width / height).ToString()}/>";
					PrefabTagInfo prefabTagInfo = new PrefabTagInfo
					{
						startIndex = num * 4
					};
					num += AppendAndCountRenderedText(text6);
					prefabTagInfo.path = path;
					prefabTagInfo.width = width;
					prefabTagInfo.height = height;
					prefabTagInfo.scale = scale;
					m_PrefabTagInfos.Add(prefabTagInfo);
					if (flag3)
					{
						HrefTagInfo hrefTagInfo6 = new HrefTagInfo();
						hrefTagInfo6.startIndex = prefabTagInfo.startIndex;
						hrefTagInfo6.endIndex = num * 4 - 1;
						hrefTagInfo6.param = m_HrefParamStack.Peek();
						m_HrefTagInfos.Add(hrefTagInfo6);
					}
					i = closeIndex3;
					num2 = i + 1;
				}
			}
		}
		if (num2 < sourceString.Length)
		{
			num += AppendAndCountRenderedText(sourceString.Substring(num2));
		}
		return m_TextBuilder.ToString();
	}

	private int AppendAndCountRenderedText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		m_TextBuilder.Append(text);
		return CalcRenderedTextLength(text);
	}

	private int CalcRenderedTextLength(string text)
	{
		int num = 0;
		for (int i = 0; i < text.Length; i++)
		{
			if (text.get_Chars(i) != '<')
			{
				num++;
				continue;
			}
			int num2 = text.IndexOf('>', i + 1);
			if (num2 < 0)
			{
				num++;
				continue;
			}
			if (IsSingleCharacterRichTag(text, i, num2))
			{
				num++;
			}
			i = num2;
		}
		return num;
	}

	private bool IsSingleCharacterRichTag(string text, int tagStartIndex, int tagEndIndex)
	{
		int i;
		for (i = tagStartIndex + 1; i < tagEndIndex && char.IsWhiteSpace(text.get_Chars(i)); i++)
		{
		}
		if (i >= tagEndIndex || text.get_Chars(i) == '/')
		{
			return false;
		}
		int j;
		for (j = i; j < tagEndIndex; j++)
		{
			char c = text.get_Chars(j);
			if (c == '=' || c == '/' || char.IsWhiteSpace(c))
			{
				break;
			}
		}
		string a = text.Substring(i, j - i);
		if (!string.Equals(a, "quad", StringComparison.OrdinalIgnoreCase) && !string.Equals(a, "sprite", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, "br", StringComparison.OrdinalIgnoreCase);
		}
		return true;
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

	protected override void GenerateTextMesh()
	{
		base.GenerateTextMesh();
		if (m_textInfo != null && m_textInfo.characterCount != 0)
		{
			ProcessRichTextTags();
			m_Dirty = true;
		}
	}

	private void ProcessRichTextTags()
	{
		if (m_textInfo != null && m_textInfo.characterCount != 0)
		{
			SetLineStartIndex();
			ProcessHrefInfo();
			InitNavTargets();
		}
	}

	private void ProcessHrefInfo()
	{
		for (int i = 0; i < m_HrefTagInfos.Count; i++)
		{
			HrefTagInfo hrefTagInfo = m_HrefTagInfos.get_Item(i);
			hrefTagInfo.boxes = new List<Rect>();
			int num = hrefTagInfo.startIndex / 4;
			int num2 = hrefTagInfo.endIndex / 4;
			if (num2 < num)
			{
				continue;
			}
			TMP_CharacterInfo tMP_CharacterInfo = m_textInfo.characterInfo[num];
			Bounds bounds = new Bounds(tMP_CharacterInfo.topLeft, Vector3.zero);
			int lineNumber = tMP_CharacterInfo.lineNumber;
			bool flag = false;
			for (int j = num; j <= num2 && j < m_textInfo.characterCount; j++)
			{
				TMP_CharacterInfo tMP_CharacterInfo2 = m_textInfo.characterInfo[j];
				if (tMP_CharacterInfo2.lineNumber != lineNumber)
				{
					flag = true;
					lineNumber = tMP_CharacterInfo2.lineNumber;
				}
				if (flag)
				{
					flag = false;
					hrefTagInfo.boxes.Add(new Rect(bounds.min, bounds.size));
					bounds = new Bounds(tMP_CharacterInfo2.topLeft, Vector3.zero);
				}
				bounds.Encapsulate(tMP_CharacterInfo2.topLeft);
				bounds.Encapsulate(tMP_CharacterInfo2.topRight);
				bounds.Encapsulate(tMP_CharacterInfo2.bottomLeft);
				bounds.Encapsulate(tMP_CharacterInfo2.bottomRight);
			}
			if (bounds.size.magnitude > 0f)
			{
				hrefTagInfo.boxes.Add(new Rect(bounds.min, bounds.size));
			}
		}
	}

	private void InitLineBottom(List<UIVertex> vertexs, List<UILineInfo> lineInfos)
	{
		m_dicLineBottomPos.Clear();
		if (m_textInfo != null && m_textInfo.lineCount > 0)
		{
			for (int i = 0; i < m_textInfo.lineCount; i++)
			{
				float descender = m_textInfo.lineInfo[i].descender;
				m_dicLineBottomPos.Add(i, descender);
			}
		}
	}

	private void DealTagOverrideIndex()
	{
	}

	private int GetOverrideIndex(List<UICharInfo> charInfos, int startIndex, int index, int overrideIndex)
	{
		return index;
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
		m_LineStartIndex.Clear();
		if (m_textInfo != null && m_textInfo.lineCount > 0)
		{
			for (int i = 0; i < m_textInfo.lineCount; i++)
			{
				m_LineStartIndex.Add(m_textInfo.lineInfo[i].firstCharacterIndex * 4);
			}
		}
	}

	private bool HideRichVertex()
	{
		_ = m_textInfo;
		return false;
	}

	public void DrawTag()
	{
		if (m_Dirty)
		{
			DrawPrefab();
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

	private void OnClickHrefRect(HrefTagInfo info)
	{
		if (info.isMjsdk)
		{
			m_OnClickMjsdk.Invoke(info.intParam);
		}
		else
		{
			m_OnClick.Invoke(info.param);
		}
	}

	public void SetAlignment(TextAnchor anchor)
	{
		switch (anchor)
		{
		case TextAnchor.MiddleCenter:
			alignment = TextAlignmentOptions.Center;
			break;
		case TextAnchor.MiddleRight:
			alignment = TextAlignmentOptions.Right;
			break;
		default:
			alignment = TextAlignmentOptions.Left;
			break;
		}
	}

	public void SetNavTargetsEnabled(bool enabled)
	{
		foreach (LButton controllerNavTarget in m_controllerNavTargets)
		{
			if (!(controllerNavTarget == null))
			{
				ILNavigation iLNavigation = controllerNavTarget;
				if (iLNavigation != null)
				{
					Navigation navigation = controllerNavTarget.navigation;
					navigation.mode = (enabled ? Navigation.Mode.Automatic : Navigation.Mode.None);
					iLNavigation.SetNavigation(navigation);
				}
			}
		}
	}

	private void InitNavTargets()
	{
		ClearNavTargets();
		foreach (HrefTagInfo hrefTagInfo in m_HrefTagInfos)
		{
			if ((!hrefTagInfo.isMjsdk && string.IsNullOrEmpty(hrefTagInfo.param)) || hrefTagInfo.boxes == null)
			{
				continue;
			}
			foreach (Rect box in hrefTagInfo.boxes)
			{
				GameObject gameObject = new GameObject($"navBtn_{hrefTagInfo.startIndex}", typeof(RectTransform), typeof(CanvasRenderer));
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				RectTransform component = gameObject.GetComponent<RectTransform>();
				component.anchorMin = Vector2.zero;
				component.anchorMax = Vector2.zero;
				component.pivot = new Vector2(0.5f, 0.5f);
				component.localPosition = box.center;
				component.sizeDelta = box.size;
				LButton lButton = gameObject.AddComponent<LButton>();
				HrefTagInfo capturedInfo = hrefTagInfo;
				lButton.onClick.AddListener(() =>
				{
					OnClickHrefRect(capturedInfo);
				});
				lButton.SetShouldBeManaged(shouldBeNavigated: false);
				m_controllerNavTargets.Add(lButton);
			}
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		OnNavTargetsInitedDelegate?.Invoke();
	}

	private void ClearNavTargets()
	{
		foreach (LButton controllerNavTarget in m_controllerNavTargets)
		{
			if (controllerNavTarget != null)
			{
				UnityEngine.Object.Destroy(controllerNavTarget.gameObject);
			}
		}
		m_controllerNavTargets.Clear();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		foreach (LButton controllerNavTarget in m_controllerNavTargets)
		{
			if (controllerNavTarget != null)
			{
				controllerNavTarget.gameObject.SetActive(InputManager.IsEnableGamePad);
			}
		}
	}
}
