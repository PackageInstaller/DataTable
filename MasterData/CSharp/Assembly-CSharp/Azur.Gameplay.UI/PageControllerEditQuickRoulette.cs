using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageControllerEditQuickRoulette")]
public class PageControllerEditQuickRoulette : Page, IModuleEventSystem<EControllerRoulette>, IUISystem, IUpdateSystem, ICheckable
{
	protected const string TXT_EDIT_TIP = "txt_edit_tip";

	protected const string ON_CLICK_UNLOAD = "onClick_unload";

	protected const string ON_CLICK_DEFAULT = "onClick_default";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string ON_CLICK_BG_CLOSE = "onClick_bgClose";

	protected LTextMeshProUGUIBinderWrap<string> m_txtEditTip;

	protected LButtonBinderWrap<UnityAction> m_onClickUnload;

	protected LButtonBinderWrap<UnityAction> m_onClickDefault;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickBgClose;

	protected const string MODULE_COMMON_ROULETTE = "moduleCommonRoulette";

	protected const string ANI_VER_GRID_VIEW_MOUNT = "ani_verGridView_mount";

	protected const string ANIM_COMMON_EDIT_ROULETTE = "anim_commonEditRoulette";

	protected const string ANIM_MOUNT_EDIT_ROULETTE = "anim_mountEditRoulette";

	protected const string GRID_VIEW_OPTIONS = "gridView_options";

	protected LRoulette m_moduleCommonRoulette;

	protected Animation m_aniVerGridViewMount;

	protected Animation m_animCommonEditRoulette;

	protected Animation m_animMountEditRoulette;

	protected LGridView m_gridViewOptions;

	private TableComponent<CellEditControllerRoulette> m_tableOption;

	private TableComponent<CellControllerRoulette> m_tableEquippedCell;

	private List<int> m_optionIds;

	private List<int> m_curInEquipped;

	private List<int> m_defaultInEquipped;

	private Dictionary<int, CellEditControllerRoulette> m_optionCells;

	private Dictionary<int, CellControllerRoulette> m_equippedCells;

	private int m_curSelectedEquippedPos = 1;

	private int m_curSelectedOptionId;

	private const int OWNER_INDEX = 1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonRoulette = bind.GetComponent<LRoulette>("moduleCommonRoulette");
		m_aniVerGridViewMount = bind.GetComponent<Animation>("ani_verGridView_mount");
		m_animCommonEditRoulette = bind.GetComponent<Animation>("anim_commonEditRoulette");
		m_animMountEditRoulette = bind.GetComponent<Animation>("anim_mountEditRoulette");
		m_gridViewOptions = bind.GetComponent<LGridView>("gridView_options");
		m_txtEditTip = new LTextMeshProUGUIBinderWrap<string>("txt_edit_tip", bind);
		m_onClickUnload = new LButtonBinderWrap<UnityAction>("onClick_unload", bind);
		m_onClickDefault = new LButtonBinderWrap<UnityAction>("onClick_default", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_onClickBgClose = new LButtonBinderWrap<UnityAction>("onClick_bgClose", bind);
	}

