using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompBasePropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterLevelPropertiesProvider _0024Vk;

	private readonly CharacterStarPropertiesProvider _0024wk;

	public ActorCompBasePropertiesProvider(ICommonActorCompOwner _1, int _1, int _1, int _1)
		: base(_1)
	{
		_0024Vk = new CharacterLevelPropertiesProvider();
		_0024Vk._0024ZAb(_1);
		_0024pV(_0024Vk);
		_0024wk = new CharacterStarPropertiesProvider();
		_0024wk._0024dbb(_1, _1, _1);
		_0024pV(_0024wk);
	}

	public void _0024qV(int _1)
	{
		_0024Vk._0024abb(_1);
		_0024wk._0024ebb(_1);
	}

	public void _0024QV(int _1)
	{
		_0024wk._0024Dbb(_1);
	}

	public void _0024rV(List<int> _1)
	{
		_0024wk._0024Gbb(_1);
	}
}
