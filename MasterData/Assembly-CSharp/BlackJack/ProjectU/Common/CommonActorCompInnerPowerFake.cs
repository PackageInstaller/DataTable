using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPowerFake : ActorCompPropertiesProvider, ICommonActorCompInnerPower, ICommonActorInnerPower, ICommonActorComp, IBufProvider
{
	public CommonActorCompInnerPowerFake(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public int _0024tKC()
	{
		return 0;
	}

	public List<int> _0024TKC()
	{
		return new List<int>();
	}

	public bool _0024uKC()
	{
		return false;
	}

	public void _0024PpC(InnerPowerBranch p1, int p2)
	{
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024UKC()
	{
		return new List<ConfigDataInnerPowerUnitInfo>();
	}

	public virtual bool _0024vKC()
	{
		return false;
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024VKC(int p1)
	{
		return null;
	}

	public bool _0024wKC()
	{
		return false;
	}

	public IEnumerable<int> _0024qpC(bool p1, bool p2 = false)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024QpC(Dictionary<PropertiesId, int> p1)
	{
	}

	public void _0024rpC(Action p1)
	{
	}

	public void _0024RpC(Action p1)
	{
	}

	public IEnumerable<int> GetInnerForceArcaneSkills(bool p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public Dictionary<InnerPowerBranch, int> GetBranch2Level()
	{
		return EnumerableEmptyRefs.EmptyBranch2LevelDictionary;
	}

	public int _0024tpC()
	{
		return 0;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.InnerPower;
	}

	public IEnumerable<int> _0024JoC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
