using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleClothPreview : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_DETAIL = "txt_detail";

	protected const string GO_WEAPON_MODE = "go_weaponMode";

	protected const string TXT_TITLE = "txt_title";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDetail;

	protected GameObjectBinderWrapBool m_goWeaponMode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected const string TOGGLE_HIDE_ROLE = "toggle_hide_role";

	protected const string TOGGLE_SHOW_ROLE = "toggle_show_role";

	protected const string COLOR_SCHEME_TIP = "colorSchemeTip";

	protected const string CELL_CLOTH_ITEM_LONG = "cellClothItem_Long";

	protected const string CELL_CLOTH_ITEM = "cellClothItem";

	protected LToggle m_toggleHideRole;

	protected LToggle m_toggleShowRole;

	protected RectTransform m_colorSchemeTip;

	protected RectTransform m_cellClothItemLong;

	protected RectTransform m_cellClothItem;

	private GameObject m_curClothItem;

	private CellClothesItem m_cellClothesItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleHideRole = bind.GetComponent<LToggle>("toggle_hide_role");
		m_toggleShowRole = bind.GetComponent<LToggle>("toggle_show_role");
		m_colorSchemeTip = bind.GetComponent<RectTransform>("colorSchemeTip");
		m_cellClothItemLong = bind.GetComponent<RectTransform>("cellClothItem_Long");
		m_cellClothItem = bind.GetComponent<RectTransform>("cellClothItem");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtDetail = new LTextMeshProUGUIBinderWrap<string>("txt_detail", bind);
		m_goWeaponMode = new GameObjectBinderWrapBool("go_weaponMode", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
	}

	public override void Created()
	{
		m_onClickBg.Add = OnClickBg;
		m_toggleShowRole.onValueChanged.AddListener(OnShowRoleChange);
		m_toggleHideRole.onValueChanged.AddListener((bool isHide) =>
		{
			OnShowRoleChange(!isHide);
		});
	}

	public void SetData(CellClothesItemParams data, bool isLongItem)
	{
		m_txtTitle.Value = TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetData(data.typeId).name.ToString();
		RefreshBtnGroup(data.typeId);
		SwitchCurItem(data, isLongItem);
		RefreshClothDetail(data);
	}

	public Transform GetColorTipRoot()
	{
		return m_colorSchemeTip;
	}

	private void RefreshBtnGroup(int typeId)
	{
		bool flag = typeId == 5;
		m_goWeaponMode.Value = flag;
		m_toggleHideRole.gameObject.SetActive(flag);
		m_toggleShowRole.gameObject.SetActive(flag);
	}

	private void SwitchCurItem(CellClothesItemParams data, bool isLongItem)
	{
		if (isLongItem)
		{
			m_cellClothItemLong.gameObject.SetActive(value: true);
			m_cellClothItem.gameObject.SetActive(value: false);
			m_curClothItem = m_cellClothItemLong.gameObject;
		}
		else
		{
			m_cellClothItemLong.gameObject.SetActive(value: false);
			m_cellClothItem.gameObject.SetActive(value: true);
			m_curClothItem = m_cellClothItem.gameObject;
		}
		m_cellClothesItem = AddModule<CellClothesItem, GameObject>(this, m_curClothItem);
		m_cellClothesItem.SetData(data);
	}

	private void RefreshClothDetail(CellClothesItemParams data)
	{
		m_txtName.Value = data.clothingName;
		m_txtDesc.Value = data.description;
		m_txtDetail.Value = data.detail;
	}

	private void OnClickBg()
	{
		if (parent is PageCustomClothes pageCustomClothes)
		{
			pageCustomClothes.OnClickBg();
		}
	}

	private void OnShowRoleChange(bool isShow)
	{
		if (parent is PageCustomClothes pageCustomClothes)
		{
			pageCustomClothes.OnWeaponModeChange(!isShow);
			m_toggleShowRole.isOn = isShow;
			m_toggleHideRole.isOn = !isShow;
		}
	}
}
