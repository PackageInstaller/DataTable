using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActivityConditionParamInfo
{
	[CompilerGenerated]
	private FaBaoActivityModeType _0024cfA;

	[CompilerGenerated]
	private List<int> _0024CfA;

	public FaBaoActivityModeType ActivityMode
	{
		[CompilerGenerated]
		get
		{
			return _0024cfA;
		}
		[CompilerGenerated]
		set
		{
			_0024cfA = value;
		}
	}

	public List<int> Params
	{
		[CompilerGenerated]
		get
		{
			return _0024CfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CfA = value;
		}
	}

	public FaBaoActivityConditionParamInfo()
	{
		Params = new List<int>();
	}
}
