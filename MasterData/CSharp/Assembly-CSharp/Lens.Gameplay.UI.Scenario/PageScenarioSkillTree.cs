using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("pageScenarioSkillTree")]
public class PageScenarioSkillTree : PageScenarioSkillTreeBase
{
	protected const string COLOR_LAB_TXT = "color_labTxt";

	protected const string TXT_LAB = "txt_lab";

	protected const string COLOR_LINE_L = "color_line_l";

	protected const string COLOR_LINE_R = "color_line_r";

	protected const string ATTRIBUTE_1 = "attribute_1";

	protected const string ATTRIBUTE_2 = "attribute_2";

	protected const string ATTRIBUTE_3 = "attribute_3";

	protected const string ATTRIBUTE_4 = "attribute_4";

	protected const string TXT_RANK_VALUE_1 = "txt_rank_value_1";

	protected const string TXT_RANK_VALUE_2 = "txt_rank_value_2";

	protected const string TXT_RANK_VALUE_3 = "txt_rank_value_3";

	protected const string TXT_RANK_VALUE_4 = "txt_rank_value_4";

	protected const string TXT_RANK_VALUE_5 = "txt_rank_value_5";

	protected const string TXT_RANK_VALUE_6 = "txt_rank_value_6";

	protected LTextMeshProUGUIBinderWrapColor m_colorLabTxt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLab;

	protected LImageBinderWrapColor m_colorLineL;

	protected LImageBinderWrapColor m_colorLineR;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute1;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute2;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute3;

	protected UIBindingBinderWrap<CellSkillAttributeHead> m_attribute4;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue3;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue4;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue5;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRankValue6;

	protected const string INFO_PANEL = "infoPanel";

	protected const string TOGGLE_GROUP = "toggleGroup";

	protected const string ANIM_INFO = "anim_info";

	protected RectTransform m_infoPanel;

	protected LToggleGroup m_toggleGroup;

	protected Animation m_animInfo;

	private ModuleScenarioSkillPanel skillInfoPanel;

	private ListComponent<CellScenarioSkillNode> cellSkills;

	protected override Animation InfoAnimation => m_animInfo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_infoPanel = bind.GetComponent<RectTransform>("infoPanel");
		m_toggleGroup = bind.GetComponent<LToggleGroup>("toggleGroup");
		m_animInfo = bind.GetComponent<Animation>("anim_info");
		m_colorLabTxt = new LTextMeshProUGUIBinderWrapColor("color_labTxt", bind);
		m_txtLab = new LTextMeshProUGUIBinderWrap<string>("txt_lab", bind);
		m_colorLineL = new LImageBinderWrapColor("color_line_l", bind);
		m_colorLineR = new LImageBinderWrapColor("color_line_r", bind);
		m_attribute1 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_1", bind, this);
		m_attribute2 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_2", bind, this);
		m_attribute3 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_3", bind, this);
		m_attribute4 = new UIBindingBinderWrap<CellSkillAttributeHead>("attribute_4", bind, this);
		m_txtRankValue1 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_1", bind);
		m_txtRankValue2 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_2", bind);
		m_txtRankValue3 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_3", bind);
		m_txtRankValue4 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_4", bind);
		m_txtRankValue5 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_5", bind);
		m_txtRankValue6 = new LTextMeshProUGUIBinderWrap<string>("txt_rank_value_6", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_attribute1.Dispose();
		m_attribute2.Dispose();
		m_attribute3.Dispose();
		m_attribute4.Dispose();
	}

	public override void Created()
	{
		skillInfoPanel = AddModule<ModuleScenarioSkillPanel, GameObject>(this, m_infoPanel.gameObject);
		cellSkills = AddComponent<ListComponent<CellScenarioSkillNode>>();
		base.Created();
		m_SkillLocationTree = new List<List<int>>
		{
			new List<int> { 101, 201, 301, 401 },
			new List<int> { 102, 202, 302, 402 },
			new List<int> { 103, 203, 303, 403 },
			new List<int> { 501, 502, 503 },
			new List<int> { 104, 204, 304, 404 },
			new List<int> { 504, 505 },
			new List<int> { 105, 205, 305, 405 },
			new List<int> { 106, 206, 306, 406 }
		};
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (cellSkills.Count > 0)
		{
			CellScenarioSkillNode cellAt = cellSkills.GetCellAt(0);
			cellAt.Select = true;
			skillInfoPanel.SetSkill(cellAt, _activityId, _saveId);
		}
	}

	protected override void InitialRowHead()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			if (item.Value.systemId == _activityId)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count >= 4)
		{
			m_attribute1.Value.SetAttribute(list.get_Item(0));
			m_attribute2.Value.SetAttribute(list.get_Item(1));
			m_attribute3.Value.SetAttribute(list.get_Item(2));
			m_attribute4.Value.SetAttribute(list.get_Item(3));
			if (_saveId != 0 && AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(_activityId, out var value) && value.ArchiveDic.TryGetValue(_saveId, out var value2))
			{
				if (value2.AttributeDic.TryGetValue(m_attribute1.Value.AttributeID, out var value3))
				{
					m_attribute1.Value.SetValue(value3.Value);
				}
				if (value2.AttributeDic.TryGetValue(m_attribute2.Value.AttributeID, out var value4))
				{
					m_attribute2.Value.SetValue(value4.Value);
				}
				if (value2.AttributeDic.TryGetValue(m_attribute3.Value.AttributeID, out var value5))
				{
					m_attribute3.Value.SetValue(value5.Value);
				}
				if (value2.AttributeDic.TryGetValue(m_attribute4.Value.AttributeID, out var value6))
				{
					m_attribute4.Value.SetValue(value6.Value);
				}
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	protected override void InitialColHead()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, TDGameEventsCulAttrRate> item in TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance())
		{
			if (item.Value.eventid == _activityId)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count >= 6)
		{
			m_txtRankValue1.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(0)).needAttr.ToString();
			m_txtRankValue2.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(1)).needAttr.ToString();
			m_txtRankValue3.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(2)).needAttr.ToString();
			m_txtRankValue4.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(3)).needAttr.ToString();
			m_txtRankValue5.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(4)).needAttr.ToString();
			m_txtRankValue6.Value = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetData(list.get_Item(5)).needAttr.ToString();
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	protected override void OnSkillSelection(CellScenarioSkillNodeBase cell)
	{
		skillInfoPanel.SetSkill(cell, _activityId, _saveId);
		PlayInfoChangeAnimation();
	}

	protected override CellScenarioSkillNodeBase SpawnSkillNode(string rootName, GameObject go)
	{
		return cellSkills.Spawn(go);
	}
}
