using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage4SelfOnFatigue : ActorBufDamage2Targets
{
	private Fix64 _0024ai = Fix64.One;

	public ActorBufDamage4SelfOnFatigue(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(0));
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024FlC()
	{
		base._0024FlC();
		switch (_0024RM())
		{
		case 1:
			_0024ai += Fix64.One;
			break;
		case 2:
			_0024ai *= new Fix64(2);
			break;
		}
	}

	protected override SkillDamageType _0024vLC()
	{
		return SkillDamageType.SkillDamageType_SpecialAbsolute;
	}

	protected override ActorSign _0024VLC()
	{
		return ActorSign.ActorSign_None;
	}

	protected override int _0024wLC()
	{
		return 0;
	}

	protected override int _0024WLC()
	{
		return 0;
	}

	protected override int _0024xLC()
	{
		return 0;
	}

	protected override Fix64 _0024amC()
	{
		return _0024ai;
	}

	public int _0024QM()
	{
		return (int)(long)_0024amC();
	}

	public int _0024rM()
	{
		return (int)(long)(_0024amC() * (new Fix64(m_confInfo.FuncParams.get_Item(0)) / new Fix64(100)));
	}

	private int _0024RM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
