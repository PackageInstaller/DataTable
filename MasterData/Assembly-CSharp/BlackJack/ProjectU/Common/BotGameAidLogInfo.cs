using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAidLogInfo
{
	[CompilerGenerated]
	private ulong _0024RbA;

	[CompilerGenerated]
	private string _0024sbA;

	[CompilerGenerated]
	private string _0024SbA;

	[CompilerGenerated]
	private int _0024tbA;

	[CompilerGenerated]
	private string _0024TbA;

	[CompilerGenerated]
	private List<int> _0024ubA;

	[CompilerGenerated]
	private int _0024UbA;

	[CompilerGenerated]
	private int _0024vbA;

	[CompilerGenerated]
	private DateTime _0024VbA;

	public ulong Id
	{
		[CompilerGenerated]
		get
		{
			return _0024RbA;
		}
		[CompilerGenerated]
		set
		{
			_0024RbA = value;
		}
	}

	public string ProviderUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024sbA;
		}
		[CompilerGenerated]
		set
		{
			_0024sbA = value;
		}
	}

	public string AidUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024SbA;
		}
		[CompilerGenerated]
		set
		{
			_0024SbA = value;
		}
	}

	public int AidUserLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024tbA;
		}
		[CompilerGenerated]
		set
		{
			_0024tbA = value;
		}
	}

	public string AidUserName
	{
		[CompilerGenerated]
		get
		{
			return _0024TbA;
		}
		[CompilerGenerated]
		set
		{
			_0024TbA = value;
		}
	}

	public List<int> AidCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024ubA;
		}
		[CompilerGenerated]
		set
		{
			_0024ubA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024UbA;
		}
		[CompilerGenerated]
		set
		{
			_0024UbA = value;
		}
	}

	public int BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024vbA;
		}
		[CompilerGenerated]
		set
		{
			_0024vbA = value;
		}
	}

	public DateTime LogTime
	{
		[CompilerGenerated]
		get
		{
			return _0024VbA;
		}
		[CompilerGenerated]
		set
		{
			_0024VbA = value;
		}
	}

	public BotGameAidLogInfo()
	{
		AidCharId = new List<int>();
	}
}
