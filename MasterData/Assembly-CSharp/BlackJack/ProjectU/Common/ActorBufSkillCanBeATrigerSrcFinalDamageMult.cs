using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufSkillCanBeATrigerSrcFinalDamageMult : ActorBufBase, IActorBufModifyDamageValueBySkillCanBeATriggerSrc
{
	public ActorBufSkillCanBeATrigerSrcFinalDamageMult(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024nGC(int _1)
	{
		Fix64 fix = new Fix64(_1) * (new Fix64(_0024es()) / Formula.Fix64_10000);
		if (fix < Fix64.One)
		{
			fix = Fix64.One;
		}
		return (int)(long)fix;
	}

	public int _0024es()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
