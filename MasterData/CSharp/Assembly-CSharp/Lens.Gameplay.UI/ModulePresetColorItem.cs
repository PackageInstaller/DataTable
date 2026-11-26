using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.CustomPlayer;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePresetColorItem : UIModule
{
	private Action<int, int> m_presetColorClickCb;

	private Action<int, int> m_customClickCb;

	private int m_type;

	private int m_regionNum;

	private int m_customRegionIdx;

	private bool m_bRightEye;

	private int m_curSelectIdx;

	private int m_lastSelectIdx;

	private int m_curPresetId = -1;

	private List<int> m_colorIdList = new List<int>(4);

	private List<string> m_colorSettingList = new List<string>(4);

	private List<int> m_presetIdList = new List<int>();

	private IReadOnlyList<int> m_presetColorIds;

	private TableComponent<ModuleColorSelectItem> m_presetColorListTable;

	private TableComponent<ModuleCustomTitle> m_partTitleListTable;

	public int curPresetId
	{
		get
		{
			return m_curPresetId;
		}
		set
		{
			m_curPresetId = value;
		}
	}

	public override void Created()
	{
		m_presetColorListTable = AddComponent<TableComponent<ModuleColorSelectItem>>();
		bind.GetComponent<LList>("PresetColorList").onAddHandler = OnPresetColorListAddHandler;
		m_partTitleListTable = AddComponent<TableComponent<ModuleCustomTitle>>();
		bind.GetComponent<LList>("TitleList").onAddHandler = OnTitleCompListAddHandler;
	}

	public void InitPresetItem(int sex, int type, int regionCount, int curPresetColorId, List<int> colorIdList)
	{
		m_type = type;
		m_regionNum = regionCount;
		m_curPresetId = curPresetColorId;
		m_colorIdList.Clear();
		m_colorIdList.AddRange(colorIdList);
		m_colorSettingList.Clear();
		if (m_curPresetId != -1)
		{
			m_colorSettingList = TDColorFormulaTable.GetPresetColors(m_curPresetId, type);
		}
		else
		{
			foreach (int colorId in m_colorIdList)
			{
				m_colorSettingList.Add(AvatarManager.ColorIntToString(colorId));
			}
		}
		SetPresetColorList(sex, m_type, curPresetColorId);
		SetPartTitleList(m_regionNum);
	}

	private void SetPresetColorList(int sex, int type, int curPresetColorId)
	{
		List<int> formularListBySexAndType = TDColorFormulaTable.GetFormularListBySexAndType(type, sex);
		List<TDColorFormula> list = new List<TDColorFormula>();
		foreach (int item in formularListBySexAndType)
		{
			list.Add(TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(item));
		}
		m_presetIdList = formularListBySexAndType;
		LList component = bind.GetComponent<LList>("PresetColorList");
		component.totalCount = m_presetIdList.Count;
		component.ReloadData();
		if (m_presetIdList.Contains(curPresetColorId))
		{
			m_curSelectIdx = m_presetIdList.IndexOf(m_curPresetId);
			m_lastSelectIdx = m_curSelectIdx;
			m_presetColorListTable.GetCellByIndex(m_curSelectIdx)?.SetSelect(isSelected: true);
		}
	}

	private void SetPartTitleList(int regionCount)
	{
		LList component = bind.GetComponent<LList>("TitleList");
		component.totalCount = regionCount;
		component.ReloadData();
	}

	private void OnPresetColorListAddHandler(GameObject go, int index, bool isAnim)
	{
		m_presetColorListTable.Spawn(go, index).InitColorSelectItem(new PresetColorDataConfig(m_type, index, m_presetIdList.get_Item(index), OnClickPresetColor));
	}

	public void OnClickPresetColor(int idx, int presetId)
	{
		if (presetId != m_curPresetId)
		{
			m_curPresetId = presetId;
			if (m_curPresetId != -1)
			{
				m_colorSettingList = TDColorFormulaTable.GetPresetColors(m_curPresetId, m_type);
			}
			m_curSelectIdx = idx;
			foreach (ModuleColorSelectItem item in m_presetColorListTable)
			{
				item.SetSelect(item.idx == m_curSelectIdx);
			}
			m_lastSelectIdx = m_curSelectIdx;
		}
		m_presetColorClickCb(m_type, presetId);
		for (int i = 0; i < m_regionNum; i++)
		{
			UpdateTitleCompData(i);
		}
	}

	public void UpdateRegionColor(int region, string colorString)
	{
		if (region < m_colorSettingList.Count && region >= 0)
		{
			m_colorSettingList.set_Item(region, colorString);
			UpdateTitleCompData(region);
		}
	}

	public void UpdateTitleCompData(int region)
	{
		if (region < m_partTitleListTable.Count() && region >= 0)
		{
			m_partTitleListTable.GetCellByIndex(region).UpdateCurColorString(m_colorSettingList.get_Item(region));
		}
	}

	private void OnTitleCompListAddHandler(GameObject go, int index, bool isAnim)
	{
		ModuleCustomTitle title = m_partTitleListTable.Spawn(go, index);
		InitPartTitleItem(title, index, m_type, m_curPresetId);
	}

	private void InitPartTitleItem(ModuleCustomTitle title, int index, int type, int presetId)
	{
		if (index < m_regionNum)
		{
			TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(StoreManager.GetStore<CustomPlayerStore>().GetIdBase((EPlayerModType)m_type) + index + 1);
			if (m_colorSettingList.Count == 0)
			{
				MJLog.LogError("TDColorFormula type,presetId:{0},{1}find no cfg or not completed", type, presetId);
			}
		}
	}

	public void SetCb(Action<int, int> cb)
	{
		m_presetColorClickCb = cb;
	}

	public void SetCustomCb(Action<int, int> cb)
	{
		m_customClickCb = cb;
	}
}
