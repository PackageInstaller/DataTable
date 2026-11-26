using System;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.PriorityQueue;

public class PriorityItem : IClass
{
	public int priority;

	public IDequeueEventProvider eventProvider;

	public ILifeCheckProvider lifeCheckProvider;

	public bool isChangeSceneClear;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string name { get; private set; }

	public object args { get; private set; }

	public int UUID { get; private set; }

	public void OnReset()
	{
		eventProvider = null;
		lifeCheckProvider = null;
		isChangeSceneClear = false;
		priority = 0;
	}

	public virtual void Initialize(string name, object args)
	{
		UUID = AzurWorld.PriorityQueueManager.GetUniqueId();
		this.name = name;
		this.args = args;
	}

	public virtual void Initialize(int uuid, string name, object args)
	{
		UUID = uuid;
		this.name = name;
		this.args = args;
	}

	public void SetChangeSceneClear(bool isChangeSceneClear)
	{
		this.isChangeSceneClear = isChangeSceneClear;
	}

	public void FreeWithArgs()
	{
		if (args is IClass { objIndex: >0u } obj)
		{
			ClassManager.Free(obj);
		}
		ClassManager.Free(this);
	}

	public void FreeWithBoxedArgs()
	{
		if (args is UIOptions uIOptions)
		{
			if (uIOptions.objIndex != 0)
			{
				ClassManager.Free(uIOptions);
			}
		}
		else if (args != null)
		{
			(UIOptions, Action<bool>) tuple = ((UIOptions, Action<bool>))args;
			if (tuple.Item1 != null && tuple.Item1.objIndex != 0)
			{
				ClassManager.Free(tuple.Item1);
			}
		}
		ClassManager.Free(this);
	}
}
