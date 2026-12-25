using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondCompare2TargetPlus : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024AG;

	private readonly int _0024bG;

	private readonly int _0024BG;

	private readonly int _0024cG;

	private readonly int _0024CG;

	public ActorBufActiveCondCompare2TargetPlus(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024AG = p1.CondParam1;
		_0024bG = p1.CondParam4;
		_0024BG = p1.CondParam3;
		_0024cG = p1.CondParam2;
		_0024CG = p1.CondParam5;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		bool flag = p1._0024al() == actorSkillBase._0024WtC();
		if (actorSkillBase._0024cEA().Count == 0)
		{
			return false;
		}
		BattleActorBase p2 = (flag ? actorSkillBase._0024cEA().First() : actorSkillBase._0024WtC());
		return _0024Xj(_0024AG, _0024cG, _0024bG, _0024CG, p1._0024al(), p2, _0024BG);
	}

	private bool _0024Xj(int p1, int p2, int p3, int p4, BattleActorBase p5, BattleActorBase p6, int p7)
	{
		int num = 0;
		int num2 = PropertyCompare._0024Kf(p1, p5);
		num = PropertyCompare._0024Kf(p3, p6);
		int p8 = (int)((long)num2 * (long)p2 / 10000);
		int p9 = (int)((long)num * (long)p4 / 10000);
		return PropertyCompare._0024mf(p7, p8, p9);
	}
}
