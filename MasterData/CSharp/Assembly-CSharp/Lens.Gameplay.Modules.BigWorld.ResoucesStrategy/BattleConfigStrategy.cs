namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class BattleConfigStrategy : ResStrategyModule
{
	public enum BattleConfigStrategyProperty
	{
		preloadElementConfig,
		elementConfigClearTime,
		skillConfigClearTime,
		bulletConfigClearTime,
		backAnimationConfigClearTime,
		characterCtrlConfigClearTime,
		fsmConfigClearTime,
		mountCtrlConfigClearTime,
		SkillTextureClearTime,
		graphAssetsClearTime
	}

	public bool preloadElementConfig
	{
		get
		{
			if (!GetValue<bool>(0))
			{
				return Macro.IsBattleSimulator;
			}
			return true;
		}
	}

	public float elementConfigClearTime => GetValue<float>(1);

	public float skillConfigClearTime => GetValue<float>(2);

	public float bulletConfigClearTime => GetValue<float>(3);

	public float backAnimationConfigClearTime => GetValue<float>(4);

	public float characterCtrlConfigClearTime => GetValue<float>(5);

	public float fsmConfigClearTime => GetValue<float>(6);

	public float mountCtrlConfigClearTime => GetValue<float>(7);

	public float SkillTextureClearTime => GetValue<float>(8);

	public float graphAssetsClearTime => GetValue<float>(9);

	public override void InitProperty()
	{
		AddChangeProperty(0, low: false, mid: true, high: true, "预加载元素配置");
		AddChangeProperty(1, 30f, 60f, 90f, "元素配置缓存时长");
		AddChangeProperty(2, 20f, 40f, 40f, "技能配置缓存时长");
		AddChangeProperty(3, 20f, 40f, 40f, "子弹配置缓存时长");
		AddChangeProperty(4, 20f, 40f, 40f, "自定义动画烘焙数据");
		AddChangeProperty(5, 20f, 40f, 40f, "角色配置缓存时长");
		AddChangeProperty(6, 20f, 40f, 40f, "fsm配置缓存时长");
		AddChangeProperty(7, 20f, 40f, 40f, "坐骑配置缓存时长");
		AddChangeProperty(8, 20f, 40f, 40f, "技能贴图缓存时长");
		AddChangeProperty(9, 20f, 40f, 40f, "行为树缓存时长");
	}
}
