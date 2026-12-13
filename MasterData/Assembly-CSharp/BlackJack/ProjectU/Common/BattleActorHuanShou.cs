using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorHuanShou : BattleActorChar
{
	protected BattleActorCompHuanShouCrystal m_compHuanShouCrystal;

	protected BattleActorCompAction4HuanShou m_compHuanShouAction;

	protected int m_huanShouId;

	public BattleActorHuanShou(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	protected override void _0024iaC()
	{
		base._0024iaC();
		m_compHuanShouCrystal = _0024mj();
		m_compList.Add(m_compHuanShouCrystal);
	}

	public override void _0024LaC()
	{
		base._0024LaC();
		_0024MaC();
	}

	protected override IBattleActorCompBasicCtx _0024SaC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.HuanShou, m_actorId);
	}

	protected override IBattleActorCompSkill _0024WaC()
	{
		return new BattleActorCompSkill4HuanShou(this);
	}

	public override void _0024ieC()
	{
		base._0024ieC();
		m_compHuanShouCrystal._0024mV();
	}

	protected override IBattleActorCompAction _0024meC()
	{
		m_compHuanShouAction = new BattleActorCompAction4HuanShou(this);
		return m_compHuanShouAction;
	}

	public override bool _0024hFC(FightCmdType _1, out int _1)
	{
		switch (_1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			_1 = 0;
			return true;
		case FightCmdType.CastFaBaoSkill:
			_1 = 1090;
			return false;
		default:
			_1 = 1110;
			return false;
		}
	}

	public int _0024kj()
	{
		return m_compHuanShouAction._0024jz();
	}

	public int _0024Kj()
	{
		return m_compHuanShouAction._0024Jz();
	}

	public void _0024lj(int _1)
	{
		m_compHuanShouAction._0024iz(_1);
	}

	public void _0024Lj(int _1)
	{
		m_compHuanShouAction._0024Iz(_1);
	}

	protected BattleActorCompHuanShouCrystal _0024mj()
	{
		return new BattleActorCompHuanShouCrystal(this);
	}

	public void _0024Mj(int _1)
	{
		m_huanShouId = _1;
		m_compHuanShouAction._0024kz(_1);
	}

	public int _0024nj()
	{
		return m_huanShouId;
	}
}
