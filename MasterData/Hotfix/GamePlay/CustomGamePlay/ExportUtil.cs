using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ExportUtil
{
	public static BaseFireLogicComponent GetWeaponCurrentFireLogic(Entity wpEntity)
	{
		return WeaponFireUtil.GetWeaponCurrentFireLogic(wpEntity);
	}

	public static ClipDataComponent GetWeaponClipComponent(World world, Entity wpEntity)
	{
		return WeaponFireUtil.GetWeaponClipComponent(world, wpEntity);
	}

	public static int GetRandomWeaponFireTrackAssetId(World world, EWeaponUpperAdditiveStateType weaponUpperAdditiveState, uint weaponId, bool isTp, bool isSmoke, LRWeaponType lrWeaponType)
	{
		return WeaponFireUtil.GetRandomWeaponFireTrackAssetId(world, weaponUpperAdditiveState, weaponId, isTp, isSmoke, lrWeaponType);
	}
}
