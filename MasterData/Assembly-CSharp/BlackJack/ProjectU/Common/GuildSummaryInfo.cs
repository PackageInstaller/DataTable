using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildSummaryInfo
{
	[CompilerGenerated]
	private ulong _0024qHA;

	[CompilerGenerated]
	private string _0024QHA;

	[CompilerGenerated]
	private int _0024rHA;

	[CompilerGenerated]
	private int _0024RHA;

	[CompilerGenerated]
	private string _0024sHA;

	[CompilerGenerated]
	private GuildMemberInfo _0024SHA;

	[CompilerGenerated]
	private bool _0024tHA;

	[CompilerGenerated]
	private int _0024THA;

	[CompilerGenerated]
	private bool _0024uHA;

	[CompilerGenerated]
	private bool _0024UHA;

	[CompilerGenerated]
	private long _0024vHA;

	[CompilerGenerated]
	private DateTime _0024VHA;

	[CompilerGenerated]
	private int _0024wHA;

	[CompilerGenerated]
	private int _0024WHA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024qHA;
		}
		[CompilerGenerated]
		set
		{
			_0024qHA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024QHA;
		}
		[CompilerGenerated]
		set
		{
			_0024QHA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024rHA;
		}
		[CompilerGenerated]
		set
		{
			_0024rHA = value;
		}
	}

	public int LastWeekActivities
	{
		[CompilerGenerated]
		get
		{
			return _0024RHA;
		}
		[CompilerGenerated]
		set
		{
			_0024RHA = value;
		}
	}

	public string Announcement
	{
		[CompilerGenerated]
		get
		{
			return _0024sHA;
		}
		[CompilerGenerated]
		set
		{
			_0024sHA = value;
		}
	}

	public GuildMemberInfo Chairman
	{
		[CompilerGenerated]
		get
		{
			return _0024SHA;
		}
		[CompilerGenerated]
		set
		{
			_0024SHA = value;
		}
	}

	public bool HaveSendJoinReq
	{
		[CompilerGenerated]
		get
		{
			return _0024tHA;
		}
		[CompilerGenerated]
		set
		{
			_0024tHA = value;
		}
	}

	public int MemberCount
	{
		[CompilerGenerated]
		get
		{
			return _0024THA;
		}
		[CompilerGenerated]
		set
		{
			_0024THA = value;
		}
	}

	public bool AutoJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024uHA;
		}
		[CompilerGenerated]
		set
		{
			_0024uHA = value;
		}
	}

	public bool IsMemberFlowFrequently
	{
		[CompilerGenerated]
		get
		{
			return _0024UHA;
		}
		[CompilerGenerated]
		set
		{
			_0024UHA = value;
		}
	}

	public long LastWeekMemberActivity
	{
		[CompilerGenerated]
		get
		{
			return _0024vHA;
		}
		[CompilerGenerated]
		set
		{
			_0024vHA = value;
		}
	}

	public DateTime LastRecruitTime
	{
		[CompilerGenerated]
		get
		{
			return _0024VHA;
		}
		[CompilerGenerated]
		set
		{
			_0024VHA = value;
		}
	}

	public int CompleteExpeditionCount
	{
		[CompilerGenerated]
		get
		{
			return _0024wHA;
		}
		[CompilerGenerated]
		set
		{
			_0024wHA = value;
		}
	}

	public int GuildBattleGradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024WHA;
		}
		[CompilerGenerated]
		set
		{
			_0024WHA = value;
		}
	}

	public GuildSimpleInfo _0024GIb()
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
