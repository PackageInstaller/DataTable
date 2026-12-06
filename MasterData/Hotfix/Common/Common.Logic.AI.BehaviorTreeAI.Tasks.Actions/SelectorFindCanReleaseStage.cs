using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("选择可释放战场")]
[TaskCategory("BattleOnly/Support")]
internal class SelectorFindCanReleaseStage : FilterAction
{
	[Tooltip("是只选主战场")]
	public bool IsSelectMainStage;

	[Tooltip("支援技能Id")]
	public SharedSkillID InputSkill;

	[Tooltip("输出战场Idx")]
	public SharedUInt OutStageIdx;

	[Tooltip("输出战场里可以攻击的单位列表")]
	public SharedListOfPropertyRole OnCanAtkRole;

	private List<KPMGCBPIFBH> ObjCache = new List<KPMGCBPIFBH>();

	public override TaskStatus OnUpdate()
	{
		if (InputSkill.IsNone || InputSkill.Value == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"AISystem FindAdvantagesStage 支援技能id错误:{InputSkill.Value}");
			return TaskStatus.Failure;
		}
		if (!m_BattleOwner.CIDMEPDFGNC(out KLAMDHJEEBM AAKDAINNPBB))
		{
			return TaskStatus.Failure;
		}
		NNIKMFOMKFC nNIKMFOMKFC = null;
		foreach (NNIKMFOMKFC item in AAKDAINNPBB.HBIMIOOGKMF)
		{
			if (item.CIELNHAOMNP == InputSkill.Value)
			{
				nNIKMFOMKFC = item;
				break;
			}
		}
		if (nNIKMFOMKFC == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"AISystem 未找到 支援技能:{InputSkill.Value}的支援小队");
			return TaskStatus.Failure;
		}
		GetAndCache(ref OnCanAtkRole, out var t);
		SharedBattleContext sharedValue = GetSharedValue<SharedBattleContext>("c_sharedUseLogicContext");
		if (IsSelectMainStage)
		{
			JHIPCCLDIPC jHIPCCLDIPC = m_Context.APKALADMIMI.OAFGKAMJDGN;
			List<KPMGCBPIFBH> canAtkRole = GetCanAtkRole(jHIPCCLDIPC);
			FillCanAtkRoles(canAtkRole);
			OutStageIdx.Value = (uint)jHIPCCLDIPC.OKDJILPKGKL;
			sharedValue.Value = (MHDJPFEIAKO)jHIPCCLDIPC.EMLACPILNKI();
		}
		else
		{
			JHIPCCLDIPC jHIPCCLDIPC2 = TraverseSubStage(nNIKMFOMKFC.JJAHBJMFAGF.AGOJPOMBPDK, nNIKMFOMKFC.GIDBOIJPHIM.KJPJCLPDAMB);
			if (jHIPCCLDIPC2 != null)
			{
				OutStageIdx.Value = (uint)jHIPCCLDIPC2.OKDJILPKGKL;
				FillCanAtkRoles(ObjCache);
				sharedValue.Value = (MHDJPFEIAKO)jHIPCCLDIPC2.EMLACPILNKI();
			}
		}
		return ReturnAndGetResult(ref OnCanAtkRole, t);
	}

	private List<KPMGCBPIFBH> GetCanAtkRole(JHIPCCLDIPC battleField)
	{
		ObjCache.Clear();
		StageSide jHFANBOIACB = FEIGEFKHBMM.GIDOKNDIBFL(m_BattleOwner.HPMLIOLJFFH);
		battleField.IDHPIPJFOED.AFMOPCJIFLJ(jHFANBOIACB, ObjCache, (KPMGCBPIFBH obj) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Read out of bounds.*/;
		});
		for (int num = ObjCache.Count - 1; num >= 0; num--)
		{
			if (GPOEOGAFKCK.BKECMOHBEEG(ObjCache.get_Item(num), m_BattleOwner.HPMLIOLJFFH))
			{
				ObjCache.RemoveAt(num);
			}
		}
		return ObjCache;
	}

	private bool FillCanAtkRoles(List<KPMGCBPIFBH> roles)
	{
		foreach (KPMGCBPIFBH role in roles)
		{
			OnCanAtkRole.Value.Add(role.LHDLJFHBFHA);
		}
		return roles.Count > 0;
	}

	private JHIPCCLDIPC TraverseSubStage(uint teamWeapon, uint distance)
	{
		List<JHIPCCLDIPC> dIJNEGNMDGF = m_Context.APKALADMIMI.DIJNEGNMDGF;
		if (teamWeapon != 0)
		{
			for (int i = 0; i < dIJNEGNMDGF.Count; i++)
			{
				JHIPCCLDIPC jHIPCCLDIPC = dIJNEGNMDGF.get_Item(i);
				if (jHIPCCLDIPC.OIIFGLAEPKJ || jHIPCCLDIPC.OKDJILPKGKL > distance || !(jHIPCCLDIPC is ACILFANAAFI aCILFANAAFI))
				{
					continue;
				}
				foreach (uint item in aCILFANAAFI.LIGGHCNDJKE.CPOBONDAPMC)
				{
					if (teamWeapon == item)
					{
						if (GetCanAtkRole(jHIPCCLDIPC).Count > 0)
						{
							return jHIPCCLDIPC;
						}
						break;
					}
				}
			}
		}
		for (int j = 0; j < dIJNEGNMDGF.Count; j++)
		{
			JHIPCCLDIPC jHIPCCLDIPC2 = dIJNEGNMDGF.get_Item(j);
			if (!jHIPCCLDIPC2.OIIFGLAEPKJ && jHIPCCLDIPC2.OKDJILPKGKL <= distance && GetCanAtkRole(jHIPCCLDIPC2).Count > 0)
			{
				return jHIPCCLDIPC2;
			}
		}
		return null;
	}
}
