using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.Data;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class FilterAction : BattleAction
{
	protected enum CompareMode
	{
		Less,
		Great,
		Equal
	}

	protected enum DistanceMode
	{
		Linear,
		Path
	}

	private List<Unique> m_ForeachListCache = new List<Unique>(32);

	private List<uint> m_ForeachListGridCache = new List<uint>(32);

	private List<uint> m_ForeachAllAbilityCache = new List<uint>(32);

	protected PJMCJFAEDFP m_GridMap => mBattleField.BMEPLLHOOAJ;

	protected HCEJBJJELAC m_CoverQuery => mBattleField.GPOKKJPMEGB.BONJLMMGMMJ;

	protected List<Unique> GetForeachCache(SharedListOfPropertyRole src, Func<KPMGCBPIFBH, bool> whereSelector = null)
	{
		List<Unique> foreachListCache = m_ForeachListCache;
		foreachListCache.Clear();
		if (!src.IsNone)
		{
			foreachListCache.AddRange(src.Value);
		}
		else
		{
			foreach (KPMGCBPIFBH item in m_AIDecideStaticCache.GONMLBFEMIM)
			{
				if (whereSelector == null || whereSelector(item))
				{
					foreachListCache.Add(item.LHDLJFHBFHA);
				}
			}
		}
		return foreachListCache;
	}

	protected List<uint> GetForeachCache(SharedListOfGrid src)
	{
		List<uint> foreachListGridCache = m_ForeachListGridCache;
		foreachListGridCache.Clear();
		if (!src.IsNone)
		{
			foreachListGridCache.AddRange(src.Value);
		}
		else
		{
			foreach (NCNLJOAEJGK item in m_AIDecideStaticCache.OPNELKGHPMJ)
			{
				foreachListGridCache.Add(item.GPNEDNDNELJ);
			}
		}
		if (foreachListGridCache.Count == 0)
		{
			foreachListGridCache.Add(m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ);
		}
		return foreachListGridCache;
	}

	protected List<uint> AcquireStaticSkillCache()
	{
		m_ForeachAllAbilityCache.Clear();
		return m_ForeachAllAbilityCache;
	}

	protected List<uint> GetAllAbilityCache(SharedListOfSkill src)
	{
		List<uint> list = AcquireStaticSkillCache();
		if (src == null || src.IsNone)
		{
			BattleBtUtils.GetRoleAllSkillList(m_BattleOwner, list);
		}
		else
		{
			list.AddRange(src.Value);
		}
		return list;
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
	}

	protected static int CalculateGridPointLength(NCNLJOAEJGK start, NCNLJOAEJGK end)
	{
		return CalculateGridPointLength(start, end.HMAFMFPMMAA, end.PDJKLHDPGMC);
	}

	protected static int CalculateGridPointLength(NCNLJOAEJGK gridPoint1, ushort gridPoint2X, ushort gridPoint2Y)
	{
		return (Math.Abs(gridPoint1.HMAFMFPMMAA - gridPoint2X) + Math.Abs(gridPoint1.PDJKLHDPGMC - gridPoint2Y)) * 100;
	}

	protected void GetAndCache(ref SharedListOfPropertyRole t, out SharedListOfPropertyRole t1)
	{
		GetAndCacheGeneric<SharedListOfPropertyRole, Unique>(ref t, out t1);
	}

	protected void GetAndCache(ref SharedListOfGrid t, out SharedListOfGrid t1)
	{
		GetAndCacheGeneric<SharedListOfGrid, uint>(ref t, out t1);
	}

	protected void GetAndCache(ref SharedListOfSkill t, out SharedListOfSkill t1)
	{
		GetAndCacheGeneric<SharedListOfSkill, uint>(ref t, out t1);
	}

	private void GetAndCacheGeneric<T1, T2>(ref T1 t, out T1 t1) where T1 : SharedVariable<List<T2>>
	{
		t1 = t;
		t = ObjectPool.Get<T1>();
		if (t.Value == null)
		{
			List<T2> value = new List<T2>();
			t.Value = value;
		}
		t.Value.Clear();
	}

	protected TaskStatus ReturnAndGetResult(ref SharedListOfGrid Output, SharedListOfGrid outputOld)
	{
		return ReturnAndGetResultGeneric<SharedListOfGrid, uint>(ref Output, outputOld);
	}

	protected TaskStatus ReturnAndGetResult(ref SharedListOfPropertyRole Output, SharedListOfPropertyRole outputOld)
	{
		return ReturnAndGetResultGeneric<SharedListOfPropertyRole, Unique>(ref Output, outputOld);
	}

	protected TaskStatus ReturnAndGetResult(ref SharedListOfSkill Output, SharedListOfSkill outputOld)
	{
		return ReturnAndGetResultGeneric<SharedListOfSkill, uint>(ref Output, outputOld);
	}

	private TaskStatus ReturnAndGetResultGeneric<T1, T2>(ref T1 Output, T1 outputOld) where T1 : SharedVariable<List<T2>>
	{
		bool flag = Output.Value.Count == 0;
		bool isNone = outputOld.IsNone;
		if (!flag && !isNone)
		{
			outputOld.Value.Clear();
			outputOld.Value.AddRange(Output.Value);
		}
		Output.Value.Clear();
		ObjectPool.Return(Output);
		Output = outputOld;
		if (!(flag | isNone))
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}

	private bool CompareBaseValue(ref int baseValue, int compareValue, CompareMode baseCompareMode)
	{
		return baseCompareMode switch
		{
			CompareMode.Less => compareValue <= baseValue, 
			CompareMode.Great => compareValue >= baseValue, 
			CompareMode.Equal => compareValue == baseValue, 
			_ => throw new ArgumentOutOfRangeException("baseCompareMode", baseCompareMode, null), 
		};
	}

	private bool CompareDistanceValue(ref int currentDistance, DistanceMode mode, CompareMode distanceCompareMode, uint startGrid, uint targetGrid, out int distance)
	{
		ushort gridPoint2X = OEOECJDKKGM.PNLPOAPCPPF(targetGrid);
		ushort gridPoint2Y = OEOECJDKKGM.MGPCLHCKCHA(targetGrid);
		distance = 0;
		switch (mode)
		{
		case DistanceMode.Linear:
			distance = CalculateGridPointLength(m_GridMap.EFNOKNLJFLE(startGrid), gridPoint2X, gridPoint2Y);
			break;
		case DistanceMode.Path:
			distance = 0;
			break;
		}
		return CompareBaseValue(ref distance, currentDistance, distanceCompareMode);
	}

	protected void TryCompareAddToOutput(ref int baseValue, int compareValue, CompareMode baseCompareMode, ref int currentDistance, DistanceMode mode, CompareMode distanceCompareMode, SharedListOfPropertyRole output, Unique roleID, uint startGrid, uint roleGrid, SharedBool singleResult)
	{
		TryCompareAddToOutputGeneric(ref baseValue, compareValue, baseCompareMode, ref currentDistance, mode, distanceCompareMode, output, roleID, startGrid, roleGrid, singleResult);
	}

	protected void TryCompareAddToOutput(ref int baseValue, int compareValue, CompareMode baseCompareMode, ref int currentDistance, DistanceMode mode, CompareMode distanceCompareMode, SharedListOfGrid output, uint startGrid, uint targetGrid, SharedBool singleResult)
	{
		TryCompareAddToOutputGeneric(ref baseValue, compareValue, baseCompareMode, ref currentDistance, mode, distanceCompareMode, output, targetGrid, startGrid, targetGrid, singleResult);
	}

	private void TryCompareAddToOutputGeneric<T1, T2>(ref int baseValue, int compareValue, CompareMode baseCompareMode, ref int currentDistance, DistanceMode mode, CompareMode distanceCompareMode, T1 output, T2 val, uint startGrid, uint targetGrid, SharedBool singleResult) where T1 : SharedVariable<List<T2>>
	{
		if (!CompareBaseValue(ref baseValue, compareValue, baseCompareMode))
		{
			return;
		}
		T2 val2 = val;
		if (!singleResult.IsNone && singleResult.Value)
		{
			if (baseValue == compareValue && output.Value.Count > 0)
			{
				if (!CompareDistanceValue(ref currentDistance, mode, distanceCompareMode, startGrid, targetGrid, out var distance))
				{
					return;
				}
				if (currentDistance == distance)
				{
					val2 = ((Comparer<T2>.Default.Compare(val2, output.Value.get_Item(0)) > 0) ? val2 : output.Value.get_Item(0));
				}
				currentDistance = distance;
			}
			output.Value.Clear();
		}
		else if (baseValue != compareValue)
		{
			output.Value.Clear();
		}
		baseValue = compareValue;
		output.Value.Add(val2);
	}

	protected unsafe int GetRolePropertyValue(KPMGCBPIFBH roleInternal, DevelopProperty property1, DevelopProperty property2)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0013: Invalid comparison between Unknown and I8
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between I4 and Unknown
		//IL_0026: Invalid comparison between Unknown and I8
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c->IL002c: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0005: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0015: Stack underflow*/ > 4040376886897227294L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0017: Stack underflow*/ != /*Error near IL_0017: Stack underflow*/)
			{
				((sbyte[])/*Error near IL_0031: Stack underflow*/)[/*Error near IL_0031: Stack underflow*/] = (sbyte)/*Error near IL_0031: Stack underflow*/;
				if (/*Error near IL_0033: Stack underflow*/ <= /*Error near IL_0033: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0038: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003f: Stack underflow*/ > /*Error near IL_003f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0045: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0045: Read out of bounds.*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001c: Stack underflow*/ < 4)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)(*(sbyte*)(nint)(/*Error near IL_001e: Stack underflow*/ / /*Error near IL_001e: Stack underflow*/)) >= (int)/*Error near IL_001f: ldloca 54 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ != /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0028: Stack underflow*/ < (long)(ulong)/*Error near IL_0026: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002a: Stack underflow*/ < /*Error near IL_002a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_002c: Stack underflow*/+ 5;
		}
		if ((int)/*Error near IL_0031: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0033: Stack underflow*/ <= /*Error near IL_0033: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0038: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_003f: Stack underflow*/ > /*Error near IL_003f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0045: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0045: Read out of bounds.*/;
	}
}
