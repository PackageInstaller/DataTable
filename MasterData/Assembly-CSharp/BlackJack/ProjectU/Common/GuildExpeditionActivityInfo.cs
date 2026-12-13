using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionActivityInfo : GuildActivityInfo
{
	public List<ExpeditionBossInfo> ExpedtionInfos = new List<ExpeditionBossInfo>();

	[CompilerGenerated]
	private int _0024GiA;

	[CompilerGenerated]
	private int _0024hiA;

	public int BossGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024GiA;
		}
		[CompilerGenerated]
		set
		{
			_0024GiA = value;
		}
	}

	public int BossLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024hiA;
		}
		[CompilerGenerated]
		set
		{
			_0024hiA = value;
		}
	}
}
