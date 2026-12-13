using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU;

public static class BattlePoZhanHelper
{
	public static void UpdatePoZhanEffect(BattleSceneActor _1, BattleActorInfo _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing || !_1 || !_1.IsVisible)
		{
			return;
		}
		List<ActorBufBase> list = _1.BattleActorInfo.BattleActor._0024PgC();
		if (list == null)
		{
			Debug.LogError("bufList==null");
			return;
		}
		foreach (ActorBufBase item in list)
		{
			if (item.Config.Categories.ContainsForBufCategory(BufCategory.BufCategory_PoZhan))
			{
				HandlePoZhanBuff(item, _1, _1);
			}
		}
	}

	private static void HandlePoZhanBuff(ActorBufBase _1, BattleSceneActor _1, BattleActorInfo _1)
	{
		if (_1 != null)
		{
			bool flag = false;
			flag = _1._0024Ul(FightLogicFlag.FightLogicFlag_AlwaysShowPoZhan) || (_1 != null && _1._0024bl()._0024AFC() == _1.ActorId);
			_1.ShowOrHideBuffEffect(_1._0024WK(), flag);
		}
	}
}
