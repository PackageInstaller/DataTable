using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellClothingItem : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string GO_LOCK_SELECT = "go_lock_select";

	protected const string GO_EQUIPPED = "go_equipped";

	protected const string GO_SELECTED = "go_selected";

	protected const string ON_CLICK_ITEM = "onClick_item";

	protected const string SORTING_ORDER = "sortingOrder";

	protected const string GO_RED_DOT = "go_redDot";

	protected const string GO_NEW = "go_new";

	protected const string GO_LOCK_NORMAL = "go_lock_normal";

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_goLockSelect;

	protected GameObjectBinderWrapBool m_goEquipped;

	protected GameObjectBinderWrapBool m_goSelected;

	protected LButtonBinderWrap<UnityAction> m_onClickItem;

	protected CanvasBinderWrapInt m_sortingOrder;

	protected GameObjectBinderWrapBool m_goRedDot;

	protected GameObjectBinderWrapBool m_goNew;

	protected GameObjectBinderWrapBool m_goLockNormal;

	protected const string ANIM_ROOT = "animRoot";

	protected Animation m_animRoot;

	private int m_clothingId;

	private CellClothingItemParams m_data;

	private UnityAction<int> m_onClickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animRoot = bind.GetComponent<Animation>("animRoot");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_goLockSelect = new GameObjectBinderWrapBool("go_lock_select", bind);
		m_goEquipped = new GameObjectBinderWrapBool("go_equipped", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClick_item", bind);
		m_sortingOrder = new CanvasBinderWrapInt("sortingOrder", bind);
		m_goRedDot = new GameObjectBinderWrapBool("go_redDot", bind);
		m_goNew = new GameObjectBinderWrapBool("go_new", bind);
		m_goLockNormal = new GameObjectBinderWrapBool("go_lock_normal", bind);
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClickItem;
	}

	public void SetClickCallback(UnityAction<int> callback)
	{
		m_onClickCallback = callback;
	}

	public void SetData(int index, CellClothingItemParams data)
	{
		m_clothingId = data.clothingId;
		m_data = data;
		m_imgIcon.Value = data.iconPath;
		m_goEquipped.Value = data.isEquipped;
		m_goRedDot.Value = data.hasRedDot;
		m_goNew.Value = !data.hasRedDot && data.isNew;
	}

	private void OnClickItem()
	{
		m_onClickCallback?.Invoke(m_clothingId);
	}

	public void Select(bool isSelected)
	{
		m_goSelected.Value = isSelected;
		if (m_data.isUnlocked)
		{
			m_goLockNormal.Value = false;
			m_goLockSelect.Value = false;
		}
		else if (isSelected)
		{
			m_goLockNormal.Value = false;
			m_goLockSelect.Value = true;
		}
		else
		{
			m_goLockNormal.Value = true;
			m_goLockSelect.Value = false;
		}
		if (isSelected)
		{
			if (m_data.hasRedDot)
			{
				m_data.hasRedDot = false;
				m_goRedDot.Value = false;
				AzurWorld.RedDotMgr.ClearNew($"HeroClothing_{m_clothingId}");
				int hero = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_clothingId).hero;
				HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(hero);
				if (heroByConfigId != null && heroByConfigId.configId == hero)
				{
					AzurWorld.RedDotMgr.MarkDirty($"HeroClothing_{heroByConfigId.guid}");
				}
			}
			if (m_data.isNew)
			{
				m_data.isNew = false;
				m_goNew.Value = false;
				GameUtil.SetLocalBoolValue("HeroClothing_ClearNew" + m_clothingId, flag: true);
			}
		}
		if (isSelected)
		{
			m_animRoot.Play("anim_cellcloth_select");
		}
		else
		{
			m_animRoot.Play("anim_cellcloth_noselect");
		}
	}

	public void UpdateEquippedState(bool isEquipped)
	{
		m_data.isEquipped = isEquipped;
		m_goEquipped.Value = isEquipped;
	}
}
