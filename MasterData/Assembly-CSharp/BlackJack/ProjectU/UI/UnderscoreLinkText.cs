using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnderscoreLinkText : Text, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
{
	[Serializable]
	public class MeshPopulateEvent : UnityEvent<List<LinkInfo>>
	{
	}

	[Serializable]
	public class LinkClickEvent : UnityEvent<string, string>
	{
	}

	public class LinkInfo
	{
		public int m_startIndex = -1;

		public int m_endIndex = -1;

		public int m_startOutputIndex = -1;

		public int m_endOutputIndex = -1;

		public string m_type = string.Empty;

		public string m_value = string.Empty;

		public bool m_isCareClick = true;

		public Color m_bgImageColor = new Color(0f, 0f, 0f, 0f);

		public readonly List<Rect> m_boxes = new List<Rect>();
	}

	private float m_precision = 100f;

	public bool m_isSetUnderLine = true;

	private LinkClickAutoShowData m_autoShowData = LinkClickAutoShowData.NoAuto;

	protected string m_outputText;

	protected readonly List<LinkInfo> m_linkInfos = new List<LinkInfo>();

	protected static readonly StringBuilder m_textBuilder = new StringBuilder();

	[SerializeField]
	private LinkClickEvent m_onLinkClick = new LinkClickEvent();

	public bool NeedPassClickEvent;

	private static readonly Regex m_linkRegex = new Regex("<link(?<DETAIL>.*?)>(?<CONTENT>.*?)(</link>)", RegexOptions.Singleline);

	private static readonly Regex m_linkRegexDetail = new Regex("[\\s]+type=(?<TYPE>[^\\s]+)|[\\s]+value=(?<VALUE>[^\\s]+)|[\\s]+click=(?<CLICK>(true|false))|[\\s]+bgcolor=(?<BGCOLOR>#[0-9a-fA-F]{8})");

	private readonly TextGenerator m_vertexCountGenerator = new TextGenerator();

	public override float preferredWidth
	{
		get
		{
			TextGenerationSettings generationSettings = GetGenerationSettings(Vector2.zero);
			return cachedTextGeneratorForLayout.GetPreferredWidth(m_outputText, generationSettings) / pixelsPerUnit;
		}
	}

	public override float preferredHeight
	{
		get
		{
			TextGenerationSettings generationSettings = GetGenerationSettings(new Vector2(rectTransform.rect.size.x, 0f));
			return cachedTextGeneratorForLayout.GetPreferredHeight(m_outputText, generationSettings) / pixelsPerUnit;
		}
	}

	public LinkClickEvent OnLinkClick
	{
		get
		{
			return m_onLinkClick;
		}
		set
		{
			m_onLinkClick = value;
		}
	}

	public event Action EventOnClickNoLickText;

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		string text = m_Text;
		m_Text = m_outputText;
		base.OnPopulateMesh(_1);
		m_Text = text;
		UpdateLinkVertexIndex(_1.currentVertCount);
		UIVertex vertex = default;
		foreach (LinkInfo linkInfo in m_linkInfos)
		{
			linkInfo.m_boxes.Clear();
			if (linkInfo.m_startIndex < 0 || linkInfo.m_startIndex >= _1.currentVertCount)
			{
				continue;
			}
			_1.PopulateUIVertex(ref vertex, linkInfo.m_startIndex);
			Vector3 position = vertex.position;
			Bounds bounds = new Bounds(position, Vector3.zero);
			int i = linkInfo.m_startIndex;
			for (int endIndex = linkInfo.m_endIndex; i <= endIndex && i < _1.currentVertCount; i++)
			{
				_1.PopulateUIVertex(ref vertex, i);
				vertex.color = linkInfo.m_bgImageColor;
				position = vertex.position;
				float num = Mathf.Round(position.x * m_precision);
				float num2 = Mathf.Round(bounds.min.x * m_precision);
				if (num < num2)
				{
					linkInfo.m_boxes.Add(new Rect(bounds.min, bounds.size));
					bounds = new Bounds(position, Vector3.zero);
				}
				else
				{
					bounds.Encapsulate(position);
				}
				_1.SetUIVertex(vertex, i);
			}
			linkInfo.m_boxes.Add(new Rect(bounds.min, bounds.size));
			foreach (Rect box in linkInfo.m_boxes)
			{
				Vector2 min = box.min;
				Vector2 vector = new Vector2(box.xMin + box.width, box.yMin);
				AddUnderline(_1, min, vector, linkInfo.m_bgImageColor);
			}
		}
	}

	public override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		UpdateOutputText();
	}

	public void SetContentText(string _1)
	{
		text = _1;
		SetVerticesDirty();
	}

	public void SetContentText(string _1, LinkClickAutoShowData _1)
	{
		m_autoShowData = _1;
		SetContentText(_1);
	}

	public void SetContentAutoData(LinkClickAutoShowData _1)
	{
		m_autoShowData = _1;
	}

	public static string ReplaceLink(string _1)
	{
		m_textBuilder.Length = 0;
		int num = 0;
		foreach (Match item in m_linkRegex.Matches(_1))
		{
			if (m_linkRegexDetail.Matches(item.Groups.get_Item("DETAIL").Value).Count != 0)
			{
				m_textBuilder.Append(_1.Substring(num, item.Index - num));
				m_textBuilder.Append(item.Groups.get_Item("CONTENT").Value);
				num = item.Index + item.Length;
			}
		}
		m_textBuilder.Append(_1.Substring(num, _1.Length - num));
		return m_textBuilder.ToString();
	}

	public virtual void OnPointerClick(PointerEventData _1)
	{
		if (!IsActive())
		{
			return;
		}
		if (EventOnClickNoLickText != null)
		{
			EventOnClickNoLickText();
		}
		bool flag = false;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, _1.position, _1.pressEventCamera, out var localPoint);
		foreach (LinkInfo linkInfo in m_linkInfos)
		{
			if (!linkInfo.m_isCareClick)
			{
				continue;
			}
			for (int i = 0; i < linkInfo.m_boxes.Count; i++)
			{
				if (linkInfo.m_boxes.get_Item(i).Contains(localPoint))
				{
					UISystemProfilerApi.AddMarker("UnderscoreLinkText.onClick", this);
					Debug.Log($"[LinkText] type: {linkInfo.m_type}, value: {linkInfo.m_value}");
					m_onLinkClick.Invoke(linkInfo.m_type, linkInfo.m_value);
					TryAutoShowLinkCommonDesc(linkInfo.m_type, linkInfo.m_value);
					flag = true;
					return;
				}
			}
		}
		if (!flag)
		{
			PassClickEvent(_1);
		}
	}

	public virtual void OnPointerUp(PointerEventData _1)
	{
	}

	public void OnPointerDown(PointerEventData _1)
	{
	}

	private void AddUnderline(VertexHelper _1, Vector2 _1, Vector2 _1, Color32 _1)
	{
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		TextGenerator textGenerator = new TextGenerator();
		textGenerator.Populate("_", generationSettings);
		IList<UIVertex> verts = textGenerator.verts;
		Vector3[] array = new Vector3[4];
		if (Mathf.Abs(_1.x - _1.x) > 0f)
		{
			array[0] = _1 + new Vector2(0f, 0f);
			array[1] = _1 + new Vector2(0f, 0f);
			array[2] = _1 + new Vector2(0f, (float)(-fontSize) * 0.1f);
			array[3] = _1 + new Vector2(0f, (float)(-fontSize) * 0.1f);
			UIVertex[] array2 = new UIVertex[4];
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < 4; i++)
			{
				array2[i] = verts.get_Item(i);
				array2[i].color = _1;
				array2[i].position = array[i];
				zero += (Vector2)array2[i].uv0;
			}
			for (int j = 0; j < 4; j++)
			{
				array2[j].uv0 = zero / 4f;
			}
			_1.AddUIVertexQuad(array2);
		}
	}

	protected void UpdateOutputText()
	{
		m_outputText = GetOutputText(text);
	}

	protected virtual string GetOutputText(string _1)
	{
		m_textBuilder.Length = 0;
		m_linkInfos.Clear();
		int num = 0;
		foreach (Match item in m_linkRegex.Matches(_1))
		{
			MatchCollection matchCollection = m_linkRegexDetail.Matches(item.Groups.get_Item("DETAIL").Value);
			if (matchCollection.Count == 0)
			{
				continue;
			}
			m_textBuilder.Append(_1.Substring(num, item.Index - num));
			LinkInfo linkInfo = new LinkInfo();
			linkInfo.m_startOutputIndex = m_textBuilder.Length;
			linkInfo.m_endOutputIndex = m_textBuilder.Length + item.Groups.get_Item("CONTENT").Length;
			foreach (Match item2 in matchCollection)
			{
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("TYPE").Value))
				{
					linkInfo.m_type = item2.Groups.get_Item("TYPE").Value;
				}
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("VALUE").Value))
				{
					linkInfo.m_value = item2.Groups.get_Item("VALUE").Value;
				}
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("CLICK").Value))
				{
					linkInfo.m_isCareClick = bool.Parse(item2.Groups.get_Item("CLICK").Value);
				}
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("BGCOLOR").Value) && ColorUtility.TryParseHtmlString(item2.Groups.get_Item("BGCOLOR").Value, out var bgImageColor))
				{
					linkInfo.m_bgImageColor = bgImageColor;
				}
			}
			m_linkInfos.Add(linkInfo);
			m_textBuilder.Append(item.Groups.get_Item("CONTENT").Value);
			num = item.Index + item.Length;
		}
		m_textBuilder.Append(_1.Substring(num, _1.Length - num));
		return m_textBuilder.ToString();
	}

	private void UpdateLinkVertexIndex(int _1)
	{
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		for (int i = 0; i < m_linkInfos.Count; i++)
		{
			LinkInfo linkInfo = m_linkInfos.get_Item(i);
			if (linkInfo.m_startOutputIndex < 0 || linkInfo.m_endOutputIndex <= linkInfo.m_startOutputIndex)
			{
				linkInfo.m_startIndex = -1;
				linkInfo.m_endIndex = -1;
				continue;
			}
			linkInfo.m_startIndex = GetGeneratedVertexCount(linkInfo.m_startOutputIndex, generationSettings);
			linkInfo.m_endIndex = GetGeneratedVertexCount(linkInfo.m_endOutputIndex, generationSettings) - 1;
			if (linkInfo.m_startIndex >= _1 || linkInfo.m_endIndex < linkInfo.m_startIndex)
			{
				linkInfo.m_startIndex = -1;
				linkInfo.m_endIndex = -1;
			}
			else if (linkInfo.m_endIndex >= _1)
			{
				linkInfo.m_endIndex = _1 - 1;
			}
		}
	}

	private int GetGeneratedVertexCount(int _1, TextGenerationSettings _1)
	{
		if (_1 <= 0)
		{
			return 0;
		}
		string str = m_outputText.Substring(0, _1);
		m_vertexCountGenerator.Populate(str, _1);
		return m_vertexCountGenerator.verts.Count;
	}

	private void PassClickEvent(PointerEventData _1)
	{
		if (!NeedPassClickEvent || EventSystem.current == null)
		{
			return;
		}
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(_1, list);
		GameObject gameObject = _1.pointerCurrentRaycast.gameObject;
		for (int i = 0; i < list.Count; i++)
		{
			if (gameObject != list.get_Item(i).gameObject && !list.get_Item(i).gameObject.transform.IsChildOf(base.gameObject.transform))
			{
				ExecuteEvents.ExecuteHierarchy(list.get_Item(i).gameObject, _1, ExecuteEvents.pointerClickHandler);
				break;
			}
		}
	}

	private void TryAutoShowLinkCommonDesc(string _1, string _1)
	{
		if (!m_autoShowData.IsAuto || CommonUITask.Instance == null)
		{
			return;
		}
		RectTransform rectTransform = ((m_autoShowData.AnchorTran == null) ? base.rectTransform : m_autoShowData.AnchorTran);
		if (_1.Equals("skill"))
		{
			if (!int.TryParse(_1, out var result))
			{
				return;
			}
			SkillTypeEnum skillType = SBSectMechanismUIUtil.GetSkillType(result);
			if (m_autoShowData.IsBattleStype)
			{
				if (m_autoShowData.IsAnchorByPos)
				{
					CommonUITask.Instance.GetBattleSkillDescCtrl(m_autoShowData.AnchorPos).UpdateSkillInfoWithId(result, skillType, _1: false);
				}
				else
				{
					CommonUITask.Instance.GetBattleSkillDescCtrl(rectTransform).UpdateSkillInfoWithId(result, skillType, _1: false);
				}
				return;
			}
			CommonUITask.Instance.GetCommonSkillDescCtrl().ShowSkillDesc(result, skillType, _1: false);
			if (m_autoShowData.IsAnchorByPos)
			{
				CommonUITask.Instance.AlignCommonSkillDescCtrl(m_autoShowData.AnchorPos);
			}
			else
			{
				CommonUITask.Instance.AlignCommonSkillDescCtrl(rectTransform);
			}
		}
		else
		{
			if (!_1.Equals("buff") || !int.TryParse(_1, out var result2))
			{
				return;
			}
			if (m_autoShowData.IsBattleStype)
			{
				if (m_autoShowData.IsAnchorByPos)
				{
					CommonUITask.Instance.GetBattleBufDescCtrl(m_autoShowData.AnchorPos).UpdateAndShow(result2);
				}
				else
				{
					CommonUITask.Instance.GetBattleBufDescCtrl(rectTransform).UpdateAndShow(result2);
				}
				return;
			}
			CommonUITask.Instance.GetCommonSkillDescCtrl().ShowSingleBufDesc(result2);
			if (m_autoShowData.IsAnchorByPos)
			{
				CommonUITask.Instance.AlignCommonSkillDescCtrl(m_autoShowData.AnchorPos);
			}
			else
			{
				CommonUITask.Instance.AlignCommonSkillDescCtrl(rectTransform);
			}
		}
	}
}
