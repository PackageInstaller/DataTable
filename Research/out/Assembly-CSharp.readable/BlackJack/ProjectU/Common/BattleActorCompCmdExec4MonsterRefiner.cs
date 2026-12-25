using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCmdExec4MonsterRefiner : BattleActorCompCmdExec
{
	public BattleActorCompCmdExec4MonsterRefiner(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024FkC(int p1, Grid2D p2, Grid2D p3, out int p4)
	{
		if (BattleLogSetting._0024JEb())
		{
			m_env._0024nfd(m_env._0024QVC()._0024fzA(p2: true));
			m_env._0024nfd(m_env._0024Kfd(), p2: true);
			string p5 = $"--CMD actorId:{m_owner._0024PtC()._0024wgC()} skillId:{p1} selectGrid1:{p2} selectGrid2:{p3} CMD--\r\n";
			m_env._0024nfd(p5);
		}
		if (!m_compSkill._0024siC(p1, out p4))
		{
			DebugUtility._0024WDb("DirectCastSkill CanCastSkill actorId:{0} skillId:{1} selectGrid1:{2} selectGrid2:{3} errCode:{4}", m_owner._0024PtC()._0024wgC(), p1, p2, p3, p4);
			return false;
		}
		bool flag = _0024fZ(p1, p2, p3, out p4, null, p6: true);
		if (!flag)
		{
			DebugUtility._0024WDb("DirectCastSkill CastSkillImpl failed actorId:{0} skillId:{1} selectGrid1:{2} selectGrid2:{3} errCode:{4}", m_owner._0024PtC()._0024wgC(), p1, p2, p3, p4);
		}
		if (BattleLogSetting._0024JEb())
		{
			m_env._0024nfd(m_env._0024QVC()._0024fzA(p2: false));
		}
		return flag;
	}

	public override List<BattleGridInfo4Select> _0024DkC(ActorSkillBase p1)
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}
}
