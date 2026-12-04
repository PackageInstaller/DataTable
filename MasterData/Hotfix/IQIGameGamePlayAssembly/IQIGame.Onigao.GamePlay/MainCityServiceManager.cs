using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class MainCityServiceManager : IReusableClass
{
	private Dictionary<MainCityTriggerType, List<ServiceNonLevel>> _serviceTypeMap = new Dictionary<MainCityTriggerType, List<ServiceNonLevel>>();

	private ServiceNonLevel _pendingMoveService;

	internal bool hasPendingMoveService => _pendingMoveService != null;

	public uint MaxStore => 50u;

	public void Init(TViewEntity host, MainCityDynParamService serviceParam)
	{
		for (int i = 0; i < serviceParam.services.Count; i++)
		{
			MainCityServiceConfig config = serviceParam.services.get_Item(i);
			ServiceNonLevel serviceNonLevel = ServiceNonLevel.Create(host, config, i);
			MainCityTriggerType type = (MainCityTriggerType)serviceNonLevel.trigger.type;
			List<ServiceNonLevel> value = null;
			if (!_serviceTypeMap.TryGetValue(type, out value))
			{
				value = new List<ServiceNonLevel>();
				_serviceTypeMap.Add(type, value);
			}
			value.Add(serviceNonLevel);
		}
	}

	public ServiceNonLevel TryTrigger(MainCityTriggerType triggerType, out bool anyExecDone, object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		anyExecDone = false;
		ServiceNonLevel result = null;
		if (_serviceTypeMap.TryGetValue(triggerType, out var value))
		{
			foreach (ServiceNonLevel item in value)
			{
				if (item.Trigger(dynamicObjParam, dynamicValueTypePram))
				{
					result = item;
					anyExecDone = item.Execute() > 0;
					break;
				}
			}
		}
		return result;
	}

	internal bool CaptureMoveService()
	{
		ServiceNonLevel serviceNonLevel = TryTrigger(MainCityTriggerType.MoveInRange, out var _, null, default);
		if (serviceNonLevel != null)
		{
			_pendingMoveService = serviceNonLevel;
		}
		return hasPendingMoveService;
	}

	internal void ClearPendingMoveService()
	{
		_pendingMoveService = null;
	}

	internal bool TryTakePendingMoveService(out int serviceIndex, out bool anyExecDone)
	{
		serviceIndex = 0;
		anyExecDone = false;
		ServiceNonLevel pendingMoveService = _pendingMoveService;
		_pendingMoveService = null;
		if (pendingMoveService == null || !pendingMoveService.IsPendingTriggerValid())
		{
			return false;
		}
		serviceIndex = pendingMoveService.index;
		anyExecDone = pendingMoveService.Execute() > 0;
		return true;
	}

	public void OnReset()
	{
		ClearPendingMoveService();
		foreach (KeyValuePair<MainCityTriggerType, List<ServiceNonLevel>> item in _serviceTypeMap)
		{
			foreach (ServiceNonLevel item2 in item.Value)
			{
				item2.Put2Pool();
			}
			item.Value.Clear();
		}
		_serviceTypeMap.Clear();
	}
}
