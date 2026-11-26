using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageLibraryBookBrowse")]
public class pageLibraryBookBrowse : Page
{
	private enum EDescType
	{
		Img = 1,
		Desc,
		CenterDesc
	}

	private enum EBgType
	{
		Charlulu = 1,
		Fleece,
		Jinghua,
		Paper,
		SCharlulu,
		SFleece,
		SJinghua
	}

	private struct DescSegment
	{
		public EDescType Type { get; set; }

		public string Value { get; set; }
	}

	private struct TabData
	{
		public int Id { get; set; }

		public int Index { get; set; }
	}

	protected const string LIST_TAB = "listTab";

	protected const string TXT_BOOK_NAME = "txtBookName";

	protected const string TXT_AUTHOR = "txtAuthor";

	protected const string LIST_TAB_ROOT = "listTabRoot";

	protected const string IMG_ORI = "imgOri";

	protected const string TXT_DESC_ORI = "txtDescOri";

	protected const string TFM_SUB_BOOK_NAME = "tfmSubBookName";

	protected const string TXT_SUB_BOOK_NAME = "txtSubBookName";

	protected const string TFM_SCROLL_VIEW = "tfmScrollView";

	protected const string TFM_EMPTY = "tfmEmpty";

	protected const string ON_CLICK_MASK = "onClickMask";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string TFM_LEFT_BTN = "tfmLeftBtn";

	protected const string TFM_RIGHT_BTN = "tfmRightBtn";

	protected const string ON_CLICK_LEFT = "onClickLeft";

	protected const string ON_CLICK_RIGHT = "onClickRight";

	protected const string IMG_BOOK_BG = "imgBookBg";

	protected const string TFM_CHARLULU = "tfmCharlulu";

	protected const string TFM_FLEECE = "tfmFleece";

	protected const string TFM_JINGHUA = "tfmJinghua";

	protected const string TFM_PAPER = "tfmPaper";

	protected const string TFM_S_CHARLULU = "tfmSCharlulu";

	protected const string TFM_S_FLEECE = "tfmSFleece";

	protected const string TFM_S_JINGHUA = "tfmSJinghua";

	protected const string IMG_PAPER_OUT_SIDE2 = "imgPaperOutSide2";

	protected const string IMG_PAPER_OUT_SIDE3 = "imgPaperOutSide3";

	protected const string IMG_PAPER_OUT_SIDE4 = "imgPaperOutSide4";

	protected const string IMG_SJINGHUA_OUT_SIDE_BACK = "imgSjinghuaOutSideBack";

	protected const string IMG_CHARLULU = "imgCharlulu";

	protected const string IMG_FLEECE = "imgFleece";

	protected const string IMG_JINGHUA = "imgJinghua";

	protected const string IMG_PAPER = "imgPaper";

	protected const string IMG_S_CHARLULU = "imgSCharlulu";

	protected const string IMG_S_FLEECE = "imgSFleece";

	protected const string IMG_S_JINGHUA = "imgSJinghua";

	protected const string GO_SUB_BOOK_NAME = "go_subBookName";

	protected LListBinderModuleWrap<cellLibraryBrowseTabItem> m_listTab;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBookName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAuthor;

	protected GameObjectBinderWrapBool m_listTabRoot;

	protected GameObjectBinderWrapBool m_imgOri;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescOri;

	protected GameObjectBinderWrapBool m_tfmSubBookName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubBookName;

	protected GameObjectBinderWrapBool m_tfmScrollView;

	protected GameObjectBinderWrapBool m_tfmEmpty;

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected GameObjectBinderWrapBool m_tfmLeftBtn;

	protected GameObjectBinderWrapBool m_tfmRightBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickLeft;

	protected LButtonBinderWrap<UnityAction> m_onClickRight;

	protected LImageBinderWrap<string> m_imgBookBg;

	protected GameObjectBinderWrapBool m_tfmCharlulu;

	protected GameObjectBinderWrapBool m_tfmFleece;

	protected GameObjectBinderWrapBool m_tfmJinghua;

	protected GameObjectBinderWrapBool m_tfmPaper;

	protected GameObjectBinderWrapBool m_tfmSCharlulu;

	protected GameObjectBinderWrapBool m_tfmSFleece;

