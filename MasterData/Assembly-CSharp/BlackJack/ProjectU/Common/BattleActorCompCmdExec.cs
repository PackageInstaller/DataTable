using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompCmdExec : BattleActorCompOpCtx, IBattleActorCompCmdExec, IBattleActorComp, ICommonActorComp, IBattleActorCmdExec, IBattleActorCompOpCtx
{
	public BattleActorCompCmdExec(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024nEC(FightCmd _1, bool _1 = false, bool _1 = false)
	{
		if (BattleLogSetting._0024Ceb())
		{
			m_env._0024jZC(m_env._0024NqC()._0024jYA(_1: true));
			m_env._0024jZC(m_env._0024GZC(), _1: true);
			m_env._0024jZC(_1._0024lYA());
		}
		switch (_1.m_cmdType)
		{
		case FightCmdType.Wait:
			_0024yz(_1.m_moveTo);
			_0024Xz(_1.m_moveTo);
			_0024zeC(_1);
			m_owner._0024YNC()._0024nDC(m_owner as BattleActorChar);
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
			if (!m_compSkill._0024AdC(param2, out var _3, list))
			{
				DebugUtility._0024Pdb("CastSkill Error:{0} ActorId:{1} SkillId:{2}", _3, m_compBasicCtx._0024EbC(), param2);
				return false;
			}
			_0024yz(_1.m_moveTo);
			_0024Xz(_1.m_moveTo);
			Grid2D _4 = new Grid2D(_1.m_param1);
			Grid2D grid2D = new Grid2D(_1.m_param2);
			if (m_compSkill._0024ImC(param2, ref _4))
			{
				DebugUtility._0024Odb("ExecFightCmd TryUpdateSkillParamForDirectionalChaos, skill:{0}, from:{1} to:{2}", param2, _1.m_param1, _4);
			}
			if (m_compSkill._0024jmC(param2, ref _4))
			{
				DebugUtility._0024Odb("ExecFightCmd TryUpdateSkillParamForGiantDirSkill, skill:{0}, from:{1} to:{2}", param2, _1.m_param1, _4);
			}
			if (!_0024CZ(param2, _4, grid2D, out _3, null, _1, list))
			{
				if (_3 == 1031)
				{
					DebugUtility._0024Pdb("ExecFightCmd ownerLocation={0} teamType={1}", m_compGridCtx._0024WbC(), m_compBasicCtx._0024kbC());
					m_compSkill._0024bdC(param2, _4, grid2D, out _3, false, true);
				}
				throw new Exception($"CastSkillImpl Error skillId:{param2} errCode:{_3}");
			}
			m_owner._0024YNC()._0024nDC(m_owner as BattleActorChar);
			break;
		}
		case FightCmdType.CastFaBaoSkill:
		{
			int param = _1.m_param3;
			if (!m_compSkill._0024AdC(param, out var _2))
			{
				DebugUtility._0024Pdb("CastFaBaoSkill Error:{0}", _2);
				return false;
			}
			if (!_0024CZ(param, new Grid2D(_1.m_param1), new Grid2D(_1.m_param2), out _2, null, _1))
			{
				throw new Exception($"CastSkillImpl Error skillId:{param} errCode:{_2}");
			}
			m_owner._0024YNC()._0024nDC(m_owner as BattleActorChar);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (BattleLogSetting._0024Ceb())
		{
			m_env._0024jZC(m_env._0024NqC()._0024jYA(_1: false));
		}
		return true;
	}

	public virtual bool _0024NEC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13871;
		return false;
	}

	private void _0024Xz(Grid2D _1)
	{
		if (Grid2D._0024afb(_1, m_compGridCtx._0024xbC()._0024dH()))
		{
			((IBattleActorCharCompOwner)m_owner)._0024RNC()._0024GMC();
		}
		if (Grid2D._0024afb(m_owner._0024uNC()._0024pbC(), _1) && !_0024cZ(_1, _1: true, null, 0, null, _1: false))
		{
			throw new Exception("MoveImpl exception");
		}
	}

	private void _0024yz(Grid2D _1)
	{
		m_owner._0024tNC()._0024tYC()._0024kyA();
		if (!Grid2D._0024afb(m_compGridCtx._0024XbC()._0024dH(), _1))
		{
			return;
		}
		List<BattleGrid> _2 = null;
		if (!m_compMoveable._0024DlC(_1, _1: true, out _2))
		{
			throw new Exception("GetMovePath4FutureFromOrg exception");
		}
		m_owner._0024tNC()._0024tYC().m_path = _2;
		m_owner._0024tNC()._0024tYC().m_actorId = m_compBasicCtx._0024EbC();
		foreach (BattleGrid item in _2)
		{
			if (item._0024jH() != null && item._0024jH() != (BattleActorChar)m_owner && !m_owner._0024tNC()._0024tYC().m_passThroughActors.Contains(item._0024jH()))
			{
				m_owner._0024tNC()._0024tYC().m_passThroughActors.Add(item._0024jH());
				m_owner._0024tNC()._0024tYC().m_passThroughActorCount++;
				if (!BattleTeamTypeRelationship._0024gyA(m_compBasicCtx._0024kbC(), item._0024jH()._0024kbC()))
				{
					m_owner._0024tNC()._0024tYC().m_passThroughEnemyCount++;
				}
			}
		}
	}
}
