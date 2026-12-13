using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class TeamSummary
{
	[CompilerGenerated]
	private UserSummary _0024lFA;

	[CompilerGenerated]
	private int _0024LFA;

	[CompilerGenerated]
	private int _0024mFA;

	[CompilerGenerated]
	private int _0024MFA;

	[CompilerGenerated]
	private bool _0024nFA;

	public UserSummary Sumamry
	{
		[CompilerGenerated]
		get
		{
			return _0024lFA;
		}
		[CompilerGenerated]
		set
		{
			_0024lFA = value;
		}
	}

	public int ShowCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024LFA;
		}
		[CompilerGenerated]
		set
		{
			_0024LFA = value;
		}
	}

	public int WeaponId
	{
		[CompilerGenerated]
		get
		{
			return _0024mFA;
		}
		[CompilerGenerated]
		set
		{
			_0024mFA = value;
		}
	}

	public int WeaponGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024MFA;
		}
		[CompilerGenerated]
		set
		{
			_0024MFA = value;
		}
	}

	public bool HaveSecretsBuff
	{
		[CompilerGenerated]
		get
		{
			return _0024nFA;
		}
		[CompilerGenerated]
		set
		{
			_0024nFA = value;
		}
	}

	public string UserId => Sumamry.UserId;
}
