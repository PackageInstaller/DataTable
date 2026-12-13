using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleTeamPlayer : BattleTeamBase
{
	protected string m_playerCtxKey;

	private bool _0024UP;

	private bool _0024vP;

	private uint _0024VP;

	private uint _0024wP;

	public BattleTeamPlayer(int _1, BattleTeamType _1, ControllerId _1, IBattleTeamEnv _1)
		: base(_1, _1, _1)
	{
		_0024OHA(_1);
	}

	public string _0024EIA()
	{
		return m_playerCtxKey;
	}

	public void _0024fIA(string _1)
	{
		m_playerCtxKey = _1;
	}

	public BattleActorPlayer _0024FIA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024aFC() == BattleActorType.Player && teamMember is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024MIC() == _1)
			{
				return battleActorPlayer;
			}
		}
		return null;
	}

	public BattleActorChar _0024gIA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024AFC() == _1)
			{
				return battleActorChar;
			}
		}
		return null;
	}

	public BattleActorFaBao _0024GIA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024aFC() == BattleActorType.FaBao && teamMember is BattleActorFaBao battleActorFaBao && battleActorFaBao._0024Hj() == _1)
			{
				return battleActorFaBao;
			}
		}
		return null;
	}

	public IEnumerable<BattleActorFaBao> _0024hIA()
	{
		List<BattleActorFaBao> list = null;
		foreach (int faBaoId in m_faBaoIds)
		{
			if (faBaoId == 0)
			{
				continue;
			}
			BattleActorFaBao battleActorFaBao = _0024GIA(faBaoId);
			if (battleActorFaBao != null)
			{
				if (list == null)
				{
					list = new List<BattleActorFaBao>();
				}
				list.Add(battleActorFaBao);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyFaBaoActorList;
		}
		return list;
	}

	public override bool _0024quC()
	{
		return _0024JIA();
	}

	private List<BattleActorFaBao> _0024HIA()
	{
		List<BattleActorFaBao> list = null;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024aFC() == BattleActorType.FaBao)
			{
				if (list == null)
				{
					list = new List<BattleActorFaBao>();
				}
				list.Add(teamMember as BattleActorFaBao);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyFaBaoActorList;
		}
		return list;
	}

	public override void _0024QuC(IBattleActorEventListener _1)
	{
		base._0024QuC(_1);
		_0024IIA();
		_0024jIA();
	}

	public void _0024iIA()
	{
		List<BattleActorFaBao> list = _0024HIA();
		foreach (BattleActorFaBao item in list)
		{
			m_teamMembers.Remove(item);
		}
		foreach (BattleActorFaBao item2 in list)
		{
			m_teamMembers.Add(item2);
		}
	}

	public override IEnumerable<ActorSkillBase> _0024VuC()
	{
		List<BattleActorFaBao> list = _0024HIA();
		if (list.Count != 0)
		{
			List<ActorSkillBase> list2 = new List<ActorSkillBase>();
			{
				foreach (BattleActorFaBao item in list)
				{
					list2.AddRange(item._0024fhC());
				}
				return list2;
			}
		}
		return base._0024VuC();
	}

	private void _0024IIA()
	{
		List<BattleActorFaBao> list = _0024HIA();
		foreach (BattleActorFaBao item in list)
		{
			long num = (long)item._0024Ij();
			m_currentFaBaoSkillEnergy += (int)num;
			long num2 = (long)item._0024jj();
			m_faBaoEnergyRecoverCount += (int)num2;
		}
		if (list.Count != 0)
		{
			m_hasFabao = true;
			foreach (BattleActorBase teamMember in m_teamMembers)
			{
				if (teamMember._0024aFC() == BattleActorType.Player && teamMember is BattleActorPlayer battleActorPlayer)
				{
					battleActorPlayer._0024Oj(list);
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (BattleActorFaBao item2 in list)
		{
			list2.AddRange(item2._0024Jj());
		}
		if (list2.Count != 0 && m_teamMembers.Count != 0 && m_teamMembers.get_Item(0) != null)
		{
			m_env._0024puC(BattleCamp.Attack, list2, _1: true);
		}
	}

	private void _0024jIA()
	{
		ControllerId controllerId = _0024oHA();
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_env._0024OuC(controllerId);
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<int> list2 = null;
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in list)
		{
			if (item == null)
			{
				continue;
			}
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(item.m_skillId, null);
			actorSkillBase._0024xdA();
			m_reinforceSkills.Add(actorSkillBase);
			foreach (KeyValuePair<int, ConfigDataCharacterReInforceInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCharacterReInforceInfo())
			{
				ConfigDataCharacterReInforceInfo value = item2.Value;
				if (value.CharId != item.m_charId)
				{
					continue;
				}
				int num = 0;
				if (item.m_skillId == value.Skill4Star)
				{
					num = value.AssistId4Star;
				}
				else if (item.m_skillId == value.Skill56Star)
				{
					num = value.AssistId56Star;
				}
				if (num > 0)
				{
					if (list2 == null)
					{
						list2 = new List<int>();
					}
					list2.Add(num);
				}
			}
		}
		if (list2 != null)
		{
			m_env._0024puC(_0024NHA(), list2, _1: false);
		}
	}

	public bool _0024JIA()
	{
		return _0024UP;
	}

	public void _0024kIA()
	{
		_0024UP = true;
	}

	public void _0024KIA()
	{
		_0024UP = false;
	}

	public void _0024lIA(bool _1)
	{
		_0024vP = _1;
	}

	public bool _0024LIA()
	{
		return _0024vP;
	}

	public void _0024mIA(uint _1)
	{
		_0024VP = _1;
		DebugUtility._0024qdb("SetAutoFormationConfirmTimeout, id:{0}, time:{1}", m_playerCtxKey, _1);
	}

	public bool _0024MIA(uint _1)
	{
		if (_0024VP == 0)
		{
			return false;
		}
		if (_0024VP > _1)
		{
			_0024VP -= _1;
			return false;
		}
		_0024VP = 0u;
		return true;
	}

	public void _0024nIA(uint _1)
	{
		_0024wP = _1;
	}

	public bool _0024NIA(uint _1)
	{
		if (_0024wP != 0)
		{
			if (_0024wP <= _1)
			{
				_0024wP = 0u;
				return true;
			}
			_0024wP -= _1;
		}
		return false;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, ctx:{m_playerCtxKey}";
	}
}
