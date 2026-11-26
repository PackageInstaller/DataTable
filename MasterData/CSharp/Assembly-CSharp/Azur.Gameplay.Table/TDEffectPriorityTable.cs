using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDEffectPriorityTable : TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>
{
	private readonly Dictionary<int, int> m_Path2Key = new Dictionary<int, int>();

	private const bool bDebugPriorityAlwaysS = false;

	protected override string tableName => "effect_priority";

	protected override string fingerprint => "d74eef52c89b67e3c82f12715873c0cf";

	protected override void ClearExtend()
	{
		m_Path2Key.Clear();
	}

	protected override void CompleteRowAdd(TDEffectPriority tdData)
	{
		VString pathVStr = tdData.pathVStr;
		m_Path2Key.Add(pathVStr.key, tdData.id);
	}

	private int GetKeyByPath(string path)
	{
		int key = VString.ToExistedVString(path).key;
		m_Path2Key.TryGetValue(key, out var value);
		return value;
	}

	public static EffectManager.EGroupPriority GetPriorityByPath(string path)
	{
		if (TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().m_Path2Key.Count == 0)
		{
			TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().m_Path2Key.EnsureCapacity(TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().count);
		}
		TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().EnsureDataParsed();
		EffectManager.EGroupPriority result = EffectManager.EGroupPriority.INVALID;
		int keyByPath = TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetKeyByPath(path);
		if (keyByPath == 0)
		{
			return result;
		}
		TDEffectPriority data = TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetData(keyByPath);
		EffectGMTools.EffectGraphicsQuality sceneEffectMaxGrade = EffectGMTools.SceneEffectMaxGrade;
		if (Application.isMobilePlatform)
		{
			switch (sceneEffectMaxGrade)
			{
			case EffectGMTools.EffectGraphicsQuality.High:
			case EffectGMTools.EffectGraphicsQuality.Ultra:
				return Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.mobile_rank_highVStr);
			case EffectGMTools.EffectGraphicsQuality.Medium:
				return Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.mobile_rank_midVStr);
			default:
				return Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.mobile_rank_lowVStr);
			}
		}
		return sceneEffectMaxGrade switch
		{
			EffectGMTools.EffectGraphicsQuality.Ultra => Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.pc_rank_perfectVStr), 
			EffectGMTools.EffectGraphicsQuality.High => Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.pc_rank_highVStr), 
			EffectGMTools.EffectGraphicsQuality.Medium => Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.pc_rank_midVStr), 
			_ => Singleton<TableMgr>.Instance.GetEnum<EffectManager.EGroupPriority>(data.pc_rank_lowVStr), 
		};
	}

	public static float GetCostByPath(string path)
	{
		if (TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().m_Path2Key.Count == 0)
		{
			TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().m_Path2Key.EnsureCapacity(TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().count);
		}
		TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().EnsureDataParsed();
		float result = 0f;
		int keyByPath = TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetInstance().GetKeyByPath(path);
		if (keyByPath == 0)
		{
			return result;
		}
		TDEffectPriority data = TDBaseTable<TDEffectPriorityTable, TDEffectPriority, int>.GetData(keyByPath);
		EffectGMTools.EffectGraphicsQuality sceneEffectMaxGrade = EffectGMTools.SceneEffectMaxGrade;
		if (Application.isMobilePlatform)
		{
			switch (sceneEffectMaxGrade)
			{
			case EffectGMTools.EffectGraphicsQuality.High:
			case EffectGMTools.EffectGraphicsQuality.Ultra:
				return data.mobile_cost_high;
			case EffectGMTools.EffectGraphicsQuality.Medium:
				return data.mobile_cost_mid;
			default:
				return data.mobile_cost_low;
			}
		}
		return sceneEffectMaxGrade switch
		{
			EffectGMTools.EffectGraphicsQuality.Ultra => data.pc_cost_perfect, 
			EffectGMTools.EffectGraphicsQuality.High => data.pc_cost_high, 
			EffectGMTools.EffectGraphicsQuality.Medium => data.pc_cost_mid, 
			_ => data.pc_cost_low, 
		};
	}

	protected override TDEffectPriority OnGenData(TDEffectPriority data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "Path", 1 },
			{ "pc_cost_low", 2 },
			{ "pc_rank_low", 3 },
			{ "pc_cost_mid", 4 },
			{ "pc_rank_mid", 5 },
			{ "pc_cost_high", 6 },
			{ "pc_rank_high", 7 },
			{ "pc_cost_perfect", 8 },
			{ "pc_rank_perfect", 9 },
			{ "mobile_cost_low", 10 },
			{ "mobile_rank_low", 11 },
			{ "mobile_cost_mid", 12 },
			{ "mobile_rank_mid", 13 },
			{ "mobile_cost_high", 14 },
			{ "mobile_rank_high", 15 }
		};
	}
}
