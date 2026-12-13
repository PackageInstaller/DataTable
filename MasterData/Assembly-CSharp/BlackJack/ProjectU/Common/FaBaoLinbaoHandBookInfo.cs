using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoLinbaoHandBookInfo
{
	[CompilerGenerated]
	private int _0024UEA;

	[CompilerGenerated]
	private int _0024vEA;

	[CompilerGenerated]
	private int _0024VEA;

	[CompilerGenerated]
	private ConfigDataFaBaoLinbaoHBInfo _0024wEA;

	public int LinbaoHandBookId
	{
		[CompilerGenerated]
		get
		{
			return _0024UEA;
		}
		[CompilerGenerated]
		set
		{
			_0024UEA = value;
		}
	}

	public int LinbaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024vEA;
		}
		[CompilerGenerated]
		set
		{
			_0024vEA = value;
		}
	}

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024VEA;
		}
		[CompilerGenerated]
		set
		{
			_0024VEA = value;
		}
	}

	public ConfigDataFaBaoLinbaoHBInfo ConfHandBookInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024wEA;
		}
		[CompilerGenerated]
		set
		{
			_0024wEA = value;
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
