using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SectionTeam : TeamBase, ISectionTeam, ITeam
{
	[CompilerGenerated]
	private GameFunctionType _0024YsA;

	[CompilerGenerated]
	private int _0024zsA;

	[CompilerGenerated]
	private DateTime _0024ZsA;

	[CompilerGenerated]
	private TeamSetting _0024aSA;

	private string _0024ASA;

	public GameFunctionType FunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024YsA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YsA = value;
		}
	}

	public int SectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024zsA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zsA = value;
		}
	}

	public DateTime LeaderKickOutTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ZsA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZsA = value;
		}
	}

	public TeamSetting Setting
	{
		[CompilerGenerated]
		get
		{
			return _0024aSA;
		}
		[CompilerGenerated]
		set
		{
			_0024aSA = value;
		}
	}

	public SectionTeam(int _1, int _1, GameFunctionType _1, int _1)
		: base(_1, _1)
	{
		FunctionType = _1;
		SectionId = _1;
		LeaderKickOutTime = DateTime.MinValue;
	}

	public override bool _0024xdd(ITeamMember _1)
	{
		if (_0024BDd())
		{
			return false;
		}
		if (_1.Position < 0)
		{
			_1.Position = _0024Smb();
		}
		else
		{
			foreach (ISectionTeamMember item in _0024Zdd())
			{
				if (item.Position == _1.Position)
				{
					DebugUtility._0024Pdb("SectionTeam::AddMember position duplicate, userId:{0} instanceId:{1} position:{2}", _1.UserId, InstanceId, _1.Position);
					return false;
				}
			}
		}
		return base._0024xdd(_1);
	}

	public override bool _0024Xdd(string _1)
	{
		bool flag = base._0024Xdd(_1);
		if (flag && _0024ASA == _1)
		{
			_0024ASA = string.Empty;
		}
		return flag;
	}

	public override bool _0024CDd(JoinTeamInfo _1, bool _1)
	{
		if (!base._0024CDd(_1, _1))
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
			if (_1.FriendList != null && _1.FriendList.Contains(_0024ASA))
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

	public override BattleType _0024DDd()
	{
		return TeamHelper._0024Omb(FunctionType);
	}

	public override int _0024EDd()
	{
		return TeamHelper._0024omb(FunctionType, SectionId);
	}

	protected override void _0024FDd(int _1, out BattleCamp _1, out ControllerId _1)
	{
		_1 = BattleCamp.Attack;
		int num = m_members.FindIndex((ITeamMember teamMember) => teamMember.Position == _1);
		_1 = BattleTeamControllerHelper._0024aeb(_1, num);
	}

	public ISectionTeamMember _0024gDd(string _1)
	{
		return _0024Ydd(_1) as ISectionTeamMember;
	}

	public new IEnumerable<ISectionTeamMember> _0024Zdd()
	{
		foreach (ITeamMember item in base._0024Zdd())
		{
			yield return item as ISectionTeamMember;
		}
	}

	public bool _0024GDd(string _1)
	{
		return _0024ASA == _1;
	}

	public void _0024hDd(string _1, bool _1)
	{
		_0024ASA = _1;
		if (_1)
		{
			LeaderKickOutTime = DateTime.Now.AddSeconds(_0024IDd());
		}
	}

	public ISectionTeamMember _0024HDd()
	{
		return _0024gDd(_0024ASA);
	}

	public bool _0024iDd()
	{
		foreach (ISectionTeamMember item in _0024Zdd())
		{
			if (!(item.UserId == _0024ASA) && !item.IsReady)
			{
				return false;
			}
		}
		return true;
	}

	public int _0024IDd()
	{
		ConfigableConstId configableConstId = ((Setting.Authority != TeamAuthority.NonPublic) ? ConfigableConstId.ConfigableConstId_TeamPublicLeaderKickOutTimeSeconds : ConfigableConstId.ConfigableConstId_TeamNonPublicLeaderKickOutTimeSeconds);
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
	}

	public void _0024jDd(TeamAuthority _1)
	{
		Setting.Authority = _1;
	}

	private int _0024Smb()
	{
		int num = 0;
		foreach (ISectionTeamMember item in _0024Zdd())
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