	protected GameObjectBinderWrapBool m_tfmSJinghua;

	protected LImageBinderWrap<string> m_imgPaperOutSide2;

	protected LImageBinderWrap<string> m_imgPaperOutSide3;

	protected LImageBinderWrap<string> m_imgPaperOutSide4;

	protected LImageBinderWrap<string> m_imgSjinghuaOutSideBack;

	protected LImageBinderWrap<string> m_imgCharlulu;

	protected LImageBinderWrap<string> m_imgFleece;

	protected LImageBinderWrap<string> m_imgJinghua;

	protected LImageBinderWrap<string> m_imgPaper;

	protected LImageBinderWrap<string> m_imgSCharlulu;

	protected LImageBinderWrap<string> m_imgSFleece;

	protected LImageBinderWrap<string> m_imgSJinghua;

	protected GameObjectBinderWrapBool m_goSubBookName;

	protected const string BOOK_SCROLL_VIEW = "bookScrollView";

	protected const string TFM_VIEWPORT = "tfmViewport";

	protected const string RTF_IMG_ORI = "rtfImgOri";

	protected const string SCROLL_VIEW_CONTENT = "scrollViewContent";

	protected const string RTF_DESC_ORI = "rtfDescOri";

	protected LScrollView m_bookScrollView;

	protected RectTransform m_tfmViewport;

	protected RectTransform m_rtfImgOri;

	protected RectTransform m_scrollViewContent;

	protected RectTransform m_rtfDescOri;

	private LibraryBookStore m_store;

	private int m_seriesId;

	private int m_selectedBookBrowseId;

	private bool m_forceShow;

	private int m_forceShowBookId;

	private int m_bookBrowseId;

	private Action m_closeCB;

	private string m_closeHighlightedTrigger;

	private readonly List<TabData> m_tabDatas = new List<TabData>();

	private readonly List<GameObject> m_cacheDescObj = new List<GameObject>();

	private readonly List<GameObject> m_cacheImgObj = new List<GameObject>();

	private int m_curDescCount;

	private int m_curImgCount;

	private const string PLAYER_NAME_PLACEHOLDER = "{playerName}";

