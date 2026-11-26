using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDSvrattr
{
	public int rowOffset;

	public string attrId => TDBaseTable<TDSvrattrTable, TDSvrattr, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString attrIdVStr => TDBaseTable<TDSvrattrTable, TDSvrattr, VString>.GetInstance().GetVString(rowOffset, 0);

	public string type => TDBaseTable<TDSvrattrTable, TDSvrattr, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeVStr => TDBaseTable<TDSvrattrTable, TDSvrattr, VString>.GetInstance().GetVString(rowOffset, 1);

	public int attrVal => TDBaseTable<TDSvrattrTable, TDSvrattr, VString>.GetInstance().GetInt(rowOffset, 2);

	public int max => TDBaseTable<TDSvrattrTable, TDSvrattr, VString>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDSvrattr left, TDSvrattr right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSvrattr left, TDSvrattr right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSvrattr? left, TDSvrattr? right)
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

	public static bool operator !=(TDSvrattr? left, TDSvrattr? right)
	{
		return !(left == right);
	}
}
