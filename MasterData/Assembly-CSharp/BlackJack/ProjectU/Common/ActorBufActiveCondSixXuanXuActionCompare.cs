using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSixXuanXuActionCompare : ActorBufActiveCondBase
{
	private readonly int _0024fh;

	private readonly int _0024Fh;

	public ActorBufActiveCondSixXuanXuActionCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024fh = p1.CondParam1;
		_0024Fh = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		int num = p1._0024El()._0024NZC();
		if (num <= 0)
		{
			return false;
		}
		return PropertyCompare._0024mf(_0024fh, num, _0024Fh);
	}
}
