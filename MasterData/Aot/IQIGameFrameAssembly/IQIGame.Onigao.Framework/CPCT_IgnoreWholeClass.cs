namespace IQIGame.Onigao.Framework;

[ClassPoolCheckIgnore]
public class CPCT_IgnoreWholeClass : IReusableClass
{
	public int Value;

	public string Text;

	public uint MaxStore => 8u;

	public void OnReset()
	{
	}
}
