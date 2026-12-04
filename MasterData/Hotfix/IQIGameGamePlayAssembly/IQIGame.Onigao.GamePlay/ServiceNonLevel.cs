using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class ServiceNonLevel : IReusableClass
{
	private TViewEntity _host;

	private List<ServiceUnitNonLevel> _units = new List<ServiceUnitNonLevel>();

	public uint MaxStore => 100u;

	public BaseNonLevelServiceTrigger trigger { get; private set; }

	public int index { get; private set; }

	public static ServiceNonLevel Create(TViewEntity host, MainCityServiceConfig config, int index)
	{
		ServiceNonLevel serviceNonLevel = ClassPool<ServiceNonLevel>.Get();
		serviceNonLevel.Init(host, config, index);
		return serviceNonLevel;
	}

	private void Init(TViewEntity host, MainCityServiceConfig config, int index)
	{
		_host = host;
		trigger = MainCityServiceFactory.CreateTrigger(config);
		trigger.InitHost(host);
		foreach (int serviceUnit in config.serviceUnits)
		{
			ServiceUnitNonLevel serviceUnitNonLevel = ClassPool<ServiceUnitNonLevel>.Get();
			serviceUnitNonLevel.Init(_host, serviceUnit);
			_units.Add(serviceUnitNonLevel);
		}
		this.index = index;
	}

	public bool Trigger(object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		return trigger.OnTrigger(dynamicObjParam, dynamicValueTypePram);
	}

	public int Execute()
	{
		int num = 0;
		foreach (ServiceUnitNonLevel unit in _units)
		{
			num += unit.Execute();
		}
		return num;
	}

	internal bool IsPendingTriggerValid()
	{
		return trigger.IsPendingTriggerValid();
	}

	public void Put2Pool()
	{
		ClassPool<ServiceNonLevel>.Put(this);
	}

	public void OnReset()
	{
		index = 0;
		_host = null;
		ClassPool.PutAutoType(trigger);
		trigger = null;
		foreach (ServiceUnitNonLevel unit in _units)
		{
			ClassPool<ServiceUnitNonLevel>.Put(unit);
		}
		_units.Clear();
	}
}
