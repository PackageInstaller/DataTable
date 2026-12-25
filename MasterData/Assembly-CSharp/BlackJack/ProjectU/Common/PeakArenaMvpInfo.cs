using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaMvpInfo
{
	[CompilerGenerated]
	private string _0024bnA;

	[CompilerGenerated]
	private int _0024BnA;

	[CompilerGenerated]
	private int _0024cnA;

	[CompilerGenerated]
	private PeakArenaMvpType _0024CnA;

	[CompilerGenerated]
	private int _0024dnA;

	[CompilerGenerated]
	private int _0024DnA;

	[CompilerGenerated]
	private int _0024enA;

	[CompilerGenerated]
	private int _0024EnA;

	[CompilerGenerated]
	private List<int> _0024fnA;

	[CompilerGenerated]
	private int _0024FnA;

	[CompilerGenerated]
	private string _0024gnA;

	[CompilerGenerated]
	private long _0024GnA;

	[CompilerGenerated]
	private int _0024hnA;

	[CompilerGenerated]
	private int _0024HnA;

	[CompilerGenerated]
	private List<int> _0024inA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024bnA;
		}
		[CompilerGenerated]
		set
		{
			_0024bnA = value;
		}
	}

	public int MvpCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024BnA;
		}
		[CompilerGenerated]
		set
		{
			_0024BnA = value;
		}
	}

	public int MvpSkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024cnA;
		}
		[CompilerGenerated]
		set
		{
			_0024cnA = value;
		}
	}

	public PeakArenaMvpType MvpType
	{
		[CompilerGenerated]
		get
		{
			return _0024CnA;
		}
		[CompilerGenerated]
		set
		{
			_0024CnA = value;
		}
	}

	public int MvpScore
	{
		[CompilerGenerated]
		get
		{
			return _0024dnA;
		}
		[CompilerGenerated]
		set
		{
			_0024dnA = value;
		}
	}

	public int DamageRatio
	{
		[CompilerGenerated]
		get
		{
			return _0024DnA;
		}
		[CompilerGenerated]
		set
		{
			_0024DnA = value;
		}
	}

	public int DefendRatio
	{
		[CompilerGenerated]
		get
		{
			return _0024enA;
		}
		[CompilerGenerated]
		set
		{
			_0024enA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024EnA;
		}
		[CompilerGenerated]
		set
		{
			_0024EnA = value;
		}
	}

	public List<int> KilledCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024fnA;
		}
		[CompilerGenerated]
		set
		{
			_0024fnA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024FnA;
		}
		[CompilerGenerated]
		set
		{
			_0024FnA = value;
		}
	}

	public string UserName
	{
		[CompilerGenerated]
		get
		{
			return _0024gnA;
		}
		[CompilerGenerated]
		set
		{
			_0024gnA = value;
		}
	}

	public long HeadIcon
	{
		[CompilerGenerated]
		get
		{
			return _0024GnA;
		}
		[CompilerGenerated]
		set
		{
			_0024GnA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024hnA;
		}
		[CompilerGenerated]
		set
		{
			_0024hnA = value;
		}
	}

	public int Nameplate
	{
		[CompilerGenerated]
		get
		{
			return _0024HnA;
		}
		[CompilerGenerated]
		set
		{
			_0024HnA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024inA;
		}
		[CompilerGenerated]
		set
		{
			_0024inA = value;
		}
	}

	public override string ToString()
	{
		return string.Format("MvpInfo: UserId={0}, MvpCharId={1}, MvpType={2}, MvpScore={3}, DamageRatio={4}%, DefendRatio={5}%, KillNum={6}, Star={7}, UserName={8}, HeadIcon={9}, Level={10}, Nameplate={11}, KilledCharIds=[{12}], AchievementIds=[{13}]", UserId, MvpCharId, MvpType, MvpScore, DamageRatio, DefendRatio, KillNum, Star, UserName, HeadIcon, Level, Nameplate, (KilledCharIds != null) ? string.Join(",", KilledCharIds) : "", (AchievementIds != null) ? string.Join(",", AchievementIds) : "");
	}
}
