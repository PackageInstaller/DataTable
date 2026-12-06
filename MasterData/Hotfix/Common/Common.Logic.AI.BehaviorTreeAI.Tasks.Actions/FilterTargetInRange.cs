using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class FilterTargetInRange : FilterAction
{
	public enum CompareType
	{
		LessThan,
		LessThanOrEqualTo,
		EqualTo,
		NotEqualTo,
		GreaterThanOrEqualTo,
		GreaterThan
	}

	public SharedListOfGrid Positions;

	[Tooltip("是否为绝对阵营:True 绝对阵营")]
	public bool IsAbsoluteSide;

	[Tooltip("相对阵营:1相对我方，2相对敌方 绝对阵营:1我方，2敌方，4中立，8友方")]
	public int SideParam = 1;

	[Tooltip("是否只算人形")]
	public bool IsOnlyFigure;

	[Tooltip("数量要求")]
	public int RequireCount = 1;

	[Tooltip("曼哈顿距离")]
	public int ManhattanDistance = 5;

	[Tooltip("比较类型")]
	public CompareType CompareOperation = CompareType.LessThanOrEqualTo;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		List<uint> foreachCache = GetForeachCache(Positions);
		GetAndCache(ref OutputGrids, out var t);
		List<KPMGCBPIFBH> list = null;
		try
		{
			list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
			GetTargetSideRole(list);
			foreach (uint item in foreachCache)
			{
				NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item);
				if (nCNLJOAEJGK == null || !m_GridMap.BJLHJLFKMMM(nCNLJOAEJGK))
				{
					continue;
				}
				int num = 0;
				foreach (KPMGCBPIFBH item2 in list)
				{
					if (item2.GPNEDNDNELJ != m_BattleRole.GPNEDNDNELJ && !item2.LADOMFNPHAO && (!IsOnlyFigure || IsFigureRole(item2)))
					{
						int lhs = OEOECJDKKGM.MKPBIDFIDEH(item2.BHHDFGNPJGE.HMAFMFPMMAA, item2.BHHDFGNPJGE.PDJKLHDPGMC, nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC);
						if (ValidDist(lhs, ManhattanDistance))
						{
							num++;
						}
					}
				}
				if (num >= RequireCount)
				{
					OutputGrids.Value.Add(item);
				}
			}
		}
		finally
		{
			if (list != null)
			{
				global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
			}
		}
		return ReturnAndGetResult(ref OutputGrids, t);
	}

	private bool IsFigureRole(KPMGCBPIFBH objectRole)
	{
		return objectRole.OCKGAKBIJOF<JHPMCBGCEDG>();
	}

	private bool ValidDist(int lhs, int rhs)
	{
		return CompareOperation switch
		{
			CompareType.LessThan => lhs < rhs, 
			CompareType.LessThanOrEqualTo => lhs <= rhs, 
			CompareType.EqualTo => lhs == rhs, 
			CompareType.NotEqualTo => lhs != rhs, 
			CompareType.GreaterThanOrEqualTo => lhs >= rhs, 
			CompareType.GreaterThan => lhs > rhs, 
			_ => false, 
		};
	}

	private void GetTargetSideRole(List<KPMGCBPIFBH> result)
	{
		StageSide jHFANBOIACB;
		if (IsAbsoluteSide)
		{
			jHFANBOIACB = (StageSide)SideParam;
		}
		else
		{
			jHFANBOIACB = ((SideParam == 1) ? FEIGEFKHBMM.HJFNNPONCIM(m_BattleOwner.HPMLIOLJFFH) : FEIGEFKHBMM.GIDOKNDIBFL(m_BattleOwner.HPMLIOLJFFH));
		}
		mBattleField.IDHPIPJFOED.AFMOPCJIFLJ(jHFANBOIACB, result, (KPMGCBPIFBH o) =>
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ >= (nint)((Array)/*Error near IL_0003: Stack underflow*/).LongLength)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}
}
