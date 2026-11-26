using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("监测血量减少")]
public class TAccumulatedBloodChangeElementParams : TElementParams
{
	public enum EAccumulateCamp
	{
		[Label("全部")]
		All,
		[Label("己方")]
		Self,
		[Label("敌方")]
		Enemy
	}

	public enum ETriggerType
	{
		[Description("阈值触发：血量变化达到设定值时触发一次")]
		Threshold,
		[Description("时间触发：按固定间隔时间触发")]
		TimeInterval
	}

	public enum EClearElementType
	{
		[Description("切换英雄时清除元素")]
		SwitchHeroClearElement = 1,
		[Description("脱战时清除元素")]
		ExitBattleClearElement
	}

	public enum EClearCountType
	{
		[Description("切换英雄时清除累计血量")]
		SwitchHeroClearCount = 1,
		[Description("脱战时清除累计血量")]
		ExitBattleClearCount
	}

	public enum InjectTargetType
	{
		[Description("自身")]
		Self = 0,
		[Description("当前英雄")]
		ControllingHero = 1,
		[Description("前台宠物")]
		ControllingPet = 2,
		[Description("玩家所有角色（不包括联机玩家）")]
		AllHero = 3,
		[Description("玩家所有宠物和友方奇波（不包括联机玩家和巢穴NPC）")]
		AllPet = 4,
		[Description("自带宠物")]
		SelfPet = 8,
		[Description("宠物")]
		Pet = 9,
		[Description("玩家")]
		Player = 15,
		[Description("所有玩家的所有角色（包括联机玩家）")]
		AllyHero = 16,
		[Description("所有敌方单位")]
		AllEnemies = 19
	}

	[Label("需要触发的子元素")]
	public List<TElementParams> autoInjectElementDataList = new List<TElementParams>();

	public EAccumulateCamp accumulateCamp;

	public int time;

	[Label("触发类型")]
	public ETriggerType triggerType;

	[Label("触发间隔(毫秒)")]
	public int timeInterval;

	[Label("触发阈值")]
	public int thresholdFormulaId;

	[Label("保护时长")]
	public int protectDuration;

	public List<EClearElementType> clearElementTypes = new List<EClearElementType>();

	public List<EClearCountType> clearCountTypes = new List<EClearCountType>();

	public InjectTargetType injectTargetType;

	public override EElementType EElementType => EElementType.AccumulatedBloodChange;

	public override Type RuntimeType => typeof(AccumulatedBloodChangeElement);
}
