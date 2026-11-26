using System;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class PreloadSkillStrategy : ResStrategyModule
{
	public enum PreloadSkillStrategyProperty
	{
		PreloadStatePriority,
		LoadPercent,
		PreloadAllAsset,
		PreloadMount,
		PreloadFlyMount,
		PreloadBullet,
		PreloadSummoned,
		HitEffectCount,
		EffectCount,
		PreloadEffect,
		CreateEntityAfterEffectLoaded,
		CreateAnimAfterEffectLoaded,
		PreloadBeHitAnimation
	}

	public int preloadPriority => GetValue<int>(0);

	public float LoadPercent => Math.Clamp(GetValue<float>(1), 0f, 1f);

	public bool PreloadAllAsset => GetValue<int>(2) == 1;

	public bool PreloadMount => GetValue<int>(3) == 1;

	public bool PreloadFlyMount => GetValue<int>(4) == 1;

	public bool PreloadBullet => GetValue<int>(5) == 1;

	public bool PreloadSummoned => GetValue<int>(6) == 1;

	public bool PreloadEffect => GetValue<int>(9) == 1;

	public int HitEffectCount => GetValue<int>(7);

	public int EffectCount => GetValue<int>(8);

	public bool IsWaitEffectLoaded => GetValue<int>(10) == 1;

	public bool IsWaitAnimLoaded => GetValue<int>(11) == 1;

	public bool PreloadBeHitAnimation => GetValue<int>(12) == 1;

	public override void InitProperty()
	{
		AddChangeProperty(0, 2, 1, 0, "预加载优先级");
		AddChangeProperty(1, 1f, 1f, 1f, "预加载比例");
		AddChangeProperty(2, 0, 1, 1, "动画和特效全加载开关");
		AddChangeProperty(3, 0, 1, 1, "预加载编队内坐骑");
		AddChangeProperty(4, 0, 0, 1, "预加载编队内飞行坐骑");
		AddChangeProperty(5, 0, 1, 1, "预加载子弹");
		AddChangeProperty(6, 0, 1, 1, "预加载召唤物");
		AddChangeProperty(8, 1, 1, 1, "技能特效预加载数量");
		AddChangeProperty(7, 1, 3, 3, "受击特效预加载数量");
		AddChangeProperty(9, 0, 1, 1, "预加载特效");
		AddChangeProperty(10, 0, 0, 0, "实体创建是否等待特效创建完成");
		AddChangeProperty(11, 0, 0, 0, "实体创建是否等待动作创建完成");
		AddChangeProperty(12, 0, 0, 1, "受击动作预加载");
	}
}
