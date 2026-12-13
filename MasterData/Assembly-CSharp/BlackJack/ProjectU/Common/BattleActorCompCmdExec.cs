using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCmdExec : BattleActorCompOpCtx, IBattleActorCompCmdExec, IBattleActorComp, ICommonActorComp, IBattleActorCmdExec, IBattleActorCompOpCtx
{
	public BattleActorCompCmdExec(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024jjC(FightCmd _1, bool _1 = false, bool _1 = false)
	{
		if (BattleLogSetting._0024eeb())
		{
			m_env._0024led(m_env._0024qUC()._0024kYA(_1: true));
			m_env._0024led(m_env._0024Ied(), _1: true);
			m_env._0024led(_1._0024mYA());
		}
		switch (_1.m_cmdType)
		{
		case FightCmdType.Wait:
			_0024Wz(_1.m_moveTo);
			_0024wz(_1.m_moveTo);
			_0024vIC(_1);
			m_owner._0024VsC()._0024IiC(m_owner as BattleActorChar);
			break;
		case FightCmdType.CastSkill:
		{
			int param2 = _1.m_param3;
			List<int> list = null;
			if (_1.m_paramList != null && _1.m_paramList.Count > 0)
			{
				list = new List<int>();
				list.AddRange(_1.m_paramList);
			}
			if (!m_compSkill._0024whC(param2, out var _3, list))
			{
				DebugUtility._0024rdb("CastSkill Error:{0} ActorId:{1} SkillId:{2}", _3, m_compBasicCtx._0024AFC(), param2);
				return false;
			}
			_0024Wz(_1.m_moveTo);
			_0024wz(_1.m_moveTo);
			Grid2D _4 = new Grid2D(_1.m_param1);
			Grid2D grid2D = new Grid2D(_1.m_param2);
			if (m_compSkill._0024fQC(param2, ref _4))
			{
				DebugUtility._0024qdb("ExecFightCmd TryUpdateSkillParamForDirectionalChaos, skill:{0}, from:{1} to:{2}", param2, _1.m_param1, _4);
			}
			if (m_compSkill._0024FQC(param2, ref _4))
			{
				DebugUtility._0024qdb("ExecFightCmd TryUpdateSkillParamForGiantDirSkill, skill:{0}, from:{1} to:{2}", param2, _1.m_param1, _4);
			}
			if (!_0024bZ(param2, _4, grid2D, out _3, null, _1, list))
			{
				if (_3 == 1031)
				{
					DebugUtility._0024rdb("ExecFightCmd ownerLocation={0} teamType={1}", m_compGridCtx._0024SFC(), m_compBasicCtx._0024gFC());
					m_compSkill._0024WhC(param2, _4, grid2D, out _3, false, true);
				}
				throw new Exception($"CastSkillImpl Error skillId:{param2} errCode:{_3}");
			}
			m_owner._0024VsC()._0024IiC(m_owner as BattleActorChar);
			break;
		}
		case FightCmdType.CastFaBaoSkill:
		{
			int param = _1.m_param3;
			if (!m_compSkill._0024whC(param, out var _2))
			{
				DebugUtility._0024rdb("CastFaBaoSkill Error:{0}", _2);
				return false;
			}
			if (!_0024bZ(param, new Grid2D(_1.m_param1), new Grid2D(_1.m_param2), out _2, null, _1))
			{
				throw new Exception($"CastSkillImpl Error skillId:{param} errCode:{_2}");
			}
			m_owner._0024VsC()._0024IiC(m_owner as BattleActorChar);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (BattleLogSetting._0024eeb())
		{
			m_env._0024led(m_env._0024qUC()._0024kYA(_1: false));
		}
		return true;
	}

	public virtual bool _0024JjC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13871;
		return false;
	}

	private void _0024wz(Grid2D _1)
	{
		if (Grid2D._0024Bfb(_1, m_compGridCtx._0024tFC()._0024DH()))
		{
			((IBattleActorCharCompOwner)m_owner)._0024OsC()._0024drC();
		}
		if (Grid2D._0024Bfb(m_owner._0024rsC()._0024lFC(), _1) && !_0024AZ(_1, _1: true, null, 0, null, _1: false))
		{
			throw new Exception("MoveImpl exception");
		}
	}

	private void _0024Wz(Grid2D _1)
	{
		m_owner._0024qsC()._0024vdd()._0024LyA();
		if (!Grid2D._0024Bfb(m_compGridCtx._0024TFC()._0024DH(), _1))
		{
			return;
		}
		List<BattleGrid> _2 = null;
		if (!m_compMoveable._0024aPC(_1, _1: true, out _2))
		{
			throw new Exception("GetMovePath4FutureFromOrg exception");
		}
		m_owner._0024qsC()._0024vdd().m_path = _2;
		m_owner._0024qsC()._0024vdd().m_actorId = m_compBasicCtx._0024AFC();
		foreach (BattleGrid item in _2)
		{
			if (item._0024JH() != null && item._0024JH() != (BattleActorChar)m_owner && !m_owner._0024qsC()._0024vdd().m_passThroughActors.Contains(item._0024JH()))
			{
				m_owner._0024qsC()._0024vdd().m_passThroughActors.Add(item._0024JH());
				m_owner._0024qsC()._0024vdd().m_passThroughActorCount++;
				if (!BattleTeamTypeRelationship._0024HyA(m_compBasicCtx._0024gFC(), item._0024JH()._0024gFC()))
				{
					m_owner._0024qsC()._0024vdd().m_passThroughEnemyCount++;
				}
			}
		}
	}
}
