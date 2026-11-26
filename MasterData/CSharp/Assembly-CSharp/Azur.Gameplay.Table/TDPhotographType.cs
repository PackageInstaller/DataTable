using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotographType
{
	public int rowOffset;

	public int id => TDBaseTable<TDPhotographTypeTable, TDPhotographType, int>.GetInstance().GetInt(rowOffset, 0);

	public int typeId => TDBaseTable<TDPhotographTypeTable, TDPhotographType, int>.GetInstance().GetInt(rowOffset, 1);

	public int sequence => TDBaseTable<TDPhotographTypeTable, TDPhotographType, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("photograph_type", TDBaseTable<TDPhotographTypeTable, TDPhotographType, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDPhotographType left, TDPhotographType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotographType left, TDPhotographType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotographType? left, TDPhotographType? right)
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

	public static bool operator !=(TDPhotographType? left, TDPhotographType? right)
	{
		return !(left == right);
	}
}
