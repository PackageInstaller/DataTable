using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSixXuanXuActionCompare : ActorBufActiveCondBase
{
	private readonly int _0024fh;

	private readonly int _0024Fh;

	public ActorBufActiveCondSixXuanXuActionCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024fh = _1.CondParam1;
		_0024Fh = _1.CondParam2;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = _1._0024El()._0024MYC();
		if (num <= 0)
		{
			return false;
		}
		return PropertyCompare._0024mf(_0024fh, num, _0024Fh);
	}
}
