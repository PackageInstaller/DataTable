using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAidLogInfo
{
	[CompilerGenerated]
	private ulong _0024JBA;

	[CompilerGenerated]
	private string _0024kBA;

	[CompilerGenerated]
	private string _0024KBA;

	[CompilerGenerated]
	private int _0024lBA;

	[CompilerGenerated]
	private string _0024LBA;

	[CompilerGenerated]
	private List<int> _0024mBA;

	[CompilerGenerated]
	private int _0024MBA;

	[CompilerGenerated]
	private int _0024nBA;

	[CompilerGenerated]
	private DateTime _0024NBA;

	public ulong Id
	{
		[CompilerGenerated]
		get
		{
			return _0024JBA;
		}
		[CompilerGenerated]
		set
		{
			_0024JBA = value;
		}
	}

	public string ProviderUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024kBA;
		}
		[CompilerGenerated]
		set
		{
			_0024kBA = value;
		}
	}

	public string AidUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024KBA;
		}
		[CompilerGenerated]
		set
		{
			_0024KBA = value;
		}
	}

	public int AidUserLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024lBA;
		}
		[CompilerGenerated]
		set
		{
			_0024lBA = value;
		}
	}

	public string AidUserName
	{
		[CompilerGenerated]
		get
		{
			return _0024LBA;
		}
		[CompilerGenerated]
		set
		{
			_0024LBA = value;
		}
	}

	public List<int> AidCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024mBA;
		}
		[CompilerGenerated]
		set
		{
			_0024mBA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024MBA;
		}
		[CompilerGenerated]
		set
		{
			_0024MBA = value;
		}
	}

	public int BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024nBA;
		}
		[CompilerGenerated]
		set
		{
			_0024nBA = value;
		}
	}

	public DateTime LogTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NBA;
		}
		[CompilerGenerated]
		set
		{
			_0024NBA = value;
		}
	}

	public BotGameAidLogInfo()
	{
		AidCharId = new List<int>();
	}
}
