using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public abstract class BaseConditionFunc : IReusableClass
{
	protected List<object> paramList;

	protected CompareOperation compareOPeration;

	protected object targetValue;

	public virtual uint MaxStore => 50u;

	public ConfigurableFSM fsm { get; protected set; }

	public LogicOperation prevLogicOperation { get; protected set; }

	public void Init(ConfigurableFSM fsm, CFSMConditionPartCfg cfgPart)
	{
		this.fsm = fsm;
		paramList = cfgPart.paramValues;
		compareOPeration = cfgPart.compareOPeration;
		targetValue = cfgPart.targetValue;
		prevLogicOperation = cfgPart.prevLogicOperation;
		OnInit();
	}

	protected abstract void OnInit();

	public virtual bool Check()
	{
		return false;
	}

	protected bool Compare(int i)
	{
		return compareOPeration switch
		{
			CompareOperation.Equal => i == (int)targetValue, 
			CompareOperation.NotEqual => i != (int)targetValue, 
			CompareOperation.GreaterEqual => i >= (int)targetValue, 
			CompareOperation.LessEqual => i <= (int)targetValue, 
			CompareOperation.GreaterThan => i > (int)targetValue, 
			CompareOperation.LessThan => i < (int)targetValue, 
			_ => false, 
		};
	}

	protected bool Compare(float i)
	{
		float num = (float)targetValue;
		return compareOPeration switch
		{
			CompareOperation.Equal => Math.Abs(i - num) < 1E-06f, 
			CompareOperation.NotEqual => Math.Abs(i - num) >= 1E-06f, 
			CompareOperation.GreaterEqual => i >= num, 
			CompareOperation.LessEqual => i <= num, 
			CompareOperation.GreaterThan => i > num, 
			CompareOperation.LessThan => i < num, 
			_ => false, 
		};
	}

	protected bool Compare(bool i)
	{
		return compareOPeration switch
		{
			CompareOperation.Equal => i == (bool)targetValue, 
			CompareOperation.NotEqual => i != (bool)targetValue, 
			_ => false, 
		};
	}

	protected bool Compare(string i)
	{
		return compareOPeration switch
		{
			CompareOperation.Equal => i == (string)targetValue, 
			CompareOperation.NotEqual => i != (string)targetValue, 
			_ => false, 
		};
	}

	public virtual void OnReset()
	{
		fsm = null;
		prevLogicOperation = LogicOperation.None;
		paramList = null;
		compareOPeration = CompareOperation.None;
		targetValue = null;
	}
}
