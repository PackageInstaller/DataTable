using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompBasePropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterLevelPropertiesProvider _0024wk;

	private readonly CharacterStarPropertiesProvider _0024Wk;

	public ActorCompBasePropertiesProvider(ICommonActorCompOwner p1, int p2, int p3, int p4)
		: base(p1)
	{
		_0024wk = new CharacterLevelPropertiesProvider();
		_0024wk._0024EBb(p3);
		_0024QV(_0024wk);
		_0024Wk = new CharacterStarPropertiesProvider();
		_0024Wk._0024iBb(p2, p4, p3);
		_0024QV(_0024Wk);
	}

	public void _0024RV(int p1)
	{
		_0024wk._0024fBb(p1);
		_0024Wk._0024jBb(p1);
	}

	public void _0024sV(int p1)
	{
		_0024Wk._0024IBb(p1);
	}

	public void _0024SV(List<int> p1)
	{
		_0024Wk._0024LBb(p1);
	}
}
