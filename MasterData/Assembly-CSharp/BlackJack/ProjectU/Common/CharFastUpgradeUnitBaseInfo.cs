using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024JCA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024kCA;

	[CompilerGenerated]
	private readonly CharacterFastUpgradeInfo _0024KCA;

	public int CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024JCA;
		}
		[CompilerGenerated]
		set
		{
			_0024JCA = value;
		}
	}

	public virtual int TargetLevel => 0;

	public Dictionary<int, int> NeedNormalMats
	{
		[CompilerGenerated]
		get
		{
			return _0024kCA;
		}
	}

	public CharacterFastUpgradeInfo Owner
	{
		[CompilerGenerated]
		get
		{
			return _0024KCA;
		}
	}

	public CharFastUpgradeUnitBaseInfo(CharacterFastUpgradeInfo p1)
	{
		_0024KCA = p1;
		_0024kCA = new Dictionary<int, int>();
	}

	public virtual int _0024Rid()
	{
		return TargetLevel;
	}

	public virtual int _0024sid()
	{
		return CurLevel;
	}

	public virtual bool _0024Sid()
	{
		if (CurLevel < TargetLevel)
		{
			return true;
		}
		return false;
	}
}
