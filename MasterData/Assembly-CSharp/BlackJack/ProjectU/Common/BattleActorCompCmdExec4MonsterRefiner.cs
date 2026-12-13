using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCmdExec4MonsterRefiner : BattleActorCompCmdExec
{
	public BattleActorCompCmdExec4MonsterRefiner(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024JjC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (BattleLogSetting._0024eeb())
		{
			m_env._0024led(m_env._0024qUC()._0024kYA(_1: true));
			m_env._0024led(m_env._0024Ied(), _1: true);
			string text = $"--CMD actorId:{m_owner._0024rsC()._0024AFC()} skillId:{_1} selectGrid1:{_1} selectGrid2:{_1} CMD--\r\n";
			m_env._0024led(text);
		}
		if (!m_compSkill._0024whC(_1, out _1))
		{
			DebugUtility._0024rdb("DirectCastSkill CanCastSkill actorId:{0} skillId:{1} selectGrid1:{2} selectGrid2:{3} errCode:{4}", m_owner._0024rsC()._0024AFC(), _1, _1, _1, _1);
			return false;
		}
		bool flag = _0024bZ(_1, _1, _1, out _1, null, true);
		if (!flag)
		{
			DebugUtility._0024rdb("DirectCastSkill CastSkillImpl failed actorId:{0} skillId:{1} selectGrid1:{2} selectGrid2:{3} errCode:{4}", m_owner._0024rsC()._0024AFC(), _1, _1, _1, _1);
		}
		if (BattleLogSetting._0024eeb())
		{
			m_env._0024led(m_env._0024qUC()._0024kYA(_1: false));
		}
		return flag;
	}

	public override List<BattleGridInfo4Select> _0024HjC(ActorSkillBase _1)
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}
}
