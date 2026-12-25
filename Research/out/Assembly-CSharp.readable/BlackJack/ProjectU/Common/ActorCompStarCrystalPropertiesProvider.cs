using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompStarCrystalPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterStarCrystalPropertiesProvider _0024dK;

	public ActorCompStarCrystalPropertiesProvider(ICommonActorCompOwner p1, Dictionary<int, int> p2)
		: base(p1)
	{
		int p3 = p1._0024UHd()._0024IJC();
		_0024dK = new CharacterStarCrystalPropertiesProvider(p3, p2);
		_0024QV(_0024dK);
	}

	public override bool _0024BoC()
	{
		_0024dK._0024hBb();
		return true;
	}

	public void _0024Aw()
	{
		_0024dK._0024HBb();
	}
}
