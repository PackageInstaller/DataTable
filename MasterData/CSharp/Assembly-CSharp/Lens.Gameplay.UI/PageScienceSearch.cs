using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageScienceSearch")]
public class PageScienceSearch : Page, IModuleEventSystem<PageScienceSearch.E_Event, int>, IUISystem, IModuleEventSystem<EModuleCommonTipEvent>
{
	public enum E_Event
	{
		SelectItem
	}

	protected const string COMMON_TIP = "commonTip";

	protected const string LIST_BIND = "listBind";

	protected const string GRID_ACTIVE = "gridActive";

	protected const string EMPTY_ACTIVE = "emptyActive";

	protected UIBindingBinderWrap<ModuleCommonTip> m_commonTip;

	protected LListBinderModuleWrap<CellScienceSearchGroupItem> m_listBind;

	protected GameObjectBinderWrapBool m_gridActive;

	protected GameObjectBinderWrapBool m_emptyActive;

	protected const string LAYOUT_CONTENT_TXT_INPUT = "layoutContentTxtInput";

	protected const string INPUT_TEXT = "inputText";

	protected const string LIST_VIEW = "listView";

	protected const string TXT_SEARCH_TIP = "txtSearchTip";

	protected const string BTN_ANIMATION = "btnAnimation";

	protected const string CONTENT = "content";

	protected VerticalLayoutGroup m_layoutContentTxtInput;

	protected LTMPInputField m_inputText;

	protected LList m_listView;

	protected LTextMeshProUGUI m_txtSearchTip;

	protected Animation m_btnAnimation;

	protected RectTransform m_content;

	private CommonTipParams commonTipParams;

	private Action<int, int> m_jumpCallBack;

	private int m_selecetdTechTreeID;

	private List<CellScienceSearchItem.CellScienceSearchData> m_cellDataList = new List<CellScienceSearchItem.CellScienceSearchData>();

	private List<List<CellScienceSearchItem.CellScienceSearchData>> m_groupCellDataList = new List<List<CellScienceSearchItem.CellScienceSearchData>>();

	private Comparison<CellScienceSearchItem.CellScienceSearchData> sortComp = (CellScienceSearchItem.CellScienceSearchData l, CellScienceSearchItem.CellScienceSearchData r) => (l.sortOrder == r.sortOrder) ? (l.techTreeId - r.techTreeId) : (l.sortOrder - r.sortOrder);

	private bool _isOpen = true;

	private string m_currentSearchStr;

	public int SelectedTechTreeID => m_selecetdTechTreeID;

