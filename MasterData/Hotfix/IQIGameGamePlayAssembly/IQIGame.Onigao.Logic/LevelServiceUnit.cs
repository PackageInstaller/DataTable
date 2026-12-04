using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LevelServiceUnit : IReusableClass
{
	private List<BaseServiceExecution> _preExecutions = new List<BaseServiceExecution>();

	private List<BaseServiceExecution> _executions = new List<BaseServiceExecution>();

	private List<BaseServiceExecution> _vetoExecutions = new List<BaseServiceExecution>();

	[ClassPoolCheckIgnore]
	private uint _version;

	private LevelServiceUnitConfig _unitConfig;

	public int serviceId { get; private set; }

	public int index { get; private set; }

	public BaseLevelFunctionHost host { get; private set; }

	public ServiceBreakType breakType => _unitConfig.breakType;

	public int delay => _unitConfig.delay;

	public bool isKeyDelay => _unitConfig.keyDelay;

	public bool disabled { get; set; }

	public uint MaxStore => 620u;

	public void Init(int serviceId, int index, LevelServiceUnitConfig unitConfig, BaseLevelFunctionHost host)
	{
		this.serviceId = serviceId;
		this.index = index;
		_unitConfig = unitConfig;
		this.host = host;
		if (host != null && host.GetRecordServiceUnitEnabled(serviceId, index, out var enabled))
		{
			disabled = !enabled;
		}
		else
		{
			disabled = unitConfig.disabled;
		}
		foreach (BaseServiceExecConfig item in unitConfig.preExecution)
		{
			CreateExecution(serviceId, item, host, _preExecutions);
		}
		foreach (BaseServiceExecConfig item2 in unitConfig.execution)
		{
			CreateExecution(serviceId, item2, host, _executions);
		}
		foreach (BaseServiceExecConfig item3 in unitConfig.vetoExecution)
		{
			CreateExecution(serviceId, item3, host, _vetoExecutions);
		}
	}

	private void CreateExecution(int serviceId, BaseServiceExecConfig execConfig, BaseLevelFunctionHost host, List<BaseServiceExecution> execList)
	{
		BaseServiceExecution baseServiceExecution = ServiceFactory.CreateExecution(execConfig.execType);
		if (baseServiceExecution != null)
		{
			baseServiceExecution.Initalize(execConfig, serviceId, host);
			execList.Add(baseServiceExecution);
		}
		else
		{
			LogicLog.LogFatal($"创建执行失败。execution type: {execConfig.execType}, entity mcid: {(host as LevelEntity)?.entityConfig.id}, service cid: {serviceId}");
		}
	}

	public bool CheckCondition(LevelPlayer player)
	{
		return ConditionLevelLogicUtil.Check(_unitConfig.conditionID, host?.region ?? player.region, player, host as LevelEntity).Item1;
	}

	public int GetCanExecCount(bool isConditionOK)
	{
		return _preExecutions.Count + (isConditionOK ? _executions.Count : _vetoExecutions.Count);
	}

	public int Execute(LevelPlayer player, bool isConditionOK)
	{
		uint version = _version;
		List<BaseServiceExecution> list = (isConditionOK ? _executions : _vetoExecutions);
		int result = _preExecutions.Count + list.Count;
		InnerExecutions(player, _preExecutions, version);
		if (version != _version)
		{
			return result;
		}
		InnerExecutions(player, list, version);
		return result;
	}

	private void InnerExecutions(LevelPlayer player, List<BaseServiceExecution> toExecutes, uint version)
	{
		List<BaseServiceExecution> list = ListPool<BaseServiceExecution>.Get();
		list.AddRange(toExecutes);
		foreach (BaseServiceExecution item in list)
		{
			try
			{
				item.Execute(host?.region ?? player.region, player);
			}
			catch (Exception e)
			{
				if (host is LevelEntity levelEntity)
				{
					LogicLog.LogError($"执行异常，实体：{levelEntity.mcid}");
				}
				else if (host != null)
				{
					LogicLog.LogError("执行异常，host：" + host.GetType().Name);
				}
				else
				{
					LogicLog.LogError("执行异常，host == null");
				}
				LogicLog.LogException(e);
			}
			if (version != _version)
			{
				break;
			}
		}
		ListPool<BaseServiceExecution>.Put(list);
	}

	public void OnReset()
	{
		_version++;
		foreach (BaseServiceExecution preExecution in _preExecutions)
		{
			ClassPool.PutAutoType(preExecution);
		}
		_preExecutions.Clear();
		foreach (BaseServiceExecution execution in _executions)
		{
			ClassPool.PutAutoType(execution);
		}
		_executions.Clear();
		foreach (BaseServiceExecution vetoExecution in _vetoExecutions)
		{
			ClassPool.PutAutoType(vetoExecution);
		}
		_vetoExecutions.Clear();
		serviceId = 0;
		host = null;
		_unitConfig = null;
		disabled = false;
		index = 0;
	}
}
