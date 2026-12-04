namespace IQIGame.Onigao.Framework;

public class CPCT_BadNullVsTemplate : IReusableClass
{
	public object Reference = new object();

	public uint MaxStore => 8u;

	public void OnReset()
	{
		Reference = null;
	}
}
