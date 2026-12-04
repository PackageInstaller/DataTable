using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffectContext : IReusableClass
{
	public BuffHandler buff;

	public object result;

	public uint MaxStore => 40u;

	public void OnReset()
	{
		buff = null;
		result = null;
	}
}
