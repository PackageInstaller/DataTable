using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerElementContext
{
	public ConfigArray<ConfigTriggerElementCondition> ZeroTriggerConditionList { get; set; }

	public ConfigArray<ConfigTriggerElementCondition> FinishTriggerConditionList { get; set; }

	public ConfigArray<ConfigTriggerElementCondition> TriggerConditionList { get; set; }

	public ConfigArray<ConfigTriggerElementEffect> ZeroEffectList { get; set; }

	public ConfigArray<ConfigTriggerElementEffect> FinishEffectList { get; set; }

	public ConfigArray<ConfigTriggerElementEffect> TriggerEffectList { get; set; }

	public EElementTriggerType TriggerType { get; set; }

	public int TriggerTargetType { get; set; }

	public int ZeroTriggerTargetType { get; set; }

	public int FinishTriggerTargetType { get; set; }

	public int TriggerParam1 { get; set; }

	public int TriggerParam2 { get; set; }

	public EStackElementTriggerType StackTriggerType { get; set; }

	public int TriggerTargetParam1 { get; set; }

	public int TriggerTargetParam2 { get; set; }

	public int ZeroTriggerTargetParam1 { get; set; }

	public int ZeroTriggerTargetParam2 { get; set; }

	public int FinishTriggerTargetParam1 { get; set; }

	public int FinishTriggerTargetParam2 { get; set; }

	public EElementTriggerConditionType TriggerConditionType { get; set; }

	public EElementTriggerConditionType ZeroTriggerConditionType { get; set; }

	public EElementTriggerConditionType FinishTriggerConditionType { get; set; }

	public MyFloat TriggerInterval { get; set; }

	public int TriggerIntervalCount { get; set; }

	public int TriggerIntervalTimes { get; set; }

	public int CfgTriggerFrequency { get; set; }

	public int CurrentTriggerFrequency { get; set; }

	public int Count { get; set; }

	public int CfgTriggerCounter { get; set; }

	public MyFloat Interval { get; set; }

	public MyFloat LastTriggerTime { get; set; }

	public ulong LastTriggerOpTimeMs { get; set; }

	public bool TimeExeFirstFrame { get; set; }

	public bool DeleteChildElementWhenFree { get; set; }

	public List<EntityHandle> TriggerTargetList { get; set; } = new List<EntityHandle>(4);

	public List<EntityHandle> ZeroTriggerTargetList { get; set; } = new List<EntityHandle>(4);

	public List<EntityHandle> FinishTriggerTargetList { get; set; } = new List<EntityHandle>(4);

	public bool BattlePollInitialized { get; set; }

	public List<bool> LastInBattleStates { get; set; } = new List<bool>(4);

	public List<(ulong uniqueId, int executorEntityId, ulong executorUUID)> ChildElementList { get; set; } = new List<(ulong, int, ulong)>(21);

	public SwitchElementMap SwitchElementMap { get; set; } = new SwitchElementMap();

	public List<EntityHandle> TargetList { get; set; } = new List<EntityHandle>(4);

	public static TriggerElementContext Create()
	{
		return new TriggerElementContext();
	}

	public void Reset()
	{
		ZeroTriggerConditionList = default;
		FinishTriggerConditionList = default;
		TriggerConditionList = default;
		ZeroEffectList = default;
		FinishEffectList = default;
		TriggerEffectList = default;
		LastTriggerTime = -1;
		LastTriggerOpTimeMs = 0uL;
		TriggerIntervalCount = 0;
		CurrentTriggerFrequency = 0;
		Count = 0;
		Interval = 0;
		TriggerInterval = 0;
		DeleteChildElementWhenFree = false;
		TimeExeFirstFrame = false;
		TriggerTargetList?.Clear();
		ZeroTriggerTargetList?.Clear();
		FinishTriggerTargetList?.Clear();
		SwitchElementMap?.Clear();
		ChildElementList?.Clear();
		TargetList?.Clear();
		BattlePollInitialized = false;
		LastInBattleStates?.Clear();
		TriggerType = EElementTriggerType.TimeEvent;
		TriggerTargetType = 0;
		ZeroTriggerTargetType = 0;
		FinishTriggerTargetType = 0;
		TriggerParam1 = 0;
		TriggerParam2 = 0;
		StackTriggerType = EStackElementTriggerType.None;
		TriggerTargetParam1 = 0;
		TriggerTargetParam2 = 0;
		ZeroTriggerTargetParam1 = 0;
		ZeroTriggerTargetParam2 = 0;
		FinishTriggerTargetParam1 = 0;
		FinishTriggerTargetParam2 = 0;
		TriggerConditionType = EElementTriggerConditionType.AND;
		ZeroTriggerConditionType = EElementTriggerConditionType.AND;
		FinishTriggerConditionType = EElementTriggerConditionType.AND;
		CfgTriggerFrequency = 0;
		CfgTriggerCounter = 0;
		TriggerIntervalTimes = 0;
	}
}
