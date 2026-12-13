using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompStarCrystalPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterStarCrystalPropertiesProvider _0024CK;

	public ActorCompStarCrystalPropertiesProvider(ICommonActorCompOwner _1, Dictionary<int, int> _1)
		: base(_1)
	{
		int num = _1._0024Qcd()._0024QeC();
		_0024CK = new CharacterStarCrystalPropertiesProvider(num, _1);
		_0024PV(_0024CK);
	}

	public override bool _0024GIC()
	{
		_0024CK._0024Abb();
		return true;
	}

	public void _0024ZV()
	{
		_0024CK._0024bbb();
	}
}
