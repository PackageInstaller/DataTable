using System;
using System.Collections.Generic;
using UnityEngine;

namespace IWanna;

[Serializable]
public class TriggerEventBase
{
	[SerializeReference]
	public List<TriggerConditionBase> conditions = new List<TriggerConditionBase>();

	[SerializeReference]
	public List<TriggerActionBase> actions = new List<TriggerActionBase>();

	public bool DGFCIHCNDKP()
	{
		bool flag = true;
		foreach (TriggerActionBase action in actions)
		{
			bool flag2 = action.DGFCIHCNDKP();
			flag &= flag2;
		}
		return flag;
	}

	public void GGMBBFPLMHH()
	{
		foreach (TriggerConditionBase condition in conditions)
		{
			condition.GGMBBFPLMHH();
		}
		foreach (TriggerActionBase action in actions)
		{
			action.GGMBBFPLMHH();
		}
	}

	public bool FGGCKKMAGNO()
	{
		bool flag = true;
		foreach (TriggerConditionBase condition in conditions)
		{
			flag = flag && condition.JLLNDKCPGDC();
		}
		return flag;
	}
}
