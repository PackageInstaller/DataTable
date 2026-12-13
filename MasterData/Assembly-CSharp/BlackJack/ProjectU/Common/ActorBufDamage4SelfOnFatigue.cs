using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage4SelfOnFatigue : ActorBufDamage2Targets
{
	private Fix64 _0024ZH = Fix64.One;

	public ActorBufDamage4SelfOnFatigue(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(0));
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024LFC()
	{
		base._0024LFC();
		switch (_0024RM())
		{
		case 1:
			_0024ZH += Fix64.One;
			break;
		case 2:
			_0024ZH *= new Fix64(2);
			break;
		}
	}

	protected override SkillDamageType _0024bGC()
	{
		return SkillDamageType.SkillDamageType_SpecialAbsolute;
	}

	protected override ActorSign _0024BGC()
	{
		return ActorSign.ActorSign_None;
	}

	protected override int _0024cGC()
	{
		return 0;
	}

	protected override int _0024CGC()
	{
		return 0;
	}

	protected override int _0024dGC()
	{
		return 0;
	}

	protected override Fix64 _0024gGC()
	{
		return _0024ZH;
	}

	public int _0024QM()
	{
		return (int)(long)_0024gGC();
	}

	public int _0024rM()
	{
		return (int)(long)(_0024gGC() * (new Fix64(m_confInfo.FuncParams.get_Item(0)) / new Fix64(100)));
	}

	private int _0024RM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