	private bool hasResult
	{
		get
		{
			if (m_cellDataList.Count > 0)
			{
				return !string.IsNullOrEmpty(m_currentSearchStr);
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutContentTxtInput = bind.GetComponent<VerticalLayoutGroup>("layoutContentTxtInput");
		m_inputText = bind.GetComponent<LTMPInputField>("inputText");
		m_listView = bind.GetComponent<LList>("listView");
		m_txtSearchTip = bind.GetComponent<LTextMeshProUGUI>("txtSearchTip");
		m_btnAnimation = bind.GetComponent<Animation>("btnAnimation");
		m_content = bind.GetComponent<RectTransform>("content");
		m_commonTip = new UIBindingBinderWrap<ModuleCommonTip>("commonTip", bind, this);
		m_listBind = new LListBinderModuleWrap<CellScienceSearchGroupItem>("listBind", bind, this);
		m_gridActive = new GameObjectBinderWrapBool("gridActive", bind);
		m_emptyActive = new GameObjectBinderWrapBool("emptyActive", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_commonTip.Dispose();
		m_listBind.Dispose();
	}

	public override void Created()
	{
		m_inputText.onValueChanged.AddListener(OnInputChange);
		m_listBind.SetOnDeleteAction(OnItemUnUse);
		m_listBind.SetOnAddAction(OnAddItem);
		commonTipParams = new CommonTipParams
		{
			txtTitle = TDWordsTable.Get("science_node_search_title"),
			hideCancel = true,
			hideConfirm = true
		};
		_isOpen = true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		for (int i = 0; i < 3; i++)
		{
			m_groupCellDataList.Add(new List<CellScienceSearchItem.CellScienceSearchData>());
		}
		ApplyOptions(options);
	}

	private void ApplyOptions(UIOptions option)
	{
		if (option is PageScienceSearchOptions pageScienceSearchOptions)
		{
			m_jumpCallBack = pageScienceSearchOptions.jumpCallBack;
		}
		else if (option is LuaUIOptions { table: not null, table: var table } && table.ContainsKey("jumpCallBack"))
		{
			m_jumpCallBack = table.Get<Action<int, int>>("jumpCallBack");
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		Refresh();
		OnSelectItem(0);
	}

	public override void OnClose()
	{
		m_inputText.onValueChanged.RemoveAllListeners();
		base.OnClose();
	}

	private void OnInputChange(string input)
	{
		input = input.Trim();
		if (m_currentSearchStr != input)
		{
			bool useLastResult = false;
			if (!string.IsNullOrEmpty(m_currentSearchStr) && TextMatch(m_currentSearchStr, input))
			{
				useLastResult = true;
			}
			m_currentSearchStr = input;
			_isOpen = false;
			SearTech(useLastResult);
			Refresh();
			OnSelectItem(0);
		}
	}

	private void SearTech(bool useLastResult = false)
	{
		if (string.IsNullOrEmpty(m_currentSearchStr))
		{
			m_cellDataList.Clear();
			return;
		}
		if (useLastResult)
		{
			List<CellScienceSearchItem.CellScienceSearchData> list = AzurCollectionPool<List<CellScienceSearchItem.CellScienceSearchData>, CellScienceSearchItem.CellScienceSearchData>.Get();
			list.Clear();
			list.AddRange(m_cellDataList);
			m_cellDataList.Clear();
			foreach (CellScienceSearchItem.CellScienceSearchData item2 in list)
			{
				SearchSingleTech(TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(item2.techTreeId));
			}
			AzurCollectionPool<List<CellScienceSearchItem.CellScienceSearchData>, CellScienceSearchItem.CellScienceSearchData>.Release(list);
		}
		else
		{
			m_cellDataList.Clear();
			foreach (var (_, techTreeTpl) in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
			{
				SearchSingleTech(techTreeTpl);
			}
		}
		m_cellDataList.Sort(sortComp);
		for (int i = 0; i < 3; i++)
		{
			m_groupCellDataList.get_Item(i).Clear();
		}
		for (int j = 0; j < m_cellDataList.Count; j++)
		{
			CellScienceSearchItem.CellScienceSearchData item = m_cellDataList.get_Item(j);
			int nodeType = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(item.techTreeId).nodeType;
			if (nodeType > 0)
			{
				m_groupCellDataList.get_Item(nodeType - 1).Add(item);
			}
		}
	}

	private void SearchSingleTech(TDHomeTechnologyTree techTreeTpl)
	{
		if (techTreeTpl.nodeType == 1)
		{
			return;
		}
		TechnologyStore store = TechnologyStore.GetStore();
		CellScienceSearchItem.CellScienceSearchData item = default;
		TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(store.GetTechnologyTplId(techTreeTpl.id, 1));
		if (data.newTechnologyProduct.Count == 0 && data.buffId.Count == 0)
		{
			return;
		}
		bool flag = TextMatch(m_currentSearchStr, techTreeTpl.name.value);
		if (!flag)
		{
			flag = TextMatch(m_currentSearchStr, data.objName.value);
			flag = (flag ? flag : TextMatch(m_currentSearchStr, data.effectDescription.value));
			if (!flag && data.newTechnologyProduct != null)
			{
				foreach (int item2 in data.newTechnologyProduct)
				{
					RewardData firstRewardData = RewardUtil.GetFirstRewardData(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(item2).rewardId);
					flag = TextMatch(m_currentSearchStr, RewardUtil.GetRewardName(firstRewardData));
					if (flag)
					{
						item.productId = item2;
						break;
					}
				}
			}
		}
		if (flag)
		{
			item.techTreeId = techTreeTpl.id;
			item.status = store.GetTechnologyNodeStatus(item.techTreeId);
			switch (item.status)
			{
			case TechnologyNodeStatus.Closed:
			case TechnologyNodeStatus.Locked:
				item.sortOrder = 30;
				break;
			case TechnologyNodeStatus.MaxLevel:
				item.sortOrder = 20;
				break;
			default:
				item.sortOrder = 10;
				break;
			}
			m_cellDataList.Add(item);
		}
	}

	private bool TextMatch(string input, string targetStr)
	{
		return targetStr.IndexOf(input, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void Refresh()
	{
		bool flag = hasResult;
		m_gridActive.Value = flag;
		m_emptyActive.Value = !flag && !_isOpen;
		if (flag)
		{
			m_txtSearchTip.text = TDWordsTable.Get("home_technology_tips_05");
			m_listBind.Count = m_groupCellDataList.Count;
			m_layoutContentTxtInput.padding.bottom = -36;
			m_txtSearchTip.gameObject.SetActive(value: true);
		}
		else if (_isOpen)
		{
			m_txtSearchTip.text = "";
			m_layoutContentTxtInput.padding.bottom = -54;
			m_txtSearchTip.gameObject.SetActive(value: false);
		}
		else
		{
			m_txtSearchTip.text = TDWordsTable.Get("home_technology_tips_04");
			m_txtSearchTip.gameObject.SetActive(value: true);
			m_layoutContentTxtInput.padding.bottom = -36;
		}
		m_content.ForceUpdateRectTransforms();
	}

	private void OnAddItem(GameObject go, int index, bool isAnima, CellScienceSearchGroupItem cell)
	{
		cell.SetData(m_groupCellDataList.get_Item(index), index);
		cell.OnSelecteItem(m_selecetdTechTreeID);
		m_listView.SetTableComponent(bAdd: true, index, cell);
	}

	private void OnItemUnUse(GameObject go, int index, bool isAnima, CellScienceSearchGroupItem cell)
	{
		m_listView.SetTableComponent(bAdd: false, index);
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, int id)
	{
		if (eve == E_Event.SelectItem)
		{
			OnSelectItem(id);
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eve, BaseModuleEventArgs args = null)
	{
		switch (eve)
		{
		case EModuleCommonTipEvent.ClickConfirm:
		{
			CellScienceSearchItem.CellScienceSearchData cellScienceSearchData = m_cellDataList.Find((CellScienceSearchItem.CellScienceSearchData v) => v.techTreeId == m_selecetdTechTreeID);
			m_jumpCallBack?.Invoke(m_selecetdTechTreeID, cellScienceSearchData.productId);
			Close();
			break;
		}
		case EModuleCommonTipEvent.ClickClose:
			Close();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnSelectItem(0);
			break;
		}
	}

	private void OnSelectItem(int id)
	{
		if (m_selecetdTechTreeID == 0 && id > 0)
		{
			m_btnAnimation.Play("anim_sciencesearch_btn");
		}
		if (m_selecetdTechTreeID == id)
		{
			if (InputManager.IsEnableGamePad && id != 0)
			{
				return;
			}
			m_selecetdTechTreeID = 0;
		}
		else
		{
			m_selecetdTechTreeID = id;
		}
		commonTipParams.hideConfirm = m_selecetdTechTreeID == 0;
		commonTipParams.hideCancel = m_selecetdTechTreeID == 0;
		m_commonTip.Value.InitModule(commonTipParams);
		if (m_listView.tableComponent == null)
		{
			return;
		}
		foreach (KeyValuePair<int, UIModule> item in m_listView.tableComponent)
		{
			item.Deconstruct(out var _, out var value);
			if (value is CellScienceSearchGroupItem cellScienceSearchGroupItem)
			{
				cellScienceSearchGroupItem.OnSelecteItem(m_selecetdTechTreeID);
			}
		}
	}

	public void Close()
	{
		UIManager.Close(name);
	}
}
