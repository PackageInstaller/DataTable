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

	public int _0024zfC()
	{
		return 0;
	}

	public List<int> _0024ZfC()
	{
		return new List<int>();
	}

	public bool _0024aFC()
	{
		return false;
	}

	public void _0024UJC(InnerPowerBranch _1, int _1)
	{
	}

	public List<ConfigDataInnerPowerUnitInfo> _0024AFC()
	{
		return new List<ConfigDataInnerPowerUnitInfo>();
	}

	public virtual bool _0024bFC()
	{
		return false;
	}

	public ConfigDataInnerForceArcaneSkillInfo _0024BFC(int _1)
	{
		return null;
	}

	public bool _0024cFC()
	{
		return false;
	}

	public IEnumerable<int> _0024vJC(bool _1, bool _1 = false)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	public void _0024VJC(Dictionary<PropertiesId, int> _1)
	{
	}

	public void _0024wJC(Action _1)
	{
	}

	public void _0024WJC(Action _1)
	{
	}

	public IEnumerable<int> _0024xJC(bool _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public Dictionary<InnerPowerBranch, int> _0024XJC()
	{
		return EnumerableEmptyRefs.EmptyBranch2LevelDictionary;
	}

	public int _0024yJC()
	{
		return 0;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.InnerPower;
	}

	public IEnumerable<int> _0024OIC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
