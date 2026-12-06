using System;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public abstract class DungeonContext_battleStatisticListener : IDisposable
{
	public DungeonContext LC;

	public EnumBattleStatisticListenerType StatisticType;

	public int BaseData = -1;

	public abstract void Dispose();

	public abstract int GetValue();

	public virtual void Init(int in_addedParam)
	{
		BaseData = in_addedParam;
	}

	public virtual void UpdateMe()
	{
	}
}
