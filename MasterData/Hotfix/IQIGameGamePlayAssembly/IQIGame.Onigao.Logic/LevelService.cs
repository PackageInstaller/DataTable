using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LevelService : IReusableClass
{
	private BaseServiceTrigger _trigger;

	private List<LevelServiceUnit> _serviceUnits = new List<LevelServiceUnit>();

	[ClassPoolCheckIgnore]
	private uint _version;

	public LevelServiceConfig config { get; private set; }

	public ServiceTriggerType triggerType => config.triggerType;

	public BaseLevelFunctionHost host { get; private set; }

	public uint MaxStore => 480u;

	public void Init(int serviceCid, BaseLevelFunctionHost host)
	{
		if (!host.region.gameplayConfig.services.TryGetValue(serviceCid, out var value))
		{
			string arg = string.Empty;
			if (host is LevelEntity levelEntity)
			{
				arg = $"实体mcid：{levelEntity.entityConfig.id}";
			}
			LogicLog.LogFatal($"关卡配置里找不到服务. Service id: {serviceCid} {arg}");
		}
		else
		{
			config = value;
			this.host = host;
			InitTrigger();
			InitUnits();
		}
	}

	private void InitTrigger()
	{
		if (config.triggerType > ServiceTriggerType.None)
		{
			_trigger = ServiceFactory.CreateTrigger(triggerType);
			if (_trigger != null)
			{
				_trigger.BeforeInit(this, host);
				_trigger.Init(config.triggerParam);
			}
		}
	}

	public ServiceTriggerType GetTriggerType()
	{
		if (_trigger != null)
		{
			return triggerType;
		}
		return ServiceTriggerType.None;
	}

	private void InitUnits()
	{
		for (int i = 0; i < config.serviceUnits.Count; i++)
		{
			LevelServiceUnitConfig unitConfig = config.serviceUnits.get_Item(i);
			LevelServiceUnit levelServiceUnit = ClassPool.Get<LevelServiceUnit>();
			levelServiceUnit.Init(config.id, i, unitConfig, host);
			_serviceUnits.Add(levelServiceUnit);
		}
	}

	public bool TryTrigger(LevelPlayer player, object dynamicObjPram, TrigValueTypeParam dynamicValueTypePram)
	{
		if (GetTriggerType() == ServiceTriggerType.None)
		{
			return false;
		}
		return _trigger.OnTrigger(player, dynamicObjPram, dynamicValueTypePram);
	}

	public int Execute(LevelPlayer player, LevelRegion region)
	{
		uint version = _version;
		int num = 0;
		List<LevelServiceUnit> list = ListPool<LevelServiceUnit>.Get();
		list.AddRange(_serviceUnits);
		foreach (LevelServiceUnit item in list)
		{
			num += LevelServiceModule.ExecUnit(player, region, item, isEntityService: true, out var needBreak, out var _);
			if (needBreak || version != _version)
			{
				break;
			}
		}
		ListPool<LevelServiceUnit>.Put(list);
		return num;
	}

	public void SetUnitEnabled(int unitIndex, bool isEnabled)
	{
		if (unitIndex < 0 || unitIndex >= _serviceUnits.Count)
		{
			LogicLog.LogFatal($"开关服务单元失败，服务id: {config.id}，index {unitIndex} 非法，服务单元列表长度：{_serviceUnits.Count}。");
			return;
		}
		_serviceUnits.get_Item(unitIndex).disabled = !isEnabled;
		host?.RecordServiceUnitEnabled(config.id, unitIndex, isEnabled);
	}

	public void OnReset()
	{
		_version++;
		config = null;
		if (_trigger != null)
		{
			ClassPool.PutAutoType(_trigger);
			_trigger = null;
		}
		foreach (LevelServiceUnit serviceUnit in _serviceUnits)
		{
			ClassPool.Put(serviceUnit);
		}
		_serviceUnits.Clear();
		host = null;
	}
}
