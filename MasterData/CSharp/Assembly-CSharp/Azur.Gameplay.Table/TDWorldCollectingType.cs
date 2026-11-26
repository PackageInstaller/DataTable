using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldCollectingType
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_collecting_type", TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>.GetInstance().GetVString(rowOffset, 1));

	public string icon => TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString iconVStr => TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>.GetInstance().GetVString(rowOffset, 2);

	public int show => TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDWorldCollectingType left, TDWorldCollectingType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldCollectingType left, TDWorldCollectingType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldCollectingType? left, TDWorldCollectingType? right)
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

	public static bool operator !=(TDWorldCollectingType? left, TDWorldCollectingType? right)
	{
		return !(left == right);
	}
}
