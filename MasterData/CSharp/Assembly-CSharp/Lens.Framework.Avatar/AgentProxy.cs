using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Avatar;

public class AgentProxy : IAgentProxy
{
	public IAvatar avatar;

	protected Dictionary<Type, IAvatarAgent> map = new Dictionary<Type, IAvatarAgent>();

	public AgentProxy(IAvatar avatar)
	{
		this.avatar = avatar;
	}

	public virtual bool Add(IAvatarAgent agent)
	{
		return Add(agent.GetType(), agent);
	}

	public virtual bool Add(Type type, IAvatarAgent agent)
	{
		agent.OnInit(avatar);
		map.Add(agent.GetType(), agent);
		return true;
	}

	public virtual T Get<T>() where T : class, IAvatarAgent
	{
		Type typeFromHandle = typeof(T);
		if (!map.TryGetValue(typeFromHandle, out var value) && typeof(IClass).IsAssignableFrom(typeFromHandle))
		{
			value = ClassManager.Get(typeFromHandle) as T;
			Add(typeFromHandle, value);
		}
		return value as T;
	}

	public virtual bool Remove(IAvatarAgent agent)
	{
		bool flag = map.Remove(agent.GetType());
		if (flag)
		{
			ReleaseAgent(agent);
		}
		return flag;
	}

	protected virtual void ReleaseAgent(IAvatarAgent agent)
	{
		if (agent is IClass obj)
		{
			ClassManager.Free(obj);
		}
	}

	public virtual void RemoveAll()
	{
		foreach (KeyValuePair<Type, IAvatarAgent> item in map)
		{
			try
			{
				ReleaseAgent(item.Value);
			}
			catch (Exception arg)
			{
				Debug.LogError($"AgentProxy.RemoveAll ReleaseAgent exception: {arg}");
			}
		}
		map.Clear();
	}
}
