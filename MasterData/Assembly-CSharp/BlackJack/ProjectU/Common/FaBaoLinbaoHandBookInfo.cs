using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoLinbaoHandBookInfo
{
	[CompilerGenerated]
	private int _0024XEA;

	[CompilerGenerated]
	private int _0024yEA;

	[CompilerGenerated]
	private int _0024YEA;

	[CompilerGenerated]
	private ConfigDataFaBaoLinbaoHBInfo _0024zEA;

	public int LinbaoHandBookId
	{
		[CompilerGenerated]
		get
		{
			return _0024XEA;
		}
		[CompilerGenerated]
		set
		{
			_0024XEA = value;
		}
	}

	public int LinbaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024yEA;
		}
		[CompilerGenerated]
		set
		{
			_0024yEA = value;
		}
	}

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024YEA;
		}
		[CompilerGenerated]
		set
		{
			_0024YEA = value;
		}
	}

	public ConfigDataFaBaoLinbaoHBInfo ConfHandBookInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024zEA;
		}
		[CompilerGenerated]
		set
		{
			_0024zEA = value;
		}
	}

	public FaBaoLinbaoHandBookInfo(int _1, int _1)
	{
		LinbaoHandBookId = _1;
		LinbaoId = _1;
		FaBaoId = 0;
		ConfHandBookInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoHBInfo(_1);
	}
}
