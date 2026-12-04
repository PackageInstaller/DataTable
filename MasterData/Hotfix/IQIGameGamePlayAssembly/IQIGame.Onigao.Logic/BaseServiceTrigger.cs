using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public abstract class BaseServiceTrigger : IReusableClass
{
	protected LevelService _service;

	protected BaseServiceTriggerConfig _paramConfig;

	protected BaseLevelFunctionHost _host;

	public virtual uint MaxStore => 100u;

	public BaseServiceTrigger()
	{
	}

	public virtual void BeforeInit(LevelService service, BaseLevelFunctionHost host)
	{
		_service = service;
		_host = host;
	}

	public virtual void Init(BaseServiceTriggerConfig paramConfig)
	{
		_paramConfig = paramConfig;
	}

	public virtual bool OnTrigger(LevelPlayer player, object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		return true;
	}

	public virtual void OnReset()
	{
		_paramConfig = null;
		_host = null;
		_service = null;
	}
}
