using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageClothesPresetSave")]
public class PageClothesPresetSave : Page
{
	private const string MODULE_COMMON_TIP_BASE = "ModuleCommonTipBase";

	private const string CELL_COLOR_CURRENT = "cellColorCurrent";

	private const string CELL_COLOR_PRESET_1 = "cellColorPreset1";

	private const string CELL_COLOR_PRESET_2 = "cellColorPreset2";

	private const string CELL_COLOR_PRESET_3 = "cellColorPreset3";

	private RectTransform m_rectModuleCommonTipBase;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private RectTransform m_cellColorCurrentTrans;

	private RectTransform m_cellColorPreset1Trans;

	private RectTransform m_cellColorPreset2Trans;

	private RectTransform m_cellColorPreset3Trans;

	private TableComponent<CellColorItem> m_colorTableComp;

	private CellColorItem m_cellColorCurrent;

	private CellColorItem m_cellColorPreset1;

	private CellColorItem m_cellColorPreset2;

	private CellColorItem m_cellColorPreset3;

	private int m_selectedPresetId = 1;

	private int m_clothId = -1;

	private Action<int> m_onConfirm;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleCommonTipBase = bind.GetComponent<RectTransform>("ModuleCommonTipBase");
		m_cellColorCurrentTrans = bind.GetComponent<RectTransform>("cellColorCurrent");
		m_cellColorPreset1Trans = bind.GetComponent<RectTransform>("cellColorPreset1");
		m_cellColorPreset2Trans = bind.GetComponent<RectTransform>("cellColorPreset2");
		m_cellColorPreset3Trans = bind.GetComponent<RectTransform>("cellColorPreset3");
	}

	public override void Created()
	{
		m_colorTableComp = AddComponent<TableComponent<CellColorItem>>();
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_rectModuleCommonTipBase.gameObject);
		m_cellColorCurrent = m_colorTableComp.Spawn(m_cellColorCurrentTrans.gameObject, 0);
		m_cellColorPreset1 = m_colorTableComp.Spawn(m_cellColorPreset1Trans.gameObject, 1);
		m_cellColorPreset2 = m_colorTableComp.Spawn(m_cellColorPreset2Trans.gameObject, 2);
		m_cellColorPreset3 = m_colorTableComp.Spawn(m_cellColorPreset3Trans.gameObject, 3);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageClothesPresetSaveParams pageClothesPresetSaveParams)
		{
			m_onConfirm = pageClothesPresetSaveParams.onConfirm;
			m_clothId = pageClothesPresetSaveParams.clothId;
			int firstEmptyPresetId = GetFirstEmptyPresetId();
			m_selectedPresetId = ((firstEmptyPresetId == -1) ? 1 : firstEmptyPresetId);
			InitCommonTipModule(m_selectedPresetId >= GetFirstEmptyPresetId());
			RefreshCurrentColor(pageClothesPresetSaveParams.editingChannelColors);
			RefreshPresetCells(pageClothesPresetSaveParams.presetDict);
			SetPresetCellSelected(m_selectedPresetId);
		}
	}

	private void InitCommonTipModule(bool isEmpty)
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetData("ui_wardrobe_clothes_preset_title").words.value;
		moduleCommonTipBaseParams.txtConfirm = (isEmpty ? null : TDWordsTable.GetData("ui_wardrobe_clothes_preset_switch_text").words.value);
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = false;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClose, OnConfirm, OnClose, OnClose);
	}

	private void RefreshCurrentColor(List<string> editingChannelColors)
	{
		if (editingChannelColors != null && editingChannelColors.Count > 0)
		{
			m_cellColorCurrent.SetDataByColors(editingChannelColors, 1);
			m_cellColorCurrent.SetSelected(isSelected: false);
		}
	}

	private void RefreshPresetCells(Dictionary<int, PresetClothColorData> presetDict)
	{
		CellColorItem[] array = new CellColorItem[3] { m_cellColorPreset1, m_cellColorPreset2, m_cellColorPreset3 };
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			if (presetDict != null && presetDict.TryGetValue(num, out var value))
			{
				List<string> presetColorStrs = ModStore.GetPresetColorStrs(m_clothId, value);
				array[i].SetDataByColors(presetColorStrs, num, isCustomPreset: true);
			}
			else
			{
				array[i].SetEmpty(num);
			}
		}
	}

	public void OnClickPresetCell(int presetId)
	{
		if (presetId > 0)
		{
			m_selectedPresetId = presetId;
			SetPresetCellSelected(presetId);
			InitCommonTipModule(presetId >= GetFirstEmptyPresetId());
		}
	}

	private void SetPresetCellSelected(int presetId)
	{
		if (presetId != -1)
		{
			m_cellColorPreset1.SetSelected(presetId == 1);
			m_cellColorPreset2.SetSelected(presetId == 2);
			m_cellColorPreset3.SetSelected(presetId == 3);
		}
	}

	private void OnConfirm()
	{
		m_onConfirm?.Invoke(m_selectedPresetId);
		UIManager.Close("pageClothesPresetSave");
	}

	private new void OnClose()
	{
		UIManager.Close("pageClothesPresetSave");
	}

	private int GetFirstEmptyPresetId()
	{
		int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		IReadOnlyDictionary<int, PresetClothColorData> presetClothesInfosBySex = StoreManager.GetStore<ModStore>().GetPresetClothesInfosBySex(sex, m_clothId);
		for (int i = 1; i <= 3; i++)
		{
			if (!presetClothesInfosBySex.ContainsKey(i))
			{
				return i;
			}
		}
		return -1;
	}
}
