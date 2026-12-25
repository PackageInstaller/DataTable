using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondCompare2TargetUseBeforeCastSkillValue : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024dG;

	private readonly int _0024DG;

	private readonly int _0024eG;

	private readonly int _0024EG;

	private readonly int _0024fG;

	public ActorBufActiveCondCompare2TargetUseBeforeCastSkillValue(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024dG = p1.CondParam1;
		_0024DG = p1.CondParam4;
		_0024eG = p1.CondParam3;
		_0024EG = p1.CondParam2;
		_0024fG = p1.CondParam5;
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
		return _0024yj(p1._0024El()._0024Wed().ActorPropSnapShot, _0024dG, _0024EG, _0024DG, _0024fG, p1._0024al(), p2, _0024eG);
	}

	private bool _0024yj(ActorPropSnapShotInfoBeforeCaskSkill p1, int p2, int p3, int p4, int p5, BattleActorBase p6, BattleActorBase p7, int p8)
	{
		int num = 0;
		int num2 = PropertyCompare._0024Lf((CompareAttribute)p2, p6, p1);
		num = PropertyCompare._0024Lf((CompareAttribute)p4, p7, p1);
		int p9 = (int)((long)num2 * (long)p3 / 10000);
		int p10 = (int)((long)num * (long)p5 / 10000);
		return PropertyCompare._0024mf(p8, p9, p10);
	}
}
