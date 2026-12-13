using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompStargazingPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterStargazingPropertiesProvider _0024BK;

	private readonly CharacterBigStarStepPropertiesProvider _0024cK;

	public ActorCompStargazingPropertiesProvider(ICommonActorCompOwner _1, IEnumerable<CharacterStargazingStepInfo> _1, CharacterStargazingStepInfo _1, int _1)
		: base(_1)
	{
		int num = _1._0024SGd()._0024MIC();
		_0024BK = new CharacterStargazingPropertiesProvider(num, _1);
		_0024pV(_0024BK);
		_0024cK = new CharacterBigStarStepPropertiesProvider(num, _1, _1);
		_0024pV(_0024cK);
	}

	public override bool _0024dnC()
	{
		_0024BK._0024Hbb();
		_0024cK._0024MAb();
		return true;
	}

	public void _0024XV()
	{
		_0024BK._0024ibb();
	}

	public void _0024yV(int _1)
	{
		_0024cK._0024NAb(_1);
	}

	public void _0024YV(CharacterStargazingStepInfo _1)
	{
		_0024cK._0024nAb(_1);
	}
}
