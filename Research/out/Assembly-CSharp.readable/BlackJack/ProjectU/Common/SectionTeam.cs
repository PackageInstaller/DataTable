using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SectionTeam : TeamBase, ISectionTeam, ITeam
{
	[CompilerGenerated]
	private GameFunctionType _0024cTA;

	[CompilerGenerated]
	private int _0024CTA;

	[CompilerGenerated]
	private DateTime _0024dTA;

	[CompilerGenerated]
	private TeamSetting _0024DTA;

	private string _0024eTA;

	public GameFunctionType FunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024cTA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cTA = value;
		}
	}

	public int SectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024CTA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CTA = value;
		}
	}

	public DateTime LeaderKickOutTime
	{
		[CompilerGenerated]
		get
		{
			return _0024dTA;
		}
		[CompilerGenerated]
		set
		{
			_0024dTA = value;
		}
	}

	public TeamSetting Setting
	{
		[CompilerGenerated]
		get
		{
			return _0024DTA;
		}
		[CompilerGenerated]
		set
		{
			_0024DTA = value;
		}
	}

	public SectionTeam(int p1, int p2, GameFunctionType p3, int p4)
		: base(p1, p2)
	{
		FunctionType = p3;
		SectionId = p4;
		LeaderKickOutTime = DateTime.MinValue;
	}

	public override bool _0024bjd(ITeamMember p1)
	{
		if (_0024Fjd())
		{
			return false;
		}
		if (p1.Position < 0)
		{
			p1.Position = _0024cnb();
		}
		else
		{
			foreach (ISectionTeamMember item in _0024Djd())
			{
				if (item.Position == p1.Position)
				{
					DebugUtility._0024WDb("SectionTeam::AddMember position duplicate, userId:{0} instanceId:{1} position:{2}", p1.UserId, InstanceId, p1.Position);
					return false;
				}
			}
		}
		return base._0024bjd(p1);
	}

	public override bool _0024Bjd(string p1)
	{
		bool flag = base._0024Bjd(p1);
		if (flag && _0024eTA == p1)
		{
			_0024eTA = string.Empty;
		}
		return flag;
	}

	public override bool _0024Gjd(JoinTeamInfo p1, bool p2)
	{
		if (!base._0024Gjd(p1, p2))
		{
			return false;
		}
		if (p2)
		{
			return true;
		}
		TeamSetting setting = Setting;
		if (p1.PlayerLevel < setting.JoinMinLevel || p1.PlayerLevel > setting.JoinMaxLevel)
		{
			return false;
		}
		switch (setting.Authority)
		{
		case TeamAuthority.AllPublic:
			return true;
		case TeamAuthority.FriendAndGuild:
			if (p1.FriendList != null && p1.FriendList.Contains(_0024eTA))
			{
				return true;
			}
			if (p1.GuildId != 0 && p1.GuildId == setting.GuildId)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public override BattleType _0024Hjd()
	{
		return TeamHelper._0024yMb(FunctionType);
	}

	public override int _0024Ijd()
	{
		return TeamHelper._0024XMb(FunctionType, SectionId);
	}

	protected override void _0024Jjd(int p1, out BattleCamp p2, out ControllerId p3)
	{
		p2 = BattleCamp.Attack;
		int p4 = m_members.FindIndex((ITeamMember teamMember) => teamMember.Position == p1);
		p3 = BattleTeamControllerHelper._0024hEb(p2, p4);
	}

	public ISectionTeamMember _0024kjd(string p1)
	{
		return _0024Cjd(p1) as ISectionTeamMember;
	}

	public new IEnumerable<ISectionTeamMember> _0024Djd()
	{
		foreach (ITeamMember item in base._0024Djd())
		{
			yield return item as ISectionTeamMember;
		}
	}

	public bool _0024Kjd(string p1)
	{
		return _0024eTA == p1;
	}

	public void _0024ljd(string p1, bool p2)
	{
		_0024eTA = p1;
		if (p2)
		{
			LeaderKickOutTime = DateTime.Now.AddSeconds(_0024Mjd());
		}
	}

	public ISectionTeamMember _0024Ljd()
	{
		return _0024kjd(_0024eTA);
	}

	public bool _0024mjd()
	{
		foreach (ISectionTeamMember item in _0024Djd())
		{
			if (!(item.UserId == _0024eTA) && !item.IsReady)
			{
				return false;
			}
		}
		return true;
	}

	public int _0024Mjd()
	{
		ConfigableConstId p = ((Setting.Authority != TeamAuthority.NonPublic) ? ConfigableConstId.ConfigableConstId_TeamPublicLeaderKickOutTimeSeconds : ConfigableConstId.ConfigableConstId_TeamNonPublicLeaderKickOutTimeSeconds);
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
	}

	public void _0024njd(TeamAuthority p1)
	{
		Setting.Authority = p1;
	}

	private int _0024cnb()
	{
		int num = 0;
		foreach (ISectionTeamMember item in _0024Djd())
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
