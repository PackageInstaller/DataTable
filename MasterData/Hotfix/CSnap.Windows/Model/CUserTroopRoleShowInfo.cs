using System.Collections.Generic;
using ProtoObject;

namespace Model;

public struct CUserTroopRoleShowInfo(UserTroopRoleShowInfoBase troop)
{
	public int cfgId = troop.CfgId;

	public int level = troop.Level;

	public int star = troop.Star;

	public int skinId = ((troop.RoleSkin != null) ? troop.RoleSkin.Id : 0);

	public bool isBroken = troop.RoleSkin != null && troop.RoleSkin.IsBreaking;

	public int weaponSkinId = ((troop.WeaponSkin != null) ? troop.WeaponSkin.Id : 0);

	public WeaponSkinData weaponSkinData = ModelFacade4All.GetModel<ModelSkin>().WeaponSkinShow2WeaponSkinData(troop.WeaponSkin);

	public int weaponSkinId2nd = ((troop.SecondaryWeaponSkin != null) ? troop.SecondaryWeaponSkin.Id : 0);

	public Dictionary<int, int> avatarDecorationWear = new Dictionary<int, int>(troop.AvatarDecorationWear);
}
