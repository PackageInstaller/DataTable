using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class TeamSummary
{
	[CompilerGenerated]
	private UserSummary _0024ggA;

	[CompilerGenerated]
	private int _0024GgA;

	[CompilerGenerated]
	private int _0024hgA;

	[CompilerGenerated]
	private int _0024HgA;

	[CompilerGenerated]
	private bool _0024igA;

	public UserSummary Sumamry
	{
		[CompilerGenerated]
		get
		{
			return _0024ggA;
		}
		[CompilerGenerated]
		set
		{
			_0024ggA = value;
		}
	}

	public int ShowCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024GgA;
		}
		[CompilerGenerated]
		set
		{
			_0024GgA = value;
		}
	}

	public int WeaponId
	{
		[CompilerGenerated]
		get
		{
			return _0024hgA;
		}
		[CompilerGenerated]
		set
		{
			_0024hgA = value;
		}
	}

	public int WeaponGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024HgA;
		}
		[CompilerGenerated]
		set
		{
			_0024HgA = value;
		}
	}

	public bool HaveSecretsBuff
	{
		[CompilerGenerated]
		get
		{
			return _0024igA;
		}
		[CompilerGenerated]
		set
		{
			_0024igA = value;
		}
	}

	public string UserId => Sumamry.UserId;
}
