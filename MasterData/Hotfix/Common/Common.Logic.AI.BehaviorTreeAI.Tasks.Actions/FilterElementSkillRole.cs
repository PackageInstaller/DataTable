using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class FilterElementSkillRole : FilterPropertyRoleAction
{
	public SharedListOfPropertyRole InputRoles;

	public int Element;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole OutputRoles;

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(InputRoles);
		GetAndCache(ref OutputRoles, out var t);
		foreach (Unique item in foreachCache)
		{
			Unique objUid = item;
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(objUid);
			if (kPMGCBPIFBH == null || !kPMGCBPIFBH.CIDMEPDFGNC(out JHPMCBGCEDG AAKDAINNPBB))
			{
				continue;
			}
			int num = -1;
			if (MEIMFDABNLB.Preset == AAKDAINNPBB.MIABCLNMFMN.EIJECAKIIIM)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL, ignoreEmpty: true);
				if (dataById != null)
				{
					num = (int)dataById.BGNGHDPGLFL;
				}
			}
			else
			{
				PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AAKDAINNPBB.MIABCLNMFMN.OMPKIALFHKL, ignoreEmpty: true);
				if (dataById2 != null)
				{
					num = (int)dataById2.BGNGHDPGLFL;
				}
			}
			if (num != -1 && num == Element)
			{
				AddRoleId(in objUid);
			}
		}
		return ReturnAndGetResult(ref OutputRoles, t);
	}

	private void AddRoleId(in Unique objUid)
	{
		if (SingleResult.Value && OutputRoles.Value.Count != 0)
		{
			if (OutputRoles.Value.get_Item(0).BitId < objUid.BitId)
			{
				OutputRoles.Value.set_Item(0, objUid);
			}
		}
		else
		{
			OutputRoles.Value.Add(objUid);
		}
	}

	public FilterElementSkillRole()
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
