using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaMvpInfo
{
	[CompilerGenerated]
	private string _0024XLA;

	[CompilerGenerated]
	private int _0024yLA;

	[CompilerGenerated]
	private int _0024YLA;

	[CompilerGenerated]
	private PeakArenaMvpType _0024zLA;

	[CompilerGenerated]
	private int _0024ZLA;

	[CompilerGenerated]
	private int _0024amA;

	[CompilerGenerated]
	private int _0024AmA;

	[CompilerGenerated]
	private int _0024bmA;

	[CompilerGenerated]
	private List<int> _0024BmA;

	[CompilerGenerated]
	private int _0024cmA;

	[CompilerGenerated]
	private string _0024CmA;

	[CompilerGenerated]
	private long _0024dmA;

	[CompilerGenerated]
	private int _0024DmA;

	[CompilerGenerated]
	private int _0024emA;

	[CompilerGenerated]
	private List<int> _0024EmA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024XLA;
		}
		[CompilerGenerated]
		set
		{
			_0024XLA = value;
		}
	}

	public int MvpCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024yLA;
		}
		[CompilerGenerated]
		set
		{
			_0024yLA = value;
		}
	}

	public int MvpSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024YLA;
		}
		[CompilerGenerated]
		set
		{
			_0024YLA = value;
		}
	}

	public PeakArenaMvpType MvpType
	{
		[CompilerGenerated]
		get
		{
			return _0024zLA;
		}
		[CompilerGenerated]
		set
		{
			_0024zLA = value;
		}
	}

	public int MvpScore
	{
		[CompilerGenerated]
		get
		{
			return _0024ZLA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZLA = value;
		}
	}

	public int DamageRatio
	{
		[CompilerGenerated]
		get
		{
			return _0024amA;
		}
		[CompilerGenerated]
		set
		{
			_0024amA = value;
		}
	}

	public int DefendRatio
	{
		[CompilerGenerated]
		get
		{
			return _0024AmA;
		}
		[CompilerGenerated]
		set
		{
			_0024AmA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024bmA;
		}
		[CompilerGenerated]
		set
		{
			_0024bmA = value;
		}
	}

	public List<int> KilledCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024BmA;
		}
		[CompilerGenerated]
		set
		{
			_0024BmA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024cmA;
		}
		[CompilerGenerated]
		set
		{
			_0024cmA = value;
		}
	}

	public string UserName
	{
		[CompilerGenerated]
		get
		{
			return _0024CmA;
		}
		[CompilerGenerated]
		set
		{
			_0024CmA = value;
		}
	}

	public long HeadIcon
	{
		[CompilerGenerated]
		get
		{
			return _0024dmA;
		}
		[CompilerGenerated]
		set
		{
			_0024dmA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024DmA;
		}
		[CompilerGenerated]
		set
		{
			_0024DmA = value;
		}
	}

	public int Nameplate
	{
		[CompilerGenerated]
		get
		{
			return _0024emA;
		}
		[CompilerGenerated]
		set
		{
			_0024emA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024EmA;
		}
		[CompilerGenerated]
		set
		{
			_0024EmA = value;
		}
	}

	public override string ToString()
	{
		return string.Format("MvpInfo: UserId={0}, MvpCharId={1}, MvpType={2}, MvpScore={3}, DamageRatio={4}%, DefendRatio={5}%, KillNum={6}, Star={7}, UserName={8}, HeadIcon={9}, Level={10}, Nameplate={11}, KilledCharIds=[{12}], AchievementIds=[{13}]", UserId, MvpCharId, MvpType, MvpScore, DamageRatio, DefendRatio, KillNum, Star, UserName, HeadIcon, Level, Nameplate, (KilledCharIds != null) ? string.Join(",", KilledCharIds) : "", (AchievementIds != null) ? string.Join(",", AchievementIds) : "");
	}
}
