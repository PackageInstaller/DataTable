using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFishFry
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishFryTable, TDFishFry, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString fryName => Singleton<TableMgr>.Instance.GetLangStr("fish_fry", TDBaseTable<TDFishFryTable, TDFishFry, int>.GetInstance().GetVString(rowOffset, 1));

	public int product => TDBaseTable<TDFishFryTable, TDFishFry, int>.GetInstance().GetInt(rowOffset, 2);

	public int time => TDBaseTable<TDFishFryTable, TDFishFry, int>.GetInstance().GetInt(rowOffset, 3);

	public int icon => TDBaseTable<TDFishFryTable, TDFishFry, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDFishFry left, TDFishFry right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishFry left, TDFishFry right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishFry? left, TDFishFry? right)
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

	public static bool operator !=(TDFishFry? left, TDFishFry? right)
	{
		return !(left == right);
	}
}
