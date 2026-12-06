using System.Collections.Generic;
using System.Text;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Decorators;

[TaskCategory("BattleOnly/Decorators")]
internal class ConditionLog : Decorator
{
	[Tooltip("when does it output to the log")]
	public TaskStatus LogStatus = TaskStatus.Failure;

	[Tooltip("Text to output to the log")]
	public SharedString Text;

	[Tooltip("Is this an error")]
	public bool IsError;

	public List<SharedListOfSkill> PrintSkills;

	public List<SharedListOfGrid> PrintGrids;

	public List<SharedListOfPropertyRole> PrintRoles;

	public List<SharedVariable> PrintVariables;

	private StringBuilder StrBuilder = new StringBuilder(1024);

	private TaskStatus ChildExecuteStatus;

	public override bool CanExecute()
	{
		if (ChildExecuteStatus != TaskStatus.Inactive)
		{
			return ChildExecuteStatus == TaskStatus.Running;
		}
		return true;
	}

	public override void OnEnd()
	{
		ChildExecuteStatus = TaskStatus.Inactive;
	}

	public override void OnChildExecuted(TaskStatus childStatus)
	{
		ChildExecuteStatus = childStatus;
		if (LogStatus != childStatus)
		{
			return;
		}
		SharedBattleContext sharedBattleContext = Owner?.GetVariable<SharedBattleContext>("c_SharedBattleContext");
		bool? flag = ((sharedBattleContext == null || sharedBattleContext.IsNone) ? new bool?(false) : sharedBattleContext.Value?.EEJDOMEICDN?.OIFJCLCEMOH);
		if (flag.HasValue && flag.Value)
		{
			if (StrBuilder == null)
			{
				StrBuilder = new StringBuilder(1024);
			}
			if (IsError)
			{
				NKPCJIMOOLG.HCACLDKOOCC(ConcatOutputString());
			}
			else
			{
				NKPCJIMOOLG.GNFCOGGNDKE(ConcatOutputString());
			}
		}
	}

	private string ConcatOutputString()
	{
		StrBuilder.Clear();
		if (!Text.IsNone)
		{
			KPMGCBPIFBH kPMGCBPIFBH = Owner?.GetVariable<SharedBattleRole>("c_SharedBattleRole")?.Value;
			StrBuilder.AppendLine(GetFirstTaskName() + " RoleId:" + (kPMGCBPIFBH?.LHDLJFHBFHA.ToString() ?? "None") + " StcId:" + kPMGCBPIFBH?.MCGAGLHLLPG.ToString() + " message:" + Text.Value);
		}
		PrintSharedList<SharedListOfPropertyRole, Unique>(PrintRoles);
		PrintSharedList<SharedListOfGrid, uint>(PrintGrids);
		PrintSharedList<SharedListOfSkill, uint>(PrintSkills);
		foreach (SharedVariable printVariable in PrintVariables)
		{
			StrBuilder.AppendLine($"Name:{printVariable.Name}  Value:{printVariable.GetValue()}");
		}
		string result = StrBuilder.ToString();
		StrBuilder.Clear();
		return result;
	}

	private void PrintSharedList<T1, T2>(List<T1> sharedList) where T1 : SharedVariable<List<T2>>
	{
		foreach (T1 shared in sharedList)
		{
			List<T2> value = shared.Value;
			StrBuilder.AppendLine("Name:" + shared.Name + " Count:" + (value?.Count ?? 0));
			if (value != null)
			{
				for (int i = 0; i < value.Count; i++)
				{
					StrBuilder.AppendLine($"{i}:{value.get_Item(i).ToString()}");
				}
			}
		}
	}

	private string GetFirstTaskName()
	{
		BehaviorTree.Task task;
		for (task = this; task is Decorator decorator; task = ((decorator.Children.Count > 0) ? decorator.Children.get_Item(0) : null))
		{
		}
		if (task == null)
		{
			return "Not found child task, " + FriendlyName;
		}
		return task.FriendlyName;
	}
}
