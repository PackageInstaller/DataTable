using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("选择元素")]
public class TConditionalSelectionElementParams : TElementParams
{
	[Serializable]
	public class ConditionalSelectionData
	{
		public EElementTriggerConditionType conditionType;

		public List<TTriggerElementParams.TriggerElementCondition> triggerConditionList = new List<TTriggerElementParams.TriggerElementCondition>();

		public List<ConditionalSelectionEffect> triggerEffectList = new List<ConditionalSelectionEffect>();

		public int selectionParam1;
	}

	[Serializable]
	public class ConditionalSelectionEffect
	{
		public TElementParams targetElement;
	}

	public enum EConditionalSelectionType
	{
		Conditional,
		Probability
	}

	[Label("触发数据")]
	public List<ConditionalSelectionData> triggerDataList = new List<ConditionalSelectionData>();

	[Label("触发类型")]
	public EConditionalSelectionType conditionalSelectionType;

	[Label("持续时间")]
	public float lastTime;

	public override EElementType EElementType => EElementType.ConditionalSelectionElement;

	public override Type RuntimeType => typeof(ConditionalSelectionElement);
}
