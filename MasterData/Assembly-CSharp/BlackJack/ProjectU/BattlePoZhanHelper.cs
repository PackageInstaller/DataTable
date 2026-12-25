using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU;

public static class BattlePoZhanHelper
{
	public static void UpdatePoZhanEffect(BattleSceneActor p1, BattleActorInfo p2)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing || !p1 || !p1.IsVisible)
		{
			return;
		}
		List<ActorBufBase> list = p1.BattleActorInfo.BattleActor._0024LhC();
		if (list == null)
		{
			Debug.LogError("bufList==null");
			return;
		}
		foreach (ActorBufBase item in list)
		{
			if (item.Config.Categories.ContainsForBufCategory(BufCategory.BufCategory_PoZhan))
			{
				HandlePoZhanBuff(item, p1, p2);
			}
		}
	}

	private static void HandlePoZhanBuff(ActorBufBase p1, BattleSceneActor p2, BattleActorInfo p3)
	{
		if (p1 != null)
		{
			bool flag = false;
			p2.ShowOrHideBuffEffect(p2: p1._0024Ul(FightLogicFlag.FightLogicFlag_AlwaysShowPoZhan) || (p3 != null && p1._0024bl()._0024wgC() == p3.ActorId), p1: p1._0024WK());
		}
	}
}
