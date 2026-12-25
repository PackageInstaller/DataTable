using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoHelper
{
	private static int GetFabaoCarryId()
	{
		return GameStaticVar.gamePlayer._0024ixd();
	}

	public static bool IsFaBaoFunctionOpen()
	{
		bool result = false;
		if (BattleStaticVar.mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = BattleStaticVar.mainBattle._0024ied();
			if (configDataBattleSceneInfo != null)
			{
				result = GameStaticVar.gamePlayer._0024GTD(configDataBattleSceneInfo.ID);
			}
		}
		return result;
	}

	public static bool IsBattleEquippedAnyFaBao()
	{
		if (!(BattleStaticVar.mainBattle._0024LVC(BattleStaticVar.hostTeamControllerId) is BattleTeamPlayer battleTeamPlayer))
		{
			return false;
		}
		return battleTeamPlayer._0024WIA().Any();
	}

	public static bool IsHaveEmptyFaBaoSlot()
	{
		bool result = false;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024FTD(carrySlot.SlotId) && GameStaticVar.gamePlayer._0024gTD(carrySlot.SlotId) == 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool TryGetFaBaoEquipSlotId(IFaBaoActor p1, ref int p2)
	{
		bool result = false;
		int num = p1._0024qOC();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024FTD(carrySlot.SlotId) && GameStaticVar.gamePlayer._0024gTD(carrySlot.SlotId) == num)
			{
				result = true;
				p2 = carrySlot.SlotId;
				break;
			}
		}
		return result;
	}

	public static bool IsFaBaoEquipped(IFaBaoActor p1)
	{
		int p2 = -1;
		return TryGetFaBaoEquipSlotId(p1, ref p2);
	}

	public static int GetFaBaoEquipSlotId(IFaBaoActor p1)
	{
		int p2 = -1;
		TryGetFaBaoEquipSlotId(p1, ref p2);
		return p2;
	}

	public static int GetBestSlotId4FaBao()
	{
		int result = -1;
		int num = int.MinValue;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024FTD(carrySlot.SlotId) && GameStaticVar.gamePlayer._0024gTD(carrySlot.SlotId) == 0 && num < carrySlot.SlotRatio)
			{
				num = carrySlot.SlotRatio;
				result = carrySlot.SlotId;
			}
		}
		return result;
	}

	public static bool TryGetFaBaoActorWithSlotId(int p1, out BattleActorFaBao p2)
	{
		p2 = null;
		BattleTeamBase battleTeamBase = BattleStaticVar.mainBattle._0024LVC(BattleStaticVar.hostTeamControllerId);
		if (battleTeamBase == null)
		{
			return false;
		}
		int p3 = battleTeamBase._0024fIA(p1);
		if (!(battleTeamBase is BattleTeamPlayer battleTeamPlayer))
		{
			return false;
		}
		p2 = battleTeamPlayer._0024wIA(p3);
		return true;
	}

	public static int GetUnLockSlotCount()
	{
		int num = 0;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024FTD(carrySlot.SlotId))
			{
				num++;
			}
		}
		return num;
	}

	public static string GetFaBaoDescription(IFaBaoActor p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		p1._0024SOC(out var p2, out var _);
		if (p2 != null)
		{
			stringBuilder.Append(ConfigDataUtils._0024Shb(p2.SkillDescStrKey));
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		new List<FaBaoSoulSlotInfo>();
		foreach (int soulSlot in configDataFaBaoInfo.SoulSlots)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = p1._0024UOC(soulSlot, out var p4);
			if (faBaoSoulSlotInfo != null && (p4 == FaBaoSoulType.FaBaoSoulType_Linbao || faBaoSoulSlotInfo.LinbaoId != 0) && ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(faBaoSoulSlotInfo.LinbaoId) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSoulSlotInfo.LinbaoId);
				if (configDataItemInfo != null)
				{
					stringBuilder.AppendFormat("\n\n[{0}]{1}", ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024Shb(configDataItemInfo.ItemDescStrKey));
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetFaBaoDescription(ICommonActorCompFaBao p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		p1._0024SOC(out var p2, out var _);
		if (p2 != null)
		{
			stringBuilder.Append(ConfigDataUtils._0024Shb(p2.SkillDescStrKey));
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024LOC();
		new List<FaBaoSoulSlotInfo>();
		foreach (int soulSlot in configDataFaBaoInfo.SoulSlots)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = p1._0024UOC(soulSlot, out var p4);
			if (faBaoSoulSlotInfo != null && (p4 == FaBaoSoulType.FaBaoSoulType_Linbao || faBaoSoulSlotInfo.LinbaoId != 0) && ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(faBaoSoulSlotInfo.LinbaoId) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSoulSlotInfo.LinbaoId);
				if (configDataItemInfo != null)
				{
					stringBuilder.AppendFormat("\n\n[{0}]{1}", ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024Shb(configDataItemInfo.ItemDescStrKey));
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static void DebugLogError(string p1)
	{
	}

	public static bool IsCustomFabaoBattleType()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		return gamePlayer._0024nld(BattleStaticVar.battleType)?._0024CLd(BattleStaticVar.battleType) ?? false;
	}
}
