using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleScenarioSkillPanelBase : UIModule
{
	protected const string TXT_SKILL_NAME = "txt_skill_name";

	protected const string TXT_SKILL_DESC = "txt_skill_desc";

	protected const string CELL_SKILL_NODE = "cell_skillNode";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkillDesc;

	protected const string LOCK_CTRL = "lockCtrl";

	protected LStatusCtrl m_lockCtrl;

	protected List<SkillMapCondition> conditions;

	protected int _activityId;

	protected int _saveId;

	protected virtual CellScenarioSkillNodeBase CellSkill { get; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_lockCtrl = bind.GetComponent<LStatusCtrl>("lockCtrl");
		m_txtSkillName = new LTextMeshProUGUIBinderWrap<string>("txt_skill_name", bind);
		m_txtSkillDesc = new LTextMeshProUGUIBinderWrap<string>("txt_skill_desc", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		conditions = new List<SkillMapCondition>();
		m_lockCtrl.Bind(bind);
	}

	public virtual void SetSkill(CellScenarioSkillNodeBase cellSkill, int activityId, int saveId)
	{
		int skillID = cellSkill.SkillID;
		_activityId = activityId;
		_saveId = saveId;
		TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(skillID);
		if (data != null)
		{
			bool flag = activityId != 0 && saveId > 0;
			ScenarioCondition conditionChecker = AzurWorld.scenarioManager.ConditionChecker;
			bool flag2 = (flag ? conditionChecker.CheckWithSaveData(activityId, saveId, data.condition) : conditionChecker.Check(data.condition));
			bool flag3 = conditionChecker.CheckSkillUnlockCondition(skillID, activityId, saveId);
			m_txtSkillName.Value = data.skillName.value;
			m_txtSkillDesc.Value = data.skillDesc.value;
			if (!flag3)
			{
				m_lockCtrl.ChangeStatus(2);
			}
			else
			{
				m_lockCtrl.ChangeStatus(flag2 ? 1 : 0);
			}
			conditions.Clear();
			ParseAndAddCondition(data.condition);
			if (data.unlockcondition != "" && data.unlockcondition != data.condition)
			{
				ParseAndAddUnlockCondition(data.unlockcondition, data.unlockconditiondesc.ToString(), flag, saveId);
			}
		}
		CellSkill?.CopyFrom(cellSkill);
	}

	protected void ParseAndAddCondition(string cond)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		if (cond.Contains("|"))
		{
			string[] array = cond.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				list.Clear();
				AzurWorld.scenarioManager.ConditionChecker.ParseCondition(array[i], list);
				if (list.Count == 4 && list.get_Item(0) == 80009)
				{
					conditions.Add(new SkillMapCondition
					{
						attribute = list.get_Item(2),
						rank = list.get_Item(3)
					});
				}
			}
		}
		else
		{
			list.Clear();
			AzurWorld.scenarioManager.ConditionChecker.ParseCondition(cond, list);
			if (list.Count == 4 && list.get_Item(0) == 80009)
			{
				conditions.Add(new SkillMapCondition
				{
					condType = SkillMapCondition.SkillMapCondType.Attr,
					attribute = list.get_Item(2),
					rank = list.get_Item(3)
				});
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	protected void ParseAndAddUnlockCondition(string cond, string unlockDesc, bool useSave, int saveId)
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		bool isUnlock = false;
		if (cond.Contains("|"))
		{
			string[] array = cond.Split('|');
			foreach (string condition in array)
			{
				list.Clear();
				if (useSave)
				{
					if (AzurWorld.scenarioManager.ConditionChecker.CheckWithSaveData(_activityId, saveId, condition))
					{
						isUnlock = true;
						break;
					}
				}
				else if (AzurWorld.scenarioManager.ConditionChecker.Check(condition))
				{
					isUnlock = true;
					break;
				}
			}
		}
		else if (useSave)
		{
			if (AzurWorld.scenarioManager.ConditionChecker.CheckWithSaveData(_activityId, saveId, cond))
			{
				isUnlock = true;
			}
		}
		else if (AzurWorld.scenarioManager.ConditionChecker.Check(cond))
		{
			isUnlock = true;
		}
		conditions.Add(new SkillMapCondition
		{
			condType = SkillMapCondition.SkillMapCondType.Unlock,
			condDesc = unlockDesc,
			isUnlock = isUnlock
		});
	}
}
