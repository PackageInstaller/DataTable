using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EmojiLinkText : EmojiText, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
{
	[Serializable]
	public class MeshPopulateEvent : UnityEvent<List<LinkInfo>>
	{
	}

	[Serializable]
	public class LinkClickEvent : UnityEvent<string>
	{
	}

	public class LinkInfo
	{
		public int startIndex = -1;

		public int endIndex = -1;

		public string type = string.Empty;

		public bool isCareClick = true;

		public Color bgImageColor = new Color(0f, 0f, 0f, 0f);

		public readonly List<Rect> boxes = new List<Rect>();
	}

	protected string m_ContentStr = string.Empty;

	protected string m_OutputText = string.Empty;

	protected readonly List<LinkInfo> m_LinkInfos = new List<LinkInfo>();

	protected static readonly StringBuilder s_TextBuilder = new StringBuilder();

	[SerializeField]
	private LinkClickEvent m_OnLinkClick = new LinkClickEvent();

	[SerializeField]
	private MeshPopulateEvent m_OnMeshPopulateEnd = new MeshPopulateEvent();

	private const string m_chatLinkMark = "<color=blue> <link type={1} click=true bgcolor=%00000000>{0}</link> </color>";

	private static readonly Regex s_LinkRegex = new Regex("<link(?<DETAIL>.*?)>(?<CONTENT>.*?)(</link>)", RegexOptions.Singleline);

	private static readonly Regex s_LinkRegexDetail = new Regex("[\\s]+type=(?<TYPE>[^\\s]+)|[\\s]+click=(?<CLICK>true|false{4})|[\\s]+bgcolor=(?<BGCOLOR>%[0-9a-fA-F]{8})");

	public LinkClickEvent onLinkClick
	{
		get
		{
			return m_OnLinkClick;
		}
		set
		{
			m_OnLinkClick = value;
		}
	}

	public MeshPopulateEvent onMeshPopulateEnd
	{
		get
		{
			return m_OnMeshPopulateEnd;
		}
		set
		{
			m_OnMeshPopulateEnd = value;
		}
	}

	public void SetBattleHeroEquipmentContentText(string p1)
	{
		m_content = ReplaceLink(p1);
		m_ContentStr = ReplaceEmoji(p1);
		m_OutputText = ReplaceEmoji(m_content);
		SetVerticesDirty();
	}

	public static string GetChatLink(string p1, ulong p2)
	{
		return string.Format("<color=blue> <link type={1} click=true bgcolor=%00000000>{0}</link> </color>", p1, p2);
	}

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		base.OnPopulateMesh(p1);
		UIVertex vertex = default;
		foreach (LinkInfo linkInfo in m_LinkInfos)
		{
			linkInfo.boxes.Clear();
			if (linkInfo.startIndex >= p1.currentVertCount)
			{
				continue;
			}
			p1.PopulateUIVertex(ref vertex, linkInfo.startIndex);
			Vector3 position = vertex.position;
			Bounds bounds = new Bounds(position, Vector3.zero);
			int i = linkInfo.startIndex;
			for (int endIndex = linkInfo.endIndex; i < endIndex && i < p1.currentVertCount; i++)
			{
				p1.PopulateUIVertex(ref vertex, i);
				position = vertex.position;
				if (position.x < bounds.min.x)
				{
					linkInfo.boxes.Add(new Rect(bounds.min, bounds.size));
					bounds = new Bounds(position, Vector3.zero);
				}
				else
				{
					bounds.Encapsulate(position);
				}
			}
			linkInfo.boxes.Add(new Rect(bounds.min, bounds.size));
		}
		m_OnMeshPopulateEnd.Invoke(m_LinkInfos);
	}

	public override void SetVerticesDirty()
	{
		base.SetVerticesDirty();
		UpdateOutputText();
	}

	public virtual void OnPointerClick(PointerEventData p1)
	{
		if (!IsActive())
		{
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, p1.position, p1.pressEventCamera, out var localPoint);
		foreach (LinkInfo linkInfo in m_LinkInfos)
		{
			if (!linkInfo.isCareClick)
			{
				continue;
			}
			List<Rect> boxes = linkInfo.boxes;
			for (int i = 0; i < boxes.Count; i++)
			{
				if (boxes.get_Item(i).Contains(localPoint))
				{
					UISystemProfilerApi.AddMarker("TextExpand.onClick", this);
					Debug.Log("EmojiLinkText OnPointerClick :" + linkInfo.type);
					m_OnLinkClick.Invoke(linkInfo.type);
					return;
				}
			}
		}
	}

	public virtual void OnPointerUp(PointerEventData p1)
	{
	}

	public void OnPointerDown(PointerEventData p1)
	{
	}

	public static string ReplaceLink(string p1)
	{
		s_TextBuilder.Length = 0;
		int num = 0;
		foreach (Match item in s_LinkRegex.Matches(p1))
		{
			if (s_LinkRegexDetail.Matches(item.Groups.get_Item("DETAIL").Value).Count != 0)
			{
				s_TextBuilder.Append(p1.Substring(num, item.Index - num));
				s_TextBuilder.Append(item.Groups.get_Item("CONTENT").Value);
				num = item.Index + item.Length;
			}
		}
		s_TextBuilder.Append(p1.Substring(num, p1.Length - num));
		return s_TextBuilder.ToString();
	}

	protected void UpdateOutputText()
	{
		m_OutputText = GetOutputText(m_ContentStr);
	}

	protected virtual string GetOutputText(string p1)
	{
		s_TextBuilder.Length = 0;
		m_LinkInfos.Clear();
		int num = 0;
		foreach (Match item in s_LinkRegex.Matches(p1))
		{
			MatchCollection matchCollection = s_LinkRegexDetail.Matches(item.Groups.get_Item("DETAIL").Value);
			if (matchCollection.Count == 0)
			{
				continue;
			}
			s_TextBuilder.Append(p1.Substring(num, item.Index - num));
			LinkInfo linkInfo = new LinkInfo();
			linkInfo.startIndex = s_TextBuilder.Length * 4;
			linkInfo.endIndex = (s_TextBuilder.Length + item.Groups.get_Item("CONTENT").Length - 1) * 4 + 3;
			foreach (Match item2 in matchCollection)
			{
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("TYPE").Value))
				{
					linkInfo.type = item2.Groups.get_Item("TYPE").Value;
				}
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("CLICK").Value))
				{
					linkInfo.isCareClick = bool.Parse(item2.Groups.get_Item("CLICK").Value);
				}
				if (!string.IsNullOrEmpty(item2.Groups.get_Item("BGCOLOR").Value))
				{
					Color bgImageColor = new Color(0f, 0f, 0f, 0f);
					if (ColorUtility.TryParseHtmlString(item2.Groups.get_Item("BGCOLOR").Value, out bgImageColor))
					{
						linkInfo.bgImageColor = bgImageColor;
					}
				}
			}
			m_LinkInfos.Add(linkInfo);
			s_TextBuilder.Append(item.Groups.get_Item("CONTENT").Value);
			num = item.Index + item.Length;
		}
		s_TextBuilder.Append(p1.Substring(num, p1.Length - num));
		return s_TextBuilder.ToString();
	}
}
