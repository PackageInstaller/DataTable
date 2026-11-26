using System;
using System.Collections.Generic;
using System.ComponentModel;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("触发")]
public class TTriggerElementParams : TElementParams
{
	public enum ETriggerEffectType
	{
		[Description("注入元素")]
		InjectElement,
		[Description("释放技能")]
		CastSkill,
		[Description("开关元素")]
		ElementSwitch,
		[Description("出现跳字")]
		ElementText,
		[Description("修改黑板值")]
		SetBlackboard,
		[Description("删除子弹")]
		RemoveBullet
	}

	public enum ETriggerECheckFactionType
	{
		Friendly,
		Enemy
	}

	public enum TriggerConditionType
	{
		Trigger,
		Time,
		Zero,
		Finish
	}

	[Serializable]
	public struct TriggerElementCondition
	{
		[Label("条件类型")]
		public int conditionParam1;

		public int conditionParam2;

		public int conditionParam3;

		public int conditionParam4;

		public List<int> conditionParamList;
	}

	[Serializable]
	public class TriggerElementEffect
	{
		[Label("效果类型")]
		public ETriggerEffectType effectType;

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

	[Label("零点触发部分")]
	public List<TriggerElementEffect> zeroEffectList = new List<TriggerElementEffect>();

	[Label("结束触发部分")]
	public List<TriggerElementEffect> finishEffectList = new List<TriggerElementEffect>();

	[Label("总持续触发次\ufffd?")]
	public int triggerFrequency;

	[Label("结束时删除生成的元素")]
	public bool deleteChildElement;

	[Label("触发器类\ufffd?")]
	public EElementTriggerType triggerType = EElementTriggerType.TriggerEvent;

	[Label("事件类型")]
	public int triggerParam1;

	[Label("时间参数(毫秒)")]
	public int triggerParam2;

	[Label("事件主体目标")]
	public EElementTriggerTargetType triggerTargetType;

	[Label("目标类型")]
	public int triggerTargetParam1;

	[Label("距离(千分比)")]
	public int triggerTargetParam2;

	[Label("起始触发")]
	public bool timeExeFirstFrame;

	[Label("零点主体目标")]
	public EElementTriggerTargetType zeroTriggerTargetType;

	[Label("目标类型")]
	public int zeroTriggerTargetParam1;

	[Label("距离(千分\ufffd?)")]
	public int zeroTriggerTargetParam2;

	[Label("结束主体目标")]
	public EElementTriggerTargetType finishTriggerTargetType;

	[Label("目标类型")]
	public int finishTriggerTargetParam1;

	[Label("距离(千分\ufffd?)")]
	public int finishTriggerTargetParam2;

	[Label("最小触发间\ufffd?(毫秒)")]
	public int triggerInv;

	[Label("检测事件次\ufffd?")]
	public int triggerCounter;

	[Label("触发逻辑类型")]
	public EElementTriggerConditionType triggerConditionType;

	[Label("零点触发逻辑类型")]
	public EElementTriggerConditionType zeroTriggerConditionType;

	[Label("结束触发逻辑类型")]
	public EElementTriggerConditionType finishTriggerConditionType;

	[Label("触发条件列表")]
	public List<TriggerElementCondition> triggerConditionList = new List<TriggerElementCondition>();

	[Label("零点触发条件列表")]
	public List<TriggerElementCondition> zeroTriggerConditionList = new List<TriggerElementCondition>();

	[Label("结束触发条件列表")]
	public List<TriggerElementCondition> finishTriggerConditionList = new List<TriggerElementCondition>();

	[Label("持续触发部分特效")]
	public List<TriggerElementEffect> triggerEffectList = new List<TriggerElementEffect>();

	[HideInInspector]
	public int sustainElement;

	[HideInInspector]
	public EStackElementTriggerType stackTriggerType;

	public int triggerIntervalTimes = 1;

	public int duration;

	public override EElementType EElementType => EElementType.TriggerElement;

