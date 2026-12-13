using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCmdExec4MonsterRefiner : BattleActorCompCmdExec
{
	public BattleActorCompCmdExec4MonsterRefiner(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024NEC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (BattleLogSetting._0024Ceb())
		{
			m_env._0024jZC(m_env._0024NqC()._0024jYA(_1: true));
			m_env._0024jZC(m_env._0024GZC(), _1: true);
			string text = $"--CMD actorId:{m_owner._0024uNC()._0024EbC()} skillId:{_1} selectGrid1:{_1} selectGrid2:{_1} CMD--\r\n";
			m_env._0024jZC(text);
		}
		if (!m_compSkill._0024AdC(_1, out _1))
		{
			DebugUtility._0024Pdb("DirectCastSkill CanCastSkill actorId:{0} skillId:{1} selectGrid1:{2} selectGrid2:{3} errCode:{4}", m_owner._0024uNC()._0024EbC(), _1, _1, _1, _1);
			return false;
		}
		bool flag = _0024CZ(_1, _1, _1, out _1, null, true);
		if (!flag)
		{
			DebugUtility._0024Pdb("DirectCastSkill CastSkillImpl failed actorId:{0} skillId:{1} selectGrid1:{2} selectGrid2:{3} errCode:{4}", m_owner._0024uNC()._0024EbC(), _1, _1, _1, _1);
		}
		if (BattleLogSetting._0024Ceb())
		{
			m_env._0024jZC(m_env._0024NqC()._0024jYA(_1: false));
		}
		return flag;
	}

	public override List<BattleGridInfo4Select> _0024LEC(ActorSkillBase _1)
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}
}
