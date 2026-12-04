using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PassiveSkillAndBuffDataMonitorSystem : ExecuteSystemBase<Game>, ICleanupSystem, ISystem
{
	public static Dictionary<uint, List<FPassiveSkillForceRepInfo>> SkillMonitorInfoDic = new Dictionary<uint, List<FPassiveSkillForceRepInfo>>();

	public static Dictionary<uint, List<FBuffForceRepInfo>> BuffMonitorInfoDic = new Dictionary<uint, List<FBuffForceRepInfo>>();

	private IMatcher passiveSkillMatcher = Matcher.AllOf(ComponentIndex<Game, PassiveSkillComponent>.value, ComponentIndex<Game, PassiveSkillComponent>.value);

	public PassiveSkillAndBuffDataMonitorSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public PassiveSkillAndBuffDataMonitorSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		GetWorld();
		Entity[] entities = m_Context.GetEntities(passiveSkillMatcher);
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, BuffComponent>.value);
		Entity[] entities2 = m_Context.GetEntities(matcher);
		ClearMonitorInfoDic();
		foreach (Entity entity in entities)
		{
			SkillMonitorInfoDic.TryAdd(entity.ID, CollectionPool<List<FPassiveSkillForceRepInfo>, FPassiveSkillForceRepInfo>.Get());
			PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
			for (int j = 0; j < component.PassiveSkillComp.AllSkillList.Count; j++)
			{
				PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[j];
				SkillMonitorInfoDic[entity.ID].Add(passiveSkillBase.GetPassiveSkillForceRepInfo());
			}
		}
		foreach (Entity entity2 in entities2)
		{
			BuffMonitorInfoDic.TryAdd(entity2.ID, CollectionPool<List<FBuffForceRepInfo>, FBuffForceRepInfo>.Get());
			BuffComponent component2 = entity2.GetComponent<BuffComponent, Game>();
			for (int l = 0; l < component2.AppendBuffData.buffInstanceList.Count; l++)
			{
				BuffBase buffBase = component2.AppendBuffData.buffInstanceList[l];
				BuffMonitorInfoDic[entity2.ID].Add(buffBase.GetBuffForceRepInfo());
			}
		}
	}

	private void ClearMonitorInfoDic()
	{
		foreach (KeyValuePair<uint, List<FPassiveSkillForceRepInfo>> item in SkillMonitorInfoDic)
		{
			CollectionPool<List<FPassiveSkillForceRepInfo>, FPassiveSkillForceRepInfo>.Release(item.Value);
		}
		foreach (KeyValuePair<uint, List<FBuffForceRepInfo>> item2 in BuffMonitorInfoDic)
		{
			CollectionPool<List<FBuffForceRepInfo>, FBuffForceRepInfo>.Release(item2.Value);
		}
		SkillMonitorInfoDic.Clear();
		BuffMonitorInfoDic.Clear();
	}

	public void Cleanup()
	{
		ClearMonitorInfoDic();
	}
}
