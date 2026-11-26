using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellIconHomeBag : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_COLOR_BG = "img_colorBg";

	protected const string IMG_COLOR = "img_color";

	protected const string TXT_NAME = "txt_name";

	protected const string ANI_CELL = "ani_cell";

	protected const string TOGGLE_IS_EMPTY = "toggle_isEmpty";

	protected const string ACTIVE_SHOW_QUALITY_LINE = "active_showQualityLine";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string IMG_SEL = "img_sel";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgColorBg;

	protected LImageBinderWrap<string> m_imgColor;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LAnimationBinderWrap<string> m_aniCell;

	protected LToggleBinderWrapBool m_toggleIsEmpty;

	protected GameObjectBinderWrapBool m_activeShowQualityLine;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected GameObjectBinderWrapBool m_imgSel;

	protected const string BUTTON = "button";

	protected const string NODE = "node";

	protected const string LIST_STAR = "list_star";

	protected const string CANVAS_GROUP = "canvas_group";

	protected RectTransform m_button;

	protected RectTransform m_node;

	protected RectTransform m_listStar;

	protected CanvasGroup m_canvasGroup;

	private UINavigationBinding m_parentNavigationBinding;

	private BagManager.BagItemData m_itemData;

	private Action<int> m_selectAction;

	private const string IMG_COLOR_BG_PATH = "UI/Atlas/CellIcon/tex_icon_raritybsqrtd_{0}.png";

	private const string IMG_COLOR_PATH = "UI/Atlas/CellIcon/tex_icon_raritybsqrt_{0}.png";

	public BagManager.BagItemData ItemData => m_itemData;

	public bool IsDataNull => m_itemData == null;

	public int Index { get; private set; }

	public int ItemId
	{
		get
		{
			if (m_itemData != null)
			{
				return m_itemData.itemId;
			}
			return 0;
		}
	}

	public int Num
	{
		get
		{
			if (m_itemData != null)
			{
				return m_itemData.itemNum;
			}
			return 0;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_button = bind.GetComponent<RectTransform>("button");
		m_node = bind.GetComponent<RectTransform>("node");
		m_listStar = bind.GetComponent<RectTransform>("list_star");
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvas_group");
		m_parentNavigationBinding = gameObject.GetComponentInParent<UINavigationBinding>();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgColorBg = new LImageBinderWrap<string>("img_colorBg", bind);
		m_imgColor = new LImageBinderWrap<string>("img_color", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_aniCell = new LAnimationBinderWrap<string>("ani_cell", bind);
		m_toggleIsEmpty = new LToggleBinderWrapBool("toggle_isEmpty", bind);
		m_activeShowQualityLine = new GameObjectBinderWrapBool("active_showQualityLine", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_imgSel = new GameObjectBinderWrapBool("img_sel", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick_Select;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		m_onClick.Remove = OnClick_Select;
		base.OnClose();
	}

	private void OnClick_Select()
	{
		m_selectAction?.Invoke(Index);
	}

	public void RefreshByItem(BagManager.BagItemData itemData, int index, Action<int> callback)
	{
		m_itemData = itemData;
		m_selectAction = callback;
		Index = index;
		LButton lButton = m_onClick.bindData.obj as LButton;
		if (lButton != null)
		{
			lButton.SetShouldBeManaged(!IsDataNull);
			Navigation navigation = lButton.navigation;
			bool flag = m_parentNavigationBinding != null && m_parentNavigationBinding.navigationEnabled && m_parentNavigationBinding.currentAreaName == "AreaBag";
			navigation.mode = ((!IsDataNull & flag) ? Navigation.Mode.Horizontal : Navigation.Mode.None);
			lButton.SetNavigation(navigation);
		}
		if (IsDataNull)
		{
			m_toggleIsEmpty.Value = true;
			return;
		}
		m_toggleIsEmpty.Value = false;
		ItemManager.ItemConfigData commonItem = AzurWorld.ItemMgr.getCommonItem(ItemId);
		m_imgIconFilter.Value = commonItem.filterIcon;
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(3, ItemId);
		for (int i = 0; i < m_listStar.childCount; i++)
		{
			m_listStar.GetChild(i).gameObject.ActiveTrans(i < itemShowStarNum);
		}
		m_imgIcon.Value = commonItem.icon;
		int num = ((commonItem.quality >= 0) ? commonItem.quality : 0);
		m_imgColorBg.Value = $"UI/Atlas/CellIcon/tex_icon_raritybsqrtd_{num}.png";
		m_imgColor.Value = $"UI/Atlas/CellIcon/tex_icon_raritybsqrt_{num}.png";
		m_txtName.Value = m_itemData.itemNum.ToString();
		PlayEndDragAnim();
	}

	public void SetSelect(bool isSelected)
	{
		m_activeSelect.Value = isSelected;
		m_imgSel.Value = isSelected;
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
		return m_node.position;
	}

	private void PlayAnim(string animName)
	{
		m_aniCell.Value = animName;
	}

	public void PlayDragAnim()
	{
		PlayAnim("anim_homebag_icon_translucent");
	}

	public void PlayEndDragAnim()
	{
		PlayAnim("anim_homebag_icon_hide");
	}
}
