using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleColorSelectItem : UIModule
{
	private int m_type;

	private int m_regionIndex;

	private int m_idx;

	private int m_colorId = -1;

	private int m_presetId = -1;

	private Action<int, int> m_onSelect;

	public int idx
	{
		get
		{
			return m_idx;
		}
		set
		{
			m_idx = value;
		}
	}

	public override void Created()
	{
		bind.GetComponent<LButton>("BtnSelect").onClick.AddListener(OnBtnClick);
	}

	public void InitColorSelectItem(ColorSelectDataConfig data)
	{
		m_type = data.type;
		m_idx = data.index;
		if (data.getIsRegionColor())
		{
			PartColorDataConfig partColorDataConfig = data as PartColorDataConfig;
			m_regionIndex = partColorDataConfig.regionIdx;
			m_colorId = partColorDataConfig.colorId;
			ColorUtility.TryParseHtmlString(partColorDataConfig.colorStr, out var color);
			bind.GetComponent<LImage>("Color").color = color;
		}
		else if (data.getIsPresetColor())
		{
			PresetColorDataConfig presetColorDataConfig = data as PresetColorDataConfig;
			m_presetId = presetColorDataConfig.presetId;
			TDColorFormula data2 = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(m_presetId);
			if (data2 != null)
			{
				bind.GetComponent<LImage>("Color").LoadSprite(data2.icon[0]);
			}
		}
		SetSelect(isSelected: false);
		m_onSelect = data.clickCb;
	}

	public void SetSelect(bool isSelected)
	{
		RectTransform component = bind.GetComponent<RectTransform>("SelectTrans");
		if (component != null && (bool)component)
		{
			component.gameObject.ActiveTrans(isSelected);
		}
	}

	private void OnBtnClick()
	{
		if (m_colorId == -1 && m_presetId != -1)
		{
			m_onSelect?.Invoke(m_idx, m_presetId);
		}
		else if (m_colorId != -1 && m_presetId == -1)
		{
			m_onSelect?.Invoke(m_idx, m_colorId);
		}
	}
}
