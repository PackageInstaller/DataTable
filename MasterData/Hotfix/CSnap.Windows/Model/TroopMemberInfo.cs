using System.Collections.Generic;
using ProtoObject;

namespace Model;

public class TroopMemberInfo
{
	public int id;

	public int level;

	public int star;

	public int skinId;

	public bool isBroken;

	public WeaponSkinData weaponData;

	public int weaponSkinId_1;

	public int weaponSkinId_2;

	public Dictionary<int, int> avatar;

	public TroopMemberInfo(UserTroopRoleShowInfoBase info)
	{
		id = info.CfgId;
		level = info.Level;
		star = info.Star;
		skinId = ((info.RoleSkin != null) ? info.RoleSkin.Id : 0);
		isBroken = info.RoleSkin != null && info.RoleSkin.IsBreaking;
		weaponSkinId_1 = ((info.WeaponSkin != null) ? info.WeaponSkin.Id : 0);
		weaponSkinId_2 = ((info.SecondaryWeaponSkin != null) ? info.SecondaryWeaponSkin.Id : 0);
		weaponData = ModelFacade4All.GetModel<ModelSkin>().WeaponSkinShow2WeaponSkinData(info.WeaponSkin);
		avatar = new Dictionary<int, int>(info.AvatarDecorationWear);
	}

	public TroopMemberInfo(UserTroopRoleShowInfo info)
	{
		id = info.CfgId;
		level = info.Level;
		star = info.Star;
		skinId = ((info.RoleSkin != null) ? info.RoleSkin.Id : 0);
		isBroken = info.RoleSkin != null && info.RoleSkin.IsBreaking;
		weaponSkinId_1 = ((info.WeaponSkin != null) ? info.WeaponSkin.Id : 0);
		weaponSkinId_2 = ((info.SecondaryWeaponSkin != null) ? info.SecondaryWeaponSkin.Id : 0);
		weaponData = ModelFacade4All.GetModel<ModelSkin>().WeaponSkin2SkinData(info.WeaponSkin);
		avatar = new Dictionary<int, int>(info.AvatarDecorationWear);
	}
}
