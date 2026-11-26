using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDUnitColliderRuntime
{
	public int rowOffset;

	public int id => TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetInstance().GetInt(rowOffset, 0);

	public List<float> colliderList => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetInstance().GetVString(rowOffset, 1));

	public List<float> kiboColliderList => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetInstance().GetVString(rowOffset, 2));

	public List<float> mountColliderList => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDUnitColliderRuntime left, TDUnitColliderRuntime right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUnitColliderRuntime left, TDUnitColliderRuntime right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUnitColliderRuntime? left, TDUnitColliderRuntime? right)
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

	public static bool operator !=(TDUnitColliderRuntime? left, TDUnitColliderRuntime? right)
	{
		return !(left == right);
	}
}
