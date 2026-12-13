using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024OcA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024pcA;

	[CompilerGenerated]
	private readonly CharacterFastUpgradeInfo _0024PcA;

	public int CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024OcA;
		}
		[CompilerGenerated]
		set
		{
			_0024OcA = value;
		}
	}

	public virtual int TargetLevel => 0;

	public Dictionary<int, int> NeedNormalMats
	{
		[CompilerGenerated]
		get
		{
			return _0024pcA;
		}
	}

	public CharacterFastUpgradeInfo Owner
	{
		[CompilerGenerated]
		get
		{
			return _0024PcA;
		}
	}

	public CharFastUpgradeUnitBaseInfo(CharacterFastUpgradeInfo _1)
	{
		_0024PcA = _1;
		_0024pcA = new Dictionary<int, int>();
	}

	public virtual int _0024NCd()
	{
		return TargetLevel;
	}

	public virtual int _0024oCd()
	{
		return CurLevel;
	}

	public virtual bool _0024OCd()
	{
		if (CurLevel < TargetLevel)
		{
			return true;
		}
		return false;
	}
}
