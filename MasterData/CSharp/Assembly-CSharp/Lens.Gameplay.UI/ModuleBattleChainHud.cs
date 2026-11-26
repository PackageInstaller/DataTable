using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleBattleChainHud : ModuleBattleChainHudBase
{
	protected class Const
	{
		public static string go_heroIcon1 = "go_heroIcon1";

		public static string go_heroIcon2 = "go_heroIcon2";

		public static string go_heroIcon3 = "go_heroIcon3";

		public static string img_heroIcon1 = "img_heroIcon1";

		public static string img_heroIcon2 = "img_heroIcon2";

		public static string img_heroIcon3 = "img_heroIcon3";

		public static string go_heroIcon1_main = "go_heroIcon1_main";

		public static string go_heroIcon2_main = "go_heroIcon2_main";

		public static string go_heroIcon3_main = "go_heroIcon3_main";

		public static string img_heroIcon1_main = "img_heroIcon1_main";

		public static string img_heroIcon2_main = "img_heroIcon2_main";

		public static string img_heroIcon3_main = "img_heroIcon3_main";
	}

	protected override bool ShouldHandlePlayerNum(int playerNum)
	{
		return playerNum > 2;
	}

	protected override int GetImageCacheCount()
	{
		return 3;
	}

	protected override string GetTimerKey()
	{
		return "ModuleBattleChainHud";
	}

	protected override void ResetHeroIcons()
	{
		bind.SetBool(Const.go_heroIcon1, val: false);
		bind.SetBool(Const.go_heroIcon2, val: false);
		bind.SetBool(Const.go_heroIcon3, val: false);
	}

	protected override void RefreshHeroIcons(MonsterData monsterData)
	{
		List<MonsterData.BreakCombinePlayerInfo> breakCombineTriggeredPlayers = monsterData.GetBreakCombineTriggeredPlayers();
		SetHeroIcon(0, breakCombineTriggeredPlayers, Const.go_heroIcon1, Const.img_heroIcon1, Const.img_heroIcon1_main);
		SetHeroIcon(1, breakCombineTriggeredPlayers, Const.go_heroIcon2, Const.img_heroIcon2, Const.img_heroIcon2_main);
		SetHeroIcon(2, breakCombineTriggeredPlayers, Const.go_heroIcon3, Const.img_heroIcon3, Const.img_heroIcon3_main);
	}

	protected override void RefreshHeroIconAt(int index, List<MonsterData.BreakCombinePlayerInfo> players)
	{
		switch (index)
		{
		case 0:
			SetHeroIcon(0, players, Const.go_heroIcon1, Const.img_heroIcon1, Const.img_heroIcon1_main);
			break;
		case 1:
			SetHeroIcon(1, players, Const.go_heroIcon2, Const.img_heroIcon2, Const.img_heroIcon2_main);
			break;
		case 2:
			SetHeroIcon(2, players, Const.go_heroIcon3, Const.img_heroIcon3, Const.img_heroIcon3_main);
			break;
		}
	}
}
