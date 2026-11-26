using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Log;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class ModuleAnnouncementRichText : UIModule, IAnnouncementModule
{
	private const string GO_SCROLL = "go_scroll";

	private const string CONTENT_SCROLL_POSITION = "contentScrollPosition";

	private const string CANVAS_GROUP = "canvasGroup";

	private GameObjectBinderWrapBool m_goScroll;

	private RectTransformBinderWrapVector2 m_contentScrollPosition;

	private CanvasGroupBinderWrapFloat m_canvasGroup;

	private const string SCROLL_RECT = "scrollRect";

	private const string ANNOUNCEMENT_CONTENT = "announcementContent";

	private const string SCROLL_LIST_CONTENT = "scrollList_content";

	private ScrollRect m_scrollRect;

	private RectTransform m_announcementContentRect;

	private LList m_scrollListContent;

	private List<Tuple<string, string>> replaceTable = new List<Tuple<string, string>>
	{
		new Tuple<string, string>("&amp;", "&"),
		new Tuple<string, string>("&lt;", "<"),
		new Tuple<string, string>("&gt;", ">"),
		new Tuple<string, string>("&#34;", "\""),
		new Tuple<string, string>("<br>", "\n"),
		new Tuple<string, string>("style=\"\">", "style=\"\"/>"),
		new Tuple<string, string>("\\n", "\n")
	};

	private CellAnnouncementContent m_announcementContent;

	private TableComponent<CellAnnouncementContent> m_contentTable;

	private List<AnnouncementContentItemData> announcementItemDatas;

	private string titleText;

	private Action<AnnouncementDataBase, Action<bool, string>> m_contentLoader;

	private Action<string> m_clearHtmlCache;

	private Func<int, bool> m_isAnnouncementSelected;

	private int m_loadVersion;

	private int m_newsId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goScroll = new GameObjectBinderWrapBool("go_scroll", bind);
		m_contentScrollPosition = new RectTransformBinderWrapVector2("contentScrollPosition", bind);
		m_canvasGroup = new CanvasGroupBinderWrapFloat("canvasGroup", bind);
		m_scrollRect = bind.GetComponent<ScrollRect>("scrollRect");
		m_scrollListContent = bind.GetComponent<LList>("scrollList_content");
		m_announcementContentRect = bind.GetComponent<RectTransform>("announcementContent");
	}

	public override void Created()
	{
		if (m_announcementContentRect != null)
		{
			m_announcementContent = AddModule<CellAnnouncementContent, GameObject>(this, m_announcementContentRect.gameObject);
		}
		m_contentTable = AddComponent<TableComponent<CellAnnouncementContent>>();
		if (m_scrollListContent != null)
		{
			LList scrollListContent = m_scrollListContent;
			scrollListContent.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollListContent.onAddHandler, new Action<GameObject, int, bool>(RefreshScrollListContent));
		}
		m_goScroll.Value = false;
		m_contentScrollPosition.Value = Vector2.zero;
		m_canvasGroup.Value = 1f;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_loadVersion++;
		m_contentLoader = null;
		m_clearHtmlCache = null;
		m_isAnnouncementSelected = null;
		if (m_scrollListContent != null)
		{
			LList scrollListContent = m_scrollListContent;
			scrollListContent.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(scrollListContent.onAddHandler, new Action<GameObject, int, bool>(RefreshScrollListContent));
		}
		if (m_contentTable != null)
		{
			m_contentTable.Clear();
		}
		if (announcementItemDatas != null)
		{
			announcementItemDatas.Clear();
			announcementItemDatas = null;
		}
	}

	private void OnDownloadCallback(bool isSuccess, string data)
	{
		MJLog.LogImportant("[临时公告诊断][普通公告正文][id:{0}][成功:{1}][HTML:{2}]", m_newsId, isSuccess, (data != null && data.Length > 128) ? data.Substring(0, 128) : data, ELogModule.Announcement);
		m_goScroll.Value = isSuccess;
		if (isSuccess)
		{
			data = FormatSrcString(data);
			List<Html2UnityRichApi.HtmlToUnityRichData> list = Html2UnityRichApi.ToUnityRichText(data);
			if (m_announcementContent != null)
			{
				m_announcementContent.Refresh();
			}
			m_canvasGroup.Value = 0f;
			if (m_scrollListContent != null)
			{
				announcementItemDatas = ParseText(list);
				MJLog.LogImportant("[临时公告诊断][普通公告解析][id:{0}][节点:{1}][显示项:{2}]", m_newsId, list.Count, announcementItemDatas.Count, ELogModule.Announcement);
				m_scrollListContent.totalCount = announcementItemDatas.Count;
				m_scrollListContent.ReloadData();
			}
		}
	}

	private void RefreshScrollListContent(GameObject obj, int index, bool flag)
	{
		if (announcementItemDatas != null && index >= 0 && index < announcementItemDatas.Count)
		{
			m_contentTable.Spawn(obj).Refresh(announcementItemDatas.get_Item(index));
		}
	}

	private string FormatSrcString(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		foreach (Tuple<string, string> item in replaceTable)
		{
			data = data.Replace(item.Item1, item.Item2);
		}
		return data;
	}

	private List<AnnouncementContentItemData> ParseText(List<Html2UnityRichApi.HtmlToUnityRichData> cList)
	{
		List<AnnouncementContentItemData> list = new List<AnnouncementContentItemData>();
		int count = cList.Count;
		for (int i = 0; i < count; i++)
		{
			Html2UnityRichApi.HtmlToUnityRichData htmlToUnityRichData = cList.get_Item(i);
			string text = Html2UnityRichApi.ReplaceStartEnBlank(htmlToUnityRichData.text);
			List<TextImageSeg> list2 = ((!string.IsNullOrEmpty(text)) ? SplitTextAndImages(text) : new List<TextImageSeg>
			{
				new TextImageSeg
				{
					kind = "text",
					text = ""
				}
			});
			foreach (TextImageSeg item in list2)
			{
				AnnouncementContentItemData announcementContentItemData = new AnnouncementContentItemData();
				announcementContentItemData.alignment = htmlToUnityRichData.alignment;
				announcementContentItemData.announcementSpaceSize = htmlToUnityRichData.spaceSize;
				announcementContentItemData.announcementBg = !string.IsNullOrEmpty(htmlToUnityRichData.bg);
				announcementContentItemData.announcementFont = htmlToUnityRichData.font;
				announcementContentItemData.announcementFontColor = htmlToUnityRichData.fontColor;
				announcementContentItemData.newsId = m_newsId;
				if (item.kind == "img")
				{
					announcementContentItemData.announcementUrl = item.url;
					announcementContentItemData.nativeSize = true;
					announcementContentItemData.announcementText = null;
				}
				else
				{
					announcementContentItemData.announcementText = item.text;
					announcementContentItemData.nativeSize = false;
				}
				list.Add(announcementContentItemData);
			}
		}
		if (list.Count > 0)
		{
			list.get_Item(list.Count - 1).textShowDoneCb = TextShowDone;
		}
		return list;
	}

	private List<TextImageSeg> SplitTextAndImages(string srcText)
	{
		List<TextImageSeg> list = new List<TextImageSeg>();
		int num = 0;
		while (true)
		{
			Match match = Regex.Match(srcText.Substring(num), "<img\\s*=\\s*\"([^\"]+)\"[^>]*>");
			string url = null;
			int num2 = 0;
			int num3 = 0;
			if (match.Success)
			{
				url = match.Groups.get_Item(1).Value;
				num2 = num + match.Index;
				num3 = num2 + match.Length - 1;
			}
			else
			{
				match = Regex.Match(srcText.Substring(num), "img\\s*=\\s*\"([^\"]+)\"");
				if (match.Success)
				{
					url = match.Groups.get_Item(1).Value;
					num2 = num + match.Index;
					num3 = num2 + match.Length - 1;
				}
			}
			if (!match.Success)
			{
				break;
			}
			string text = srcText.Substring(num, num2 - num);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(new TextImageSeg
				{
					kind = "text",
					text = text
				});
			}
			list.Add(new TextImageSeg
			{
				kind = "img",
				url = url
			});
			num = num3 + 1;
		}
		string text2 = srcText.Substring(num);
		if (!string.IsNullOrEmpty(text2))
		{
			list.Add(new TextImageSeg
			{
				kind = "text",
				text = text2
			});
		}
		return list;
	}

	private void TextShowDone()
	{
		m_canvasGroup.Value = 1f;
	}

	public void SetContentProvider(Action<AnnouncementDataBase, Action<bool, string>> contentLoader, Action<string> clearHtmlCache, Func<int, bool> isAnnouncementSelected)
	{
		m_contentLoader = contentLoader;
		m_clearHtmlCache = clearHtmlCache;
		m_isAnnouncementSelected = isAnnouncementSelected;
	}

	public void InitData(AnnouncementDataBase data)
	{
		if (m_scrollRect != null)
		{
			m_scrollRect.StopMovement();
		}
		m_contentScrollPosition.Value = Vector2.zero;
		m_newsId = data?.GetId() ?? 0;
		int newsId = m_newsId;
		int loadVersion = ++m_loadVersion;
		if (announcementItemDatas != null && announcementItemDatas.Count > 0)
		{
			announcementItemDatas.get_Item(announcementItemDatas.Count - 1).textShowDoneCb = null;
		}
		if (m_contentTable != null)
		{
			foreach (CellAnnouncementContent value in m_contentTable.GetCells().Values)
			{
				value.CancelTextShowDone();
			}
		}
		m_canvasGroup.Value = 0f;
		m_goScroll.Value = false;
		if (m_contentLoader == null)
		{
			OnDownloadCallback(isSuccess: false, null);
			return;
		}
		m_contentLoader(data, (bool isSuccess, string content) =>
		{
			if (loadVersion == m_loadVersion && m_isAnnouncementSelected != null && m_isAnnouncementSelected(newsId))
			{
				OnDownloadCallback(isSuccess, content);
			}
		});
	}

	public void ClearHtmlCache(string html)
	{
		m_clearHtmlCache?.Invoke(html);
	}
}
