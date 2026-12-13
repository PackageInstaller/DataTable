using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionActivityInfo : GuildActivityInfo
{
	public List<ExpeditionBossInfo> ExpedtionInfos = new List<ExpeditionBossInfo>();

	[CompilerGenerated]
	private int _0024DiA;

	[CompilerGenerated]
	private int _0024eiA;

	public int BossGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024DiA;
		}
		[CompilerGenerated]
		set
		{
			_0024DiA = value;
		}
	}

	public int BossLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024eiA;
		}
		[CompilerGenerated]
		set
		{
			_0024eiA = value;
		}
	}
}
