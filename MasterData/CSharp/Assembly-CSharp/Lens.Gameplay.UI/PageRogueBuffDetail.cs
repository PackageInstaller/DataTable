using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueBuffDetail")]
public class PageRogueBuffDetail : Page, IEscSystem, IUISystem
{
	private const string TXT_TITLE = "txt_title";

	private const string BTN_CLOSE = "btn_close";

	private const string TXT_TIME = "txt_time";

	private const string TXT_BUFF_DES = "txt_buffDes";

	private const string LIST_BUFF_ICON = "list_buffIcon";

	private const string POS_BUFF_ICON = "pos_buffIcon";

	private const string LIST_DRAGON_DES = "list_dragonDes";

	private const string POS_DRAGON_DES = "pos_dragonDes";

	private const string TXT_NAME = "txt_name";

	private const string IMG_DRAGON_PROP_ICON = "img_dragonPropIcon";

	private const string TXT_BUFF_NUM = "txt_buffNum";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuffDes;

	private LListBinderModuleWrap<CellRogueDragonBuffItem> m_listBuffIcon;

	private RectTransformBinderWrapVector2 m_posBuffIcon;

	private LListBinderModuleWrap<CellRogueDragonBuffInfo> m_listDragonDes;

	private RectTransformBinderWrapVector2 m_posDragonDes;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgDragonPropIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuffNum;

	private const string TSF_BUFF_DES = "tsf_buffDes";

	private RectTransform m_tsfBuffDes;

	private TDRogueActivity m_cfg;

	private int m_curSelectedId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tsfBuffDes = bind.GetComponent<RectTransform>("tsf_buffDes");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtBuffDes = new LTextMeshProUGUIBinderWrap<string>("txt_buffDes", bind);
		m_listBuffIcon = new LListBinderModuleWrap<CellRogueDragonBuffItem>("list_buffIcon", bind, this);
		m_posBuffIcon = new RectTransformBinderWrapVector2("pos_buffIcon", bind);
		m_listDragonDes = new LListBinderModuleWrap<CellRogueDragonBuffInfo>("list_dragonDes", bind, this);
		m_posDragonDes = new RectTransformBinderWrapVector2("pos_dragonDes", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgDragonPropIcon = new LImageBinderWrap<string>("img_dragonPropIcon", bind);
		m_txtBuffNum = new LTextMeshProUGUIBinderWrap<string>("txt_buffNum", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBuffIcon.Dispose();
		m_listDragonDes.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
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
		InitUIEvents();
	}

	private void InitFields()
	{
		if (options != null)
		{
			PageRogueBuffDetailOptions pageRogueBuffDetailOptions = options as PageRogueBuffDetailOptions;
			m_cfg = pageRogueBuffDetailOptions.cfg;
		}
	}

	private void InitUIEvents()
	{
		m_btnClose.Add = ClosePage;
		m_listBuffIcon.SetOnAddAction(OnDragonItemCellSpawn);
		m_listDragonDes.SetOnAddAction(OnDragonInfoCellSpawn);
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void RefreshUI()
	{
		InitFields();
		if (!(m_cfg == default(TDRogueActivity)))
		{
			RefreshBuffDes();
			RefreshDragonShow();
		}
	}

	private void RefreshBuffDes()
	{
		string value = TDWordsTable.GetData("ui_rogue_weekly_buff").words.value;
		if (!string.IsNullOrEmpty(value))
		{
			m_txtTitle.Value = value;
		}
		m_txtTime.Value = AzurWorld.rogueMgr.rogueGlobalData.rogueChallengeData.rotateEndTimeStr;
		m_txtBuffDes.Value = string.Join("\n", m_cfg.buffDec);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_tsfBuffDes);
	}

	private void RefreshDragonShow()
	{
		List<int> initialEffectDetails = m_cfg.initialEffectDetails;
		if (initialEffectDetails.Count > 0)
		{
			m_listBuffIcon.Count = initialEffectDetails.Count;
			m_posBuffIcon.Value = Vector2.zero;
			m_curSelectedId = initialEffectDetails.get_Item(0);
			RefreshDragonDesShow();
			RefreshCurSelectedDragonShow();
			RefreshDragonItemSelected();
		}
	}

	private void RefreshDragonDesShow()
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_curSelectedId);
		if (data != default(TDRogueDragon) && data.needCarpNum.Count > 0)
		{
			m_listDragonDes.Count = data.needCarpNum.Count;
			m_posDragonDes.Value = Vector2.zero;
		}
		else
		{
			m_listDragonDes.Count = 0;
		}
	}

	private void RefreshCurSelectedDragonShow()
	{
		if (m_curSelectedId > 0)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_curSelectedId);
			m_txtName.Value = data.name.value;
			TDBattleInfo data2 = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(data.battleInfoId.get_Item(0));
			m_imgDragonPropIcon.Value = data2.iconRogue[0];
			RogueItemBattleAttribute rogueDragonAttr = RogueAttrUtil.GetRogueDragonAttr(data.id, 0);
			float num = rogueDragonAttr.Value;
			if (rogueDragonAttr.isRatio != 0)
			{
				num = (float)rogueDragonAttr.Value / 100f;
			}
			string text = num.ToString();
			int num2 = text.IndexOf('.');
			if (num2 >= 0)
			{
				string text2 = text.Substring(0, num2 + 1);
				string text3 = text.Substring(num2 + 1);
				text = text2 + "<size=24>" + text3 + "</size>";
			}
			if (rogueDragonAttr.isRatio == 0)
			{
				m_txtBuffNum.Value = $"+{text}";
			}
			else
			{
				m_txtBuffNum.Value = $"+{text}%";
			}
		}
	}

	private void OnDragonItemCellSpawn(GameObject go, int index, bool isAnim, CellRogueDragonBuffItem cell)
	{
		if (m_cfg.initialEffectDetails.Count > index)
		{
			CellRogueDragonBuffItemOptions cellRogueDragonBuffItemOptions = new CellRogueDragonBuffItemOptions();
			cellRogueDragonBuffItemOptions.dragonId = m_cfg.initialEffectDetails.get_Item(index);
			cellRogueDragonBuffItemOptions.clickCallback = OnClickDragonItem;
			cell.SetOptions(cellRogueDragonBuffItemOptions);
			cell.RefreshSelected(m_curSelectedId);
			cell.RefreshUI();
		}
	}

	private void OnDragonInfoCellSpawn(GameObject go, int index, bool isAnim, CellRogueDragonBuffInfo cell)
	{
		CellRogueDragonBuffInfoOptions cellRogueDragonBuffInfoOptions = new CellRogueDragonBuffInfoOptions();
		cellRogueDragonBuffInfoOptions.dragonId = m_curSelectedId;
		cellRogueDragonBuffInfoOptions.index = index;
		cell.SetOptions(cellRogueDragonBuffInfoOptions);
		cell.RefreshUI();
	}

	private void RefreshDragonItemSelected()
	{
		foreach (CellRogueDragonBuffItem value in m_listBuffIcon.ModuleTable.GetCells().Values)
		{
			value.RefreshSelected(m_curSelectedId);
		}
	}

	private void OnClickDragonItem(int dragonId)
	{
		if (m_curSelectedId != dragonId)
		{
			m_curSelectedId = dragonId;
			RefreshDragonItemSelected();
			RefreshDragonDesShow();
			RefreshCurSelectedDragonShow();
		}
	}
}
