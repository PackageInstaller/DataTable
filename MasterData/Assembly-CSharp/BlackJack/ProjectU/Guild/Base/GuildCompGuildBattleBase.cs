using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildCompGuildBattleBase : GuildCompBase, IGuildCompGuildBattleBase, IGuildCompBase, IGuildGuildBattleBase
{
	[CompilerGenerated]
	private Action _0024Nf;

	[CompilerGenerated]
	private Action _0024of;

	protected IGuildGuildBattleDataContainerBase m_dcBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected IGuildCompExpeditionTeamBase m_compTeamBase;

	public event Action EventOnBattleSwitchStage
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Nf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Nf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Nf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleSwitchSeason
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024of;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024of, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024of;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024of, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GuildCompGuildBattleBase(IGuildCompOwner _1, IGuildGuildBattleDataContainerBase _1)
		: base(_1)
	{
		m_dcBase = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024lXc();
		m_compMembersBase = m_owner._0024LXc();
		m_compTeamBase = m_owner._0024QXc();
		return true;
	}

	public virtual bool CanGuildBattleApply(string _1, bool _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		return true;
	}

	public virtual bool CanGuildBattleSetAutoApply(string _1, bool _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		return true;
	}

	public bool _0024yWc(string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		return true;
	}

	public bool _0024YWc(string _1, string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo2 == null)
		{
			_1 = 6110;
			return false;
		}
		if (!_0024dG(guildMemberInfo2, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024zWc(string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		return true;
	}

	public bool _0024ZWc(string _1, ulong _1, int _1, out int _1)
	{
		if (_1 == m_compBasicBase._0024aWc())
		{
			_1 = 8164;
			return false;
		}
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		if (_1 != -1 && ConfigDataLoader.Instance.GetConfigDataGuildBattleAttackInstructionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual int _0024axc()
	{
		return 0;
	}

	protected void _0024cG()
	{
		if (_0024Nf != null)
		{
			_0024Nf();
		}
	}

	protected void _0024CG()
	{
		if (_0024of != null)
		{
			_0024of();
		}
	}

	protected bool _0024dG(GuildMemberInfo _1, out int _1)
	{
		if (_1.IsUrgeAttack)
		{
			_1 = 8171;
			return false;
		}
		if (_1.IsJoinCurrentStage || _1.GuildBattleStageBattleTimes >= m_compTeamBase._0024VWc())
		{
			_1 = 8170;
			return false;
		}
		_1 = 0;
		return true;
	}
}
