using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldEntityTips
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] resourcePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>.GetInstance().GetVString(rowOffset, 1));

	public float scanDuration => TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>.GetInstance().GetFloat(rowOffset, 2);

	public int floorRange => TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>.GetInstance().GetInt(rowOffset, 3);

	public int airRange => TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDWorldEntityTips left, TDWorldEntityTips right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEntityTips left, TDWorldEntityTips right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEntityTips? left, TDWorldEntityTips? right)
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

	public static bool operator !=(TDWorldEntityTips? left, TDWorldEntityTips? right)
	{
		return !(left == right);
	}
}
