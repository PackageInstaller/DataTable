using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleTeamPlayer : BattleTeamBase
{
	protected string m_playerCtxKey;

	private bool _0024Eq;

	private bool _0024fq;

	private uint _0024Fq;

	private uint _0024gq;

	public BattleTeamPlayer(int p1, BattleTeamType p2, ControllerId p3, IBattleTeamEnv p4)
		: base(p1, p2, p4)
	{
		_0024diA(p3);
	}

	public string _0024uIA()
	{
		return m_playerCtxKey;
	}

	public void _0024UIA(string p1)
	{
		m_playerCtxKey = p1;
	}

	public BattleActorPlayer _0024vIA(int p1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024VgC() == BattleActorType.Player && teamMember is BattleActorPlayer battleActorPlayer && battleActorPlayer._0024IJC() == p1)
			{
				return battleActorPlayer;
			}
		}
		return null;
	}

	public BattleActorChar _0024VIA(int p1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember is BattleActorChar battleActorChar && battleActorChar._0024wgC() == p1)
			{
				return battleActorChar;
			}
		}
		return null;
	}

	public BattleActorFaBao _0024wIA(int p1)
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024VgC() == BattleActorType.FaBao && teamMember is BattleActorFaBao battleActorFaBao && battleActorFaBao._0024Hj() == p1)
			{
				return battleActorFaBao;
			}
		}
		return null;
	}

	public IEnumerable<BattleActorFaBao> _0024WIA()
	{
		List<BattleActorFaBao> list = null;
		foreach (int faBaoId in m_faBaoIds)
		{
			if (faBaoId == 0)
			{
				continue;
			}
			BattleActorFaBao battleActorFaBao = _0024wIA(faBaoId);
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

	public override bool _0024QvC()
	{
		return _0024zIA();
	}

	private List<BattleActorFaBao> _0024xIA()
	{
		List<BattleActorFaBao> list = null;
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			if (teamMember._0024VgC() == BattleActorType.FaBao)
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

	public override void _0024rvC(IBattleActorEventListener p1)
	{
		base._0024rvC(p1);
		_0024yIA();
		_0024YIA();
	}

	public void _0024XIA()
	{
		List<BattleActorFaBao> list = _0024xIA();
		foreach (BattleActorFaBao item in list)
		{
			m_teamMembers.Remove(item);
		}
		foreach (BattleActorFaBao item2 in list)
		{
			m_teamMembers.Add(item2);
		}
	}

	public override IEnumerable<ActorSkillBase> _0024wvC()
	{
		List<BattleActorFaBao> list = _0024xIA();
		if (list.Count != 0)
		{
			List<ActorSkillBase> list2 = new List<ActorSkillBase>();
			{
				foreach (BattleActorFaBao item in list)
				{
					list2.AddRange(item._0024biC());
				}
				return list2;
			}
		}
		return base._0024wvC();
	}

	private void _0024yIA()
	{
		List<BattleActorFaBao> list = _0024xIA();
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
				if (teamMember._0024VgC() == BattleActorType.Player && teamMember is BattleActorPlayer battleActorPlayer)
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
			m_env._0024PvC(BattleCamp.Attack, list2, p3: true);
		}
	}

	private void _0024YIA()
	{
		ControllerId p = _0024CiA();
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_env._0024pvC(p);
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
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(item.m_skillId, null);
			actorSkillBase._0024cDA();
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
			m_env._0024PvC(_0024ciA(), list2, p3: false);
		}
	}

	public bool _0024zIA()
	{
		return _0024Eq;
	}

	public void _0024ZIA()
	{
		_0024Eq = true;
	}

	public void _0024ajA()
	{
		_0024Eq = false;
	}

	public void _0024AjA(bool p1)
	{
		_0024fq = p1;
	}

	public bool _0024bjA()
	{
		return _0024fq;
	}

	public void _0024BjA(uint p1)
	{
		_0024Fq = p1;
		DebugUtility._0024VDb("SetAutoFormationConfirmTimeout, id:{0}, time:{1}", m_playerCtxKey, p1);
	}

	public bool _0024cjA(uint p1)
	{
		if (_0024Fq == 0)
		{
			return false;
		}
		if (_0024Fq > p1)
		{
			_0024Fq -= p1;
			return false;
		}
		_0024Fq = 0u;
		return true;
	}

	public void _0024CjA(uint p1)
	{
		_0024gq = p1;
	}

	public bool _0024djA(uint p1)
	{
		if (_0024gq != 0)
		{
			if (_0024gq <= p1)
			{
				_0024gq = 0u;
				return true;
			}
			_0024gq -= p1;
		}
		return false;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, ctx:{m_playerCtxKey}";
	}
}
