using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaMvpInfo
{
	[CompilerGenerated]
	private string _0024iMA;

	[CompilerGenerated]
	private int _0024IMA;

	[CompilerGenerated]
	private int _0024jMA;

	[CompilerGenerated]
	private PeakArenaMvpType _0024JMA;

	[CompilerGenerated]
	private int _0024kMA;

	[CompilerGenerated]
	private int _0024KMA;

	[CompilerGenerated]
	private int _0024lMA;

	[CompilerGenerated]
	private int _0024LMA;

	[CompilerGenerated]
	private List<int> _0024mMA;

	[CompilerGenerated]
	private int _0024MMA;

	[CompilerGenerated]
	private string _0024nMA;

	[CompilerGenerated]
	private long _0024NMA;

	[CompilerGenerated]
	private int _0024oMA;

	[CompilerGenerated]
	private int _0024OMA;

	[CompilerGenerated]
	private List<int> _0024pMA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iMA;
		}
		[CompilerGenerated]
		set
		{
			_0024iMA = value;
		}
	}

	public int MvpCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024IMA;
		}
		[CompilerGenerated]
		set
		{
			_0024IMA = value;
		}
	}

	public int MvpSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024jMA;
		}
		[CompilerGenerated]
		set
		{
			_0024jMA = value;
		}
	}

	public PeakArenaMvpType MvpType
	{
		[CompilerGenerated]
		get
		{
			return _0024JMA;
		}
		[CompilerGenerated]
		set
		{
			_0024JMA = value;
		}
	}

	public int MvpScore
	{
		[CompilerGenerated]
		get
		{
			return _0024kMA;
		}
		[CompilerGenerated]
		set
		{
			_0024kMA = value;
		}
	}

	public int DamageRatio
	{
		[CompilerGenerated]
		get
		{
			return _0024KMA;
		}
		[CompilerGenerated]
		set
		{
			_0024KMA = value;
		}
	}

	public int DefendRatio
	{
		[CompilerGenerated]
		get
		{
			return _0024lMA;
		}
		[CompilerGenerated]
		set
		{
			_0024lMA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024LMA;
		}
		[CompilerGenerated]
		set
		{
			_0024LMA = value;
		}
	}

	public List<int> KilledCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024mMA;
		}
		[CompilerGenerated]
		set
		{
			_0024mMA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024MMA;
		}
		[CompilerGenerated]
		set
		{
			_0024MMA = value;
		}
	}

	public string UserName
	{
		[CompilerGenerated]
		get
		{
			return _0024nMA;
		}
		[CompilerGenerated]
		set
		{
			_0024nMA = value;
		}
	}

	public long HeadIcon
	{
		[CompilerGenerated]
		get
		{
			return _0024NMA;
		}
		[CompilerGenerated]
		set
		{
			_0024NMA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024oMA;
		}
		[CompilerGenerated]
		set
		{
			_0024oMA = value;
		}
	}

	public int Nameplate
	{
		[CompilerGenerated]
		get
		{
			return _0024OMA;
		}
		[CompilerGenerated]
		set
		{
			_0024OMA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024pMA;
		}
		[CompilerGenerated]
		set
		{
			_0024pMA = value;
		}
	}

	public override string ToString()
	{
		return string.Format("MvpInfo: UserId={0}, MvpCharId={1}, MvpType={2}, MvpScore={3}, DamageRatio={4}%, DefendRatio={5}%, KillNum={6}, Star={7}, UserName={8}, HeadIcon={9}, Level={10}, Nameplate={11}, KilledCharIds=[{12}], AchievementIds=[{13}]", UserId, MvpCharId, MvpType, MvpScore, DamageRatio, DefendRatio, KillNum, Star, UserName, HeadIcon, Level, Nameplate, (KilledCharIds != null) ? string.Join(",", KilledCharIds) : "", (AchievementIds != null) ? string.Join(",", AchievementIds) : "");
	}
}
