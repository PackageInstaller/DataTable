using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRecordDirectionBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4), IActorBufRecordDirection
{
	protected Grid2D m_recordDir = Grid2D.Null;

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufRecordDirectionBase actorBufRecordDirectionBase)
		{
			m_recordDir = actorBufRecordDirectionBase.m_recordDir;
		}
	}

	protected override bool _0024GlC()
	{
		return Grid2D._0024hFb(m_recordDir, Grid2D.Null);
	}

	protected override void _0024FlC()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx.ActionInitiator != m_owner)
		{
			return;
		}
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		if (activeSkill != null)
		{
			Grid2D? grid2D = activeSkill._0024seA();
			if (grid2D.HasValue)
			{
				m_recordDir = grid2D.Value;
			}
		}
	}

	public Grid2D _0024hnC()
	{
		return m_recordDir;
	}
}
