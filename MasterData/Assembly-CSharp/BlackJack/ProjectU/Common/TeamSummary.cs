using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class TeamSummary
{
	[CompilerGenerated]
	private UserSummary _0024oFA;

	[CompilerGenerated]
	private int _0024OFA;

	[CompilerGenerated]
	private int _0024pFA;

	[CompilerGenerated]
	private int _0024PFA;

	[CompilerGenerated]
	private bool _0024qFA;

	public UserSummary Sumamry
	{
		[CompilerGenerated]
		get
		{
			return _0024oFA;
		}
		[CompilerGenerated]
		set
		{
			_0024oFA = value;
		}
	}

	public int ShowCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024OFA;
		}
		[CompilerGenerated]
		set
		{
			_0024OFA = value;
		}
	}

	public int WeaponId
	{
		[CompilerGenerated]
		get
		{
			return _0024pFA;
		}
		[CompilerGenerated]
		set
		{
			_0024pFA = value;
		}
	}

	public int WeaponGrade
	{
		[CompilerGenerated]
		get
		{
			return _0024PFA;
		}
		[CompilerGenerated]
		set
		{
			_0024PFA = value;
		}
	}

	public bool HaveSecretsBuff
	{
		[CompilerGenerated]
		get
		{
			return _0024qFA;
		}
		[CompilerGenerated]
		set
		{
			_0024qFA = value;
		}
	}

	public string UserId => Sumamry.UserId;
}
