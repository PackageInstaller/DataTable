using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueCarpIllustrated")]
public class PageRogueCarpIllustrated : Page, IEscSystem, IUISystem
{
	private const string BTN_CLOSE = "btn_close";

	private const string LIST_CARP = "list_carp";

	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string TXT_TAG = "txt_tag";

	private const string TXT_CARP_DES = "txt_carpDes";

	private const string POS_CARP_DES = "pos_carpDes";

	private const string LIST_ATTR = "list_attr";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LGridViewBinderModuleWrap<CellRogueCarpIllustrated> m_listCarp;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtTag;

	private LTextMeshProUGUIBinderWrap<string> m_txtCarpDes;

	private RectTransformBinderWrapVector2 m_posCarpDes;

	private LListBinderModuleWrap<CellRogueAttr> m_listAttr;

	private List<TDRogueCarp> m_dataListCarps = new List<TDRogueCarp>();

	private ERogueCarpIllustratedMode m_showMode;

	private TDRogueCarp m_curSelectedCarp;

	private int m_carpType;

	private RogueIllustratedData m_data => AzurWorld.rogueMgr.rogueGlobalData.rogueIllustratedData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_listCarp = new LGridViewBinderModuleWrap<CellRogueCarpIllustrated>("list_carp", bind, this);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txt_tag", bind);
		m_txtCarpDes = new LTextMeshProUGUIBinderWrap<string>("txt_carpDes", bind);
		m_posCarpDes = new RectTransformBinderWrapVector2("pos_carpDes", bind);
		m_listAttr = new LListBinderModuleWrap<CellRogueAttr>("list_attr", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCarp.Dispose();
		m_listAttr.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshOptions();
		RefreshUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Created()
	{
		InitFields();
		InitUIEvents();
	}

	private void InitFields()
	{
	}

	private void InitUIEvents()
	{
		m_listCarp.SetOnAddAction(OnUseCarpCell);
		m_listAttr.SetOnAddAction(OnUseAttrCell);
		m_btnClose.Add = ClosePage;
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	public void OnUseCarpCell(GameObject go, int index, bool isAnim, CellRogueCarpIllustrated cell)
	{
		if (m_dataListCarps != null && m_dataListCarps.Count != 0)
		{
			TDRogueCarp cfg = m_dataListCarps.get_Item(index);
			CellRogueCarpIllustratedOptions cellRogueCarpIllustratedOptions = new CellRogueCarpIllustratedOptions();
			cellRogueCarpIllustratedOptions.cfg = cfg;
			cellRogueCarpIllustratedOptions.m_action = OnClickCarpCell;
			cellRogueCarpIllustratedOptions.isShowName = true;
			cell.RefreshByData(cellRogueCarpIllustratedOptions);
			if (m_curSelectedCarp != default(TDRogueCarp))
			{
				cell.RefreshSelected(m_curSelectedCarp.id);
			}
		}
	}

	private void OnUseAttrCell(GameObject go, int index, bool isAnim, CellRogueAttr cell)
	{
		if (m_curSelectedCarp == null)
		{
			return;
		}
		RogueItemBattleAttribute rogueCarpAttr = RogueAttrUtil.GetRogueCarpAttr(m_curSelectedCarp.id);
		if (rogueCarpAttr != null)
		{
			CellRogueAttrOptions cellRogueAttrOptions = new CellRogueAttrOptions();
			cellRogueAttrOptions.attrId = rogueCarpAttr.Id;
			if (rogueCarpAttr.isRatio == 0)
			{
				cellRogueAttrOptions.buffValue = rogueCarpAttr.Value.ToString();
			}
			else
			{
				cellRogueAttrOptions.buffValue = (float)rogueCarpAttr.Value / 100f + "%";
			}
			cell.RefreshByData(cellRogueAttrOptions);
		}
	}

	private void OnClickCarpCell(TDRogueCarp carp, Vector3 clickPos)
	{
		if (!(m_curSelectedCarp != null) || m_curSelectedCarp.id != carp.id)
		{
			m_curSelectedCarp = carp;
			RefreshCarpDetailShow();
			RefreshCarpSlected();
		}
	}

	private void RefreshOptions()
	{
		if (options != null)
		{
			PageRogueCarpIllustratedOptions pageRogueCarpIllustratedOptions = options as PageRogueCarpIllustratedOptions;
			m_showMode = pageRogueCarpIllustratedOptions.showMode;
			m_carpType = pageRogueCarpIllustratedOptions.carpType;
			if (m_showMode == ERogueCarpIllustratedMode.All)
			{
				m_dataListCarps = m_data.CarpList;
			}
			else
			{
				m_dataListCarps = m_data.GetCarpListByType(m_carpType);
			}
			m_curSelectedCarp = m_dataListCarps.get_Item(0);
		}
	}

	private void RefreshUI()
	{
		RefreshCarpList();
		RefreshCarpDetailShow();
	}

	public void RefreshAttrListShow()
	{
		if (!(m_curSelectedCarp == null) && RogueAttrUtil.GetRogueCarpAttr(m_curSelectedCarp.id) != null)
		{
			m_listAttr.Count = 1;
		}
	}

	private void RefreshCarpList()
	{
		if (m_dataListCarps != null && m_dataListCarps.Count != 0)
		{
			m_listCarp.Count = m_dataListCarps.Count;
		}
	}

	private void RefreshCarpSlected()
	{
		if (m_curSelectedCarp == null)
		{
			return;
		}
		foreach (CellRogueCarpIllustrated value in m_listCarp.ModuleTable.GetCells().Values)
		{
			value.RefreshSelected(m_curSelectedCarp.id);
		}
	}

	private void RefreshCarpDetailShow()
	{
		if (!(m_curSelectedCarp == null))
		{
			m_txtName.Value = m_curSelectedCarp.name.value;
			if (m_curSelectedCarp.type == 0)
			{
				m_txtTag.Value = TDWordsTable.GetData("ui_rogue_carp_tag_common").words.value;
			}
			else
			{
				m_txtTag.Value = TDWordsTable.GetData("ui_rogue_carp_tag_exclusive").words.value;
			}
			m_imgIcon.Value = m_curSelectedCarp.bigicon[0];
			m_txtCarpDes.Value = m_curSelectedCarp.simpleDesc.value;
			m_posCarpDes.Value = Vector2.zero;
			RefreshAttrListShow();
		}
	}
}
