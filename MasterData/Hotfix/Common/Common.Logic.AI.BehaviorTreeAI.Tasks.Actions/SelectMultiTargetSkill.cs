using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("多次选敌专用节点, 根据输入的技能ID、目标，筛选并确定最终施放的技能及其生效范围")]
[TaskCategory("BattleOnly/Special")]
internal class SelectMultiTargetSkill : FilterAction
{
	[Tooltip("输入技能id")]
	public SharedSkillID InputSkillId;

	[Tooltip("上一步的技能目标,只取第一个单位")]
	public SharedListOfPropertyRole InputSkillTarget;

	[Tooltip("第一个当是真正想要移动的格子,节点不会检测后面的格子")]
	public SharedListOfGrid InputMovables;

	[Tooltip("释放的技能Id")]
	public SharedSkillID OutputSkillId;

	[Tooltip("输出的技能施法范围")]
	public SharedListOfGrid OutputSkillRange;

	public override TaskStatus OnUpdate()
	{
		if (InputSkillId.IsNone || InputSkillTarget.IsNone || InputSkillTarget.Value.Count == 0)
		{
			return TaskStatus.Failure;
		}
		if (!m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB) || !AAKDAINNPBB.PMKJBMJBBJK(InputSkillId.Value, out var DEKFPGKMALC) || DEKFPGKMALC.OHJJNCNJCCN.NLAEOOEAOAH.Count == 0)
		{
			return TaskStatus.Failure;
		}
		GetAndCache(ref OutputSkillRange, out var t);
		JHIPCCLDIPC jHIPCCLDIPC = mBattleField;
		KPMGCBPIFBH kPMGCBPIFBH = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(InputSkillTarget.Value.get_Item(0));
		IReadOnlyList<HOOKCBGHHLC.LCKCJBJFGJD> readOnlyList = DEKFPGKMALC.OHJJNCNJCCN.NLAEOOEAOAH;
		uint num = 0u;
		EGMKKKPPMHD eGMKKKPPMHD = EGMKKKPPMHD.MakerPoint;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			bool flag = true;
			HOOKCBGHHLC.LCKCJBJFGJD lCKCJBJFGJD = readOnlyList.get_Item(i);
			DKKCLPNLJGG mLGAODMLFIH = lCKCJBJFGJD.MLGAODMLFIH;
			if (mLGAODMLFIH != null && mLGAODMLFIH.PLOJGEPEHHL != 0)
			{
				flag = HNIJBMEOMAP.APHGJKGJLOM(m_Context, mLGAODMLFIH, kPMGCBPIFBH, m_BattleOwner);
			}
			if (flag)
			{
				num = lCKCJBJFGJD.GPAOPDMHHFH;
				eGMKKKPPMHD = lCKCJBJFGJD.KAHDJAMOPAL;
				break;
			}
		}
		KPMGCBPIFBH kPMGCBPIFBH2 = null;
		if (num != 0)
		{
			kPMGCBPIFBH2 = ((eGMKKKPPMHD == EGMKKKPPMHD.MakerPoint || eGMKKKPPMHD != EGMKKKPPMHD.PrevSelectPoint) ? m_BattleOwner : kPMGCBPIFBH);
		}
		if (kPMGCBPIFBH2 != null && AAKDAINNPBB.PMKJBMJBBJK(num, out var DEKFPGKMALC2))
		{
			List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			BattleBtUtils.GetGridsInSkillRangeAndInBound(jHIPCCLDIPC, DEKFPGKMALC2, kPMGCBPIFBH2.BHHDFGNPJGE, fix64.Zero, ref result, (int)kPMGCBPIFBH2.AENAHKGIEBP, ignoreLayer: false);
			LFMHEIEKGGG lFMHEIEKGGG = mBattleField.GCHKIALMBPP;
			bool flag2 = DEKFPGKMALC2.OHJJNCNJCCN.LEIBJPICGCB;
			uint num2 = ((InputMovables.Value != null && InputMovables.Value.Count > 0) ? InputMovables.Value.get_Item(0) : m_BattleOwner.BMIIGAFHLBN);
			foreach (NCNLJOAEJGK item in result)
			{
				if (flag2)
				{
					if (num2 == item.GPNEDNDNELJ)
					{
						continue;
					}
					long num3 = lFMHEIEKGGG.HIHGMJKGBID(item.GPNEDNDNELJ);
					if (num3 != 0L && num3 != m_BattleOwner.GPNEDNDNELJ)
					{
						continue;
					}
				}
				OutputSkillRange.Value.Add(item.GPNEDNDNELJ);
			}
			JNIOMFNJBID.EJCOJJOOHFG(result);
		}
		TaskStatus taskStatus = ReturnAndGetResult(ref OutputSkillRange, t);
		if (taskStatus == TaskStatus.Success)
		{
			OutputSkillId.Value = num;
		}
		return taskStatus;
	}
}
