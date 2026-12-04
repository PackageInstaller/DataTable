using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public abstract class BaseLevelEO : IReusableClass, IPODFactory
{
	public virtual uint MaxStore => 100u;

	public BaseLevelEO()
	{
	}

	public abstract IPOD GeneratePOD();

	public virtual void OnReset()
	{
	}
}
