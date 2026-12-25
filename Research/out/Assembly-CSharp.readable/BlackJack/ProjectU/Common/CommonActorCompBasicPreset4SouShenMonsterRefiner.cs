using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicPreset4SouShenMonsterRefiner : CommonActorCompBasicPreset
{
	public CommonActorCompBasicPreset4SouShenMonsterRefiner(ICommonActorCompOwner p1, ICommonActorBasicDataContainer p2, Dictionary<PropertiesId, Fix64> p3)
		: base(p1, p2, p3)
	{
	}

	public override IEnumerable<int> _0024JoC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
