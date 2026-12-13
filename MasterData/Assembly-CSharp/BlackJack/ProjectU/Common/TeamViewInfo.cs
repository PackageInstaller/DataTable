using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TeamViewInfo
{
	[CompilerGenerated]
	private GameFunctionType _0024CtA;

	public List<int> SectionIds = new List<int>();

	public GameFunctionType GameFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024CtA;
		}
		[CompilerGenerated]
		set
		{
			_0024CtA = value;
		}
	}
}
