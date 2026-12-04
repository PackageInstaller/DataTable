namespace IQIGame.Onigao.Framework;

public class CPCT_IgnoreRefHolder : IReusableClass
{
	public CPCT_IgnoredRef Ref = new CPCT_IgnoredRef();

	public object DynamicRef;

	public uint MaxStore => 8u;

	public void OnReset()
	{
	}
}
