using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterPropertyTarget : FilterAction
{
	public SharedRoleProperty Prop1;

	public SharedRoleProperty Prop2;

	public SharedInt CompareWith;

	[Tooltip("Input And Output")]
	public SharedListOfPropertyRole TargetList;

	[Tooltip("True: > False: <")]
	public bool IsGreater = true;

	public bool IsEqual;

	public override TaskStatus OnUpdate()
	{
		if (Prop1.IsNone || CompareWith.IsNone || TargetList.IsNone)
		{
			return TaskStatus.Failure;
		}
		bool flag = false;
		if (TargetList.Value.Count > 0)
		{
			List<Unique> list = global::CBJBMMNFNCJ<List<Unique>>.BPNNBLKPKGL();
			list.AddRange(TargetList.Value);
			for (int num = TargetList.Value.Count - 1; num >= 0; num--)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(TargetList.Value.get_Item(num));
				if (!OnCompareProperty(battleObject))
				{
					TargetList.Value.RemoveAt(num);
				}
			}
			if (TargetList.Value.Count <= 0)
			{
				TargetList.Value.AddRange(list);
				flag = true;
			}
			list.Clear();
			global::CBJBMMNFNCJ<List<Unique>>.ReleaseGlobal(list);
		}
		else
		{
			foreach (KPMGCBPIFBH item in m_AIDecideStaticCache.GONMLBFEMIM)
			{
				if (OnCompareProperty(item))
				{
					TargetList.Value.Add(item.LHDLJFHBFHA);
				}
			}
		}
		if (!flag && TargetList.Value.Count > 0)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}

	private bool OnCompareProperty(KPMGCBPIFBH target)
	{
		if (target == null)
		{
			return false;
		}
		int rolePropertyValue = GetRolePropertyValue(target, Prop1.Value, Prop2.Value);
		if (!(IsGreater ? (rolePropertyValue > CompareWith.Value) : (rolePropertyValue < CompareWith.Value)))
		{
			if (IsEqual)
			{
				return rolePropertyValue == CompareWith.Value;
			}
			return false;
		}
		return true;
	}
}
