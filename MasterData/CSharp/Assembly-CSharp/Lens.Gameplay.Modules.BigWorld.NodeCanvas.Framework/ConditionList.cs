using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

[DoNotList]
public class ConditionList : ConditionTask
{
	public enum ConditionsCheckMode
	{
		AllTrueRequired,
		AnyTrueSuffice
	}

	public ConditionsCheckMode checkMode;

	public List<ConditionTask> conditions = new List<ConditionTask>();

	private bool allTrueRequired => checkMode == ConditionsCheckMode.AllTrueRequired;

	protected override string info
	{
		get
		{
			if (conditions.Count == 0)
			{
				return "No Conditions";
			}
			string text = ((conditions.Count > 1) ? ("<b>(" + (allTrueRequired ? "ALL True" : "ANY True") + ")</b>\n") : string.Empty);
			for (int i = 0; i < conditions.Count; i++)
			{
				if (conditions.get_Item(i) != null && conditions.get_Item(i).isUserEnabled)
				{
					string text2 = "▪";
					text = text + text2 + conditions.get_Item(i).summaryInfo + ((i == conditions.Count - 1) ? "" : "\n");
				}
			}
			return text;
		}
	}

	public override Task Duplicate(ITaskSystem newOwnerSystem)
	{
		ConditionList conditionList = (ConditionList)base.Duplicate(newOwnerSystem);
		conditionList.conditions.Clear();
		foreach (ConditionTask condition in conditions)
		{
			conditionList.AddCondition((ConditionTask)condition.Duplicate(newOwnerSystem));
		}
		return conditionList;
	}

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
		for (int i = 0; i < conditions.Count; i++)
		{
			conditions.get_Item(i).Disable();
		}
	}

	protected override bool OnCheck()
	{
		int num = 0;
		for (int i = 0; i < conditions.Count; i++)
		{
			if (!conditions.get_Item(i).isUserEnabled)
			{
				num++;
				continue;
			}
			conditions.get_Item(i).Enable(agent, blackboard);
			if (conditions.get_Item(i).Check(agent, blackboard))
			{
				if (!allTrueRequired)
				{
					return true;
				}
				num++;
			}
			else if (allTrueRequired)
			{
				return false;
			}
		}
		return num == conditions.Count;
	}

	public override void OnDrawGizmosSelected()
	{
		for (int i = 0; i < conditions.Count; i++)
		{
			if (conditions.get_Item(i).isUserEnabled)
			{
				conditions.get_Item(i).OnDrawGizmosSelected();
			}
		}
	}

	public void AddCondition(ConditionTask condition)
	{
		if (condition is ConditionList)
		{
			foreach (ConditionTask condition2 in (condition as ConditionList).conditions)
			{
				AddCondition(condition2);
			}
			return;
		}
		conditions.Add(condition);
		condition.SetOwnerSystem(ownerSystem);
	}

	internal override string GetWarningOrError()
	{
		for (int i = 0; i < conditions.Count; i++)
		{
			string warningOrError = conditions.get_Item(i).GetWarningOrError();
			if (warningOrError != null)
			{
				return warningOrError;
			}
		}
		return null;
	}
}
