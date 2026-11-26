using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Modules.BigWorld;

public static class WeaponSkinHelper
{
	public static int GetWeaponSkinId(AliveData aliveData)
	{
		if (aliveData.entityType != EEntityType.Hero)
		{
			return 0;
		}
		if (Macro.IsBattleSimulator)
		{
			return GetWeaponSkinIdFromSimulator(aliveData.configId);
		}
		return GameUtil.GetWeaponClothIdByUUID(aliveData.UUID);
	}

	public static string GetWeaponSkinReplaceWeaponPath(AliveData aliveData)
	{
		if (Macro.IsBattleSimulator)
		{
			return GetSimulateWeaponSkinAvatarList(aliveData);
		}
		return GameUtil.GetReplaceWeaponPathByUUID(aliveData.UUID);
	}

	public static void GetWeaponPathList(AliveData aliveData, int weaponId, List<string> weaponPathList, bool needMainHeroRelace = true)
	{
		weaponPathList.Clear();
		TDWeapon data = TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(weaponId);
		List<List<string>> avatar = data.GetAvatar();
		for (int i = 0; i < avatar.Count; i++)
		{
			weaponPathList.Add(avatar.get_Item(i).get_Item(0));
		}
		if (!needMainHeroRelace || !GameUtil.IsMainHero(aliveData.configId) || !IsHeroDefaultWeapon(aliveData, weaponId))
		{
			return;
		}
		string weaponSkinReplaceWeaponPath = GetWeaponSkinReplaceWeaponPath(aliveData);
		if (weaponSkinReplaceWeaponPath != null && data.avatarMark != 0)
		{
			if (data.avatarMark <= weaponPathList.Count)
			{
				weaponPathList.set_Item(data.avatarMark - 1, weaponSkinReplaceWeaponPath);
			}
			else
			{
				MJLog.LogError("武器皮肤替换路径索引超出范围");
			}
		}
	}

	private static bool IsHeroDefaultWeapon(AliveData aliveData, int weaponId)
	{
		if (aliveData.entityType != EEntityType.Hero)
		{
			return false;
		}
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(aliveData.UUID, aliveData.configId));
		if (data != null)
		{
			return data.weaponDefault == weaponId;
		}
		return false;
	}

	private static int GetWeaponSkinIdFromSimulator(int configId)
	{
		if (AzurWorld.playerMgr.myPlayerUnitAdapter is SimulatorPlayerUnitAdapter { isCustom: not false })
		{
			foreach (TeamHeroData value in BattleSimulatorManager.instance.battleTeam.currentTeam.Values)
			{
				if (configId == value.id)
				{
					return value.weaponSkinId;
				}
			}
		}
		return 0;
	}

	public static string GetSimulateWeaponSkinAvatarList(AliveData aliveData)
	{
		int weaponSkinIdFromSimulator = GetWeaponSkinIdFromSimulator(aliveData.configId);
		if (weaponSkinIdFromSimulator == 0)
		{
			return null;
		}
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(weaponSkinIdFromSimulator);
		if (data == null || data.id == 0)
		{
			return null;
		}
		if (GameUtil.GetSexByHeroId(aliveData.configId) == EPlayerSexType.Male)
		{
			return data.weaponAvatarM.get_Item(0).get_Item(0);
		}
		return data.weaponAvatarF.get_Item(0).get_Item(0);
	}
}
