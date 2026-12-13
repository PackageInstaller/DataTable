using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummon : ActionProcess
{
	public BattleActorBase m_actor;

	public Grid2D? m_faced;

	public int? m_fadeInEffectId;

	public Grid2D? m_fixedDir;

	public Grid2D? m_rushStartLocation;

	public Grid2D? m_rushTargetLocation;

	public Grid2D? m_rushDestLocation;

	public ActionProcessSummon(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Summon;
	}

	protected override BattleActorBase _0024HBd()
	{
		return m_actor;
	}

	public override string ToString()
	{
		Grid2D grid2D = Grid2D.Null;
		if (m_actor != null)
		{
			grid2D = m_actor._0024WbC()._0024dH();
		}
		return string.Format("{0}, grid:{1}, face:{2}, fixedDir:{3}", base.ToString(), grid2D, m_faced.HasValue ? m_faced.Value.ToString() : "(0,0)", m_fixedDir.HasValue ? m_fixedDir.Value.ToString() : "(0,0)");
	}
}
