using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseNonLevelServiceTrigger : IReusableClass
{
	protected TViewEntity _host;

	protected IReadOnlyList<int> _configParams;

	public uint MaxStore => 50u;

	public int type { get; private set; }

	public void Init(int type, IReadOnlyList<int> configParams)
	{
		this.type = type;
		_configParams = configParams;
		OnInit();
	}

	public void InitHost(TViewEntity host)
	{
		_host = host;
	}

	protected virtual void OnInit()
	{
	}

	public abstract bool OnTrigger(object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram);

	internal virtual bool IsPendingTriggerValid()
	{
		return true;
	}

	public void OnReset()
	{
		type = 0;
		_host = null;
		_configParams = null;
		OnPoolReset();
	}

	protected abstract void OnPoolReset();
}
