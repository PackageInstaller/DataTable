using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTemplateHerolevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int skillLevel => TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetInt(rowOffset, 1);

	public string baseAttribute => TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString baseAttributeVStr => TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 2);

	public string extraAttribute => TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString extraAttributeVStr => TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 3);

	public List<int> baseElement => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<int, int> baseWeaponSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<int, int> baseEquipSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetInstance().GetVString(rowOffset, 6));

	public string GetName()
	{
		return id.ToString();
	}

	public Dictionary<int, float> GetBaseAttribute()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(baseAttributeVStr);
	}

	public Dictionary<int, float> GetExtraAttribute()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(extraAttributeVStr);
	}

	public List<int> GetBaseElementList()
	{
		return baseElement;
	}

	public static bool operator ==(TDTemplateHerolevel left, TDTemplateHerolevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTemplateHerolevel left, TDTemplateHerolevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTemplateHerolevel? left, TDTemplateHerolevel? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDTemplateHerolevel? left, TDTemplateHerolevel? right)
	{
		return !(left == right);
	}
}
