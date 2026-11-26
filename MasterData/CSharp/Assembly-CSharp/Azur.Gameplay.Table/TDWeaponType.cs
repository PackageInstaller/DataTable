using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWeaponType
{
	public int rowOffset;

	public int id => TDBaseTable<TDWeaponTypeTable, TDWeaponType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("weapon_type", TDBaseTable<TDWeaponTypeTable, TDWeaponType, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDWeaponType left, TDWeaponType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWeaponType left, TDWeaponType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWeaponType? left, TDWeaponType? right)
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

	public static bool operator !=(TDWeaponType? left, TDWeaponType? right)
	{
		return !(left == right);
	}
}
