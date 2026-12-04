#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PassiveCommandIDComponent : BaseComponent
{
	private static readonly IComparer<CommandHandle> PriorityComparer = new PriorityComparerClass();

	public uint OwnerEntityId;

	public List<List<CommandHandle>> commandHandles;

	public void initialize()
	{
		int num = 33;
		commandHandles = CollectionPool<List<List<CommandHandle>>, List<CommandHandle>>.Get();
		commandHandles.Capacity = num;
		for (int i = 0; i < num; i++)
		{
			List<CommandHandle> item = CollectionPool<List<CommandHandle>, CommandHandle>.Get();
			commandHandles.Add(item);
		}
	}

	public void RegisterCommandHandle(CommandID commandID, int priority, CommandCallBackHandle passiveSkill)
	{
		List<CommandHandle> list = commandHandles[(int)commandID];
		if (list == null)
		{
			Log.Error($"[Passive]:RegisterCommandHandle {OwnerEntityId} not init  {commandID} Success");
			return;
		}
		CommandHandle oneObject = CommonObjectPool.Instance().GetOneObject<CommandHandle>();
		oneObject.Init(priority, passiveSkill);
		list.Insert(0, oneObject);
		if (priority > 0)
		{
			list.Sort(PriorityComparer);
		}
	}

	public void UnRegisterCommandHandle(CommandID commandID, CommandCallBackHandle passiveSkill)
	{
		if (commandHandles == null)
		{
			return;
		}
		List<CommandHandle> list = commandHandles[(int)commandID];
		if (list == null)
		{
			Log.Error($"[Passive]:{OwnerEntityId} UnRegisterCommandHandle {commandID} NotExit");
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			CommandHandle obj = list[num];
			if ((Delegate?)obj.CallBackHandle == (Delegate?)passiveSkill)
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
				list.RemoveAt(num);
			}
		}
	}

	public void DoCommand(CommandID commandID, uint sender, PassiveCommandArgs? args)
	{
		if (Check(commandID))
		{
			DoCommandImpl(commandID, sender, args);
		}
	}

	public bool Check(CommandID commandID)
	{
		if ((int)commandID >= commandHandles.Count || commandID < CommandID.ENone)
		{
			return false;
		}
		List<CommandHandle> list = commandHandles[(int)commandID];
		if (list != null)
		{
			return list.Count > 0;
		}
		return false;
	}

	protected void DoCommandImpl(CommandID commandID, uint sender, PassiveCommandArgs? args)
	{
		if ((int)commandID >= commandHandles.Count || commandID < CommandID.ENone)
		{
			return;
		}
		List<CommandHandle> list = commandHandles[(int)commandID];
		if (list == null)
		{
			Log.Warning($"DoCommandImpl {commandID} but Fail");
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (num < list.Count)
			{
				CommandHandle commandHandle = list[num];
				if (commandHandle.CallBackHandle != null)
				{
					commandHandle.CallBackHandle(commandID, OwnerEntityId, sender, args);
				}
			}
		}
	}

	public override void OnReset()
	{
		int num = 33;
		for (int i = 0; i < num; i++)
		{
			List<CommandHandle> list = commandHandles[i];
			if (list.Count > 0)
			{
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					CommandHandle obj = list[num2];
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
			}
			CollectionPool<List<CommandHandle>, CommandHandle>.Release(list);
			list.Clear();
		}
		OwnerEntityId = 0u;
		CollectionPool<List<List<CommandHandle>>, List<CommandHandle>>.Release(commandHandles);
		commandHandles.Clear();
	}
}
