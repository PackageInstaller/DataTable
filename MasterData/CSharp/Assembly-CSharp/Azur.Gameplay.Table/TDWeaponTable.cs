using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWeaponTable : TDBaseTable<TDWeaponTable, TDWeapon, int>
{
	protected override string tableName => "weapon";

	protected override string fingerprint => "483eac1f16abe1b665efdcf2f7bb9ab0";

	protected override void ClearExtend()
	{
	}

	protected override TDWeapon OnGenData(TDWeapon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "type", 3 },
			{ "rarity", 4 },
			{ "attribute", 5 },
			{ "weaponSkill", 6 },
			{ "weaponDefault", 7 },
			{ "weaponExp", 8 },
			{ "avatarCount", 9 },
			{ "avatar", 10 },
			{ "avatarMark", 11 },
			{ "avatarTexture", 12 }
		};
	}
}
