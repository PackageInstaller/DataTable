using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNumberOfSkillInCD : ActorBufActiveCondBase
{
	private readonly int _0024bh;

	private readonly int _0024Bh;

	public ActorBufActiveCondNumberOfSkillInCD(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024bh = p1.CondParam1;
		_0024Bh = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1._0024al() == null || p1._0024al()._0024biC() == null)
		{
			return false;
		}
		int p2 = p1._0024al()._0024ciC();
		return PropertyCompare._0024mf(_0024bh, p2, _0024Bh);
	}
}
