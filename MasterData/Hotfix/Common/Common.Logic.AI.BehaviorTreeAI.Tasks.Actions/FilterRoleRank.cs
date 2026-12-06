using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("筛选出的数量大于0时成功")]
[TaskCategory("BattleOnly/Action")]
internal class FilterRoleRank : FilterAction
{
	public SharedListOfPropertyRole InputTargetList;

	[Tooltip("1:人形 2:召唤兽 4:普通怪物 8:精英 16:Boss")]
	public uint RoleType;

	public SharedListOfPropertyRole OutputTargetList;

	public override TaskStatus OnUpdate()
	{
		if (InputTargetList.IsNone || OutputTargetList.IsNone || InputTargetList.Value.Count <= 0 || RoleType == 0)
		{
			return TaskStatus.Failure;
		}
		GetAndCache(ref InputTargetList, out var t);
		GetAndCache(ref OutputTargetList, out var t2);
		foreach (Unique item in t.Value)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(item);
			if (kPMGCBPIFBH == null)
			{
				continue;
			}
			MMLFBPDHPKM AAKDAINNPBB;
			KLKCECHCDCL AAKDAINNPBB2;
			if ((RoleType & 1) == 1 && kPMGCBPIFBH.OCKGAKBIJOF<JHPMCBGCEDG>())
			{
				OutputTargetList.Value.Add(item);
			}
			else if ((RoleType & 2) == 2 && kPMGCBPIFBH.OCKGAKBIJOF<PILEAFKLJDG>())
			{
				OutputTargetList.Value.Add(item);
			}
			else if (kPMGCBPIFBH.CIDMEPDFGNC<MMLFBPDHPKM>(out AAKDAINNPBB))
			{
				if (CheckEnemyRank(AAKDAINNPBB.LCJGEJKPIFD.IILPPJKCLIO))
				{
					OutputTargetList.Value.Add(item);
				}
			}
			else if (kPMGCBPIFBH.CIDMEPDFGNC<KLKCECHCDCL>(out AAKDAINNPBB2) && CheckEnemyRank((int)AAKDAINNPBB2.HLHFOFNDINC.IILPPJKCLIO))
			{
				OutputTargetList.Value.Add(item);
			}
		}
		int result = ((OutputTargetList.Value.Count <= 0) ? 1 : 2);
		ReturnAndGetResult(ref InputTargetList, t);
		ReturnAndGetResult(ref OutputTargetList, t2);
		return (TaskStatus)result;
	}

	private bool CheckEnemyRank(int rank)
	{
		if ((RoleType & 4) == 4 && rank == 1)
		{
			return true;
		}
		if ((RoleType & 8) == 8 && rank == 2)
		{
			return true;
		}
		if ((RoleType & 0x10) == 16 && rank == 3)
		{
			return true;
		}
		return false;
	}
}
