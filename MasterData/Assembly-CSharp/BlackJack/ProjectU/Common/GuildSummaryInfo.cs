using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildSummaryInfo
{
	[CompilerGenerated]
	private ulong _0024tHA;

	[CompilerGenerated]
	private string _0024THA;

	[CompilerGenerated]
	private int _0024uHA;

	[CompilerGenerated]
	private int _0024UHA;

	[CompilerGenerated]
	private string _0024vHA;

	[CompilerGenerated]
	private GuildMemberInfo _0024VHA;

	[CompilerGenerated]
	private bool _0024wHA;

	[CompilerGenerated]
	private int _0024WHA;

	[CompilerGenerated]
	private bool _0024xHA;

	[CompilerGenerated]
	private bool _0024XHA;

	[CompilerGenerated]
	private long _0024yHA;

	[CompilerGenerated]
	private DateTime _0024YHA;

	[CompilerGenerated]
	private int _0024zHA;

	[CompilerGenerated]
	private int _0024ZHA;

	public ulong GuildId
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

	public string GuildName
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

	public int Fight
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

	public int LastWeekActivities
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

	public string Announcement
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

	public GuildMemberInfo Chairman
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

	public bool HaveSendJoinReq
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

	public int MemberCount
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

	public bool AutoJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024xHA;
		}
		[CompilerGenerated]
		set
		{
			_0024xHA = value;
		}
	}

	public bool IsMemberFlowFrequently
	{
		[CompilerGenerated]
		get
		{
			return _0024XHA;
		}
		[CompilerGenerated]
		set
		{
			_0024XHA = value;
		}
	}

	public long LastWeekMemberActivity
	{
		[CompilerGenerated]
		get
		{
			return _0024yHA;
		}
		[CompilerGenerated]
		set
		{
			_0024yHA = value;
		}
	}

	public DateTime LastRecruitTime
	{
		[CompilerGenerated]
		get
		{
			return _0024YHA;
		}
		[CompilerGenerated]
		set
		{
			_0024YHA = value;
		}
	}

	public int CompleteExpeditionCount
	{
		[CompilerGenerated]
		get
		{
			return _0024zHA;
		}
		[CompilerGenerated]
		set
		{
			_0024zHA = value;
		}
	}

	public int GuildBattleGradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024ZHA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZHA = value;
		}
	}

	public GuildSimpleInfo _0024jIb()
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
