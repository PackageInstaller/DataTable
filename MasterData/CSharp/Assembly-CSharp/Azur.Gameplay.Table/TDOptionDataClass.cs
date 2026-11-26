using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDOptionDataClass
{
	public int rowOffset;

	public int id => TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString optionclassName => Singleton<TableMgr>.Instance.GetLangStr("optionData_class", TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetVString(rowOffset, 1));

	public int displayFilters => TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetInt(rowOffset, 2);

	public string englishDecorate => TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString englishDecorateVStr => TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetVString(rowOffset, 3);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetVString(rowOffset, 4));

	public int datastorage => TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDOptionDataClass left, TDOptionDataClass right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOptionDataClass left, TDOptionDataClass right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOptionDataClass? left, TDOptionDataClass? right)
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

	public static bool operator !=(TDOptionDataClass? left, TDOptionDataClass? right)
	{
		return !(left == right);
	}
}
