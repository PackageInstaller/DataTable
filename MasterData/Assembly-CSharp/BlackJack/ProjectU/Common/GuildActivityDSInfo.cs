using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildActivityDSInfo
{
	public List<GuildActivityInfo> ActivityInfos = new List<GuildActivityInfo>();

	[CompilerGenerated]
	private int _0024ZiA;

	public int LastExpeditionActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZiA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZiA = value;
		}
	}
}