	public override void BindComponent()
	{
		base.BindComponent();
		m_bookScrollView = bind.GetComponent<LScrollView>("bookScrollView");
		m_tfmViewport = bind.GetComponent<RectTransform>("tfmViewport");
		m_rtfImgOri = bind.GetComponent<RectTransform>("rtfImgOri");
		m_scrollViewContent = bind.GetComponent<RectTransform>("scrollViewContent");
		m_rtfDescOri = bind.GetComponent<RectTransform>("rtfDescOri");
		m_listTab = new LListBinderModuleWrap<cellLibraryBrowseTabItem>("listTab", bind, this);
		m_txtBookName = new LTextMeshProUGUIBinderWrap<string>("txtBookName", bind);
		m_txtAuthor = new LTextMeshProUGUIBinderWrap<string>("txtAuthor", bind);
		m_listTabRoot = new GameObjectBinderWrapBool("listTabRoot", bind);
		m_imgOri = new GameObjectBinderWrapBool("imgOri", bind);
		m_txtDescOri = new LTextMeshProUGUIBinderWrap<string>("txtDescOri", bind);
		m_tfmSubBookName = new GameObjectBinderWrapBool("tfmSubBookName", bind);
		m_txtSubBookName = new LTextMeshProUGUIBinderWrap<string>("txtSubBookName", bind);
		m_tfmScrollView = new GameObjectBinderWrapBool("tfmScrollView", bind);
		m_tfmEmpty = new GameObjectBinderWrapBool("tfmEmpty", bind);
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClickMask", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_tfmLeftBtn = new GameObjectBinderWrapBool("tfmLeftBtn", bind);
		m_tfmRightBtn = new GameObjectBinderWrapBool("tfmRightBtn", bind);
		m_onClickLeft = new LButtonBinderWrap<UnityAction>("onClickLeft", bind);
		m_onClickRight = new LButtonBinderWrap<UnityAction>("onClickRight", bind);
		m_imgBookBg = new LImageBinderWrap<string>("imgBookBg", bind);
		m_tfmCharlulu = new GameObjectBinderWrapBool("tfmCharlulu", bind);
		m_tfmFleece = new GameObjectBinderWrapBool("tfmFleece", bind);
		m_tfmJinghua = new GameObjectBinderWrapBool("tfmJinghua", bind);
		m_tfmPaper = new GameObjectBinderWrapBool("tfmPaper", bind);
		m_tfmSCharlulu = new GameObjectBinderWrapBool("tfmSCharlulu", bind);
		m_tfmSFleece = new GameObjectBinderWrapBool("tfmSFleece", bind);
		m_tfmSJinghua = new GameObjectBinderWrapBool("tfmSJinghua", bind);
		m_imgPaperOutSide2 = new LImageBinderWrap<string>("imgPaperOutSide2", bind);
		m_imgPaperOutSide3 = new LImageBinderWrap<string>("imgPaperOutSide3", bind);
		m_imgPaperOutSide4 = new LImageBinderWrap<string>("imgPaperOutSide4", bind);
		m_imgSjinghuaOutSideBack = new LImageBinderWrap<string>("imgSjinghuaOutSideBack", bind);
		m_imgCharlulu = new LImageBinderWrap<string>("imgCharlulu", bind);
		m_imgFleece = new LImageBinderWrap<string>("imgFleece", bind);
		m_imgJinghua = new LImageBinderWrap<string>("imgJinghua", bind);
		m_imgPaper = new LImageBinderWrap<string>("imgPaper", bind);
		m_imgSCharlulu = new LImageBinderWrap<string>("imgSCharlulu", bind);
		m_imgSFleece = new LImageBinderWrap<string>("imgSFleece", bind);
		m_imgSJinghua = new LImageBinderWrap<string>("imgSJinghua", bind);
		m_goSubBookName = new GameObjectBinderWrapBool("go_subBookName", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
		bind.SetAction("onClickClose", OnClickClose);
		if (m_onClickClose.bindData.obj is LButton lButton)
		{
			m_closeHighlightedTrigger = lButton.legacyAnimationTriggers.highlightedTrigger;
			lButton.onDown.AddListener(OnCloseButtonDown);
			lButton.onUp.AddListener(OnCloseButtonUp);
		}
		bind.SetAction("onClickLeft", OnClickLeft);
		bind.SetAction("onClickRight", OnClickRight);
		m_listTab.SetOnAddAction(OnAddTabCell);
		m_store = LibraryBookStore.GetStore();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_seriesId = 0;
		m_bookBrowseId = 0;
		m_forceShow = false;
		m_forceShowBookId = 0;
		m_closeCB = null;
		if (options is PageLibraryBookBrowseOptions pageLibraryBookBrowseOptions)
		{
			m_seriesId = pageLibraryBookBrowseOptions.SeriesId;
			m_bookBrowseId = pageLibraryBookBrowseOptions.BookBrowseId;
			m_forceShow = pageLibraryBookBrowseOptions.ForceShow;
			m_forceShowBookId = pageLibraryBookBrowseOptions.ForceShowBookId;
			m_closeCB = pageLibraryBookBrowseOptions.CloseCB;
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			m_seriesId = luaUIOptions.Get<int>("seriesId");
			m_bookBrowseId = luaUIOptions.Get<int>("bookBrowseId");
			m_forceShow = luaUIOptions.Get<bool>("forceShow");
			m_forceShowBookId = luaUIOptions.Get<int>("forceShowBookId");
			m_closeCB = luaUIOptions.Get<Action>("closeCB");
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (m_onClickClose.bindData.obj is LButton lButton)
		{
			lButton.interactable = true;
			lButton.legacyAnimationTriggers.highlightedTrigger = m_closeHighlightedTrigger;
		}
		EventAdapter<ELibraryBookStoreEvent>.instance?.Listen(ELibraryBookStoreEvent.LibraryBookChange, OnLibraryBookChange);
		InitData();
		InitSubTab();
		Refresh();
		RefreshScrollView();
		RefreshTabCellSelected();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_closeCB != null)
		{
			Action closeCB = m_closeCB;
			m_closeCB = null;
			closeCB();
		}
		EventAdapter<ELibraryBookStoreEvent>.instance?.Cancel(ELibraryBookStoreEvent.LibraryBookChange, OnLibraryBookChange);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnCloseButtonDown()
	{
		if (m_onClickClose.bindData.obj is LButton lButton)
		{
			lButton.legacyAnimationTriggers.highlightedTrigger = string.Empty;
		}
	}

	private void OnCloseButtonUp()
	{
		if (m_onClickClose.bindData.obj is LButton lButton)
		{
			lButton.legacyAnimationTriggers.highlightedTrigger = m_closeHighlightedTrigger;
		}
	}

	private void OnClickLeft()
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		if (data == null || data.subId == null)
		{
			return;
		}
		int num = -1;
		foreach (int item in data.subId)
		{
			if (item == m_selectedBookBrowseId)
			{
				break;
			}
			num = item;
		}
		if (num != -1)
		{
			m_selectedBookBrowseId = num;
			RefreshAll();
		}
	}

	private void OnClickRight()
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		if (data == null || data.subId == null)
		{
			return;
		}
		int num = -1;
		bool flag = false;
		foreach (int item in data.subId)
		{
			if (flag)
			{
				num = item;
				break;
			}
			if (item == m_selectedBookBrowseId)
			{
				flag = true;
			}
		}
		if (num != -1)
		{
			m_selectedBookBrowseId = num;
			RefreshAll();
		}
	}

