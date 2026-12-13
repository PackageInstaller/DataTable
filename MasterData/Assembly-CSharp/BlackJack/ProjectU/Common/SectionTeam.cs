using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SectionTeam : TeamBase, ISectionTeam, ITeam
{
	[CompilerGenerated]
	private GameFunctionType _0024jtA;

	[CompilerGenerated]
	private int _0024JtA;

	[CompilerGenerated]
	private DateTime _0024ktA;

	[CompilerGenerated]
	private TeamSetting _0024KtA;

	private string _0024ltA;

	public GameFunctionType FunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024jtA;
		}
		[CompilerGenerated]
		private set
		{
			_0024jtA = value;
		}
	}

	public int SectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024JtA;
		}
		[CompilerGenerated]
		private set
		{
			_0024JtA = value;
		}
	}

	public DateTime LeaderKickOutTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ktA;
		}
		[CompilerGenerated]
		set
		{
			_0024ktA = value;
		}
	}

	public TeamSetting Setting
	{
		[CompilerGenerated]
		get
		{
			return _0024KtA;
		}
		[CompilerGenerated]
		set
		{
			_0024KtA = value;
		}
	}

	public SectionTeam(int _1, int _1, GameFunctionType _1, int _1)
		: base(_1, _1)
	{
		FunctionType = _1;
		SectionId = _1;
		LeaderKickOutTime = DateTime.MinValue;
	}

	public override bool _0024zHd(ITeamMember _1)
	{
		if (_0024Did())
		{
			return false;
		}
		if (_1.Position < 0)
		{
			_1.Position = _0024wmb();
		}
		else
		{
			foreach (ISectionTeamMember item in _0024Bid())
			{
				if (item.Position == _1.Position)
				{
					DebugUtility._0024rdb("SectionTeam::AddMember position duplicate, userId:{0} instanceId:{1} position:{2}", _1.UserId, InstanceId, _1.Position);
					return false;
				}
			}
		}
		return base._0024zHd(_1);
	}

	public override bool _0024ZHd(string _1)
	{
		bool flag = base._0024ZHd(_1);
		if (flag && _0024ltA == _1)
		{
			_0024ltA = string.Empty;
		}
		return flag;
	}

	public override bool _0024Eid(JoinTeamInfo _1, bool _1)
	{
		if (!base._0024Eid(_1, _1))
		{
			return false;
		}
		if (_1)
		{
			return true;
		}
		TeamSetting setting = Setting;
		if (_1.PlayerLevel < setting.JoinMinLevel || _1.PlayerLevel > setting.JoinMaxLevel)
		{
			return false;
		}
		switch (setting.Authority)
		{
		case TeamAuthority.AllPublic:
			return true;
		case TeamAuthority.FriendAndGuild:
			if (_1.FriendList != null && _1.FriendList.Contains(_0024ltA))
			{
				return true;
			}
			if (_1.GuildId != 0 && _1.GuildId == setting.GuildId)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public override BattleType _0024Fid()
	{
		return TeamHelper._0024smb(FunctionType);
	}

	public override int _0024Gid()
	{
		return TeamHelper._0024Rmb(FunctionType, SectionId);
	}

	protected override void _0024Hid(int _1, out BattleCamp _1, out ControllerId _1)
	{
		_1 = BattleCamp.Attack;
		int num = m_members.FindIndex((ITeamMember teamMember) => teamMember.Position == _1);
		_1 = BattleTeamControllerHelper._0024Beb(_1, num);
	}

	public ISectionTeamMember _0024iid(string _1)
	{
		return _0024Aid(_1) as ISectionTeamMember;
	}

	public new IEnumerable<ISectionTeamMember> _0024Bid()
	{
		foreach (ITeamMember item in base._0024Bid())
		{
			yield return item as ISectionTeamMember;
		}
	}

	public bool _0024Iid(string _1)
	{
		return _0024ltA == _1;
	}

	public void _0024jid(string _1, bool _1)
	{
		_0024ltA = _1;
		if (_1)
		{
			LeaderKickOutTime = DateTime.Now.AddSeconds(_0024Kid());
		}
	}

	public ISectionTeamMember _0024Jid()
	{
		return _0024iid(_0024ltA);
	}

	public bool _0024kid()
	{
		foreach (ISectionTeamMember item in _0024Bid())
		{
			if (!(item.UserId == _0024ltA) && !item.IsReady)
			{
				return false;
			}
		}
		return true;
	}

	public int _0024Kid()
	{
		ConfigableConstId configableConstId = ((Setting.Authority != TeamAuthority.NonPublic) ? ConfigableConstId.ConfigableConstId_TeamPublicLeaderKickOutTimeSeconds : ConfigableConstId.ConfigableConstId_TeamNonPublicLeaderKickOutTimeSeconds);
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
	}

	public void _0024lid(TeamAuthority _1)
	{
		Setting.Authority = _1;
	}

	private int _0024wmb()
	{
		int num = 0;
		foreach (ISectionTeamMember item in _0024Bid())
		{
			if (num < item.Position)
			{
				break;
			}
			num = item.Position + 1;
		}
		return num;
	}
}
