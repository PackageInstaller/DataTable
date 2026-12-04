using CSnap.Client;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public struct RoleSkinShow
{
	public int roleSkinId;

	public int weaponSkinId;

	public int weaponVariantId;

	public int RoleId => PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinId)?.RoleId ?? 0;

	public RoleSkinShow(SC_TakeOnRoleSkinShow msg)
	{
		roleSkinId = msg.RoleSkinId;
		weaponSkinId = msg.WeaponSkinId;
		weaponVariantId = msg.WeaponVariantSkinId;
	}

	public RoleSkinShow(UserSkinShowData data)
	{
		roleSkinId = data.RoleSkinId;
		weaponSkinId = data.WeaponSkinId;
		weaponVariantId = data.WeaponVariantSkinId;
	}
}
