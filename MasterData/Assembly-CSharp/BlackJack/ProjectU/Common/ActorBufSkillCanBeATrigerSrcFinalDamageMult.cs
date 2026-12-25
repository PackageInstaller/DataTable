using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufSkillCanBeATrigerSrcFinalDamageMult : ActorBufBase, IActorBufModifyDamageValueBySkillCanBeATriggerSrc
{
	public ActorBufSkillCanBeATrigerSrcFinalDamageMult(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024hmC(int p1)
	{
		Fix64 fix = new Fix64(p1) * (new Fix64(_0024Es()) / Formula.Fix64_10000);
		if (fix < Fix64.One)
		{
			fix = Fix64.One;
		}
		return (int)(long)fix;
	}

	public int _0024Es()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
