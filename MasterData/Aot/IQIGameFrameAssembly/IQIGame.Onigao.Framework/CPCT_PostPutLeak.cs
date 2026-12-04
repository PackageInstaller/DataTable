namespace IQIGame.Onigao.Framework;

public class CPCT_PostPutLeak : IReusableClass
{
	public int IntField;

	public uint MaxStore => 8u;

	public void OnReset()
	{
		IntField = 0;
	}
}
