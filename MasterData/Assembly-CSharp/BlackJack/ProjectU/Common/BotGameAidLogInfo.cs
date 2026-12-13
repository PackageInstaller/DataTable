using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameAidLogInfo
{
	[CompilerGenerated]
	private ulong _0024ObA;

	[CompilerGenerated]
	private string _0024pbA;

	[CompilerGenerated]
	private string _0024PbA;

	[CompilerGenerated]
	private int _0024qbA;

	[CompilerGenerated]
	private string _0024QbA;

	[CompilerGenerated]
	private List<int> _0024rbA;

	[CompilerGenerated]
	private int _0024RbA;

	[CompilerGenerated]
	private int _0024sbA;

	[CompilerGenerated]
	private DateTime _0024SbA;

	public ulong Id
	{
		[CompilerGenerated]
		get
		{
			return _0024ObA;
		}
		[CompilerGenerated]
		set
		{
			_0024ObA = value;
		}
	}

	public string ProviderUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024pbA;
		}
		[CompilerGenerated]
		set
		{
			_0024pbA = value;
		}
	}

	public string AidUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024PbA;
		}
		[CompilerGenerated]
		set
		{
			_0024PbA = value;
		}
	}

	public int AidUserLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024qbA;
		}
		[CompilerGenerated]
		set
		{
			_0024qbA = value;
		}
	}

	public string AidUserName
	{
		[CompilerGenerated]
		get
		{
			return _0024QbA;
		}
		[CompilerGenerated]
		set
		{
			_0024QbA = value;
		}
	}

	public List<int> AidCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024rbA;
		}
		[CompilerGenerated]
		set
		{
			_0024rbA = value;
		}
	}

	public int BattleSceneId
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

	public int BattleType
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

	public DateTime LogTime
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

	public BotGameAidLogInfo()
	{
		AidCharId = new List<int>();
	}
}
