using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActivityConditionParamInfo
{
	[CompilerGenerated]
	private FaBaoActivityModeType _0024ufA;

	[CompilerGenerated]
	private List<int> _0024UfA;

	public FaBaoActivityModeType ActivityMode
	{
		[CompilerGenerated]
		get
		{
			return _0024ufA;
		}
		[CompilerGenerated]
		set
		{
			_0024ufA = value;
		}
	}

	public List<int> Params
	{
		[CompilerGenerated]
		get
		{
			return _0024UfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UfA = value;
		}
	}

	public FaBaoActivityConditionParamInfo()
	{
		Params = new List<int>();
	}
}
