#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PassiveSkillManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public PassiveSkillManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, PassiveSkillComponent>.value))
	{
	}

	public PassiveSkillManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, PassiveSkillComponent>.value);
	}

	public void Initialize()
	{
		InitPassiveSkillInfo();
	}

	public override void Execute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		if (world.IsRunningDedicatedServer() && PassiveSkillUtils.PassiveDataAnalysis != null)
		{
			PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerTimes = 0;
			PassiveSkillUtils.PassiveDataAnalysis.ResetCurFrameTriggerTimes();
		}
		for (int i = 0; i < entities.Length; i++)
		{
			PassiveSkillComponent component = entities[i].GetComponent<PassiveSkillComponent, Game>();
			HandlePassiveSkill(world, component);
		}
		if (world.IsRunningDedicatedServer() && PassiveSkillUtils.PassiveDataAnalysis != null && PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerTimes > 250)
		{
			Log.Error($"-----------------------------PassiveDataAnalysis OneFrame At {GetWorld().CommandFrame}-------------------------------");
			Log.Error(PassiveSkillUtils.PassiveDataAnalysis.OneFrameToString());
		}
	}

	private void HandlePassiveSkill(World world, PassiveSkillComponent passiveSkillComp)
	{
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		if (passiveSkillComp.PassiveSkillComp.AllSkillList == null || passiveSkillComp.PassiveSkillComp.AllSkillList.Count <= 0)
		{
			return;
		}
		for (int num = passiveSkillComp.PassiveSkillComp.AllSkillList.Count - 1; num >= 0; num--)
		{
			if (num >= 0 && num < passiveSkillComp.PassiveSkillComp.AllSkillList.Count)
			{
				PassiveSkillBase passiveSkillBase = passiveSkillComp.PassiveSkillComp.AllSkillList[num];
				if (passiveSkillBase != null && passiveSkillBase.GetCfg() != null && passiveSkillBase.GetIsActive())
				{
					if (passiveSkillBase.TickTime >= 0.001f)
					{
						passiveSkillBase.TickTimeHandle += currentFrameCommandFrameInterval;
						if (passiveSkillBase.TickTimeHandle >= passiveSkillBase.TickTime)
						{
							passiveSkillBase.TickTimeHandle -= passiveSkillBase.TickTime;
							passiveSkillBase.OnTick(world, world.CommandFrame);
						}
					}
					if (passiveSkillBase.PassiveLifeType != EPassiveLifeType.Always)
					{
						passiveSkillBase.Duration -= currentFrameCommandFrameInterval;
						if (passiveSkillBase.Duration <= 0f)
						{
							if (passiveSkillBase.GetRemoveStackType() == 0)
							{
								if (passiveSkillBase.GetStack() > 1)
								{
									passiveSkillBase.RemoveStack(1);
								}
								else
								{
									PassiveSkillUtils.RemovePassiveSKill(world, passiveSkillBase.GetCarrierId(), passiveSkillBase.GetCasterId(), passiveSkillBase.GetCfg().Id);
								}
							}
							else if (passiveSkillBase.GetRemoveStackType() == 1)
							{
								PassiveSkillUtils.RemovePassiveSKill(world, passiveSkillBase.GetCarrierId(), passiveSkillBase.GetCasterId(), passiveSkillBase.GetCfg().Id);
							}
						}
					}
				}
			}
		}
	}

	private void InitPassiveSkillInfo()
	{
		PassiveSkillInfoComponent singletonComponent = GetWorld().GetSingletonComponent<PassiveSkillInfoComponent>();
		InitSkillAction(singletonComponent);
		InitListener(singletonComponent);
	}

	private void InitSkillAction(PassiveSkillInfoComponent passiveSkillInfoComp)
	{
		Dictionary<ESkillActionType, SkillActionBase> skillActionTypeToClass = passiveSkillInfoComp.SkillActionTypeToClass;
		if (skillActionTypeToClass.Count > 0)
		{
			return;
		}
		Type skillActionBaseType = typeof(SkillActionBase);
		foreach (Type item in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && skillActionBaseType.IsAssignableFrom(p)
			select p)
		{
			SkillActionBase skillActionBase = (SkillActionBase)GameConfigManager.TryDelayWrapLoader(item);
			skillActionBase.OwnerWorld = GetWorld();
			if (item.GetCustomAttribute(typeof(SkillActionTypeAttribute)) is SkillActionTypeAttribute { SkillActionType: var skillActionType })
			{
				skillActionTypeToClass[skillActionType] = skillActionBase;
			}
		}
	}

	private void InitListener(PassiveSkillInfoComponent passiveSkillInfoComp)
	{
		Dictionary<CommandID, PassiveEventListenerBase> dictionary = passiveSkillInfoComp.ListenerKV;
		if (dictionary == null)
		{
			dictionary = new Dictionary<CommandID, PassiveEventListenerBase>();
		}
		dictionary.Clear();
		Type typeFromHandle = typeof(PassiveEventListenerBase);
		Type[] types = typeFromHandle.Assembly.GetTypes();
		foreach (Type type in types)
		{
			PassiveEventAttribute customAttribute = type.GetCustomAttribute<PassiveEventAttribute>();
			if (customAttribute != null && !type.IsAbstract && !type.IsInterface && !type.IsGenericType && type.IsClass && type.IsPublic && typeFromHandle.IsAssignableFrom(type) && !dictionary.ContainsKey(customAttribute.CommandID))
			{
				object obj = Activator.CreateInstance(type);
				if (obj != null && obj is PassiveEventListenerBase passiveEventListenerBase)
				{
					passiveEventListenerBase.argsCount = customAttribute.argCount;
					passiveEventListenerBase.OnPassiveEventCallBack = passiveEventListenerBase.CauseEvent;
					passiveEventListenerBase.OnPassiveEventRemoveCallBack = passiveEventListenerBase.CauseRemoveEvent;
					passiveEventListenerBase.InitListener(GetWorld());
					dictionary.Add(customAttribute.CommandID, passiveEventListenerBase);
				}
			}
		}
	}
}
