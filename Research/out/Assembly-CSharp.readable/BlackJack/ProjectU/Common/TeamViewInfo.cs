using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TeamViewInfo
{
	[CompilerGenerated]
	private GameFunctionType _0024VtA;

	public List<int> SectionIds = new List<int>();

	public GameFunctionType GameFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024VtA;
		}
		[CompilerGenerated]
		set
		{
			_0024VtA = value;
		}
	}
}
