using System;
using System.Collections.Generic;

public class ClientCache
{
	private static HashSet<ContainerBase> containers = new HashSet<ContainerBase>();

	public static void ProcessDefaultRespond(object resp, string rpcCmd = "")
	{
		if (containers.Count == 0)
		{
			Type[] loadedTypes = WMHotAppDomain.inst.LoadedTypes;
			Type[] array = loadedTypes;
			foreach (Type type in array)
			{
				if (typeof(ContainerBase).IsAssignableFrom(type) && !type.IsAbstract)
				{
					ContainerBase item = WMHotAppDomain.inst.CreateInstance(type.Name) as ContainerBase;
					containers.Add(item);
				}
			}
		}
		Dictionary<string, object> dictionary = resp as Dictionary<string, object>;
		if (rpcCmd == "main.logic_player.on_enter")
		{
			if (dictionary.ContainsKey("playerInfo"))
			{
				Dictionary<string, object> dictionary2 = dictionary.get_Item("playerInfo") as Dictionary<string, object>;
				dictionary = new Dictionary<string, object>();
				dictionary.set_Item("refresh_resource_info", dictionary2.get_Item("res_info"));
			}
			else
			{
				dictionary = new Dictionary<string, object>();
			}
		}
		if (rpcCmd == "main.logic_player.on_create")
		{
			return;
		}
		bool flag = false;
		foreach (ContainerBase container in containers)
		{
			if (dictionary.ContainsKey(container.Key))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (KeyValuePair<string, object> item2 in dictionary)
		{
			ContainerBase containerBase = null;
			foreach (ContainerBase container2 in containers)
			{
				if (container2.Key == item2.Key)
				{
					containerBase = container2;
					break;
				}
			}
			containerBase?.RefreshModel(item2.Value);
		}
	}

	public static ResourceContainer GetResourceContainer()
	{
		return GetContainer<ResourceContainer>();
	}

	public static PlayerDataContainer GetPlayerDataContainer()
	{
		return GetContainer<PlayerDataContainer>();
	}

	public static CardDataContainer GetCardDataContainer()
	{
		return GetContainer<CardDataContainer>();
	}

	public static InfrasContainer GetInfrasContainer()
	{
		return GetContainer<InfrasContainer>();
	}

	private static T GetContainer<T>() where T : ContainerBase
	{
		foreach (ContainerBase container in containers)
		{
			if (container is T)
			{
				return container as T;
			}
		}
		return (T)null;
	}

	public static void Clear()
	{
		containers.Clear();
	}
}
