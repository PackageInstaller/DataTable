using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCmdExec : BattleActorCompOpCtx, IBattleActorCompCmdExec, IBattleActorComp, ICommonActorComp, IBattleActorCmdExec, IBattleActorCompOpCtx
{
	public BattleActorCompCmdExec(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024fkC(FightCmd p1, bool p2 = false, bool p3 = false)
	{
		m_env._0024Wed()._0024GKB();
		if (BattleLogSetting._0024JEb())
		{
			m_env._0024nfd(m_env._0024QVC()._0024fzA(p2: true));
			m_env._0024nfd(m_env._0024Kfd(), p2: true);
			m_env._0024nfd(p1._0024hzA());
		}
		switch (p1.m_cmdType)
		{
		case FightCmdType.Wait:
			_0024AZ(p1.m_moveTo);
			_0024aZ(p1.m_moveTo);
			_0024rJC(p2);
			m_owner._0024utC()._0024EjC(m_owner as BattleActorChar);
			break;
		case FightCmdType.CastSkill:
		{
			int param2 = p1.m_param3;
			List<int> list = null;
			if (p1.m_paramList != null && p1.m_paramList.Count > 0)
			{
				list = new List<int>();
				list.AddRange(p1.m_paramList);
			}
			if (!m_compSkill._0024siC(param2, out var p5, list))
			{
				DebugUtility._0024WDb("CastSkill Error:{0} ActorId:{1} SkillId:{2}", p5, m_compBasicCtx._0024wgC(), param2);
				return false;
			}
			_0024AZ(p1.m_moveTo);
			_0024aZ(p1.m_moveTo);
			Grid2D p6 = new Grid2D(p1.m_param1);
			Grid2D p7 = new Grid2D(p1.m_param2);
			if (m_compSkill._0024DRC(param2, ref p6))
			{
				DebugUtility._0024VDb("ExecFightCmd TryUpdateSkillParamForDirectionalChaos, skill:{0}, from:{1} to:{2}", param2, p1.m_param1, p6);
			}
			if (m_compSkill._0024eRC(param2, ref p6))
			{
				DebugUtility._0024VDb("ExecFightCmd TryUpdateSkillParamForGiantDirSkill, skill:{0}, from:{1} to:{2}", param2, p1.m_param1, p6);
			}
			if (!_0024fZ(param2, p6, p7, out p5, null, p2, list))
			{
				if (p5 == 1031)
				{
					DebugUtility._0024WDb("ExecFightCmd ownerLocation={0} teamType={1}", m_compGridCtx._0024oGC(), m_compBasicCtx._0024BGC());
					m_compSkill._0024SiC(param2, p6, p7, out p5, p5: false, p6: true);
				}
				throw new Exception($"CastSkillImpl Error skillId:{param2} errCode:{p5}");
			}
			m_owner._0024utC()._0024EjC(m_owner as BattleActorChar);
			break;
		}
		case FightCmdType.CastFaBaoSkill:
		{
			int param = p1.m_param3;
			if (!m_compSkill._0024siC(param, out var p4))
			{
				DebugUtility._0024WDb("CastFaBaoSkill Error:{0}", p4);
				return false;
			}
			if (!_0024fZ(param, new Grid2D(p1.m_param1), new Grid2D(p1.m_param2), out p4, null, p2))
			{
				throw new Exception($"CastSkillImpl Error skillId:{param} errCode:{p4}");
			}
			m_owner._0024utC()._0024EjC(m_owner as BattleActorChar);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (BattleLogSetting._0024JEb())
		{
			m_env._0024nfd(m_env._0024QVC()._0024fzA(p2: false));
		}
		return true;
	}

	public virtual bool _0024FkC(int p1, Grid2D p2, Grid2D p3, out int p4)
	{
		p4 = 13871;
		return false;
	}

	private void _0024aZ(Grid2D p1)
	{
		if (Grid2D._0024HFb(p1, m_compGridCtx._0024OGC()._0024DH()))
		{
			((IBattleActorCharCompOwner)m_owner)._0024ntC()._0024BsC();
		}
		if (Grid2D._0024HFb(m_owner._0024PtC()._0024GGC(), p1) && !_0024EZ(p1, p2: true))
		{
			throw new Exception("MoveImpl exception");
		}
	}

	private void _0024AZ(Grid2D p1)
	{
		m_owner._0024OtC()._0024xed()._0024FYA();
		if (!Grid2D._0024HFb(m_compGridCtx._0024pGC()._0024DH(), p1))
		{
			return;
		}
		List<BattleGrid> p2 = null;
		if (!m_compMoveable._0024YqC(p1, p2: true, out p2))
		{
			throw new Exception("GetMovePath4FutureFromOrg exception");
		}
		m_owner._0024OtC()._0024xed().m_path = p2;
		m_owner._0024OtC()._0024xed().m_actorId = m_compBasicCtx._0024wgC();
		foreach (BattleGrid item in p2)
		{
			if (item._0024JH() != null && item._0024JH() != (BattleActorChar)m_owner && !m_owner._0024OtC()._0024xed().m_passThroughActors.Contains(item._0024JH()))
			{
				m_owner._0024OtC()._0024xed().m_passThroughActors.Add(item._0024JH());
				m_owner._0024OtC()._0024xed().m_passThroughActorCount++;
				if (!BattleTeamTypeRelationship._0024BYA(m_compBasicCtx._0024BGC(), item._0024JH()._0024BGC()))
				{
					m_owner._0024OtC()._0024xed().m_passThroughEnemyCount++;
				}
			}
		}
	}
}
