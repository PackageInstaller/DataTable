using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class TeamBase : ITeam
{
	[CompilerGenerated]
	private GameSessionInitInfo _0024tsA;

	[CompilerGenerated]
	private DateTime _0024TsA;

	[CompilerGenerated]
	private int _0024usA;

	[CompilerGenerated]
	private int _0024UsA;

	[CompilerGenerated]
	private TeamStatus _0024vsA;

	private static int _0024VsA = 1;

	protected readonly List<ITeamMember> m_members = new List<ITeamMember>();

	[CompilerGenerated]
	private Action<ITeamMember, ITeam> _0024wsA;

	[CompilerGenerated]
	private Action<ITeamMember, ITeam> _0024WsA;

	public GameSessionInitInfo GameSession
	{
		[CompilerGenerated]
		get
		{
			return _0024tsA;
		}
		[CompilerGenerated]
		set
		{
			_0024tsA = value;
		}
	}

	public DateTime PrepareTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024TsA;
		}
		[CompilerGenerated]
		set
		{
			_0024TsA = value;
		}
	}

	public int InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024usA;
		}
		[CompilerGenerated]
		private set
		{
			_0024usA = value;
		}
	}

	public int Capacity
	{
		[CompilerGenerated]
		get
		{
			return _0024UsA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UsA = value;
		}
	}

	public TeamStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024vsA;
		}
		[CompilerGenerated]
		set
		{
			_0024vsA = value;
		}
	}

	public event Action<ITeamMember, ITeam> EventOnAddMember
	{
		[CompilerGenerated]
		add
		{
			Action<ITeamMember, ITeam> action = _0024wsA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024wsA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ITeamMember, ITeam> action = _0024wsA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024wsA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ITeamMember, ITeam> EventOnDelMember
	{
		[CompilerGenerated]
		add
		{
			Action<ITeamMember, ITeam> action = _0024WsA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024WsA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ITeamMember, ITeam> action = _0024WsA;
			Action<ITeamMember, ITeam> action2;
			do
			{
				action2 = action;
				Action<ITeamMember, ITeam> value2 = (Action<ITeamMember, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024WsA, value2, action2);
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

	public virtual bool _0024xdd(ITeamMember _1)
	{
		if (_0024ydd(_1.UserId))
		{
			return false;
		}
		m_members.Add(_1);
		m_members.Sort((ITeamMember teamMember, ITeamMember teamMember2) => teamMember.Position.CompareTo(teamMember2.Position));
		if (_0024wsA != null)
		{
			_0024wsA(_1, this);
		}
		return true;
	}

	public virtual bool _0024Xdd(string _1)
	{
		ITeamMember teamMember = _0024Ydd(_1);
		if (teamMember == null)
		{
			return false;
		}
		m_members.Remove(teamMember);
		if (_0024WsA != null)
		{
			_0024WsA(teamMember, this);
		}
		return true;
	}

	public bool _0024ydd(string _1)
	{
		return m_members.Exists((ITeamMember teamMember) => teamMember.UserId == _1);
	}

	public ITeamMember _0024Ydd(string _1)
	{
		return m_members.Find((ITeamMember teamMember) => teamMember.UserId == _1);
	}

	public ITeamMember _0024zdd()
	{
		if (_0024cDd())
		{
			return null;
		}
		return m_members.get_Item(0);
	}

	public IEnumerable<ITeamMember> _0024Zdd()
	{
		return m_members;
	}

	public int _0024aDd()
	{
		return m_members.Count;
	}

	public bool _0024ADd(List<TeamMemberPositionInfo> _1, out int _1)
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
			if (!_0024ydd(item.UserId))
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
			_0024Ydd(item2.UserId).Position = item2.Position;
		}
		m_members.Sort((ITeamMember teamMember, ITeamMember teamMember2) => teamMember.Position.CompareTo(teamMember2.Position));
		return true;
	}

	public List<TeamMemberPositionInfo> _0024bDd()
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

	public bool _0024BDd()
	{
		return Capacity <= m_members.Count;
	}

	public bool _0024cDd()
	{
		return m_members.Count == 0;
	}

	public virtual bool _0024CDd(JoinTeamInfo _1, bool _1)
	{
		if (_0024BDd())
		{
			return false;
		}
		if (Status > TeamStatus.Teaming)
		{
			return false;
		}
		return true;
	}

	public void _0024dDd(Action<ITeamMember> _1)
	{
		foreach (ITeamMember member in m_members)
		{
			_1(member);
		}
	}

	public abstract BattleType _0024DDd();

	public virtual int _0024eDd()
	{
		return 0;
	}

	public abstract int _0024EDd();

	public void _0024fDd(FormationPlayerInfo _1, List<PlayerTeamBattleFormationInfo.Item> _1, PlayerEnvironmentInfo _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		string userId = _1.UserId;
		ITeamMember teamMember = _0024Ydd(userId);
		if (teamMember == null)
		{
			DebugUtility._0024Pdb("Invalid userId: {0}", userId);
			return;
		}
		_0024FDd(teamMember.Position, out var _2, out var _3);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo
		{
			m_battleCamp = _2,
			m_playerCtxKey = userId,
			m_controllerId = _3,
			m_playerInfo = _1
		};
		if (_0024DDd() != BattleType.BattleType_PeakArena || !_0024eDd()._0024ieb())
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

	public static int _0024qmb()
	{
		if (_0024VsA == int.MaxValue)
		{
			_0024VsA = 1;
		}
		return _0024VsA++;
	}

	protected abstract void _0024FDd(int _1, out BattleCamp _1, out ControllerId _1);
}
