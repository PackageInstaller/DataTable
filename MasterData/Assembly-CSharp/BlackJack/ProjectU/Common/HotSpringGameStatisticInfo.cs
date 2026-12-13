using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class HotSpringGameStatisticInfo
{
	[CompilerGenerated]
	private int _0024LjA;

	public List<HotSpringRoleInteractInfo> RoleInfos = new List<HotSpringRoleInteractInfo>();

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024LjA;
		}
		[CompilerGenerated]
		set
		{
			_0024LjA = value;
		}
	}
}
