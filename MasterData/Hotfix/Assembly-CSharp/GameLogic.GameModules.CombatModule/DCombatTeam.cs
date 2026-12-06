using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatTeam : IDisposable
{
	private List<Member> _standings = new List<Member>();

	private List<Member> _members = new List<Member>();

	public DCombater LastSwitchOutCombater;

	private int _baseSerial;

	private Character _curBindChar;

	public List<Member> Members => _members;

	public int ID { get; }

	public Team BindTeam { get; }

	public Camp Camp { get; }

	public bool InManual { get; }

	public float StageSkillCD { get; set; }

	public static float MaxStageSkillCD => Mathf.Max(1f, GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STAGE_SWITCH_CD).ToFloat10000());

	public static float MaxSwitchCD => Mathf.Max(1f, GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SWITCH_CD).ToFloat10000());

	public static int SwitchSkill_BuffGroup => GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SWITCHSKILL_BUFFGROUP);

	public long Hp
	{
		get
		{
			long num = 0L;
			for (int i = 0; i < _standings.Count; i++)
			{
				if (_standings.get_Item(i).combater != null)
				{
					num += _standings.get_Item(i).combater.Hp;
				}
			}
			return num;
		}
	}

	public long TeamThreat { get; set; }

	public DCombatTeam(int teamID, Team team, Camp camp, bool manual)
	{
		ID = teamID;
		BindTeam = team;
		Camp = camp;
		InManual = manual;
		_baseSerial = (ID & 0x1FFFFFFF) << 8;
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatStatusChange>(Callback_CombatSwitchRefresh);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__Start>(Callback_CombatStart);
	}

	public void Dispose()
	{
		for (int i = 0; i < _members.Count; i++)
		{
			Member member = _members.get_Item(i);
			if (member != null)
			{
				if (member.bindChar != null)
				{
					Singleton<DCombatManager>.Get().RemoveCombater(member.bindChar);
				}
				if (member.daemonChar != null)
				{
					Singleton<DCombatManager>.Get().RemoveCombater(member.daemonChar);
				}
			}
		}
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatStatusChange>(Callback_CombatSwitchRefresh);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__Start>(Callback_CombatStart);
	}

	public void Init(Vector3 pos, Quaternion rot)
	{
		RefreshMembers(respawn: true);
		RefreshStandings(respawn: false);
		Reposition(pos, rot);
	}

	public void RefreshMembers(bool respawn)
	{
		List<Member> list = new List<Member>(_members);
		_members.Clear();
		Buddy captain = BindTeam.Captain;
		Skill skill = null;
		if (captain != null)
		{
			skill = captain.BindChar.SkillSystem.Captain;
		}
		for (int i = 0; i < BindTeam.Count; i++)
		{
			Character bindChar = BindTeam[i].BindChar;
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				Member member = list.get_Item(j);
				if (!(bindChar == member.bindChar))
				{
					continue;
				}
				member.teamIndex = i;
				if (respawn && (member.combater == null || member.combater.Hp <= 0))
				{
					if (member.combater != null)
					{
						Singleton<DCombatManager>.Get().RemoveCombater(member.bindChar);
					}
					DCombater dCombater = Singleton<DCombatManager>.Get().CreateCombater(bindChar, Camp, (uint)(_baseSerial + bindChar.Data.ID));
					dCombater.Team = this;
					dCombater.BindCaptainSkill(skill);
					if (InManual)
					{
						dCombater.CheckTeamBonus(BindTeam);
					}
					dCombater.SwitchCD = 0f;
					member.combater = dCombater;
				}
				member.combater?.ShutdownCombat();
				_members.Add(member);
				list.Remove(member);
				flag = true;
				break;
			}
			if (flag)
			{
				continue;
			}
			DCombater dCombater2 = null;
			if (respawn)
			{
				dCombater2 = Singleton<DCombatManager>.Get().CreateCombater(bindChar, Camp, (uint)(_baseSerial + bindChar.Data.ID));
				dCombater2.Team = this;
				dCombater2.BindCaptainSkill(skill);
				if (InManual)
				{
					dCombater2.CheckTeamBonus(BindTeam);
				}
				dCombater2.SwitchCD = 0f;
				dCombater2.ShutdownCombat();
			}
			Member item = new Member
			{
				teamIndex = i,
				bindChar = bindChar,
				combater = dCombater2
			};
			_members.Add(item);
		}
		StageSkillCD = 0f;
		for (int k = 0; k < list.Count; k++)
		{
			Member member2 = list.get_Item(k);
			if (member2 != null)
			{
				if (member2.bindChar != null)
				{
					Singleton<DCombatManager>.Get().RemoveCombater(member2.bindChar);
				}
				if (member2.daemonChar != null)
				{
					Singleton<DCombatManager>.Get().RemoveCombater(member2.daemonChar);
				}
			}
		}
		for (int l = 0; l < _members.Count; l++)
		{
			DestroyDaemon(_members.get_Item(l));
		}
	}

	public void RefreshStandings(bool respawn)
	{
		_standings.Clear();
		Buddy[] standings = BindTeam.Standings;
		for (int i = 0; i < standings.Length; i++)
		{
			if (standings[i] == null)
			{
				continue;
			}
			for (int j = 0; j < _members.Count; j++)
			{
				if (_members.get_Item(j).bindChar == standings[i].BindChar)
				{
					_standings.Add(_members.get_Item(j));
					break;
				}
			}
		}
		if (_standings.Count <= 0)
		{
			return;
		}
		List<int> list = null;
		if (InManual)
		{
			list = new List<int>();
		}
		for (int k = 0; k < _standings.Count; k++)
		{
			if (_standings.get_Item(k) != null && _standings.get_Item(k).combater != null)
			{
				_standings.get_Item(k).combater.IsPlayer = InManual;
				Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDEnd>()?.Invoke(_standings.get_Item(k).combater);
				list?.Add(_standings.get_Item(k).combater.BindChar.Data.element_type.ToInt());
			}
		}
		var (num, num2) = GLMisc.GetDungeonWeakLevel(list);
		if (num > 0)
		{
			int num3 = 0;
			if (num == num2)
			{
				num3 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEONELEMENTCONDITION_SATISFY_04);
			}
			else
			{
				switch (num)
				{
				case 1:
					num3 = ((num2 != 2) ? GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEONELEMENTCONDITION_SATISFY_02) : GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEONELEMENTCONDITION_SATISFY_01));
					break;
				case 2:
					num3 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEONELEMENTCONDITION_SATISFY_03);
					break;
				}
			}
			if (num3 > 0)
			{
				foreach (Member standing in _standings)
				{
					standing?.combater?.CreateBuffGroup(num3);
				}
			}
		}
		if (InManual)
		{
			MonoSingleton<DungeonMonsterController>.Get().weakLevel = num;
			MonoSingleton<DungeonMonsterController>.Get().weakCount = num2;
		}
		Character curBindChar = _curBindChar;
		BindTeam.Deactivate(dontDestroyAvatarModels: true);
		BindTeam.Activate(_standings.get_Item(0).teamIndex, ModelType.Default, respawn);
		_curBindChar = BindTeam.Active?.BindChar;
		if (_curBindChar != null && curBindChar != null)
		{
			_curBindChar.SetLocation(curBindChar.Position, curBindChar.Rotation);
		}
		_standings.get_Item(0).combater.SetManual(InManual);
		_standings.get_Item(0).combater.StartCombat();
		_standings.get_Item(0).combater.CheckSkillAux(14, _standings.get_Item(0).combater, null);
		CreateDaemon(_standings.get_Item(0));
		Singleton<SignalManager>.Get().Find<Signal_Combat__DCombatTeamActive>()?.Invoke();
	}

	public void Respawn()
	{
		RefreshMembers(respawn: true);
		RefreshStandings(respawn: true);
		Singleton<SignalManager>.Get().Find<Signal_Combat__RefreshRiskGroup>()?.Invoke(isConstructed: true);
		Singleton<SignalManager>.Get().Find<Signal_Combat__RefreshWatchBattleUI>()?.Invoke(ID);
	}

	public void Reposition(Vector3 pos, Quaternion rot)
	{
		_standings.get_Item(0).bindChar.SetLocation(pos, rot);
		if (_standings.get_Item(0).daemonChar != null)
		{
			Transform transform = _standings.get_Item(0).bindChar.ActiveModel["v_daemon"];
			_standings.get_Item(0).daemonChar.SetLocation(transform.position, transform.rotation);
		}
	}

	public void SwitchCombater(int teamIndex)
	{
		int num = 0;
		for (int i = 1; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i).teamIndex == teamIndex)
			{
				num = i;
				break;
			}
		}
		if (num == 0)
		{
			return;
		}
		Member member = _standings.get_Item(num);
		if (member.combater != null)
		{
			Member member2 = _standings.get_Item(0);
			BindTeam.Activate(teamIndex, ModelType.Default, respawn: false);
			_curBindChar = BindTeam.Active?.BindChar;
			if (member2.combater != null)
			{
				member2.combater.SetManual(manual: false);
				member2.combater.ShutdownCombat();
				member2.combater.CheckSkillAux(13, member2.combater, null);
				member2.combater.SwitchCD = member2.combater.MaxSwitchCD;
				DestroyDaemon(member2);
			}
			member.combater.SetManual(InManual);
			member.combater.StartCombat();
			member.combater.CheckSkillAux(14, member.combater, null);
			CreateDaemon(member);
			LastSwitchOutCombater = member2?.combater;
			if (member.combater.TryExecuteStageSkill())
			{
				member.combater.CreateBuffGroup(SwitchSkill_BuffGroup, 0f, member.combater.SnapshotCombatContext());
			}
			StageSkillCD = MaxStageSkillCD;
			member.combater.PushOut(0.5f);
			_standings.set_Item(0, member);
			_standings.set_Item(num, member2);
			if (InManual)
			{
				member.combater.BindChar.PlaySfxVoice("Prefab/SkillSound/switch_charactar_vo");
			}
			if (ID == Singleton<PlayerManager>.Get()?.Master?.UserID)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDStart>()?.Invoke();
			}
		}
	}

	public void RemoveCombater(DCombater combater)
	{
		for (int i = 0; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i).combater == combater)
			{
				_standings.get_Item(i).combater = null;
				DestroyDaemon(_standings.get_Item(i));
				break;
			}
		}
	}

	public int GetMaxHate()
	{
		int num = 0;
		for (int i = 0; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i).combater != null)
			{
				num = Mathf.Max(num, _standings.get_Item(i).combater.Hate);
			}
		}
		return num;
	}

	public DCombater GetCombaterNext(out int index)
	{
		index = -1;
		DCombater dCombater = null;
		for (int i = 1; i <= BindTeam.Count; i++)
		{
			int num = (BindTeam.ActiveIndex + i) % BindTeam.Count;
			Character bindChar = BindTeam[num].BindChar;
			if (!(bindChar != BindTeam.Active.BindChar))
			{
				continue;
			}
			DCombater combater = GetCombater(bindChar);
			if (combater != null && combater.Hp > 0)
			{
				if (combater.SwitchCD == 0f)
				{
					index = num;
					dCombater = combater;
					break;
				}
				if (dCombater == null)
				{
					index = num;
					dCombater = combater;
				}
			}
		}
		return dCombater;
	}

	public DCombater GetCombaterInQueue(int qIndex)
	{
		if (qIndex >= 0 && qIndex < _standings.Count)
		{
			return _standings.get_Item(qIndex)?.combater;
		}
		return null;
	}

	public List<DCombater> GetAllAliveStandingCombater()
	{
		List<DCombater> list = new List<DCombater>();
		if (_standings != null)
		{
			for (int i = 0; i < _standings.Count; i++)
			{
				Member member = _standings.get_Item(i);
				if (member != null && member.combater != null && member.combater.Alive)
				{
					list.Add(member.combater);
				}
			}
		}
		return list;
	}

	public DCombater[] GetAllStandingCombater()
	{
		DCombater[] array = null;
		if (_standings != null)
		{
			array = new DCombater[_standings.Count];
			for (int i = 0; i < _standings.Count; i++)
			{
				Member member = _standings.get_Item(i);
				if (member != null && member.combater != null)
				{
					array[i] = member.combater;
				}
			}
		}
		return array;
	}

	public Character GetBindCharInQueue(int qIndex)
	{
		if (qIndex >= 0 && qIndex < _standings.Count)
		{
			return _standings.get_Item(qIndex)?.bindChar;
		}
		return null;
	}

	public int GetTeamIndexInQueue(int qIndex)
	{
		if (qIndex >= 0 && qIndex < _standings.Count)
		{
			return _standings.get_Item(qIndex).teamIndex;
		}
		return -1;
	}

	public DCombater GetStagedCombater()
	{
		if (_standings.Count <= 0)
		{
			return null;
		}
		return _standings.get_Item(0).combater;
	}

	public DCombater GetStagedDaemonCombater()
	{
		return _standings.get_Item(0).daemonCombater;
	}

	public DCombater GetCombater(Character active)
	{
		for (int i = 0; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i).bindChar == active)
			{
				return _standings.get_Item(i).combater;
			}
		}
		return null;
	}

	public DCombater GetCurCombater()
	{
		return GetCombater(_curBindChar);
	}

	public void GetAliveCombaters(ref List<DCombater> combaters)
	{
		for (int i = 0; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i).combater != null && _standings.get_Item(i).combater.Valid && _standings.get_Item(i).combater.Alive)
			{
				combaters.Add(_standings.get_Item(i).combater);
			}
		}
	}

	public void GetAllCombaters(ref List<DCombater> combaters)
	{
		for (int i = 0; i < _members.Count; i++)
		{
			if (_members.get_Item(i).combater != null && _members.get_Item(i).combater.Valid && _members.get_Item(i).combater.Alive)
			{
				combaters.Add(_members.get_Item(i).combater);
			}
		}
	}

	public void GetLongLevelBuffCombaters(ref List<DCombater> combaters)
	{
		for (int i = 0; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i).combater != null && _standings.get_Item(i).combater.Hp > 0)
			{
				combaters.Add(_standings.get_Item(i).combater);
			}
		}
	}

	public DCombater GetMemberCombater(Character memberChar)
	{
		for (int i = 0; i < _members.Count; i++)
		{
			if (_members.get_Item(i).bindChar == memberChar)
			{
				return _members.get_Item(i).combater;
			}
		}
		return null;
	}

	public void GetAllMembers(ref List<Member> members)
	{
		members = _members;
	}

	public void GetAllStandings(ref List<Member> members)
	{
		members = _members;
	}

	public void LockSlp(DCombatSkill state)
	{
	}

	public void UnlockSlp(DCombatSkill state)
	{
	}

	public void Update(float deltaTime)
	{
		UpdateCoolDown(deltaTime);
	}

	private void UpdateCoolDown(float deltaTime)
	{
		if (Hp > 0)
		{
			if (deltaTime == 0f)
			{
				return;
			}
			StageSkillCD = Mathf.Max(0f, StageSkillCD - deltaTime);
			for (int i = 0; i < _standings.Count; i++)
			{
				DCombater combater = _standings.get_Item(i).combater;
				if (combater == null)
				{
					continue;
				}
				if (StageSkillCD > 0f || combater.SwitchCD > 0f)
				{
					combater.SwitchCD = Mathf.Max(0f, combater.SwitchCD - deltaTime * (1f + combater.GetTempAttribute(3).ToFloat10000()));
					float total = combater.MaxSwitchCD;
					float num = combater.SwitchCD;
					if (num < StageSkillCD)
					{
						num = StageSkillCD;
						total = MaxStageSkillCD;
					}
					if (num == 0f)
					{
						Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDEnd>()?.Invoke(combater);
					}
					else
					{
						Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDUpdate>()?.Invoke(combater, num, total);
					}
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDEnd>()?.Invoke(combater);
				}
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDEnd>()?.Invoke(null);
		}
	}

	private void CreateDaemon(Member member)
	{
	}

	private void DestroyDaemon(Member member)
	{
	}

	private void Callback_CombatSwitchRefresh(bool fight)
	{
		if (fight)
		{
			return;
		}
		StageSkillCD = 0f;
		for (int i = 0; i < _standings.Count; i++)
		{
			DCombater combater = _standings.get_Item(i).combater;
			if (combater != null && combater.SwitchCD > 0f)
			{
				combater.SwitchCD = 0f;
				Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchCDEnd>()?.Invoke(combater);
			}
		}
	}

	private void Callback_CombatStart()
	{
		for (int i = 0; i < _standings.Count; i++)
		{
			if (_standings.get_Item(i) != null && _standings.get_Item(i).combater != null)
			{
				DCombater combater = _standings.get_Item(i).combater;
				combater.CheckSkillAux(1, combater, null);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Combat__AfterStart>()?.Invoke();
	}
}