	public override void Created()
	{
		m_tableOption = AddComponent<TableComponent<CellEditControllerRoulette>>();
		m_tableEquippedCell = AddComponent<TableComponent<CellControllerRoulette>>();
		LGridView gridViewOptions = m_gridViewOptions;
		gridViewOptions.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewOptions.cellOnUseDelegate, new CellOnUseDelegate(OnOptionCellUse));
		LGridView gridViewOptions2 = m_gridViewOptions;
		gridViewOptions2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridViewOptions2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnOptionCellUnuse));
		m_onClickUnload.Add = OnClickUnload;
		m_onClickDefault.Add = OnClickDefault;
		m_onClickClose.Add = OnClickClose;
		m_onClickBgClose.Add = OnClickClose;
		m_moduleCommonRoulette.AutoCenteringForPad = false;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
	}

	public override void OnClose()
	{
		UIManager.RecoverMainCityPage();
		base.OnClose();
	}

	public override void Destroy()
	{
		LGridView gridViewOptions = m_gridViewOptions;
		gridViewOptions.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewOptions.cellOnUseDelegate, new CellOnUseDelegate(OnOptionCellUse));
		LGridView gridViewOptions2 = m_gridViewOptions;
		gridViewOptions2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(gridViewOptions2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnOptionCellUnuse));
		m_onClickUnload.Remove = OnClickUnload;
		m_onClickDefault.Remove = OnClickDefault;
		m_onClickClose.Remove = OnClickClose;
		m_onClickBgClose.Remove = OnClickClose;
		base.Destroy();
	}

	public void OnUpdate(float time)
	{
		m_moduleCommonRoulette.CallUpdateRouletteEffect();
		int selectIndex = m_moduleCommonRoulette.GetSelectIndex();
		if (selectIndex != m_curSelectedEquippedPos && selectIndex > 0)
		{
			SetReplaceStatus(showReplace: false, m_curSelectedEquippedPos, 0);
			m_curSelectedEquippedPos = selectIndex;
			SetReplaceStatus(showReplace: true, m_curSelectedEquippedPos, m_curSelectedOptionId);
		}
	}

	public bool Check(UIOptions options)
	{
		return ControllerRouletteCommon.IsControllerRouletteEditable();
	}

	private void InitData()
	{
		m_optionCells = new Dictionary<int, CellEditControllerRoulette>();
		m_equippedCells = new Dictionary<int, CellControllerRoulette>();
		int[] collection = new int[9];
		m_curInEquipped = new List<int>(collection);
		m_defaultInEquipped = new List<int>(collection);
		m_optionIds = new List<int>();
		TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.TableKeyEnumerator keysEnumerator = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetKeysEnumerator();
		while (keysEnumerator.MoveNext())
		{
			TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData(keysEnumerator.Current);
			if (data.owner_roulette == 1 && data.type == 1)
			{
				m_optionIds.Add(keysEnumerator.Current);
				if (ControllerRouletteCommon.IsInRouletteRange(data.default_wheel_slot))
				{
					m_defaultInEquipped.set_Item(data.default_wheel_slot, keysEnumerator.Current);
				}
			}
		}
		for (int i = 1; i < m_curInEquipped.Count; i++)
		{
			string saveKey = ControllerRouletteCommon.GetSaveKey(i);
			if (PlayerPrefsUtility.HasKey(saveKey))
			{
				m_curInEquipped.set_Item(i, PlayerPrefsUtility.GetInt(saveKey));
				continue;
			}
			m_curInEquipped.set_Item(i, m_defaultInEquipped.get_Item(i));
			PlayerPrefsUtility.SetInt(saveKey, m_curInEquipped.get_Item(i));
		}
		m_gridViewOptions.totalCount = m_optionIds.Count;
		m_gridViewOptions.ReloadData();
		m_moduleCommonRoulette.InitMountList(ECommonRouletteType.EditRoulette, AddCellInUsage);
		m_moduleCommonRoulette.SetDataRouletteEdit(m_curSelectedEquippedPos);
	}

	public void OnModuleEvent(UIEntity sender, EControllerRoulette eve, BaseModuleEventArgs args)
	{
		if (!ControllerRouletteCommon.IsInRouletteRange(m_curSelectedEquippedPos) || !(args is ControllerRouletteArgs controllerRouletteArgs))
		{
			return;
		}
		switch (eve)
		{
		case EControllerRoulette.OptionSelected:
			m_equippedCells.get_Item(m_curSelectedEquippedPos).SetReplacingTarget(isActive: true, controllerRouletteArgs.id);
			m_curSelectedOptionId = controllerRouletteArgs.id;
			break;
		case EControllerRoulette.OptionClicked:
		{
			if (m_equippedCells.get_Item(m_curSelectedEquippedPos).ID == controllerRouletteArgs.id)
			{
				break;
			}
			int num = m_curInEquipped.IndexOf(controllerRouletteArgs.id);
			if (num > 0)
			{
				SetCurrentEquippedId(num, 0);
				if (m_equippedCells.TryGetValue(num, out var value))
				{
					value.SetData(0, num);
				}
			}
			SetCurrentEquippedId(m_curSelectedEquippedPos, controllerRouletteArgs.id);
			if (m_equippedCells.TryGetValue(m_curSelectedEquippedPos, out var value2))
			{
				SetOptionCellEquippedPos((int)value2.ID, 0, highlight: false);
				value2.SetData(controllerRouletteArgs.id, m_curSelectedEquippedPos);
			}
			SetOptionCellEquippedPos(controllerRouletteArgs.id, m_curSelectedEquippedPos, highlight: true);
			break;
		}
		}
	}

	private void SetCurrentEquippedId(int pos, int optionId)
	{
		m_curInEquipped.set_Item(pos, optionId);
		PlayerPrefsUtility.SetInt(ControllerRouletteCommon.GetSaveKey(pos), optionId);
	}

	private void SetOptionCellEquippedPos(int id, int pos, bool highlight)
	{
		if (m_optionCells.TryGetValue(id, out var value))
		{
			value.SetPos(pos);
			value.SetPosHighlight(highlight);
		}
	}

	private void SetReplaceStatus(bool showReplace, int pos, int targetId)
	{
		if (m_equippedCells.TryGetValue(pos, out var value))
		{
			value.SetReplacingTarget(showReplace, targetId);
			if (m_optionCells.TryGetValue((int)value.ID, out var value2))
			{
				value2.SetPosHighlight(showReplace);
			}
		}
	}

	private void RefreshAll()
	{
		m_optionCells.Clear();
		m_equippedCells.Clear();
		m_gridViewOptions.ReloadData();
		m_moduleCommonRoulette.LList.ReloadData();
		m_moduleCommonRoulette.SetDataRouletteEdit(m_curSelectedEquippedPos);
	}

	private void OnOptionCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellEditControllerRoulette cellEditControllerRoulette = m_tableOption.Spawn(cell.gameObject, id);
		if (id >= 0 && id < m_optionIds.Count)
		{
			int posInUsage = m_curInEquipped.IndexOf(m_optionIds.get_Item(id));
			cellEditControllerRoulette.SetData(m_optionIds.get_Item(id), posInUsage);
			m_optionCells.Add(m_optionIds.get_Item(id), cellEditControllerRoulette);
		}
	}

	private void OnOptionCellUnuse(LTableViewCell cell)
	{
	}

	private void AddCellInUsage(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_curInEquipped.Count - 1)
		{
			CellControllerRoulette cellControllerRoulette = m_tableEquippedCell.Spawn(go, index);
			cellControllerRoulette.SetData(m_curInEquipped.get_Item(index + 1), index);
			m_equippedCells.Add(index + 1, cellControllerRoulette);
		}
	}

	private void OnClickUnload()
	{
		for (int i = 1; i < m_curInEquipped.Count; i++)
		{
			SetCurrentEquippedId(i, 0);
		}
		RefreshAll();
	}

	private void OnClickDefault()
	{
		for (int i = 1; i < m_curInEquipped.Count; i++)
		{
			SetCurrentEquippedId(i, m_defaultInEquipped.get_Item(i));
		}
		RefreshAll();
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
