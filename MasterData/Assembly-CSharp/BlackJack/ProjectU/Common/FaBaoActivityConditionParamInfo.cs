using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActivityConditionParamInfo
{
	[CompilerGenerated]
	private FaBaoActivityModeType _0024zEA;

	[CompilerGenerated]
	private List<int> _0024ZEA;

	public FaBaoActivityModeType ActivityMode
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

	public List<int> Params
	{
		[CompilerGenerated]
		get
		{
			return _0024ZEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZEA = value;
		}
	}

	public FaBaoActivityConditionParamInfo()
	{
		Params = new List<int>();
	}
}
