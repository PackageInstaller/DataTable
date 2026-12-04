using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PassiveSkillCompData : IResetable
{
	public List<PassiveSkillBase> AllSkillList = new List<PassiveSkillBase>(10);

	public Dictionary<int, PassiveSkillBase> AllSkillDic = new Dictionary<int, PassiveSkillBase>(10);

	public Action<PassiveSkillBase>? OnSkillAdd;

	public Action<PassiveSkillBase>? OnSkillTrigger;

	public Action<PassiveSkillBase>? OnSkillRemove;

	public void Reset()
	{
		foreach (int key in AllSkillDic.Keys)
		{
			PassiveSkillBase obj = AllSkillDic[key];
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		AllSkillList.Clear();
		AllSkillDic.Clear();
	}
}
