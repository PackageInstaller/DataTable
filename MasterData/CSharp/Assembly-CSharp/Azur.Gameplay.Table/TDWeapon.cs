using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWeapon
{
	public int rowOffset;

	public int id => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("weapon", TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("weapon", TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetVString(rowOffset, 2));

	public int type => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 3);

	public int rarity => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 4);

	public int attribute => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 5);

	public int weaponSkill => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 6);

	public int weaponDefault => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 7);

	public int weaponExp => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 8);

	public int avatarCount => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 9);

	public List<List<string>> avatar => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetVString(rowOffset, 10));

	public int avatarMark => TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetInt(rowOffset, 11);

	public string[] avatarTexture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWeaponTable, TDWeapon, int>.GetInstance().GetVString(rowOffset, 12));

	public List<List<string>> GetAvatar()
	{
		return avatar;
	}

	public static bool operator ==(TDWeapon left, TDWeapon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWeapon left, TDWeapon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWeapon? left, TDWeapon? right)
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

	public static bool operator !=(TDWeapon? left, TDWeapon? right)
	{
		return !(left == right);
	}
}
