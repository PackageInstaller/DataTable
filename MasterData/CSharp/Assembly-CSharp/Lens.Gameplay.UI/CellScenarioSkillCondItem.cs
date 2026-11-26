using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Scenario;

namespace Lens.Gameplay.UI;

public class CellScenarioSkillCondItem : UIModule
{
	protected const string TXT_COND = "txt_condText";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCond;

	protected const string STATUS = "status";

	protected LStatusCtrl m_statusCtrl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("status");
		m_txtCond = new LTextMeshProUGUIBinderWrap<string>("txt_condText", bind);
	}

	public override void Created()
	{
		m_statusCtrl.Bind(bind);
		m_statusCtrl.ChangeStatus(0);
		m_txtCond.Value = "";
	}

	public void SetAttrCondition(SkillMapCondition cond, int activityId, int saveId)
	{
		if (activityId <= 0)
		{
			activityId = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		}
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(cond.attribute);
		TDGameEventsCulAttrRate tDGameEventsCulAttrRate = default;
		bool flag = false;
		foreach (KeyValuePair<int, TDGameEventsCulAttrRate> item in TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance())
		{
			if (item.Value.eventid == activityId && item.Value.rating == cond.rank)
			{
				tDGameEventsCulAttrRate = item.Value;
				flag = true;
				break;
			}
		}
		if (!((data.systemId == activityId) & flag))
		{
			return;
		}
		bool flag2 = false;
		if (activityId != 0 && saveId != 0)
		{
			if (AzurWorld.scenarioManager.EndlessTrial.Data.TryGetEndlessSaveData(activityId, saveId, out var data2))
			{
				flag2 = AzurWorld.scenarioManager.DataHelper.GetAttrRank(activityId, data2.AttributeDic.get_Item(cond.attribute).Value) >= cond.rank;
			}
		}
		else
		{
			int attrVal = AzurWorld.scenarioManager.RuntimeData.attributeValue.get_Item(cond.attribute);
			flag2 = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(attrVal).rating >= cond.rank;
		}
		string text = TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1095", data.name, tDGameEventsCulAttrRate.ratingText);
		m_txtCond.Value = (string.IsNullOrEmpty(text) ? ZString.Format("{0} {1}", data.name, tDGameEventsCulAttrRate.ratingText) : text);
		m_statusCtrl.ChangeStatus(flag2 ? 1 : 0);
	}

	public void SetUnlockCondition(string condDesc, bool unlock)
	{
		m_txtCond.Value = condDesc;
		m_statusCtrl.ChangeStatus(unlock ? 1 : 0);
	}
}
