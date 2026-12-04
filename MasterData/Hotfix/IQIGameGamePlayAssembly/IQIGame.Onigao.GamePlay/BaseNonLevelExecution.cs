using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseNonLevelExecution : IReusableClass
{
	protected TViewEntity _host;

	protected CfgNonLevelExecution _cfgExecution;

	protected TViewEntity triggerEntity => _host;

	public virtual bool autoRelease => true;

	public uint MaxStore => 100u;

	public void Init(CfgNonLevelExecution cfgExecution)
	{
		_cfgExecution = cfgExecution;
	}

	public void InitHost(TViewEntity host)
	{
		_host = host;
	}

	public virtual void Execute()
	{
		OnExecute(_cfgExecution);
	}

	protected abstract void OnExecute(CfgNonLevelExecution cfgExecution);

	public virtual void OnReset()
	{
		_host = null;
		_cfgExecution = null;
		OnPoolReset();
	}

	protected abstract void OnPoolReset();
}
