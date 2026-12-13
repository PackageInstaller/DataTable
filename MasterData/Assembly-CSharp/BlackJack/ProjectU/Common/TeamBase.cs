using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class TeamBase : ITeam
{
	[CompilerGenerated]
	private GameSessionInitInfo _0024DtA;

	[CompilerGenerated]
	private DateTime _0024etA;

	[CompilerGenerated]
	private int _0024EtA;

	[CompilerGenerated]
	private int _0024ftA;

	[CompilerGenerated]
	private TeamStatus _0024FtA;

	private static int _0024gtA = 1;

	protected readonly List<ITeamMember> m_members = new List<ITeamMember>();

	[CompilerGenerated]
	private Action<ITeamMember, ITeam> _0024GtA;

	[CompilerGenerated]
	private Action<ITeamMember, ITeam> _0024htA;

	public GameSessionInitInfo GameSession
	{
		[CompilerGenerated]
		get
		{
			return _0024DtA;
		}
		[CompilerGenerated]
		set
		{
			_0024DtA = value;
		}
	}

	public DateTime PrepareTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024etA;
		}
		[CompilerGenerated]
		set
		{
			_0024etA = value;
		}
	}

	public int InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024EtA;
		}
		[CompilerGenerated]
		private set
		{
			_0024EtA = value;
		}
	}

	public int Capacity
	{
		[CompilerGenerated]
		get
		{
			return _0024ftA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ftA = value;
		}
	}

	public TeamStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024FtA;
		}
		[CompilerGenerated]
		set
		{
			_0024FtA = value;
		}
	}

	public event Action<ITeamMember, ITeam> EventOnAddMember
	{
		[CompilerGenerated]
		add
		{
			Action<ITeamMember, ITeam> action = _0024GtA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024GtA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ITeamMember, ITeam> action = _0024GtA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024GtA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ITeamMember, ITeam> EventOnDelMember
	{
		[CompilerGenerated]
		add
		{
			Action<ITeamMember, ITeam> action = _0024htA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024htA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ITeamMember, ITeam> action = _0024htA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024htA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected TeamBase(int _1, int _1)
	{
		InstanceId = _1;
		Capacity = _1;
		Status = TeamStatus.Teaming;
	}

	public virtual bool _0024zHd(ITeamMember _1)
	{
		if (_0024aid(_1.UserId))
		{
			return false;
		}
		m_members.Add(_1);
		m_members.Sort((ITeamMember teamMember, ITeamMember teamMember2) => teamMember.Position.CompareTo(teamMember2.Position));
		if (_0024GtA != null)
		{
			_0024GtA(_1, this);
		}
		return true;
	}

	public virtual bool _0024ZHd(string _1)
	{
		ITeamMember teamMember = _0024Aid(_1);
		if (teamMember == null)
		{
			return false;
		}
		m_members.Remove(teamMember);
		if (_0024htA != null)
		{
			_0024htA(teamMember, this);
		}
		return true;
	}

	public bool _0024aid(string _1)
	{
		return m_members.Exists((ITeamMember teamMember) => teamMember.UserId == _1);
	}

	public ITeamMember _0024Aid(string _1)
	{
		return m_members.Find((ITeamMember teamMember) => teamMember.UserId == _1);
	}

	public ITeamMember _0024bid()
	{
		if (_0024eid())
		{
			return null;
		}
		return m_members.get_Item(0);
	}

	public IEnumerable<ITeamMember> _0024Bid()
	{
		return m_members;
	}

	public int _0024cid()
	{
		return m_members.Count;
	}

	public bool _0024Cid(List<TeamMemberPositionInfo> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count != m_members.Count)
		{
			_1 = 6015;
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (TeamMemberPositionInfo item in _1)
		{
			if (!_0024aid(item.UserId))
			{
				_1 = 6014;
				return false;
			}
			if (item.Position < 0 || item.Position >= Capacity)
			{
				_1 = 6014;
				return false;
			}
			if (hashSet.Contains(item.UserId) || hashSet2.Contains(item.Position))
			{
				_1 = 6014;
				return false;
			}
			hashSet.Add(item.UserId);
			hashSet2.Add(item.Position);
		}
		foreach (TeamMemberPositionInfo item2 in _1)
		{
			_0024Aid(item2.UserId).Position = item2.Position;
		}
		m_members.Sort((ITeamMember teamMember, ITeamMember teamMember2) => teamMember.Position.CompareTo(teamMember2.Position));
		return true;
	}

	public List<TeamMemberPositionInfo> _0024did()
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

	public bool _0024Did()
	{
		return Capacity <= m_members.Count;
	}

	public bool _0024eid()
	{
		return m_members.Count == 0;
	}

	public virtual bool _0024Eid(JoinTeamInfo _1, bool _1)
	{
		if (_0024Did())
		{
			return false;
		}
		if (Status > TeamStatus.Teaming)
		{
			return false;
		}
		return true;
	}

	public void _0024fid(Action<ITeamMember> _1)
	{
		foreach (ITeamMember member in m_members)
		{
			_1(member);
		}
	}

	public abstract BattleType _0024Fid();

	public virtual int _0024gid()
	{
		return 0;
	}

	public abstract int _0024Gid();

	public void _0024hid(FormationPlayerInfo _1, List<PlayerTeamBattleFormationInfo.Item> _1, PlayerEnvironmentInfo _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		string userId = _1.UserId;
		ITeamMember teamMember = _0024Aid(userId);
		if (teamMember == null)
		{
			DebugUtility._0024rdb("Invalid userId: {0}", userId);
			return;
		}
		_0024Hid(teamMember.Position, out var _2, out var _3);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo
		{
			m_battleCamp = _2,
			m_playerCtxKey = userId,
			m_controllerId = _3,
			m_playerInfo = _1
		};
		if (_0024Fid() != BattleType.BattleType_PeakArena || !_0024gid()._0024Jeb())
		{
			playerTeamBattleFormationInfo.m_members.AddRange(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			playerTeamBattleFormationInfo.m_reforceItems.AddRange(_1);
		}
		GameSessionControllerInfo item = new GameSessionControllerInfo
		{
			BasicInfo = new GameSessionControllerBasicInfo
			{
				ControllerId = _3,
				UserId = userId,
				Name = _1.Name,
				HeadIcon = _1.HeadIcon,
				Level = _1.Level,
				EquipTitleId = _1.EquipTitleId,
				BattleShowIcon = _1.BattleShowIcon
			}
		};
		GameSession.Formations.Add(playerTeamBattleFormationInfo);
		GameSession.ControllerInfos.Add(item);
		GameSession.PlayerEnvInfos.Add(_1);
	}

	public static int _0024Tmb()
	{
		if (_0024gtA == int.MaxValue)
		{
			_0024gtA = 1;
		}
		return _0024gtA++;
	}

	protected abstract void _0024Hid(int _1, out BattleCamp _1, out ControllerId _1);
}
