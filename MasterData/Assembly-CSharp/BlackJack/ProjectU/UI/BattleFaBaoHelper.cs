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
		return GameStaticVar.gamePlayer._0024cRd();
	}

	public static bool IsFaBaoFunctionOpen()
	{
		bool result = false;
		if (BattleStaticVar.mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = BattleStaticVar.mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				result = GameStaticVar.gamePlayer._0024OnD(configDataBattleSceneInfo.ID);
			}
		}
		return result;
	}

	public static bool IsBattleEquippedAnyFaBao()
	{
		if (!(BattleStaticVar.mainBattle._0024IqC(BattleStaticVar.hostTeamControllerId) is BattleTeamPlayer battleTeamPlayer))
		{
			return false;
		}
		return battleTeamPlayer._0024lIA().Any();
	}

	public static bool IsHaveEmptyFaBaoSlot()
	{
		bool result = false;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024NnD(carrySlot.SlotId) && GameStaticVar.gamePlayer._0024onD(carrySlot.SlotId) == 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool TryGetFaBaoEquipSlotId(IFaBaoActor _1, ref int _1)
	{
		bool result = false;
		int num = _1._0024vjC();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024NnD(carrySlot.SlotId) && GameStaticVar.gamePlayer._0024onD(carrySlot.SlotId) == num)
			{
				result = true;
				_1 = carrySlot.SlotId;
				break;
			}
		}
		return result;
	}

	public static bool IsFaBaoEquipped(IFaBaoActor _1)
	{
		int _2 = -1;
		return TryGetFaBaoEquipSlotId(_1, ref _2);
	}

	public static int GetFaBaoEquipSlotId(IFaBaoActor _1)
	{
		int _2 = -1;
		TryGetFaBaoEquipSlotId(_1, ref _2);
		return _2;
	}

	public static int GetBestSlotId4FaBao()
	{
		int result = -1;
		int num = int.MinValue;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024NnD(carrySlot.SlotId) && GameStaticVar.gamePlayer._0024onD(carrySlot.SlotId) == 0 && num < carrySlot.SlotRatio)
			{
				num = carrySlot.SlotRatio;
				result = carrySlot.SlotId;
			}
		}
		return result;
	}

	public static bool TryGetFaBaoActorWithSlotId(int _1, out BattleActorFaBao _1)
	{
		_1 = null;
		BattleTeamBase battleTeamBase = BattleStaticVar.mainBattle._0024IqC(BattleStaticVar.hostTeamControllerId);
		if (battleTeamBase == null)
		{
			return false;
		}
		int num = battleTeamBase._0024TiA(_1);
		if (!(battleTeamBase is BattleTeamPlayer battleTeamPlayer))
		{
			return false;
		}
		_1 = battleTeamPlayer._0024KIA(num);
		return true;
	}

	public static int GetUnLockSlotCount()
	{
		int num = 0;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(GetFabaoCarryId()).CarrySlots)
		{
			if (GameStaticVar.gamePlayer._0024NnD(carrySlot.SlotId))
			{
				num++;
			}
		}
		return num;
	}

	public static string GetFaBaoDescription(IFaBaoActor _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		_1._0024XjC(out var _2, out var _);
		if (_2 != null)
		{
			stringBuilder.Append(ConfigDataUtils._0024kGb(_2.SkillDescStrKey));
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024AKd();
		new List<FaBaoSoulSlotInfo>();
		foreach (int soulSlot in configDataFaBaoInfo.SoulSlots)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024ZjC(soulSlot, out var _4);
			if (faBaoSoulSlotInfo != null && (_4 == FaBaoSoulType.FaBaoSoulType_Linbao || faBaoSoulSlotInfo.LinbaoId != 0) && ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(faBaoSoulSlotInfo.LinbaoId) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSoulSlotInfo.LinbaoId);
				if (configDataItemInfo != null)
				{
					stringBuilder.AppendFormat("\n\n[{0}]{1}", ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024kGb(configDataItemInfo.ItemDescStrKey));
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetFaBaoDescription(ICommonActorCompFaBao _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		_1._0024XjC(out var _2, out var _);
		if (_2 != null)
		{
			stringBuilder.Append(ConfigDataUtils._0024kGb(_2.SkillDescStrKey));
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024QjC();
		new List<FaBaoSoulSlotInfo>();
		foreach (int soulSlot in configDataFaBaoInfo.SoulSlots)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024ZjC(soulSlot, out var _4);
			if (faBaoSoulSlotInfo != null && (_4 == FaBaoSoulType.FaBaoSoulType_Linbao || faBaoSoulSlotInfo.LinbaoId != 0) && ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(faBaoSoulSlotInfo.LinbaoId) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(faBaoSoulSlotInfo.LinbaoId);
				if (configDataItemInfo != null)
				{
					stringBuilder.AppendFormat("\n\n[{0}]{1}", ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024kGb(configDataItemInfo.ItemDescStrKey));
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static void DebugLogError(string _1)
	{
	}

	public static bool IsCustomFabaoBattleType()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		return gamePlayer._0024IFd(BattleStaticVar.battleType)?._0024yFd(BattleStaticVar.battleType) ?? false;
	}
}
