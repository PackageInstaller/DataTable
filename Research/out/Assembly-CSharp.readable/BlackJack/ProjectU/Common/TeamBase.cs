using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class TeamBase : ITeam
{
	[CompilerGenerated]
	private GameSessionInitInfo _0024WtA;

	[CompilerGenerated]
	private DateTime _0024xtA;

	[CompilerGenerated]
	private int _0024XtA;

	[CompilerGenerated]
	private int _0024ytA;

	[CompilerGenerated]
	private TeamStatus _0024YtA;

	private static int _0024ztA = 1;

	protected readonly List<ITeamMember> m_members = new List<ITeamMember>();

	[CompilerGenerated]
	private Action<ITeamMember, ITeam> _0024ZtA;

	[CompilerGenerated]
	private Action<ITeamMember, ITeam> _0024aTA;

	public GameSessionInitInfo GameSession
	{
		[CompilerGenerated]
		get
		{
			return _0024WtA;
		}
		[CompilerGenerated]
		set
		{
			_0024WtA = value;
		}
	}

	public DateTime PrepareTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024xtA;
		}
		[CompilerGenerated]
		set
		{
			_0024xtA = value;
		}
	}

	public int InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024XtA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XtA = value;
		}
	}

	public int Capacity
	{
		[CompilerGenerated]
		get
		{
			return _0024ytA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ytA = value;
		}
	}

	public TeamStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024YtA;
		}
		[CompilerGenerated]
		set
		{
			_0024YtA = value;
		}
	}

	public event Action<ITeamMember, ITeam> EventOnAddMember
	{
		[CompilerGenerated]
		add
		{
			Action<ITeamMember, ITeam> action = _0024ZtA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZtA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ITeamMember, ITeam> action = _0024ZtA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZtA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ITeamMember, ITeam> EventOnDelMember
	{
		[CompilerGenerated]
		add
		{
			Action<ITeamMember, ITeam> action = _0024aTA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aTA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ITeamMember, ITeam> action = _0024aTA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aTA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected TeamBase(int p1, int p2)
	{
		InstanceId = p1;
		Capacity = p2;
		Status = TeamStatus.Teaming;
	}

	public virtual bool _0024bjd(ITeamMember p1)
	{
		if (_0024cjd(p1.UserId))
		{
			return false;
		}
		m_members.Add(p1);
		m_members.Sort((ITeamMember teamMember, ITeamMember teamMember2) => teamMember.Position.CompareTo(teamMember2.Position));
		if (_0024ZtA != null)
		{
			_0024ZtA(p1, this);
		}
		return true;
	}

	public virtual bool _0024Bjd(string p1)
	{
		ITeamMember teamMember = _0024Cjd(p1);
		if (teamMember == null)
		{
			return false;
		}
		m_members.Remove(teamMember);
		if (_0024aTA != null)
		{
			_0024aTA(teamMember, this);
		}
		return true;
	}

	public bool _0024cjd(string p1)
	{
		return m_members.Exists((ITeamMember teamMember) => teamMember.UserId == p1);
	}

	public ITeamMember _0024Cjd(string p1)
	{
		return m_members.Find((ITeamMember teamMember) => teamMember.UserId == p1);
	}

	public ITeamMember _0024djd()
	{
		if (_0024gjd())
		{
			return null;
		}
		return m_members.get_Item(0);
	}

	public IEnumerable<ITeamMember> _0024Djd()
	{
		return m_members;
	}

	public int _0024ejd()
	{
		return m_members.Count;
	}

	public bool _0024Ejd(List<TeamMemberPositionInfo> p1, out int p2)
	{
		p2 = 0;
		if (p1.Count != m_members.Count)
		{
			p2 = 6015;
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (TeamMemberPositionInfo item in p1)
		{
			if (!_0024cjd(item.UserId))
			{
				p2 = 6014;
				return false;
			}
			if (item.Position < 0 || item.Position >= Capacity)
			{
				p2 = 6014;
				return false;
			}
			if (hashSet.Contains(item.UserId) || hashSet2.Contains(item.Position))
			{
				p2 = 6014;
				return false;
			}
			hashSet.Add(item.UserId);
			hashSet2.Add(item.Position);
		}
		foreach (TeamMemberPositionInfo item2 in p1)
		{
			_0024Cjd(item2.UserId).Position = item2.Position;
		}
		m_members.Sort((ITeamMember teamMember, ITeamMember teamMember2) => teamMember.Position.CompareTo(teamMember2.Position));
		return true;
	}

	public List<TeamMemberPositionInfo> _0024fjd()
	{
		List<TeamMemberPositionInfo> list = new List<TeamMemberPositionInfo>();
		foreach (ITeamMember member in m_members)
		{
			list.Add(new TeamMemberPositionInfo
			{
				UserId = member.UserId,
				Position = member.Position
			});
		}
		return list;
	}

	public bool _0024Fjd()
	{
		return Capacity <= m_members.Count;
	}

	public bool _0024gjd()
	{
		return m_members.Count == 0;
	}

	public virtual bool _0024Gjd(JoinTeamInfo p1, bool p2)
	{
		if (_0024Fjd())
		{
			return false;
		}
		if (Status > TeamStatus.Teaming)
		{
			return false;
		}
		return true;
	}

	public void _0024hjd(Action<ITeamMember> p1)
	{
		foreach (ITeamMember member in m_members)
		{
			p1(member);
		}
	}

	public abstract BattleType _0024Hjd();

	public virtual int _0024ijd()
	{
		return 0;
	}

	public abstract int _0024Ijd();

	public void _0024jjd(FormationPlayerInfo p1, List<PlayerTeamBattleFormationInfo.Item> p2, PlayerEnvironmentInfo p3, List<PlayerTeamBattleFormationInfo.ReInforceItem> p4)
	{
		string userId = p1.UserId;
		ITeamMember teamMember = _0024Cjd(userId);
		if (teamMember == null)
		{
			DebugUtility._0024WDb("Invalid userId: {0}", userId);
			return;
		}
		_0024Jjd(teamMember.Position, out var p5, out var p6);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo
		{
			m_battleCamp = p5,
			m_playerCtxKey = userId,
			m_controllerId = p6,
			m_playerInfo = p1
		};
		if (_0024Hjd() != BattleType.BattleType_PeakArena || !_0024ijd()._0024pEb())
		{
			playerTeamBattleFormationInfo.m_members.AddRange(p2);
		}
		if (p4 != null && p4.Count > 0)
		{
			playerTeamBattleFormationInfo.m_reforceItems.AddRange(p4);
		}
		GameSessionControllerInfo item = new GameSessionControllerInfo
		{
			BasicInfo = new GameSessionControllerBasicInfo
			{
				ControllerId = p6,
				UserId = userId,
				Name = p1.Name,
				HeadIcon = p1.HeadIcon,
				Level = p1.Level,
				EquipTitleId = p1.EquipTitleId,
				BattleShowIcon = p1.BattleShowIcon
			}
		};
		GameSession.Formations.Add(playerTeamBattleFormationInfo);
		GameSession.ControllerInfos.Add(item);
		GameSession.PlayerEnvInfos.Add(p3);
	}

	public static int _0024ZMb()
	{
		if (_0024ztA == int.MaxValue)
		{
			_0024ztA = 1;
		}
		return _0024ztA++;
	}

	protected abstract void _0024Jjd(int p1, out BattleCamp p2, out ControllerId p3);
}
