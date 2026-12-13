using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleTeamPlayer : BattleTeamBase
{
	protected string m_playerCtxKey;

	private bool _0024aq;

	private bool _0024Aq;

	private uint _0024bq;

	private uint _0024Bq;

	public BattleTeamPlayer(int _1, BattleTeamType _1, ControllerId _1, IBattleTeamEnv _1)
		: base(_1, _1, _1)
	{
		_0024RHA(_1);
	}

	public string _0024IIA()
	{
		return m_playerCtxKey;
	}

	public void _0024jIA(string _1)
	{
		m_playerCtxKey = _1;
	}

	public BattleActorPlayer _0024JIA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024ebC() == BattleActorType.Player && teamMember is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024QeC() == _1)
			{
				return battleActorPlayer;
			}
		}
		return null;
	}

	public BattleActorChar _0024kIA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024EbC() == _1)
			{
				return battleActorChar;
			}
		}
		return null;
	}

	public BattleActorFaBao _0024KIA(int _1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024ebC() == BattleActorType.FaBao && teamMember is BattleActorFaBao battleActorFaBao && battleActorFaBao._0024Hj() == _1)
			{
				return battleActorFaBao;
			}
		}
		return null;
	}

	public IEnumerable<BattleActorFaBao> _0024lIA()
	{
		List<BattleActorFaBao> list = null;
		foreach (int faBaoId in m_faBaoIds)
		{
			if (faBaoId == 0)
			{
				continue;
			}
			BattleActorFaBao battleActorFaBao = _0024KIA(faBaoId);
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

	public override bool _0024SPC()
	{
		return _0024NIA();
	}

	private List<BattleActorFaBao> _0024LIA()
	{
		List<BattleActorFaBao> list = null;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024ebC() == BattleActorType.FaBao)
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

	public override void _0024tPC(IBattleActorEventListener _1)
	{
		base._0024tPC(_1);
		_0024MIA();
		_0024nIA();
	}

	public void _0024mIA()
	{
		List<BattleActorFaBao> list = _0024LIA();
		foreach (BattleActorFaBao item in list)
		{
			m_teamMembers.Remove(item);
		}
		foreach (BattleActorFaBao item2 in list)
		{
			m_teamMembers.Add(item2);
		}
	}

	public override IEnumerable<ActorSkillBase> _0024yPC()
	{
		List<BattleActorFaBao> list = _0024LIA();
		if (list.Count != 0)
		{
			List<ActorSkillBase> list2 = new List<ActorSkillBase>();
			{
				foreach (BattleActorFaBao item in list)
				{
					list2.AddRange(item._0024JCC());
				}
				return list2;
			}
		}
		return base._0024yPC();
	}

	private void _0024MIA()
	{
		List<BattleActorFaBao> list = _0024LIA();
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
				if (teamMember._0024ebC() == BattleActorType.Player && teamMember is BattleActorPlayer battleActorPlayer)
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
			m_env._0024RPC(BattleCamp.Attack, list2, _1: true);
		}
	}

	private void _0024nIA()
	{
		ControllerId controllerId = _0024rHA();
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_env._0024rPC(controllerId);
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
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(item.m_skillId, null);
			actorSkillBase._0024ZdA();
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
			m_env._0024RPC(_0024QHA(), list2, _1: false);
		}
	}

	public bool _0024NIA()
	{
		return _0024aq;
	}

	public void _0024oIA()
	{
		_0024aq = true;
	}

	public void _0024OIA()
	{
		_0024aq = false;
	}

	public void _0024pIA(bool _1)
	{
		_0024Aq = _1;
	}

	public bool _0024PIA()
	{
		return _0024Aq;
	}

	public void _0024qIA(uint _1)
	{
		_0024bq = _1;
		DebugUtility._0024Odb("SetAutoFormationConfirmTimeout, id:{0}, time:{1}", m_playerCtxKey, _1);
	}

	public bool _0024QIA(uint _1)
	{
		if (_0024bq == 0)
		{
			return false;
		}
		if (_0024bq > _1)
		{
			_0024bq -= _1;
			return false;
		}
		_0024bq = 0u;
		return true;
	}

	public void _0024rIA(uint _1)
	{
		_0024Bq = _1;
	}

	public bool _0024RIA(uint _1)
	{
		if (_0024Bq != 0)
		{
			if (_0024Bq <= _1)
			{
				_0024Bq = 0u;
				return true;
			}
			_0024Bq -= _1;
		}
		return false;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, ctx:{m_playerCtxKey}";
	}
}