	private void OnTabClicked(cellLibraryBrowseTabItem cell)
	{
		m_selectedBookBrowseId = cell.Id;
		RefreshAll();
	}

	private void OnLibraryBookChange(ELibraryBookStoreEvent id, VarList args)
	{
		RefreshAll();
	}

	private void InitData()
	{
		if (m_bookBrowseId > 0)
		{
			m_selectedBookBrowseId = m_bookBrowseId;
			m_seriesId = TDLibrarySeriesTable.GetIdBySubId(m_bookBrowseId);
		}
		else
		{
			m_selectedBookBrowseId = GetDefaultSelectedId();
		}
	}

	private int GetDefaultSelectedId()
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		if (data == null || data.subId == null || data.subId.Count == 0)
		{
			return 0;
		}
		if (data.subId.Count == 1)
		{
			return data.subId.get_Item(0);
		}
		foreach (int item in data.subId)
		{
			if (m_store.IsLibraryBookCollect(item))
			{
				return item;
			}
		}
		return data.subId.get_Item(0);
	}

	private void InitSubTab()
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		if (data == null || data.subId == null)
		{
			return;
		}
		if (data.subId.Count <= 1)
		{
			bind.SetBool("listTabRoot", val: false);
			return;
		}
		bind.SetBool("listTabRoot", val: true);
		m_tabDatas.Clear();
		for (int i = 0; i < data.subId.Count; i++)
		{
			m_tabDatas.Add(new TabData
			{
				Id = data.subId.get_Item(i),
				Index = (i + 1) * 2 - 1
			});
			if (i == data.subId.Count - 1)
			{
				break;
			}
			m_tabDatas.Add(new TabData
			{
				Id = 0,
				Index = (i + 1) * 2
			});
		}
		m_listTab.Count = 0;
		m_listTab.Count = m_tabDatas.Count;
	}

	private void OnAddTabCell(GameObject go, int index, bool isReload, cellLibraryBrowseTabItem cell)
	{
		TabData tabData = m_tabDatas.get_Item(index);
		cell.SetData(tabData.Id, tabData.Index, OnTabClicked);
		cell.SetSelected(m_selectedBookBrowseId == tabData.Id);
	}

	private void RefreshAll()
	{
		Refresh();
		RefreshScrollView();
		RefreshTabCellSelected();
	}

	private void Refresh()
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		TDLibraryReadings data2 = TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetData(m_selectedBookBrowseId);
		if (!(data == null) && !(data2 == null))
		{
			bind.SetString("txtBookName", data.name?.value ?? string.Empty);
			bind.SetString("txtAuthor", data2.author?.value ?? string.Empty);
			string text = data2.subTitle?.value ?? string.Empty;
			bind.SetBool("tfmSubBookName", !string.IsNullOrEmpty(text));
			bind.SetString("txtSubBookName", text);
			bind.SetBool("go_subBookName", !string.IsNullOrEmpty(text));
			bool flag = m_store.IsLibraryBookCollect(m_selectedBookBrowseId) || m_forceShow;
			if (m_forceShowBookId > 0 && m_forceShowBookId == m_selectedBookBrowseId)
			{
				flag = true;
			}
			bind.SetBool("tfmScrollView", flag);
			bind.SetBool("tfmEmpty", !flag);
			m_store.ReqBookReadBySeriesId(m_seriesId);
			List<int> subId = data.subId;
			bool flag2 = subId != null && subId.Count > 0;
			bind.SetBool("tfmLeftBtn", flag2 && m_selectedBookBrowseId != subId.get_Item(0));
			bind.SetBool("tfmRightBtn", flag2 && m_selectedBookBrowseId != subId.get_Item(subId.Count - 1));
			string[] icon = data.icon;
			if (icon != null && icon.Length != 0)
			{
				bind.SetString("imgBookBg", icon[0]);
			}
			SetBgByType();
		}
	}

	private void RefreshTabCellSelected()
	{
		TableComponent<cellLibraryBrowseTabItem> moduleTable = m_listTab.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_tabDatas.Count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				cell.SetSelected(m_selectedBookBrowseId == cell.Id);
			}
		}
	}

	private void RefreshScrollView()
	{
		m_rtfImgOri.gameObject.SetActive(value: false);
		m_rtfDescOri.gameObject.SetActive(value: false);
		m_curDescCount = 0;
		m_curImgCount = 0;
		foreach (GameObject item in m_cacheDescObj)
		{
			item.SetActive(value: false);
		}
		foreach (GameObject item2 in m_cacheImgObj)
		{
			item2.SetActive(value: false);
		}
		TDLibraryReadings data = TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetData(m_selectedBookBrowseId);
		if (data == null)
		{
			return;
		}
		foreach (DescSegment item3 in AnalysizeDesc(data.detail?.value ?? string.Empty))
		{
			if (item3.Type == EDescType.Desc || item3.Type == EDescType.CenterDesc)
			{
				m_curDescCount++;
				GameObject gameObject;
				if (m_cacheDescObj.Count >= m_curDescCount)
				{
					gameObject = m_cacheDescObj.get_Item(m_curDescCount - 1);
				}
				else
				{
					gameObject = AzurAssets.Instantiate(m_rtfDescOri.gameObject, isAsync: false, m_scrollViewContent).Result;
					m_cacheDescObj.Add(gameObject);
				}
				gameObject.GetComponent<RectTransform>().SetAsLastSibling();
				gameObject.SetActive(value: true);
				TMP_Text component = gameObject.GetComponent<TMP_Text>();
				string value = item3.Value;
				string playerName = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
				value = value.Replace("{playerName}", playerName);
				component.text = value;
				component.horizontalAlignment = ((item3.Type != EDescType.CenterDesc) ? HorizontalAlignmentOptions.Left : HorizontalAlignmentOptions.Center);
			}
			else
			{
				m_curImgCount++;
				GameObject gameObject2;
				if (m_cacheImgObj.Count >= m_curImgCount)
				{
					gameObject2 = m_cacheImgObj.get_Item(m_curImgCount - 1);
				}
				else
				{
					gameObject2 = AzurAssets.Instantiate(m_rtfImgOri.gameObject, isAsync: false, m_scrollViewContent).Result;
					m_cacheImgObj.Add(gameObject2);
				}
				gameObject2.GetComponent<RectTransform>().SetAsLastSibling();
				gameObject2.SetActive(value: true);
				gameObject2.GetComponent<LImage>().LoadSprite(item3.Value, isAtlas: false);
			}
		}
		m_bookScrollView.verticalNormalizedPosition = 1f;
		DelayRefreshScrollVertical().Forget();
	}

	private async UniTaskVoid DelayRefreshScrollVertical()
	{
		await UniTask.DelayFrame(1);
		if (!(m_bookScrollView == null) && !(m_tfmViewport == null) && !(m_scrollViewContent == null))
		{
			bool vertical = m_tfmViewport.rect.height < m_scrollViewContent.rect.height;
			m_bookScrollView.vertical = vertical;
		}
	}

	private List<DescSegment> AnalysizeDesc(string text)
	{
		List<DescSegment> list = new List<DescSegment>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		(string, EDescType)[] array = new (string, EDescType)[2]
		{
			("lbimg", EDescType.Img),
			("lbcenterDesc", EDescType.CenterDesc)
		};
		int num = 0;
		while (num < text.Length)
		{
			int num2 = -1;
			int num3 = -1;
			string value = null;
			EDescType type = EDescType.Desc;
			(string, EDescType)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(string, EDescType) tuple = array2[i];
				string text2 = "<" + tuple.Item1 + ">";
				string text3 = "</" + tuple.Item1 + ">";
				int num4 = text.IndexOf(text2, num, StringComparison.Ordinal);
				if (num4 >= 0)
				{
					int num5 = num4 + text2.Length;
					int num6 = text.IndexOf(text3, num5, StringComparison.Ordinal);
					if (num6 >= 0 && (num2 < 0 || num4 < num2))
					{
						num2 = num4;
						num3 = num6 + text3.Length;
						value = text.Substring(num5, num6 - num5);
						type = tuple.Item2;
					}
				}
			}
			if (num2 < 0)
			{
				break;
			}
			if (num2 > num)
			{
				string text4 = text.Substring(num, num2 - num);
				if (text4 != string.Empty)
				{
					list.Add(new DescSegment
					{
						Type = EDescType.Desc,
						Value = text4
					});
				}
			}
			list.Add(new DescSegment
			{
				Type = type,
				Value = value
			});
			num = num3;
		}
		if (num < text.Length)
		{
			string text5 = text.Substring(num);
			if (text5 != string.Empty)
			{
				list.Add(new DescSegment
				{
					Type = EDescType.Desc,
					Value = text5
				});
			}
		}
		return list;
	}

	private void SetBgByType()
	{
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(m_seriesId);
		if (!(data == null))
		{
			bind.SetBool("tfmCharlulu", val: false);
			bind.SetBool("tfmFleece", val: false);
			bind.SetBool("tfmJinghua", val: false);
			bind.SetBool("tfmPaper", val: false);
			bind.SetBool("tfmSCharlulu", val: false);
			bind.SetBool("tfmSFleece", val: false);
			bind.SetBool("tfmSJinghua", val: false);
			switch ((EBgType)data.bg)
			{
			case EBgType.Charlulu:
				bind.SetBool("tfmCharlulu", val: true);
				bind.SetString("imgCharlulu", "UI/Texture/IllustrationBook/tex_library_bg_charlulu.png");
				break;
			case EBgType.Fleece:
				bind.SetBool("tfmFleece", val: true);
				bind.SetString("imgFleece", "UI/Texture/IllustrationBook/tex_library_bg_fleece.png");
				break;
			case EBgType.Jinghua:
				bind.SetBool("tfmJinghua", val: true);
				bind.SetString("imgJinghua", "UI/Texture/IllustrationBook/tex_library_bg_jinghua.png");
				break;
			case EBgType.Paper:
				bind.SetBool("tfmPaper", val: true);
				bind.SetString("imgPaper", "UI/Texture/IllustrationBook/tex_library_bg_paper_4.png");
				bind.SetString("imgPaperOutSide2", "UI/Texture/IllustrationBook/tex_library_bg_paper_3.png");
				bind.SetString("imgPaperOutSide3", "UI/Texture/IllustrationBook/tex_library_bg_paper_2.png");
				bind.SetString("imgPaperOutSide4", "UI/Texture/IllustrationBook/tex_library_bg_paper_1.png");
				break;
			case EBgType.SCharlulu:
				bind.SetBool("tfmSCharlulu", val: true);
				bind.SetString("imgSCharlulu", "UI/Texture/IllustrationBook/tex_library_bg_s_charlulu.png");
				break;
			case EBgType.SFleece:
				bind.SetBool("tfmSFleece", val: true);
				bind.SetString("imgSFleece", "UI/Texture/IllustrationBook/tex_library_bg_s_fleece_4.png");
				break;
			case EBgType.SJinghua:
				bind.SetBool("tfmSJinghua", val: true);
				bind.SetString("imgSJinghua", "UI/Texture/IllustrationBook/tex_library_bg_s_jinghua.png");
				bind.SetString("imgSjinghuaOutSideBack", "UI/Texture/IllustrationBook/tex_library_bg_s_jinghua.png");
				break;
			}
		}
	}
}
