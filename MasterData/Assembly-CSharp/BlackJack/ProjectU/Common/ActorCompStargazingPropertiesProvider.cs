using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompStargazingPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterStargazingPropertiesProvider _0024cK;

	private readonly CharacterBigStarStepPropertiesProvider _0024CK;

	public ActorCompStargazingPropertiesProvider(ICommonActorCompOwner p1, IEnumerable<CharacterStargazingStepInfo> p2, CharacterStargazingStepInfo p3, int p4)
		: base(p1)
	{
		int p5 = p1._0024UHd()._0024IJC();
		_0024cK = new CharacterStargazingPropertiesProvider(p5, p2);
		_0024QV(_0024cK);
		_0024CK = new CharacterBigStarStepPropertiesProvider(p5, p3, p4);
		_0024QV(_0024CK);
	}

	public override bool _0024BoC()
	{
		_0024cK._0024MBb();
		_0024CK._0024Rbb();
		return true;
	}

	public void _0024zV()
	{
		_0024cK._0024nBb();
	}

	public void _0024ZV(int p1)
	{
		_0024CK._0024Sbb(p1);
	}

	public void _0024aw(CharacterStargazingStepInfo p1)
	{
		_0024CK._0024sbb(p1);
	}
}
