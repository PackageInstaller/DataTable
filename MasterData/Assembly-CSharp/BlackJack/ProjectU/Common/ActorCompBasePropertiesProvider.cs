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
		_0024Vk._0024yAb(_1);
		_0024PV(_0024Vk);
		_0024wk = new CharacterStarPropertiesProvider();
		_0024wk._0024Bbb(_1, _1, _1);
		_0024PV(_0024wk);
	}

	public void _0024QV(int _1)
	{
		_0024Vk._0024YAb(_1);
		_0024wk._0024Cbb(_1);
	}

	public void _0024rV(int _1)
	{
		_0024wk._0024cbb(_1);
	}

	public void _0024RV(List<int> _1)
	{
		_0024wk._0024fbb(_1);
	}
}
