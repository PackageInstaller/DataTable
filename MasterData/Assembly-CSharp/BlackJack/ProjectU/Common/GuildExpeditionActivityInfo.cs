using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionActivityInfo : GuildActivityInfo
{
	public List<ExpeditionBossInfo> ExpedtionInfos = new List<ExpeditionBossInfo>();

	[CompilerGenerated]
	private int _0024YiA;

	[CompilerGenerated]
	private int _0024ziA;

	public int BossGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024YiA;
		}
		[CompilerGenerated]
		set
		{
			_0024YiA = value;
		}
	}

	public int BossLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024ziA;
		}
		[CompilerGenerated]
		set
		{
			_0024ziA = value;
		}
	}
}
