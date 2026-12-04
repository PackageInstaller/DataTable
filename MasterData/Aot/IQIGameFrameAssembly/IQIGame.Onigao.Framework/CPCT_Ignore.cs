namespace IQIGame.Onigao.Framework;

public class CPCT_Ignore : IReusableClass
{
	[ClassPoolCheckIgnore]
	public int IgnoredField;

	public int CheckedField;

	public uint MaxStore => 8u;

	[ClassPoolCheckIgnore]
	public int IgnoredProp { get; set; }

	public void OnReset()
	{
	}
}
