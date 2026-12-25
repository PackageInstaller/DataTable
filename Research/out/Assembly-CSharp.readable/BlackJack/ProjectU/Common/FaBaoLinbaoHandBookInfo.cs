using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoLinbaoHandBookInfo
{
	[CompilerGenerated]
	private int _0024PfA;

	[CompilerGenerated]
	private int _0024qfA;

	[CompilerGenerated]
	private int _0024QfA;

	[CompilerGenerated]
	private ConfigDataFaBaoLinbaoHBInfo _0024rfA;

	public int LinbaoHandBookId
	{
		[CompilerGenerated]
		get
		{
			return _0024PfA;
		}
		[CompilerGenerated]
		set
		{
			_0024PfA = value;
		}
	}

	public int LinbaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024qfA;
		}
		[CompilerGenerated]
		set
		{
			_0024qfA = value;
		}
	}

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024QfA;
		}
		[CompilerGenerated]
		set
		{
			_0024QfA = value;
		}
	}

	public ConfigDataFaBaoLinbaoHBInfo ConfHandBookInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rfA;
		}
		[CompilerGenerated]
		set
		{
			_0024rfA = value;
		}
	}

	public FaBaoLinbaoHandBookInfo(int p1, int p2)
	{
		LinbaoHandBookId = p1;
		LinbaoId = p2;
		FaBaoId = 0;
		ConfHandBookInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoHBInfo(p1);
	}
}
