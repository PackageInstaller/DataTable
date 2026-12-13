using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompStarCrystalPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterStarCrystalPropertiesProvider _0024CK;

	public ActorCompStarCrystalPropertiesProvider(ICommonActorCompOwner _1, Dictionary<int, int> _1)
		: base(_1)
	{
		int num = _1._0024SGd()._0024MIC();
		_0024CK = new CharacterStarCrystalPropertiesProvider(num, _1);
		_0024pV(_0024CK);
	}

	public override bool _0024dnC()
	{
		_0024CK._0024cbb();
		return true;
	}

	public void _0024zV()
	{
		_0024CK._0024Cbb();
	}
}
