using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Modules.BigWorld;

public static class HeroSkinHelper
{
	public static int GetHeroSkinId(AliveData aliveData)
	{
		if (aliveData == null || aliveData.entityType != EEntityType.Hero)
		{
			return 0;
		}
		return GetHeroSkinId(aliveData.UUID, aliveData.configId);
	}

	public static int GetHeroSkinId(ulong uuid, int configId)
	{
		if (!GameUtil.IsMainHero(configId))
		{
			return 0;
		}
		if (Macro.IsBattleSimulator)
		{
			return GetHeroSkinIdFromSimulator(configId);
		}
		if (uuid == 0L)
		{
			return GetHeroSkinClothIdByHeroId(configId);
		}
		return GetHeroSkinClothIdByUUID(uuid, configId);
	}

	private static int GetHeroSkinClothIdByUUID(ulong uuid, int heroId)
	{
		if (uuid == 0L)
		{
			return 0;
		}
		uint playerId = (uint)DataUtil.GetUuid2PlayerId(uuid);
		AzurPlayerData playerData = AzurWorld.playerMgr.GetPlayerData(playerId);
		if (playerData == null)
		{
			MJLog.LogError("HeroSkinHelper: Player data is null uuid:{0}", uuid);
			return 0;
		}
		return GetHeroSkinClothIdByHeroId(heroId, playerData);
	}

	private static int GetHeroSkinClothIdByHeroId(int heroId, AzurPlayerData playerData = null)
	{
		if (!GameUtil.IsMainHero(heroId))
		{
			return 0;
		}
		List<int> clothesIds = GameUtil.GetClothesIds(playerData);
		if (clothesIds == null || clothesIds.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < clothesIds.Count; i++)
		{
			int num = clothesIds.get_Item(i);
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(num);
			if (data != null && data.id != 0 && data.typeId == 1)
			{
				return num;
			}
		}
		return 0;
	}

	private static int GetHeroSkinIdFromSimulator(int configId)
	{
		if (AzurWorld.playerMgr.myPlayerUnitAdapter is SimulatorPlayerUnitAdapter { isCustom: not false })
		{
			foreach (TeamHeroData value in BattleSimulatorManager.instance.battleTeam.currentTeam.Values)
			{
				if (configId == value.id)
				{
					return value.heroSkinId;
				}
			}
		}
		return 0;
	}

	public static void GetHeroCreateDataFormSimulator(ref HeroCreateData data)
	{
		if (data != null && data.heroConfigId != 0)
		{
			int heroSkinIdFromSimulator = GetHeroSkinIdFromSimulator(data.heroConfigId);
			if (heroSkinIdFromSimulator != 0)
			{
				EPlayerSexType sexByHeroId = GameUtil.GetSexByHeroId(data.heroConfigId);
				data.avatarData = AzurWorld.avatarMgr.GetDefaultData((int)sexByHeroId);
				data.avatarData.SetClothesId(heroSkinIdFromSimulator);
			}
		}
	}

	public static int ComputeSkinSkillId(int heroBattleInfoId, int originalSkillId)
	{
		return heroBattleInfoId * 100 + originalSkillId % 100;
	}

	public static bool IsSkinnedSkill(int heroBattleInfoId, int skinnedSkillId, out int originalSkillId)
	{
		originalSkillId = 0;
		int num = heroBattleInfoId / 100;
		int num2 = skinnedSkillId % 100;
		bool flag = skinnedSkillId / 100 == heroBattleInfoId;
		if (flag)
		{
			originalSkillId = num * 100 + num2;
		}
		return flag;
	}

	public static bool IsSkinActive(int clothingId, int configId)
	{
		return clothingId != configId;
	}
}
