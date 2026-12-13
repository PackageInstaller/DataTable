using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorCompStargazingPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly CharacterStargazingPropertiesProvider _0024BK;

	private readonly CharacterBigStarStepPropertiesProvider _0024cK;

	public ActorCompStargazingPropertiesProvider(ICommonActorCompOwner _1, IEnumerable<CharacterStargazingStepInfo> _1, CharacterStargazingStepInfo _1, int _1)
		: base(_1)
	{
		int num = _1._0024Qcd()._0024QeC();
		_0024BK = new CharacterStargazingPropertiesProvider(num, _1);
		_0024PV(_0024BK);
		_0024cK = new CharacterBigStarStepPropertiesProvider(num, _1, _1);
		_0024PV(_0024cK);
	}

	public override bool _0024GIC()
	{
		_0024BK._0024gbb();
		_0024cK._0024lAb();
		return true;
	}

	public void _0024yV()
	{
		_0024BK._0024Gbb();
	}

	public void _0024YV(int _1)
	{
		_0024cK._0024mAb(_1);
	}

	public void _0024zV(CharacterStargazingStepInfo _1)
	{
		_0024cK._0024LAb(_1);
	}
}
