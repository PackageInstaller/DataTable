namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class FightingUIResStrategy : ResStrategyModule
{
	public enum EFightUIResStrategyProperty
	{
		HEAD_INFO_BAR_NORMAL_COUNT,
		HEAD_INFO_BAR_KIBO_COUNT,
		BUFF_INFO_COUNT,
		STACK_INFO_COUNT,
		STACK_EFFECT_COUNT,
		BUFF_HUD_COUNT,
		IS_PRELOAD_FLOATINGBAR,
		IS_PRELOAD_STACK_EFFECT,
		DamageTextClearTime
	}

	public int StackEffectPreload => GetValue<int>(4);

	public int BuffHudPreload => GetValue<int>(5);

	public bool IsPreloadFloatingBar => GetValue<int>(6) == 1;

	public bool IsPreloadStackEffect => GetValue<int>(7) == 1;

	public int DamageTextClearTime => GetValue<int>(8);

	public override void InitProperty()
	{
		AddChangeProperty(0, 0, 3, 5, "大世界头顶信息预加载数量");
		AddChangeProperty(0, 0, 1, 2, "大世界精英头顶信息预加载数量");
		AddChangeProperty(1, 0, 3, 5, "奇波对战头顶信息预加载数量");
		AddChangeProperty(2, 0, 3, 5, "Buff信息预加载数量");
		AddChangeProperty(3, 0, 3, 5, "Stack信息预加载数量");
		AddChangeProperty(4, 0, 1, 3, "调谐跳字预加载数量");
		AddChangeProperty(5, 0, 1, 1, "Buff跳字预加载数量");
		AddChangeProperty(6, 0, 0, 0, "是否预加载血条");
		AddChangeProperty(7, 0, 1, 1, "是否预加载跳字");
		AddChangeProperty(8, 30, 60, 120, "伤害跳字缓存时长");
	}

	public int GetPreloadCount(int type)
	{
		return GetValue<int>(type);
	}
}
