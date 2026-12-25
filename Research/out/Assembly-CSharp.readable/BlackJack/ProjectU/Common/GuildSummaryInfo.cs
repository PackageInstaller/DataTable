using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildSummaryInfo
{
	[CompilerGenerated]
	private ulong _0024liA;

	[CompilerGenerated]
	private string _0024LiA;

	[CompilerGenerated]
	private int _0024miA;

	[CompilerGenerated]
	private int _0024MiA;

	[CompilerGenerated]
	private string _0024niA;

	[CompilerGenerated]
	private GuildMemberInfo _0024NiA;

	[CompilerGenerated]
	private bool _0024oiA;

	[CompilerGenerated]
	private int _0024OiA;

	[CompilerGenerated]
	private bool _0024piA;

	[CompilerGenerated]
	private bool _0024PiA;

	[CompilerGenerated]
	private long _0024qiA;

	[CompilerGenerated]
	private DateTime _0024QiA;

	[CompilerGenerated]
	private int _0024riA;

	[CompilerGenerated]
	private int _0024RiA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024liA;
		}
		[CompilerGenerated]
		set
		{
			_0024liA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024LiA;
		}
		[CompilerGenerated]
		set
		{
			_0024LiA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024miA;
		}
		[CompilerGenerated]
		set
		{
			_0024miA = value;
		}
	}

	public int LastWeekActivities
	{
		[CompilerGenerated]
		get
		{
			return _0024MiA;
		}
		[CompilerGenerated]
		set
		{
			_0024MiA = value;
		}
	}

	public string Announcement
	{
		[CompilerGenerated]
		get
		{
			return _0024niA;
		}
		[CompilerGenerated]
		set
		{
			_0024niA = value;
		}
	}

	public GuildMemberInfo Chairman
	{
		[CompilerGenerated]
		get
		{
			return _0024NiA;
		}
		[CompilerGenerated]
		set
		{
			_0024NiA = value;
		}
	}

	public bool HaveSendJoinReq
	{
		[CompilerGenerated]
		get
		{
			return _0024oiA;
		}
		[CompilerGenerated]
		set
		{
			_0024oiA = value;
		}
	}

	public int MemberCount
	{
		[CompilerGenerated]
		get
		{
			return _0024OiA;
		}
		[CompilerGenerated]
		set
		{
			_0024OiA = value;
		}
	}

	public bool AutoJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024piA;
		}
		[CompilerGenerated]
		set
		{
			_0024piA = value;
		}
	}

	public bool IsMemberFlowFrequently
	{
		[CompilerGenerated]
		get
		{
			return _0024PiA;
		}
		[CompilerGenerated]
		set
		{
			_0024PiA = value;
		}
	}

	public long LastWeekMemberActivity
	{
		[CompilerGenerated]
		get
		{
			return _0024qiA;
		}
		[CompilerGenerated]
		set
		{
			_0024qiA = value;
		}
	}

	public DateTime LastRecruitTime
	{
		[CompilerGenerated]
		get
		{
			return _0024QiA;
		}
		[CompilerGenerated]
		set
		{
			_0024QiA = value;
		}
	}

	public int CompleteExpeditionCount
	{
		[CompilerGenerated]
		get
		{
			return _0024riA;
		}
		[CompilerGenerated]
		set
		{
			_0024riA = value;
		}
	}

	public int GuildBattleGradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024RiA;
		}
		[CompilerGenerated]
		set
		{
			_0024RiA = value;
		}
	}

	public GuildSimpleInfo _0024pjb()
	{
		return new GuildSimpleInfo
		{
			GuildName = GuildName,
			GuildId = GuildId,
			Fight = Fight,
			Chairman = Chairman.Summary
		};
	}
}
