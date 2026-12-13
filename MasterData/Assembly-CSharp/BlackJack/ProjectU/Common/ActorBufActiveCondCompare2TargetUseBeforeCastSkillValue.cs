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

	public ActorBufActiveCondCompare2TargetUseBeforeCastSkillValue(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024dG = _1.CondParam1;
		_0024DG = _1.CondParam4;
		_0024eG = _1.CondParam3;
		_0024EG = _1.CondParam2;
		_0024fG = _1.CondParam5;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		bool flag = _1._0024al() == actorSkillBase._0024boC();
		if (actorSkillBase._0024ZeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024ZeA().First() : actorSkillBase._0024boC());
		return _0024yj(_1._0024El()._0024SYC().ActorPropSnapShot, _0024dG, _0024EG, _0024DG, _0024fG, _1._0024al(), battleActorBase, _0024eG);
	}

	private bool _0024yj(ActorPropSnapShotInfoBeforeCaskSkill _1, int _1, int _1, int _1, int _1, BattleActorBase _1, BattleActorBase _1, int _1)
	{
		int num = 0;
		int num2 = PropertyCompare._0024lf((CompareAttribute)_1, _1, _1);
		num = PropertyCompare._0024lf((CompareAttribute)_1, _1, _1);
		int num3 = (int)((long)num2 * (long)_1 / 10000);
		int num4 = (int)((long)num * (long)_1 / 10000);
		return PropertyCompare._0024Lf(_1, num3, num4);
	}
}
