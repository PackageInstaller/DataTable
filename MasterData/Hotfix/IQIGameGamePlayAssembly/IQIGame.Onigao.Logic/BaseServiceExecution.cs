using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public abstract class BaseServiceExecution : IReusableClass
{
	protected BaseServiceExecConfig _config;

	protected BaseLevelFunctionHost _host;

	public int serviceCid { get; private set; }

	protected LevelEntity triggerEntity => _host as LevelEntity;

	public virtual uint MaxStore => 200u;

	public abstract void Execute(LevelRegion region, LevelPlayer player);

	public virtual void Initalize(BaseServiceExecConfig execConfig, int serviceCid, BaseLevelFunctionHost host)
	{
		_config = execConfig;
		this.serviceCid = serviceCid;
		_host = host;
	}

	public virtual void OnReset()
	{
		_config = null;
		serviceCid = 0;
		_host = null;
	}

	protected void PrintParamInvalidError()
	{
		LogicLog.LogError($"参数非法：服务: {serviceCid}, args: {_config.execType}");
	}
}
