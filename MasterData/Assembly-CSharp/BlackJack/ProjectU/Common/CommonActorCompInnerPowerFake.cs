using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompInnerPowerFake : ActorCompPropertiesProvider, ICommonActorCompInnerPower, ICommonActorInnerPower, ICommonActorComp, IBufProvider
{
	public CommonActorCompInnerPowerFake(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public int _0024VJC()
	{
		return 0;
	}

	public List<int> _0024wJC()
	{
		return new List<int>();
	}

	public bool _0024WJC()
	{
		return false;
	}

	public void _0024roC(InnerPowerBranch _1, int _1)
	{
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024xJC()
	{
		return new List<ConfigDataInnerPowerUnitInfo>();
	}

	public virtual bool _0024XJC()
	{
		return false;
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024yJC(int _1)
	{
		return null;
	}

	public bool _0024YJC()
	{
		return false;
	}

	public IEnumerable<int> _0024RoC(bool _1, bool _1 = false)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024soC(Dictionary<PropertiesId, int> _1)
	{
	}

	public void _0024SoC(Action _1)
	{
	}

	public void _0024toC(Action _1)
	{
	}

	public IEnumerable<int> _0024ToC(bool _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public Dictionary<InnerPowerBranch, int> _0024uoC()
	{
		return EnumerableEmptyRefs.EmptyBranch2LevelDictionary;
	}

	public int _0024UoC()
	{
		return 0;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.InnerPower;
	}

	public IEnumerable<int> _0024lnC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
