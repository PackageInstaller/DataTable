using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoralePointCompare : ActorBufActiveCondBase
{
	private readonly int _0024rG;

	private readonly int _0024RG;

	public ActorBufActiveCondMoralePointCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024rG = p1.CondParam1;
		_0024RG = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		int p2 = p1._0024El()._0024cFd();
		return PropertyCompare._0024mf(_0024rG, p2, _0024RG);
	}
}
