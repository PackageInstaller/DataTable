using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoralePointCompare : ActorBufActiveCondBase
{
	private readonly int _0024rG;

	private readonly int _0024RG;

	public ActorBufActiveCondMoralePointCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024rG = _1.CondParam1;
		_0024RG = _1.CondParam2;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		int num = _1._0024El()._0024aEd();
		return PropertyCompare._0024mf(_0024rG, num, _0024RG);
	}
}
