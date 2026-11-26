using System;
using System.Collections.Generic;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueDragonIllustrated : UIModule
{
	private const string LLIST_LEVEL_LIST = "llist_levelList";

	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string TXT_DES = "txt_des";

	private const string POS_DES = "pos_des";

	private const string BTN_MORE_CARP = "btn_moreCarp";

	private const string GO_VALID = "go_valid";

	private const string GO_EMPTY = "go_empty";

	private const string LIST_CARP = "list_carp";

	private const string CELL_ROGUE_INSIDE_ACTIVATION = "cellRogueInsideActivation";

	private const string LIST_ATTR = "list_attr";

	private const string POS_CARP = "pos_carp";

	private const string GO_CARP_TIPS = "go_carpTips";

	private const string TXT_CARP_TITLE = "txt_carpTitle";

	private const string TXT_CARP_DES = "txt_carpDes";

	private const string POS_CARP_DES = "pos_carpDes";

	private const string BTN_CLOSE_TIPS = "btn_closeTips";

	private const string VELOCITY_CARP_LIST = "velocity_carpList";

	private LListBinderModuleWrap<CellRogueDragonLevel> m_llistLevelList;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtDes;

	private RectTransformBinderWrapVector2 m_posDes;

	private LButtonBinderWrap<UnityAction> m_btnMoreCarp;

	private GameObjectBinderWrapBool m_goValid;

	private GameObjectBinderWrapBool m_goEmpty;

	private LListBinderModuleWrap<CellRogueCarpIllustrated> m_listCarp;

	private UIBindingBinderWrap<CellRogueInsideActivation> m_cellRogueInsideActivation;

	private LListBinderModuleWrap<CellRogueAttr> m_listAttr;

	private RectTransformBinderWrapVector2 m_posCarp;

	private GameObjectBinderWrapBool m_goCarpTips;

	private LTextMeshProUGUIBinderWrap<string> m_txtCarpTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtCarpDes;

	private RectTransformBinderWrapVector2 m_posCarpDes;

	private LButtonBinderWrap<UnityAction> m_btnCloseTips;

	private LScrollViewBinderWrapVector2 m_velocityCarpList;

	private const string TSF_CARP_TIPS = "tsf_carpTips";

	private RectTransform m_tsfCarpTips;

	private RogueDragonIllustratedData m_data;

	private Action m_stopListMove;

	private Action<bool> m_setScrollable;

	private List<TDRogueCarp> m_carpList;

	private int m_levelSelected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tsfCarpTips = bind.GetComponent<RectTransform>("tsf_carpTips");
		m_llistLevelList = new LListBinderModuleWrap<CellRogueDragonLevel>("llist_levelList", bind, this);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
		m_posDes = new RectTransformBinderWrapVector2("pos_des", bind);
		m_btnMoreCarp = new LButtonBinderWrap<UnityAction>("btn_moreCarp", bind);
		m_goValid = new GameObjectBinderWrapBool("go_valid", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_listCarp = new LListBinderModuleWrap<CellRogueCarpIllustrated>("list_carp", bind, this);
		m_cellRogueInsideActivation = new UIBindingBinderWrap<CellRogueInsideActivation>("cellRogueInsideActivation", bind, this);
		m_listAttr = new LListBinderModuleWrap<CellRogueAttr>("list_attr", bind, this);
		m_posCarp = new RectTransformBinderWrapVector2("pos_carp", bind);
		m_goCarpTips = new GameObjectBinderWrapBool("go_carpTips", bind);
		m_txtCarpTitle = new LTextMeshProUGUIBinderWrap<string>("txt_carpTitle", bind);
		m_txtCarpDes = new LTextMeshProUGUIBinderWrap<string>("txt_carpDes", bind);
		m_posCarpDes = new RectTransformBinderWrapVector2("pos_carpDes", bind);
		m_btnCloseTips = new LButtonBinderWrap<UnityAction>("btn_closeTips", bind);
		m_velocityCarpList = new LScrollViewBinderWrapVector2("velocity_carpList", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistLevelList.Dispose();
		m_listCarp.Dispose();
		m_cellRogueInsideActivation.Dispose();
		m_listAttr.Dispose();
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_btnMoreCarp.Add = ShowExculsiveCarp;
		m_llistLevelList.SetOnAddAction(OnUseLevelStateCell);
		m_listAttr.SetOnAddAction(OnUseAttrCell);
		m_listCarp.SetOnAddAction(OnUseCarpCell);
		m_btnCloseTips.Add = HideCarpTips;
	}

	public void RefreshByData(CellRogueDragonIllustratedOptions data)
	{
		m_data = data.data;
		m_stopListMove = data.stopListMove;
		m_setScrollable = data.setScrollable;
		bool flag = m_data.HasUnlocked();
		RefreshEmptyShow(flag);
		if (flag)
		{
			RefreshCarpListData();
			RefreshBaseInfoShow();
			RefreshStarShow();
			RefreshStateListShow();
			RefreshAttrListShow();
			RefreshCarpListShow();
		}
	}

	public void HideCarpTips()
	{
		m_goCarpTips.Value = false;
		if (m_setScrollable != null)
		{
			m_setScrollable(obj: true);
		}
	}

	public void RefreshCarpListData()
	{
		int needCarpType = m_data.cfg.needCarpType;
		if (needCarpType != 0)
		{
			m_carpList = AzurWorld.rogueMgr.rogueGlobalData.rogueIllustratedData.GetCarpListByType(needCarpType);
		}
	}

	public void RefreshCarpListShow()
	{
		if (m_carpList != null)
		{
			m_posCarp.Value = Vector2.zero;
			m_listCarp.Count = m_carpList.Count;
		}
	}

	public void RefreshAttrListShow()
	{
		if (RogueAttrUtil.GetRogueDragonAttr(m_data.cfg.id, m_levelSelected) != null)
		{
			m_listAttr.Count = 1;
		}
	}

	public void RefreshEmptyShow(bool isValid)
	{
		m_goValid.Value = isValid;
		m_goEmpty.Value = !isValid;
	}

	private void RefreshBaseInfoShow()
	{
		m_imgIcon.Value = m_data.cfg.GetIcon(m_levelSelected);
		m_txtName.Value = m_data.cfg.name.value;
		m_txtDes.Value = m_data.cfg.newsimpleDesc.get_Item(m_levelSelected).value;
		m_posDes.Value = Vector2.zero;
		m_goCarpTips.Value = false;
	}

	private void RefreshStarShow()
	{
	}

	private void OnUseLevelStateCell(GameObject go, int index, bool isAnim, CellRogueDragonLevel cell)
	{
		if (m_data != null)
		{
			if (m_data.cfg.carpTypeNeedLevelUp.ContainsKey(index))
			{
				CellRogueDragonLevelOptions cellRogueDragonLevelOptions = new CellRogueDragonLevelOptions();
				cellRogueDragonLevelOptions.level = index;
				cellRogueDragonLevelOptions.clickCallback = OnClickLevelCell;
				cellRogueDragonLevelOptions.unlocked = m_data.HasUnlocked(index);
				cellRogueDragonLevelOptions.icon = m_data.cfg.GetIcon(index);
				cell.RefreshByData(cellRogueDragonLevelOptions);
			}
		}
	}

	private void OnUseAttrCell(GameObject go, int index, bool isAnim, CellRogueAttr cell)
	{
		if (m_data == null)
		{
			return;
		}
		RogueItemBattleAttribute rogueDragonAttr = RogueAttrUtil.GetRogueDragonAttr(m_data.cfg.id, m_levelSelected);
		if (rogueDragonAttr != null)
		{
			CellRogueAttrOptions cellRogueAttrOptions = new CellRogueAttrOptions();
			cellRogueAttrOptions.attrId = rogueDragonAttr.Id;
			if (rogueDragonAttr.isRatio == 0)
			{
				cellRogueAttrOptions.buffValue = rogueDragonAttr.Value.ToString();
			}
			else
			{
				cellRogueAttrOptions.buffValue = (float)rogueDragonAttr.Value / 100f + "%";
			}
			cell.RefreshByData(cellRogueAttrOptions);
		}
	}

	private void OnUseCarpCell(GameObject go, int index, bool isAnim, CellRogueCarpIllustrated cell)
	{
		if (m_data != null && m_carpList != null)
		{
			TDRogueCarp cfg = m_carpList.get_Item(index);
			CellRogueCarpIllustratedOptions cellRogueCarpIllustratedOptions = new CellRogueCarpIllustratedOptions();
			cellRogueCarpIllustratedOptions.cfg = cfg;
			cellRogueCarpIllustratedOptions.m_action = OnClickCarpCell;
			cell.RefreshByData(cellRogueCarpIllustratedOptions);
		}
	}

	private void OnClickCarpCell(TDRogueCarp carp, Vector3 worldPos)
	{
		if (!(carp == default(TDRogueCarp)))
		{
			if (m_stopListMove != null)
			{
				m_stopListMove();
			}
			m_velocityCarpList.Value = Vector2.zero;
			if (m_setScrollable != null)
			{
				m_setScrollable(obj: false);
			}
			m_goCarpTips.Value = true;
			m_tsfCarpTips.position = worldPos;
			m_txtCarpTitle.Value = carp.name.value;
			m_txtCarpDes.Value = carp.simpleDesc.value;
			m_posCarpDes.Value = Vector2.zero;
		}
	}

	private void OnClickLevelCell(int levelIndex)
	{
		if (m_levelSelected != levelIndex)
		{
			m_levelSelected = levelIndex;
			RefreshLevelBtnSelected();
			RefreshBaseInfoShow();
		}
	}

	private void RefreshStateListShow()
	{
		Dictionary<int, int> carpTypeNeedLevelUp = m_data.cfg.carpTypeNeedLevelUp;
		m_llistLevelList.Count = carpTypeNeedLevelUp.Count;
		RefreshLevelBtnSelected();
	}

	private void RefreshLevelBtnSelected()
	{
		foreach (CellRogueDragonLevel item in m_llistLevelList.ModuleTable)
		{
			item.RefreshSelected(m_levelSelected);
		}
	}

	private void ShowExculsiveCarp()
	{
		PageRogueCarpIllustratedOptions pageRogueCarpIllustratedOptions = ClassManager.Get<PageRogueCarpIllustratedOptions>();
		pageRogueCarpIllustratedOptions.showMode = ERogueCarpIllustratedMode.Exclusion;
		pageRogueCarpIllustratedOptions.carpType = m_data.cfg.needCarpType;
		UIManager.Open<PageRogueCarpIllustrated>(pageRogueCarpIllustratedOptions);
	}
}
