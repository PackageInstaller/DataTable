using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SelectorFindHasWeaknessTarget : FilterAction
{
	public SharedListOfPropertyRole InputRole;

	public List<BTElementType> WeakTag;

	public bool Has;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole OutputRole;

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(InputRole);
		GetAndCache(ref OutputRole, out var t);
		int num = 0;
		foreach (BTElementType item in WeakTag)
		{
			num |= 1 << (int)(item - 1);
		}
		foreach (Unique item2 in foreachCache)
		{
			if ((mBattleField.IDHPIPJFOED.DNBBMBFIJIP(item2).LMBCPBEHLAE() & num) != 0 == Has)
			{
				OutputRole.Value.Add(item2);
				if (SingleResult.Value)
				{
					break;
				}
			}
		}
		return ReturnAndGetResult(ref OutputRole, t);
	}
}
