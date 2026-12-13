using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRecordDirectionBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1), IActorBufRecordDirection
{
	protected Grid2D m_recordDir = Grid2D.Null;

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufRecordDirectionBase actorBufRecordDirectionBase)
		{
			m_recordDir = actorBufRecordDirectionBase.m_recordDir;
		}
	}

	protected override bool _0024MFC()
	{
		return Grid2D._0024ZEb(m_recordDir, Grid2D.Null);
	}

	protected override void _0024LFC()
	{
		FightCtx fightCtx = _0024El()._0024SYC();
		if (fightCtx.ActionInitiator != m_owner)
		{
			return;
		}
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		if (activeSkill != null)
		{
			Grid2D? grid2D = activeSkill._0024PeA();
			if (grid2D.HasValue)
			{
				m_recordDir = grid2D.Value;
			}
		}
	}

	public Grid2D _0024nHC()
	{
		return m_recordDir;
	}
}
