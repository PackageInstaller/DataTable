using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPlayercardDressList
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetInt(rowOffset, 0);

	public int team => TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("playercard_dress_list", TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetVString(rowOffset, 2));

	public int show => TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetInt(rowOffset, 3);

	public int order => TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetInt(rowOffset, 4);

	public string condition => TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString conditionVStr => TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDPlayercardDressList left, TDPlayercardDressList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayercardDressList left, TDPlayercardDressList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayercardDressList? left, TDPlayercardDressList? right)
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

	public static bool operator !=(TDPlayercardDressList? left, TDPlayercardDressList? right)
	{
		return !(left == right);
	}
}
