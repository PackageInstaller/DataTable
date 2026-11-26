using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellIconHomeBox : UIModule
{
	protected const string ACTIVE_SELECT = "active_select";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string ON_CLICK = "onClick";

	protected const string ON_REMOVE_CLICK = "onRemoveClick";

	protected const string TXT_INDEX = "txt_index";

	protected const string ON_ENTER = "onEnter";

	protected const string ON_EXIT = "onExit";

	protected const string TOGGLE_HAS_DATA = "toggle_hasData";

	protected const string IMG_LIGHT = "img_light";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LButtonBinderWrap<UnityAction> m_onRemoveClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	protected LButtonBinderWrap<UnityAction> m_onEnter;

	protected LButtonBinderWrap<UnityAction> m_onExit;

	protected LToggleBinderWrapBool m_toggleHasData;

	protected GameObjectBinderWrapBool m_imgLight;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected const string ITEWMINUSBTN = "itemMinusBtn";

	protected const string STAR_LIST = "starList";

	protected const string BUTTON = "button";

	protected const string LEFT_NODE = "left_node";

	protected const string RIGHT_NODE = "right_node";

	protected const string CANVAS_GROUP = "canvas_group";

	protected const string ANI_HAS_ITEM = "ani_hasItem";

	protected LButton m_minusBtn;

	protected LList m_starList;

	protected RectTransform m_button;

	protected RectTransform m_leftNode;

	protected RectTransform m_rightNode;

	protected CanvasGroup m_canvasGroup;

	protected Animation m_aniHasItem;

	private const string Ani_HasItemIn = "ani_pageHomeCropBox_hasItem_in";

	private CommonItem m_itemData;

	private Action<int> m_selectAction;

	private Action<int, CommonItem> m_removeAction;

	private PageHomeCropBox.OnIsSelectedCellSeedItem m_isSelectedAction;

	public CommonItem ItemData => m_itemData;

	public bool IsDataNull => m_itemData == null;

	public int Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_minusBtn = bind.GetComponent<LButton>("itemMinusBtn");
		m_starList = bind.GetComponent<LList>("starList");
		m_button = bind.GetComponent<RectTransform>("button");
		m_leftNode = bind.GetComponent<RectTransform>("left_node");
		m_rightNode = bind.GetComponent<RectTransform>("right_node");
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvas_group");
		m_aniHasItem = bind.GetComponent<Animation>("ani_hasItem");
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_onRemoveClick = new LButtonBinderWrap<UnityAction>("onRemoveClick", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_onEnter = new LButtonBinderWrap<UnityAction>("onEnter", bind);
		m_onExit = new LButtonBinderWrap<UnityAction>("onExit", bind);
		m_toggleHasData = new LToggleBinderWrapBool("toggle_hasData", bind);
		m_imgLight = new GameObjectBinderWrapBool("img_light", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick_Select;
		m_onRemoveClick.Add = OnClick_Remove;
		m_onEnter.Add = OnClick_Enter;
		m_onExit.Add = OnClick_Exit;
	}

	public override void OnClose()
	{
		m_onClick.Remove = OnClick_Select;
		m_onRemoveClick.Remove = OnClick_Remove;
		m_onEnter.Remove = OnClick_Enter;
		m_onExit.Remove = OnClick_Exit;
		base.OnClose();
	}

	private void OnClick_Select()
	{
		m_selectAction?.Invoke(Index);
	}

	private void OnClick_Remove()
	{
		m_removeAction?.Invoke(Index, ItemData);
	}

	private void OnClick_Enter()
	{
		if (m_isSelectedAction != null && m_isSelectedAction())
		{
			SetEmptySelect(isSelected: true);
		}
	}

	private void OnClick_Exit()
	{
		SetEmptySelect(isSelected: false);
	}

	public void RefreshByItem(CommonItem itemData, int index, Action<int> onSelect, Action<int, CommonItem> onRemove, PageHomeCropBox.OnIsSelectedCellSeedItem isSelected)
	{
		m_itemData = itemData;
		Index = index;
		m_selectAction = onSelect;
		m_removeAction = onRemove;
		m_isSelectedAction = isSelected;
		if (IsDataNull)
		{
			SetEmptySelect(isSelected: false);
			m_toggleHasData.Value = false;
			m_txtIndex.Value = Index.ToString();
			return;
		}
		m_toggleHasData.Value = true;
		ItemManager.ItemConfigData commonItem = AzurWorld.ItemMgr.getCommonItem((int)m_itemData.itemId);
		if (commonItem != null)
		{
			m_imgIcon.Value = commonItem.icon;
			m_txtName.Value = m_itemData.itemNum.ToString();
		}
		m_starList.totalCount = AzurWorld.ItemMgr.GetItemShowStarNum(3, (int)itemData.itemId);
		m_starList.ReloadData();
	}

	public void SetSelect(bool isSelected)
	{
		m_activeSelect.Value = isSelected;
	}

	public void SetEmptySelect(bool isSelected)
	{
		m_imgLight.Value = isSelected;
	}

	public void SetAlpha(float alpha)
	{
		m_canvasGroup.alpha = alpha;
	}

	public GameObject GetRaycastGo()
	{
		return m_button.gameObject;
	}

	public Vector3 GetTipPosition()
	{
		if (m_itemData != null && ((Index <= 3 && Index >= 1) || (Index <= 9 && Index >= 7)))
		{
			return m_leftNode.position;
		}
		return m_rightNode.position;
	}

	public void PlayItemAnimation()
	{
		m_aniHasItem.Stop();
		m_aniHasItem.Play("ani_pageHomeCropBox_hasItem_in");
	}

	public void TryPerformClickRemoveBtn()
	{
		m_minusBtn?.PerformClick();
	}
}