	public override Type RuntimeType => typeof(TriggerElement);

	public override void RemapToClone(Dictionary<TElementParams, TElementParams> original2CloneMap)
	{
		base.RemapToClone(original2CloneMap);
		for (int i = 0; i < zeroEffectList.Count; i++)
		{
			TriggerElementEffect triggerElementEffect = zeroEffectList.get_Item(i);
			if ((bool)triggerElementEffect.targetElement && original2CloneMap.TryGetValue(triggerElementEffect.targetElement, out var value))
			{
				triggerElementEffect.targetElement = value;
				zeroEffectList.set_Item(i, triggerElementEffect);
			}
		}
		for (int j = 0; j < finishEffectList.Count; j++)
		{
			TriggerElementEffect triggerElementEffect2 = finishEffectList.get_Item(j);
			if ((bool)triggerElementEffect2.targetElement && original2CloneMap.TryGetValue(triggerElementEffect2.targetElement, out var value2))
			{
				triggerElementEffect2.targetElement = value2;
				finishEffectList.set_Item(j, triggerElementEffect2);
			}
		}
		for (int k = 0; k < triggerEffectList.Count; k++)
		{
			TriggerElementEffect triggerElementEffect3 = triggerEffectList.get_Item(k);
			if ((bool)triggerElementEffect3.targetElement && original2CloneMap.TryGetValue(triggerElementEffect3.targetElement, out var value3))
			{
				triggerElementEffect3.targetElement = value3;
				triggerEffectList.set_Item(k, triggerElementEffect3);
			}
		}
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		if (zeroEffectList != null)
		{
			foreach (TriggerElementEffect zeroEffect in zeroEffectList)
			{
				zeroEffect.targetElement?.CollectReferencedElements(referencedElements);
			}
		}
		if (finishEffectList != null)
		{
			foreach (TriggerElementEffect finishEffect in finishEffectList)
			{
				finishEffect.targetElement?.CollectReferencedElements(referencedElements);
			}
		}
		if (triggerEffectList == null)
		{
			return;
		}
		foreach (TriggerElementEffect triggerEffect in triggerEffectList)
		{
			triggerEffect.targetElement?.CollectReferencedElements(referencedElements);
		}
	}

	public override List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		foreach (TriggerElementEffect zeroEffect in zeroEffectList)
		{
			if ((bool)zeroEffect.targetElement)
			{
				list.Add(zeroEffect.targetElement);
			}
		}
		foreach (TriggerElementEffect finishEffect in finishEffectList)
		{
			if ((bool)finishEffect.targetElement)
			{
				list.Add(finishEffect.targetElement);
			}
		}
		foreach (TriggerElementEffect triggerEffect in triggerEffectList)
		{
			if ((bool)triggerEffect.targetElement)
			{
				list.Add(triggerEffect.targetElement);
			}
		}
		return list;
	}

	public override void CheckValid()
	{
		foreach (TriggerElementEffect zeroEffect in zeroEffectList)
		{
			ETriggerEffectType effectType = zeroEffect.effectType;
			if (effectType == ETriggerEffectType.ElementSwitch || effectType == ETriggerEffectType.InjectElement)
			{
				_ = (bool)zeroEffect.targetElement;
			}
		}
		foreach (TriggerElementEffect finishEffect in finishEffectList)
		{
			ETriggerEffectType effectType = finishEffect.effectType;
			if (effectType == ETriggerEffectType.ElementSwitch || effectType == ETriggerEffectType.InjectElement)
			{
				_ = (bool)finishEffect.targetElement;
			}
		}
		foreach (TriggerElementEffect triggerEffect in triggerEffectList)
		{
			ETriggerEffectType effectType = triggerEffect.effectType;
			if (effectType == ETriggerEffectType.ElementSwitch || effectType == ETriggerEffectType.InjectElement)
			{
				_ = (bool)triggerEffect.targetElement;
			}
		}
	}
}
