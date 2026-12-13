using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNumberOfSkillInCD : ActorBufActiveCondBase
{
	private readonly int _0024bh;

	private readonly int _0024Bh;

	public ActorBufActiveCondNumberOfSkillInCD(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024bh = _1.CondParam1;
		_0024Bh = _1.CondParam2;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1._0024al() == null || _1._0024al()._0024fhC() == null)
		{
			return false;
		}
		int num = _1._0024al()._0024ghC();
		return PropertyCompare._0024mf(_0024bh, num, _0024Bh);
	}
}
