using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024RcA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024scA;

	[CompilerGenerated]
	private readonly CharacterFastUpgradeInfo _0024ScA;

	public int CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024RcA;
		}
		[CompilerGenerated]
		set
		{
			_0024RcA = value;
		}
	}

	public virtual int TargetLevel => 0;

	public Dictionary<int, int> NeedNormalMats
	{
		[CompilerGenerated]
		get
		{
			return _0024scA;
		}
	}

	public CharacterFastUpgradeInfo Owner
	{
		[CompilerGenerated]
		get
		{
			return _0024ScA;
		}
	}

	public CharFastUpgradeUnitBaseInfo(CharacterFastUpgradeInfo _1)
	{
		_0024ScA = _1;
		_0024scA = new Dictionary<int, int>();
	}

	public virtual int _0024Phd()
	{
		return TargetLevel;
	}

	public virtual int _0024qhd()
	{
		return CurLevel;
	}

	public virtual bool _0024Qhd()
	{
		if (CurLevel < TargetLevel)
		{
			return true;
		}
		return false;
	}
}
