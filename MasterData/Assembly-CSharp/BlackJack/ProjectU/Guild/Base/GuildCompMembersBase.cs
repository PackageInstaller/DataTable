using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompMembersBase : GuildCompBase, IGuildCompMembersBase, IGuildCompBase, IGuildMembersBase
{
	protected IGuildMembersDataContainerBase m_dcBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	private IGuildCompBasicBase _0024Of;

	[CompilerGenerated]
	private Action<GuildMemberInfo> _0024pf;

	[CompilerGenerated]
	private Action<GuildMemberInfo, GuildMemberQuitReasonType> _0024Pf;

	[CompilerGenerated]
	private Action<GuildMemberInfo> _0024qf;

	private int _0024Qf;

	public event Action<GuildMemberInfo> EventOnGuildMemberJoin
	{
		[CompilerGenerated]
		add
		{
			Action<GuildMemberInfo> action = _0024pf;
			Action<GuildMemberInfo> action2;
			do
			{
				action2 = action;
				Action<GuildMemberInfo> value2 = (Action<GuildMemberInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GuildMemberInfo> action = _0024pf;
			Action<GuildMemberInfo> action2;
			do
			{
				action2 = action;
				Action<GuildMemberInfo> value2 = (Action<GuildMemberInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<GuildMemberInfo, GuildMemberQuitReasonType> EventOnGuildMemberQuit
	{
		[CompilerGenerated]
		add
		{
			Action<GuildMemberInfo, GuildMemberQuitReasonType> action = _0024Pf;
			Action<GuildMemberInfo, GuildMemberQuitReasonType> action2;
			do
			{
				action2 = action;
				Action<GuildMemberInfo, GuildMemberQuitReasonType> value2 = (Action<GuildMemberInfo, GuildMemberQuitReasonType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GuildMemberInfo, GuildMemberQuitReasonType> action = _0024Pf;
			Action<GuildMemberInfo, GuildMemberQuitReasonType> action2;
			do
			{
				action2 = action;
				Action<GuildMemberInfo, GuildMemberQuitReasonType> value2 = (Action<GuildMemberInfo, GuildMemberQuitReasonType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<GuildMemberInfo> EventOnGuildMemberSummaryUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<GuildMemberInfo> action = _0024qf;
			Action<GuildMemberInfo> action2;
			do
			{
				action2 = action;
				Action<GuildMemberInfo> value2 = (Action<GuildMemberInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GuildMemberInfo> action = _0024qf;
			Action<GuildMemberInfo> action2;
			do
			{
				action2 = action;
				Action<GuildMemberInfo> value2 = (Action<GuildMemberInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GuildCompMembersBase(IGuildCompOwner _1, IGuildMembersDataContainerBase _1)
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
		m_compEventPipeBase = m_owner._0024NXc();
		_0024Of = m_owner._0024lXc();
		return true;
	}

	public IEnumerable<GuildMemberInfo> _0024Fxc()
	{
		return m_dcBase._0024fYc();
	}

	public bool _0024gxc()
	{
		return m_dcBase._0024fYc().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberMax);
	}

	public IEnumerable<string> _0024Gxc()
	{
		return m_dcBase._0024gYc();
	}

	public bool _0024hxc()
	{
		return m_dcBase._0024gYc().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyMax);
	}

	public GuildMemberInfo _0024Hxc()
	{
		foreach (GuildMemberInfo item in m_dcBase._0024fYc())
		{
			if (item.Title == GuildTitle.Chairman)
			{
				return item;
			}
		}
		return null;
	}

	public List<GuildMemberInfo> _0024ixc()
	{
		List<GuildMemberInfo> list = new List<GuildMemberInfo>();
		foreach (GuildMemberInfo item in m_dcBase._0024fYc())
		{
			if (item.Title == GuildTitle.ViceChairman)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<GuildMemberInfo> _0024Ixc()
	{
		List<GuildMemberInfo> list = new List<GuildMemberInfo>();
		foreach (GuildMemberInfo item in m_dcBase._0024fYc())
		{
			if (item.Title == GuildTitle.Elite)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<GuildMemberInfo> _0024jxc()
	{
		List<GuildMemberInfo> list = new List<GuildMemberInfo>();
		foreach (GuildMemberInfo item in m_dcBase._0024fYc())
		{
			if (item.Title == GuildTitle.Oridinary)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public GuildMemberInfo _0024Jxc(string _1)
	{
		foreach (GuildMemberInfo item in m_dcBase._0024fYc())
		{
			if (item.UserId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024kxc(string _1)
	{
		return _0024Jxc(_1) != null;
	}

	public void _0024Kxc(string _1)
	{
		if (m_dcBase._0024gYc().Contains(_1))
		{
			m_dcBase._0024hYc(_1);
		}
	}

	public void _0024lxc()
	{
		if (m_dcBase._0024gYc().Count > 0)
		{
			m_dcBase._0024HYc();
		}
	}

	public bool _0024Lxc(string _1, string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = _0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = _0024Jxc(_1);
		if (guildMemberInfo2 == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title != GuildTitle.Elite && guildMemberInfo2.Title != GuildTitle.Oridinary)
		{
			_1 = 6119;
			return false;
		}
		_0024Pxc(_1, GuildMemberQuitReasonType.KickOut);
		return true;
	}

	public bool _0024mxc(string _1, string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = _0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = _0024Jxc(_1);
		if (guildMemberInfo2 == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title == GuildTitle.ViceChairman)
		{
			_1 = 6120;
			return false;
		}
		if (_0024hG())
		{
			_1 = 6122;
			return false;
		}
		m_dcBase._0024IYc(_1, GuildTitle.ViceChairman);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.GuildAppoint, 1);
		objectGameEvent._0024ZGb(0, guildMemberInfo2);
		m_compEventPipeBase._0024vWc(objectGameEvent);
		return true;
	}

	public virtual bool _0024Mxc(string _1, string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = _0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = _0024Jxc(_1);
		if (guildMemberInfo2 == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title != GuildTitle.ViceChairman)
		{
			_1 = 6121;
			return false;
		}
		m_dcBase._0024IYc(_1, GuildTitle.Oridinary);
		return true;
	}

	public void _0024nxc(string _1, UserSummary _1)
	{
		GuildMemberInfo guildMemberInfo = _0024Jxc(_1);
		if (guildMemberInfo != null)
		{
			m_dcBase._0024jYc(_1, _1);
			if (_0024qf != null)
			{
				_0024qf(guildMemberInfo);
			}
		}
	}

	public int _0024Nxc()
	{
		int num = 0;
		foreach (GuildMemberInfo item in _0024Fxc())
		{
			num += item.ActivityPoint;
		}
		return num;
	}

	public int _0024oxc()
	{
		int num = 0;
		foreach (GuildMemberInfo item in _0024Fxc())
		{
			if (item.Summary != null)
			{
				num += item.Summary.AllCharBattlePower;
			}
		}
		if (_0024Qf != 0)
		{
			num = _0024Qf;
		}
		return num;
	}

	public bool _0024Oxc(string _1)
	{
		return m_dcBase._0024gYc().Contains(_1);
	}

	public void _0024pxc(GuildMemberInfo _1)
	{
		if (m_dcBase._0024FYc(_1.UserId) == null)
		{
			m_dcBase._0024eYc(_1);
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.JoinGuild, 1);
			objectGameEvent._0024ZGb(0, _1);
			m_compEventPipeBase._0024vWc(objectGameEvent);
			if (_0024pf != null)
			{
				_0024pf(_1);
			}
		}
	}

	public void _0024Pxc(string _1, GuildMemberQuitReasonType _1)
	{
		GuildMemberInfo guildMemberInfo = _0024Jxc(_1);
		if (guildMemberInfo != null)
		{
			m_dcBase._0024EYc(_1);
			_0024Of._0024HWc();
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.QuitGuild, 2);
			objectGameEvent._0024ZGb(0, guildMemberInfo);
			objectGameEvent._0024ZGb(1, _1);
			m_compEventPipeBase._0024vWc(objectGameEvent);
			if (_0024Pf != null)
			{
				_0024Pf(guildMemberInfo, _1);
			}
		}
	}

	public bool _0024qxc(string _1, string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = _0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (_0024kxc(_1))
		{
			_1 = 6174;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return false;
		}
		if (_0024gxc())
		{
			_1 = 6113;
			return false;
		}
		return true;
	}

	public void _0024Qxc(string _1, int _1)
	{
		m_dcBase._0024kYc(_1, _1);
	}

	public void _0024rxc(string _1, bool _1)
	{
		m_dcBase._0024JYc(_1, _1);
	}

	public void _0024Rxc(string _1)
	{
		m_dcBase._0024KYc(_1);
	}

	public void _0024sxc()
	{
		m_dcBase._0024lYc();
	}

	public void _0024Sxc(string _1)
	{
		m_dcBase._0024nYc(_1);
	}

	public virtual void _0024txc(int _1)
	{
		_0024Qf = _1;
	}

	public bool _0024hG()
	{
		return _0024ixc().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildViceChairmanCountMax);
	}
}
