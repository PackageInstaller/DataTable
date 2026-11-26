using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelCheckTip : UIModule
{
	protected const string LIST_CHECK = "list_check";

	protected const string CELL_TOTAL = "cell_total";

	protected const string TXT_NEED_VALUE = "txt_need_value";

	protected const string TXT_DESC_VALUE = "txt_desc_value";

	protected const string TXT_NEED_DESC = "txt_need_desc";

	protected LListBinderModuleWrap<CellTravelCheck> m_listCheck;

	protected UIBindingBinderWrap<CellTravelCheck> m_cellTotal;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNeedValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNeedDesc;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private List<(int, int)> statusValue = new List<(int, int)>();

	private (int, int) attrValue;

	private bool isShowing;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_listCheck = new LListBinderModuleWrap<CellTravelCheck>("list_check", bind, this);
		m_cellTotal = new UIBindingBinderWrap<CellTravelCheck>("cell_total", bind, this);
		m_txtNeedValue = new LTextMeshProUGUIBinderWrap<string>("txt_need_value", bind);
		m_txtDescValue = new LTextMeshProUGUIBinderWrap<string>("txt_desc_value", bind);
		m_txtNeedDesc = new LTextMeshProUGUIBinderWrap<string>("txt_need_desc", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCheck.Dispose();
		m_cellTotal.Dispose();
	}

	public override void Created()
	{
		m_cellTotal.Value.SetName(TDWordsTable.Get("ui_cul_event_dice_1"));
		m_txtNeedDesc.Value = TDWordsTable.Get("ui_cul_event_dice_3");
		m_listCheck.SetOnAddAction(OnAddCheckItem);
	}

	public void FadeIn()
	{
		if (isShowing)
		{
			StopAnimation("anim_scenario_travel_checkTip_change");
			PlayAnimation("anim_scenario_travel_checkTip_change");
		}
		else
		{
			PlayAnimation("anim_scenario_travel_checkTip_in");
		}
		isShowing = true;
	}

	public void FadeOut()
	{
		if (isShowing)
		{
			PlayAnimation("anim_scenario_travel_checkTip_out");
		}
		isShowing = false;
	}

	private void OnAddCheckItem(GameObject go, int index, bool _, CellTravelCheck cell)
	{
		if (index == 0)
		{
			TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(attrValue.Item1);
			if (data != null)
			{
				cell.SetName(TDWordsTable.Get("ui_cul_event_dice_2", data.name.value));
			}
			cell.SetValue(attrValue.Item2.ToString());
			return;
		}
		(int, int) tuple = statusValue.get_Item(Mathf.Clamp(index - 1, 0, statusValue.Count - 1));
		TDGameEventsCulStatus data2 = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(tuple.Item1);
		if (data2 != null)
		{
			cell.SetName(data2.statusName.value);
		}
		cell.SetValue(tuple.Item2.ToString());
	}

	public void SetOption(int optionID)
	{
		TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData(optionID);
		if (data == null)
		{
			MJLog.LogError("游历事件-选项ID错误：{0}", optionID);
		}
		else
		{
			if (data.checkDifficulty == 0)
			{
				return;
			}
			int num = 0;
			AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(data.checkType, out var value);
			TDGameEventsCulAttrRate attrRankData = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(value);
			attrValue = (data.checkType, attrRankData.aCBonus - attrRankData.aCJian);
			num += attrRankData.aCBonus - attrRankData.aCJian;
			statusValue.Clear();
			foreach (int statusBuff in AzurWorld.scenarioManager.RuntimeData.statusBuffList)
			{
				TDGameEventsCulStatus data2 = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusBuff);
				if (!(data2 != null))
				{
					continue;
				}
				AzurWorld.scenarioManager.RuntimeData.TryGetGrowUpStatus(statusBuff, out var growUpStatus);
				int count = growUpStatus?.curCount ?? 0;
				int num2 = 0;
				foreach (int item in data2.effect)
				{
					num2 += AzurWorld.scenarioManager.EffectExcuter.GetDiceValue(item, count);
				}
				if (num2 > 0)
				{
					statusValue.Add((statusBuff, num2));
					num += num2;
				}
			}
			m_cellTotal.Value.SetValue(data.checkDifficulty.ToString());
			if (num > 0)
			{
				m_txtDescValue.Value = $"{data.checkDifficulty}-{num.ToString()}＝";
			}
			else
			{
				m_txtDescValue.Value = $"{data.checkDifficulty}+{(-num).ToString()}＝";
			}
			m_txtNeedValue.Value = (data.checkDifficulty - num).ToString();
			m_listCheck.Count = statusValue.Count + 1;
		}
	}
}
