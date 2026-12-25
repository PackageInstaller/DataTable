using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorHuanShou : BattleActorChar
{
	protected BattleActorCompHuanShouCrystal m_compHuanShouCrystal;

	protected BattleActorCompAction4HuanShou m_compHuanShouAction;

	protected int m_huanShouId;

	public BattleActorHuanShou(ConfigDataCharacterInfo p1)
		: base(p1)
	{
	}

	protected override void _0024zfC()
	{
		base._0024zfC();
		m_compHuanShouCrystal = _0024mj();
		m_compList.Add(m_compHuanShouCrystal);
	}

	public override void _0024CFC()
	{
		base._0024CFC();
		_0024DFC();
	}

	protected override IBattleActorCompBasicCtx _0024JFC()
	{
		return new BattleActorCompBasicCtx(this, m_sourceType, BattleActorType.HuanShou, m_actorId);
	}

	protected override IBattleActorCompSkill _0024NFC()
	{
		return new BattleActorCompSkill4HuanShou(this);
	}

	public override void _0024ZjC()
	{
		base._0024ZjC();
		m_compHuanShouCrystal._0024nV();
	}

	protected override IBattleActorCompAction _0024DJC()
	{
		m_compHuanShouAction = new BattleActorCompAction4HuanShou(this);
		return m_compHuanShouAction;
	}

	public override bool _0024blC(FightCmdType p1, out int p2)
	{
		switch (p1)
		{
		case FightCmdType.Wait:
		case FightCmdType.CastSkill:
			p2 = 0;
			return true;
		case FightCmdType.CastFaBaoSkill:
			p2 = 1090;
			return false;
		default:
			p2 = 1110;
			return false;
		}
	}

	public int _0024kj()
	{
		return m_compHuanShouAction._0024Lz();
	}

	public int _0024Kj()
	{
		return m_compHuanShouAction._0024mz();
	}

	public void _0024lj(int p1)
	{
		m_compHuanShouAction._0024Kz(p1);
	}

	public void _0024Lj(int p1)
	{
		m_compHuanShouAction._0024lz(p1);
	}

	protected BattleActorCompHuanShouCrystal _0024mj()
	{
		return new BattleActorCompHuanShouCrystal(this);
	}

	public void _0024Mj(int p1)
	{
		m_huanShouId = p1;
		m_compHuanShouAction._0024Mz(p1);
	}

	public int _0024nj()
	{
		return m_huanShouId;
	}
}
