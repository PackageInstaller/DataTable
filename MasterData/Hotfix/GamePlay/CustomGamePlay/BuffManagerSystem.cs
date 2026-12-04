using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class BuffManagerSystem : ExecuteSystemBase<Game>
{
	public static readonly Dictionary<EBuffTypeEnum, Type> buffTypeLookup = new Dictionary<EBuffTypeEnum, Type>();

	private readonly List<BuffBase> toRemoveList = new List<BuffBase>(256);

	public BuffManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, BuffComponent>.value))
	{
		InitBuffData();
	}

	public BuffManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, BuffComponent>.value);
		InitBuffData();
	}

	public override void Execute()
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		for (int i = 0; i < entities.Length; i++)
		{
			BuffComponent component = entities[i].GetComponent<BuffComponent, Game>();
			HandleEntityBuffInstance(component, world);
		}
	}

	protected void HandleRemoveBuffInfo(BuffComponent buffComponent, BuffChangeInfoComponent buffChangeInfoComponent, World world, Entity entity)
	{
		if (!world.IsRunningDedicatedServer())
		{
			world.IsRunningClient();
		}
	}

	private void HandleRemoveBuffInfo_Server(BuffComponent buffComponent, BuffChangeInfoComponent buffChangeInfoComponent, World world, Entity entity)
	{
	}

	private void HandleRemoveBuffInfo_Client(BuffComponent buffComponent, BuffChangeInfoComponent buffChangeInfoComponent, World world)
	{
	}

	protected void HandleEntityBuffInstance(BuffComponent buffComponent, World world)
	{
		List<BuffBase> buffInstanceList = buffComponent.AppendBuffData.buffInstanceList;
		toRemoveList.Clear();
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		for (int i = 0; i < buffInstanceList.Count; i++)
		{
			BuffBase buffBase = buffInstanceList[i];
			if (!buffBase.bIsActive)
			{
				continue;
			}
			if (!buffBase.bIsPermanent)
			{
				buffBase.duration -= currentFrameCommandFrameInterval;
			}
			buffBase.timeElapsed += currentFrameCommandFrameInterval;
			if (buffBase.buffModel.TickTime > 0f && buffBase.timeElapsed >= (float)(buffBase.ticked + 1) * buffBase.buffModel.TickTime)
			{
				buffBase.OnTick();
				buffBase.ticked++;
			}
			if (buffBase.bIsNeedRemove)
			{
				toRemoveList.Add(buffBase);
			}
			else if (buffBase.duration <= 0f && !buffBase.bIsPermanent && buffBase.buffModel.BuffRemoveProxy == 1)
			{
				toRemoveList.Add(buffBase);
			}
			else if (buffBase.duration <= 0f && !buffBase.bIsPermanent && buffBase.buffModel.BuffRemoveProxy == 0)
			{
				buffBase.stack--;
				buffBase.OnOverLap(buffBase.stack + 1, buffBase.stack);
				if (buffBase.stack <= 0)
				{
					toRemoveList.Add(buffBase);
				}
				else
				{
					buffBase.duration += buffBase.buffModel.StackDuration;
				}
			}
		}
		if (toRemoveList.Count > 0)
		{
			for (int j = 0; j < toRemoveList.Count; j++)
			{
				BuffBase buff = toRemoveList[j];
				RemoveHandle(buff, buffComponent);
			}
		}
	}

	protected void InitBuffData()
	{
		RegisterAllBuffTypes();
	}

	protected void RegisterAllBuffTypes()
	{
		if (buffTypeLookup.Count > 0)
		{
			return;
		}
		Type archetypeProcessorType = typeof(BuffBase);
		foreach (Type item in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && archetypeProcessorType.IsAssignableFrom(p)
			select p)
		{
			if (item.GetCustomAttribute(typeof(BuffTypeAttribute)) is BuffTypeAttribute { BuffTypeEnum: var buffTypeEnum })
			{
				buffTypeLookup[buffTypeEnum] = item;
			}
		}
	}

	protected void RemoveHandle(BuffBase buff, BuffComponent buffComponent)
	{
		if (GetWorld().IsRunningClient())
		{
			buff.SetInValid(newState: false);
		}
		else if (GetWorld().IsRunningDedicatedServer())
		{
			BuffUtils.RemoveBuffFromEntity(GetWorld(), buff.buffModel.BuffId, buff.carrierEntity);
		}
	}
}
