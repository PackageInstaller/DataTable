using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDErrorCode
{
	public int rowOffset;

	public int id => TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("errorCode", TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetVString(rowOffset, 1));

	public string _desc => TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString _descVStr => TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetVString(rowOffset, 2);

	public string _en_desc => TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString _en_descVStr => TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetVString(rowOffset, 3);

	public int type => TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDErrorCode left, TDErrorCode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDErrorCode left, TDErrorCode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDErrorCode? left, TDErrorCode? right)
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

	public static bool operator !=(TDErrorCode? left, TDErrorCode? right)
	{
		return !(left == right);
	}
}
