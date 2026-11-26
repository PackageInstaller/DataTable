using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Scenario;

public class CellSkillAttributeNeed : UIModule
{
	protected const string TXT_ATTRUBTE = "txt_attrubte";

	protected const string IMG_NAMEICON = "img_nameicon";

	protected const string IMG_RANK = "img_rank";

	protected const string ACTIVE_BG_NML = "active_bgNml";

	protected const string ACTIVE_BG_LOCK = "active_bgLock";

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrubte;

	protected LImageBinderWrap<string> m_imgNameIcon;

	protected LImageBinderWrap<string> m_imgRank;

	protected GameObjectBinderWrapBool m_activeBgNml;

	protected GameObjectBinderWrapBool m_activeBgLock;

	protected const string UNLOCK_CTRL = "unlockCtrl";

	protected LStatusCtrl m_unlockCtrl;

	private string PathImgRank
	{
		get
		{
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60001)
			{
				return "ScenarioIcon/tex_cul104001_common_word_1{0}.png";
			}
			return "ScenarioIcon/tex_cul101010_common_word_1{0}.png";
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_unlockCtrl = bind.GetComponent<LStatusCtrl>("unlockCtrl");
		m_txtAttrubte = new LTextMeshProUGUIBinderWrap<string>("txt_attrubte", bind);
		m_imgNameIcon = new LImageBinderWrap<string>("img_nameicon", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
		m_activeBgNml = new GameObjectBinderWrapBool("active_bgNml", bind);
		m_activeBgLock = new GameObjectBinderWrapBool("active_bgLock", bind);
	}

	public override void Created()
	{
		m_unlockCtrl.Bind(bind);
	}

	public void SetCondition(SkillMapCondition condition, int activityId, int saveId)
	{
		if (activityId <= 0)
		{
			activityId = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		}
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(condition.attribute);
		TDGameEventsCulAttrRate tDGameEventsCulAttrRate = default;
		bool flag = false;
		foreach (KeyValuePair<int, TDGameEventsCulAttrRate> item in TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance())
		{
			if (item.Value.eventid == activityId && item.Value.rating == condition.rank)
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
		if (activityId != 0 && saveId > 0)
		{
			if (AzurWorld.scenarioManager.EndlessTrial.Data.TryGetEndlessSaveData(activityId, saveId, out var data2))
			{
				flag2 = AzurWorld.scenarioManager.DataHelper.GetAttrRank(activityId, data2.AttributeDic.get_Item(condition.attribute).Value) >= condition.rank;
			}
		}
		else
		{
			int attrVal = AzurWorld.scenarioManager.RuntimeData.attributeValue.get_Item(condition.attribute);
			flag2 = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(attrVal).rating >= condition.rank;
		}
		m_txtAttrubte.Value = data.name.value;
		m_imgNameIcon.Value = ((data.icon.Length > 1) ? data.icon[1] : string.Empty);
		string text = tDGameEventsCulAttrRate.ratingText.value;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60001)
		{
			text = text.ToLowerInvariant();
		}
		m_imgRank.Value = string.Format(PathImgRank, text);
		m_unlockCtrl.ChangeStatus((!flag2) ? 1 : 0);
	}
}
