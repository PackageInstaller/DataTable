using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("Dot伤害")]
public class TDotDamageElementParams : TDamageElementParams
{
	public enum EDotType
	{
		[Description("中毒")]
		Poisoning,
		[Description("灼烧")]
		Burn,
		[Description("流血")]
		Bleeding,
		[Description("诅咒")]
		Curse
	}

	public enum EDotTimeType
	{
		None,
		[Description("倒计时触发")]
		TimerEvent,
		[Description("循环倒计时触发")]
		LoopTimeEvent
	}

	public EDotType dotType;

	public uint timeInterval;

	public EDotTimeType dotTimeType;

	public int time;

	public int executeCount;

	public bool startExecute;

	public List<int> endDamageFunctionParams;

	public int endDamageFunctionId;

	public List<ElementEffect> hitElementEffects = new List<ElementEffect>();

	public override EElementType EElementType => EElementType.DotDamageElement;

	public override Type RuntimeType => typeof(DotDamageElement);
}
