using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class ServiceManager : IReusableClass
{
	private Dictionary<ServiceTriggerType, List<LevelService>> _serviceTypeMap = new Dictionary<ServiceTriggerType, List<LevelService>>();

	private BaseLevelFunctionHost _host;

	private Dictionary<ServiceTriggerType, List<LevelService>> _reversedExecutingServices = new Dictionary<ServiceTriggerType, List<LevelService>>();

	public bool haveMoveTrigger { get; set; }

	public int serviceCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<ServiceTriggerType, List<LevelService>> item in _serviceTypeMap)
			{
				num += item.Value.Count;
			}
			return num;
		}
	}

	public uint MaxStore => 480u;

	public void SetHost(BaseLevelFunctionHost hostEntity)
	{
		_host = hostEntity;
	}

	public void Refresh(IReadOnlyList<int> services)
	{
		haveMoveTrigger = false;
		ClearTempReversedExecutingServices(isDispose: false);
		ClearServices();
		if (services == null)
		{
			return;
		}
		for (int i = 0; i < services.Count; i++)
		{
			LevelService levelService = ClassPool.Get<LevelService>();
			levelService.Init(services.get_Item(i), _host);
			if (levelService.config == null)
			{
				ClassPool<LevelService>.Put(levelService);
				continue;
			}
			ServiceTriggerType triggerType = levelService.GetTriggerType();
			if (!_serviceTypeMap.TryGetValue(triggerType, out var value))
			{
				value = ListPool<LevelService>.Get();
				_serviceTypeMap.Add(triggerType, value);
			}
			value.Add(levelService);
			if (triggerType == ServiceTriggerType.MoveInRange)
			{
				haveMoveTrigger = true;
			}
		}
	}

	private void ClearServices()
	{
		if (_serviceTypeMap == null)
		{
			return;
		}
		foreach (KeyValuePair<ServiceTriggerType, List<LevelService>> item in _serviceTypeMap)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				ClassPool.Put(item.Value.get_Item(i));
			}
			item.Value.Clear();
			ListPool<LevelService>.Put(item.Value);
		}
		_serviceTypeMap.Clear();
	}

	public bool TryTrigger(LevelPlayer player, ServiceTriggerType triggerType, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		if (player != null && player.level == null)
		{
			return false;
		}
		bool flag = false;
		if (_serviceTypeMap.TryGetValue(triggerType, out var value))
		{
			if (value == null || value.Count == 0)
			{
				return false;
			}
			if (!_reversedExecutingServices.TryGetValue(triggerType, out var value2))
			{
				value2 = new List<LevelService>();
				_reversedExecutingServices.Add(triggerType, value2);
			}
			if (value2.Count > 0)
			{
				LogicLog.LogError($"触发失败，触发类型{triggerType}正在执行一系列服务的过程中又触发了同样类型的触发器，这可能导致递归。");
				return false;
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				value2.Add(value.get_Item(num));
			}
			while (value2.Count > 0)
			{
				int index = value2.Count - 1;
				LevelService levelService = value2.get_Item(index);
				value2.RemoveAt(index);
				if (triggerType == ServiceTriggerType.None || levelService.TryTrigger(player, objectParam, valueTypeParam))
				{
					flag = (levelService.Execute(player, _host.region) > 0) | flag;
				}
			}
			ClearTempReversedExecutingServices(isDispose: false);
		}
		return flag;
	}

	private void ClearTempReversedExecutingServices(bool isDispose)
	{
		foreach (KeyValuePair<ServiceTriggerType, List<LevelService>> reversedExecutingService in _reversedExecutingServices)
		{
			reversedExecutingService.Deconstruct(out var _, out var value);
			value.Clear();
		}
		if (isDispose)
		{
			_reversedExecutingServices.Clear();
		}
	}

	public void ClearAll()
	{
		ClearServices();
		ClearTempReversedExecutingServices(isDispose: true);
	}

	public int GetServiceCount(ServiceTriggerType triggerType)
	{
		if (!_serviceTypeMap.TryGetValue(triggerType, out var value))
		{
			return 0;
		}
		return value?.Count ?? 0;
	}

	public void Dispose()
	{
		ClearAll();
		_host = null;
		haveMoveTrigger = false;
	}

	public void SetServiceUnitEnabled(int serviceId, int unitIndex, bool isEnabled)
	{
		foreach (KeyValuePair<ServiceTriggerType, List<LevelService>> item in _serviceTypeMap)
		{
			bool flag = false;
			foreach (LevelService item2 in item.Value)
			{
				if (item2.config.id == serviceId)
				{
					item2.SetUnitEnabled(unitIndex, isEnabled);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	public List<int> ToServiceCidList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<ServiceTriggerType, List<LevelService>> item in _serviceTypeMap)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				list.Add(item.Value.get_Item(i).config.id);
			}
		}
		return list;
	}

	public void OnReset()
	{
		Dispose();
	}
}
