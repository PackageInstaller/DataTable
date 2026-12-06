using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionReturnShapeGrid : FilterAction
{
	public SharedListOfPropertyRole InputRole;

	public SharedUInt ShapeType;

	public SharedUInt Max;

	public SharedUInt Min;

	public SharedListOfGrid OutputGrids;

	private readonly Func<KPMGCBPIFBH, bool> CachePredicate;

	private fix64 Angle;

	public ActionReturnShapeGrid()
	{
		CachePredicate = (KPMGCBPIFBH s) => m_BattleOwner.JLDGECCJPBH(s);
	}

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(InputRole, CachePredicate);
		GetAndCache(ref OutputGrids, out var t);
		OutputGrids.Value.Clear();
		MADPBOMAJEK bJHKEJIMFII = new MADPBOMAJEK((byte)ShapeType.Value, ValueTuple.Create((int)Max.Value, (int)Min.Value, 0, 0));
		if (foreachCache.Count != 0)
		{
			List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			foreach (Unique item in foreachCache)
			{
				KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(item);
				for (int i = 0; i < 4; i++)
				{
					Angle = fix64.MEKONCAOKFG(90 * i);
					CNCNIMPHOAM.ELAEOKOONPP(mBattleField.BMEPLLHOOAJ, kPMGCBPIFBH.BHHDFGNPJGE, Angle, bJHKEJIMFII, ref PLDNADKNAIA, 1, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
					for (int j = 0; j < PLDNADKNAIA.Count; j++)
					{
						if (!OutputGrids.Value.Contains(PLDNADKNAIA.get_Item(j).GPNEDNDNELJ))
						{
							OutputGrids.Value.Add(PLDNADKNAIA.get_Item(j).GPNEDNDNELJ);
						}
					}
				}
			}
			JNIOMFNJBID.EJCOJJOOHFG(PLDNADKNAIA);
			return ReturnAndGetResult(ref OutputGrids, t);
		}
		NKPCJIMOOLG.HCACLDKOOCC("输入单位个数不能为0");
		return TaskStatus.Failure;
	}
}
