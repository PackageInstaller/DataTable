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

	protected GuildCompMembersBase(IGuildCompOwner p1, IGuildMembersDataContainerBase p2)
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
		m_compEventPipeBase = m_owner._0024EdC();
		_0024Of = m_owner._0024cdC();
		return true;
	}

	public IEnumerable<GuildMemberInfo> _0024WcC()
	{
		return m_dcBase._0024wDC();
	}

	public bool _0024xcC()
	{
		return m_dcBase._0024wDC().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberMax);
	}

	public IEnumerable<string> _0024XcC()
	{
		return m_dcBase._0024xDC();
	}

	public bool _0024ycC()
	{
		return m_dcBase._0024xDC().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyMax);
	}

	public GuildMemberInfo _0024YcC()
	{
		foreach (GuildMemberInfo item in m_dcBase._0024wDC())
		{
			if (item.Title == GuildTitle.Chairman)
			{
				return item;
			}
		}
		return null;
	}

	public List<GuildMemberInfo> _0024zcC()
	{
		List<GuildMemberInfo> list = new List<GuildMemberInfo>();
		foreach (GuildMemberInfo item in m_dcBase._0024wDC())
		{
			if (item.Title == GuildTitle.ViceChairman)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<GuildMemberInfo> _0024ZcC()
	{
		List<GuildMemberInfo> list = new List<GuildMemberInfo>();
		foreach (GuildMemberInfo item in m_dcBase._0024wDC())
		{
			if (item.Title == GuildTitle.Elite)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<GuildMemberInfo> _0024aCC()
	{
		List<GuildMemberInfo> list = new List<GuildMemberInfo>();
		foreach (GuildMemberInfo item in m_dcBase._0024wDC())
		{
			if (item.Title == GuildTitle.Oridinary)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public GuildMemberInfo _0024ACC(string p1)
	{
		foreach (GuildMemberInfo item in m_dcBase._0024wDC())
		{
			if (item.UserId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024bCC(string p1)
	{
		return _0024ACC(p1) != null;
	}

	public void _0024BCC(string p1)
	{
		if (m_dcBase._0024xDC().Contains(p1))
		{
			m_dcBase._0024yDC(p1);
		}
	}

	public void _0024cCC()
	{
		if (m_dcBase._0024xDC().Count > 0)
		{
			m_dcBase._0024YDC();
		}
	}

	public bool _0024CCC(string p1, string p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = _0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = _0024ACC(p2);
		if (guildMemberInfo2 == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title != GuildTitle.Elite && guildMemberInfo2.Title != GuildTitle.Oridinary)
		{
			p3 = 6119;
			return false;
		}
		_0024GCC(p2, GuildMemberQuitReasonType.KickOut);
		return true;
	}

	public bool _0024dCC(string p1, string p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = _0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p3 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = _0024ACC(p2);
		if (guildMemberInfo2 == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title == GuildTitle.ViceChairman)
		{
			p3 = 6120;
			return false;
		}
		if (_0024HG())
		{
			p3 = 6122;
			return false;
		}
		m_dcBase._0024ZDC(p2, GuildTitle.ViceChairman);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.GuildAppoint, 1);
		objectGameEvent._0024iHb(0, guildMemberInfo2);
		m_compEventPipeBase._0024mcC(objectGameEvent);
		return true;
	}

	public virtual bool _0024DCC(string p1, string p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = _0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6105;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			p3 = 6111;
			return false;
		}
		GuildMemberInfo guildMemberInfo2 = _0024ACC(p2);
		if (guildMemberInfo2 == null)
		{
			p3 = 6110;
			return false;
		}
		if (guildMemberInfo2.Title != GuildTitle.ViceChairman)
		{
			p3 = 6121;
			return false;
		}
		m_dcBase._0024ZDC(p2, GuildTitle.Oridinary);
		return true;
	}

	public void _0024eCC(string p1, UserSummary p2)
	{
		GuildMemberInfo guildMemberInfo = _0024ACC(p1);
		if (guildMemberInfo != null)
		{
			m_dcBase._0024aeC(p1, p2);
			if (_0024qf != null)
			{
				_0024qf(guildMemberInfo);
			}
		}
	}

	public int _0024ECC()
	{
		int num = 0;
		foreach (GuildMemberInfo item in _0024WcC())
		{
			num += item.ActivityPoint;
		}
		return num;
	}

	public int _0024fCC()
	{
		int num = 0;
		foreach (GuildMemberInfo item in _0024WcC())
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

	public bool _0024FCC(string p1)
	{
		return m_dcBase._0024xDC().Contains(p1);
	}

	public void _0024gCC(GuildMemberInfo p1)
	{
		if (m_dcBase._0024WDC(p1.UserId) == null)
		{
			m_dcBase._0024vDC(p1);
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.JoinGuild, 1);
			objectGameEvent._0024iHb(0, p1);
			m_compEventPipeBase._0024mcC(objectGameEvent);
			if (_0024pf != null)
			{
				_0024pf(p1);
			}
		}
	}

	public void _0024GCC(string p1, GuildMemberQuitReasonType p2)
	{
		GuildMemberInfo guildMemberInfo = _0024ACC(p1);
		if (guildMemberInfo != null)
		{
			m_dcBase._0024VDC(p1);
			_0024Of._0024YBC();
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.QuitGuild, 2);
			objectGameEvent._0024iHb(0, guildMemberInfo);
			objectGameEvent._0024iHb(1, p2);
			m_compEventPipeBase._0024mcC(objectGameEvent);
			if (_0024Pf != null)
			{
				_0024Pf(guildMemberInfo, p2);
			}
		}
	}

	public bool _0024hCC(string p1, string p2, out int p3)
	{
		p3 = 0;
		GuildMemberInfo guildMemberInfo = _0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p3 = 6110;
			return false;
		}
		if (_0024bCC(p2))
		{
			p3 = 6174;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			p3 = 6111;
			return false;
		}
		if (_0024xcC())
		{
			p3 = 6113;
			return false;
		}
		return true;
	}

	public void _0024HCC(string p1, int p2)
	{
		m_dcBase._0024beC(p1, p2);
	}

	public void _0024iCC(string p1, bool p2)
	{
		m_dcBase._0024AeC(p1, p2);
	}

	public void _0024ICC(string p1)
	{
		m_dcBase._0024BeC(p1);
	}

	public void _0024jCC()
	{
		m_dcBase._0024ceC();
	}

	public void _0024JCC(string p1)
	{
		m_dcBase._0024eeC(p1);
	}

	public virtual void _0024kCC(int p1)
	{
		_0024Qf = p1;
	}

	public bool _0024HG()
	{
		return _0024zcC().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildViceChairmanCountMax);
	}
}
