using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage4ActionInitiator : ActorBufDamage2Targets
{
	public ActorBufDamage4ActionInitiator(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(4));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(5));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(6));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(7));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(10));
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override SkillDamageType _0024vLC()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override ActorSign _0024VLC()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(1);
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(2) == 1;
	}

	protected override int _0024wLC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024WLC()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	protected override int _0024xLC()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}
}
