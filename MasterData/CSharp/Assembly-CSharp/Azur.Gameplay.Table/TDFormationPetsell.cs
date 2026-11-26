using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFormationPetsell
{
	public int rowOffset;

	public int id => TDBaseTable<TDFormationPetsellTable, TDFormationPetsell, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("formation_petsell", TDBaseTable<TDFormationPetsellTable, TDFormationPetsell, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDFormationPetsell left, TDFormationPetsell right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFormationPetsell left, TDFormationPetsell right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFormationPetsell? left, TDFormationPetsell? right)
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

	public static bool operator !=(TDFormationPetsell? left, TDFormationPetsell? right)
	{
		return !(left == right);
	}
}
