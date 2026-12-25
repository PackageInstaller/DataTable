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

	protected GuildCompGuildBattleBase(IGuildCompOwner p1, IGuildGuildBattleDataContainerBase p2)
		: base(p1)
	{
		m_dcBase = p2;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024cdC();
		m_compMembersBase = m_owner._0024CdC();
		m_compTeamBase = m_owner._0024HdC();
		return true;
	}

	public virtual bool CanGuildBattleApply(string p1, bool p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6111;
			return false;
		}
		return true;
	}

	public virtual bool CanGuildBattleSetAutoApply(string p1, bool p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6111;
			return false;
		}
		return true;
	}

	public bool _0024pcC(string p1, out int p2)
	{
		p2 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p2 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p2 = 6111;
			return false;
		}
		return true;
	}

	public bool _0024PcC(string p1, string p2, out int p3)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = m_compMembersBase._0024ACC(p2);
		if (guildMemberInfo2 == null)
		{
			p3 = 6110;
			return false;
		}
		if (!_0024DG(guildMemberInfo2, out p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024qcC(string p1, out int p2)
	{
		p2 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p2 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p2 = 6111;
			return false;
		}
		return true;
	}

	public bool _0024QcC(string p1, ulong p2, int p3, out int p4)
	{
		if (p2 == m_compBasicBase._0024rBC())
		{
			p4 = 8164;
			return false;
		}
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p4 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p4 = 6111;
			return false;
		}
		if (p3 != -1 && ConfigDataLoader.Instance.GetConfigDataGuildBattleAttackInstructionInfo(p3) == null)
		{
			p4 = -33;
			return false;
		}
		p4 = 0;
		return true;
	}

	public virtual int _0024rcC()
	{
		return 0;
	}

	protected void _0024CG()
	{
		if (_0024Nf != null)
		{
			_0024Nf();
		}
	}

	protected void _0024dG()
	{
		if (_0024of != null)
		{
			_0024of();
		}
	}

	protected bool _0024DG(GuildMemberInfo p1, out int p2)
	{
		if (p1.IsUrgeAttack)
		{
			p2 = 8171;
			return false;
		}
		if (p1.IsJoinCurrentStage || p1.GuildBattleStageBattleTimes >= m_compTeamBase._0024McC())
		{
			p2 = 8170;
			return false;
		}
		p2 = 0;
		return true;
	}
}
