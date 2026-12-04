using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseGuideTriggerParam : IReusableClass
{
	public uint MaxStore => 5u;

	public abstract void OnReset();
}
