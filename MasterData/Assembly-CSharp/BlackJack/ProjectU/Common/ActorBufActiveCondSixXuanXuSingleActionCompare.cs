using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSixXuanXuSingleActionCompare : ActorBufActiveCondBase
{
	private readonly int _0024tO;

	private readonly int _0024Eu;

	public ActorBufActiveCondSixXuanXuSingleActionCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024tO = p1.CondParam1;
		_0024Eu = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		int num = p1._0024El()._0024OFd();
		if (num <= 0)
		{
			return false;
		}
		return PropertyCompare._0024mf(_0024tO, num, _0024Eu);
	}
}
