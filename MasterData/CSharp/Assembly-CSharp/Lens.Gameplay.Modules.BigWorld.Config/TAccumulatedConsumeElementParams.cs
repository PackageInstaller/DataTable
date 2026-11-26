using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("检测调谐变动")]
public class TAccumulatedConsumeElementParams : TElementParams
{
	public enum EConsumeEClearType
	{
		SwitchHeroClearCount,
		DeadClearCount,
		BattleEndClearCount,
		SwitchHeroClearElement,
		BattleEndClearElement
	}

	public enum EConsumeEffectType
	{
		[Description("注入元素")]
		InjectElement,
		[Description("释放技能")]
		CastSkill
	}

	[Serializable]
	public struct AccumulatedConsumeCondition
	{
		[Label("条件类型")]
		public int conditionParam1;

		public int conditionParam2;

		public int conditionParam3;

		public int conditionParam4;
	}

	[Serializable]
	public class ConsumeElementEffect
	{
		[Label("效果类型")]
		public EConsumeEffectType effectType;

		[Label("效果目标")]
		public ETriggerEffectTargetType targetType;

		public int param1;

		public int param2;

		public int param3;

		public int param4;

		public int param5;

		public bool bParam1;

		public bool bParam2;

		public bool bParam3;

		public string strParam1;

		public float fParam1;

		public TElementParams targetElement;

		public bool considerInterrupt;

		public List<ESkillSlotType> canInterruptSkillSlotTypes = new List<ESkillSlotType>();
	}

	public enum EAccumulatedCountType
	{
		[Label("消耗")]
		Consume,
		[Label("获得")]
		Add
	}

	[Label("引爆时间")]
	public int time;

	[Label("按元素类型记录")]
	public bool recordByElementType = true;

	[Label("元素属性类型ID(多选)")]
	public EEntityElementalType recorderDamageElementalType = EEntityElementalType.None;

	[Label("允许注入的对象类型")]
	public EEntityType allowEntityType = EEntityType.Player;

	[Label("清除类型")]
	public List<EConsumeEClearType> clearTypes = new List<EConsumeEClearType>();

	[Label("是否消耗调谐触发效果")]
	public bool isConsumeCount;

	[Label("计数逻辑类型")]
	public EElementTriggerConditionType countConditionType;

	[Label("计数条件")]
	public List<AccumulatedConsumeCondition> countConditionList = new List<AccumulatedConsumeCondition>();

	[Label("消耗调谐数量")]
	public int consumeCount;

	[Label("和调谐数量的逻辑类型")]
	public EElementTriggerConditionType conditionWithCount;

	[Label("触发逻辑类型")]
	public EElementTriggerConditionType effectConditionType;

	[Label("触发效果条件")]
	public List<AccumulatedConsumeCondition> effectConditionList = new List<AccumulatedConsumeCondition>();

	[Label("触发效果列表")]
	public List<ConsumeElementEffect> effectList = new List<ConsumeElementEffect>();

	[Label("监听的调谐变化类型")]
	public EAccumulatedCountType countType;

	public override EElementType EElementType => EElementType.AccumulatedConsume;

	public override Type RuntimeType => typeof(AccumulatedConsumeElement);
}
