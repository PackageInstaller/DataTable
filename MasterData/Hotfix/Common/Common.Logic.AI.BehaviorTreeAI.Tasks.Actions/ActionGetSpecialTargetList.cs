using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetSpecialTargetList : FilterPropertyRoleAction
{
	public SharedUInt StcID;

	public SharedUInt StcType;

	public SharedUInt GroupID;

	public SharedListOfPropertyRole OutputRole;

	public SharedListOfGrid OutputGrid;

	public override TaskStatus OnUpdate()
	{
		if (StcID.IsNone)
		{
			AddToOutput(m_BattleOwner);
			return TaskStatus.Success;
		}
		GetAndCache(ref OutputRole, out var t);
		GetAndCache(ref OutputGrid, out var t2);
		switch (StcType.Value)
		{
		case 1u:
			IteratorObject<JHPMCBGCEDG>();
			break;
		case 2u:
			IteratorObject<MMLFBPDHPKM>();
			IteratorObject<KLKCECHCDCL>();
			break;
		case 3u:
			IteratorObject<PILEAFKLJDG>();
			break;
		}
		TaskStatus taskStatus = ReturnAndGetResult(ref OutputRole, t);
		TaskStatus taskStatus2 = ReturnAndGetResult(ref OutputGrid, t2);
		if (TaskStatus.Success != taskStatus && TaskStatus.Success != taskStatus2)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private void IteratorObject<T>() where T : NDNCLKONPHL
	{
		IReadOnlyList<NDNCLKONPHL> readOnlyList = mBattleField.IDHPIPJFOED.DEOEEOELGGA<T>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			NDNCLKONPHL nDNCLKONPHL = readOnlyList.get_Item(i);
			KPMGCBPIFBH kPMGCBPIFBH = nDNCLKONPHL.MCJPFDOOONA;
			if (kPMGCBPIFBH != null && CheckRole(nDNCLKONPHL.MCJPFDOOONA))
			{
				AddToOutput(kPMGCBPIFBH);
			}
		}
	}

	private bool CheckRole(KPMGCBPIFBH role)
	{
		if (role.LADOMFNPHAO || role.CMDCHMKIDID)
		{
			return false;
		}
		if (role.MCGAGLHLLPG != StcID.Value)
		{
			return false;
		}
		if (!GroupID.IsNone && GroupID.Value != 0 && role.MBKFGKEGDKO != GroupID.Value)
		{
			return false;
		}
		return true;
	}

	private void AddToOutput(KPMGCBPIFBH BattleObject)
	{
		OutputRole.Value.Add(BattleObject.LHDLJFHBFHA);
		OutputGrid.Value.Add(BattleObject.BHHDFGNPJGE.GPNEDNDNELJ);
	}

	public ActionGetSpecialTargetList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
