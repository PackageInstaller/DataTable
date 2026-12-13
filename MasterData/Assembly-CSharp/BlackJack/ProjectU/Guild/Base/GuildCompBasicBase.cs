using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompBasicBase : GuildCompBase, IGuildCompBasicBase, IGuildCompBase, IGuildBasicBase
{
	protected IGuildBasicDataContainerBase m_dcBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	protected IGuildCompSummaryBase m_compSummaryBase;

	private IGuildContextEnvBase _0024lf;

	protected IGuildCompMembersBase m_compMembersBase;

	private Random _0024Lf = new Random();

	[CompilerGenerated]
	private Action _0024mf;

	[CompilerGenerated]
	private Action _0024Mf;

	[CompilerGenerated]
	private Action<string> _0024nf;

	public event Action EventOnDailyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EvenOnWeeklyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Mf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Mf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string> EventOnGuildNameModify
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = _0024nf;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = _0024nf;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GuildCompBasicBase(IGuildCompOwner _1, IGuildBasicDataContainerBase _1, IGuildContextEnvBase _1)
		: base(_1)
	{
		m_dcBase = _1;
		_0024lf = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compMembersBase = m_owner._0024LXc();
		m_compEventPipeBase = m_owner._0024NXc();
		m_compSummaryBase = m_owner._0024mXc();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public ulong _0024aWc()
	{
		return m_dcBase._0024zXc();
	}

	public string _0024AWc()
	{
		return m_dcBase._0024ayc();
	}

	public string _0024bWc()
	{
		return m_dcBase._0024byc();
	}

	public string _0024BWc()
	{
		return m_dcBase._0024Eyc();
	}

	public bool _0024cWc()
	{
		return m_dcBase._0024Dyc();
	}

	public bool _0024CWc()
	{
		return m_dcBase._0024Cyc();
	}

	public bool _0024dWc(string _1, string _1, string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		if (!_0024Tg(_1, _1, out _1))
		{
			return false;
		}
		m_dcBase._0024Byc(_1);
		_1 = 0;
		return true;
	}

	public bool _0024DWc(string _1, string _1, string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman)
		{
			_1 = 6111;
			return false;
		}
		if (!_0024ug(_1, _1, out _1))
		{
			return false;
		}
		if (_0024gWc() >= _0024nWc())
		{
			_1 = 6179;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024eWc(string _1, bool _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return;
		}
		if (guildMemberInfo.Title != GuildTitle.Chairman && guildMemberInfo.Title != GuildTitle.ViceChairman)
		{
			_1 = 6111;
			return;
		}
		_1 = 0;
		m_dcBase._0024dyc(_1);
	}

	public bool _0024EWc(string _1, string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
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
		GuildMemberInfo guildMemberInfo2 = m_compMembersBase._0024Jxc(_1);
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
		if (m_dcBase._0024Dyc())
		{
			_1 = 6123;
			return false;
		}
		DateTime dateTime = _0024gWc();
		if (m_dcBase._0024fyc() > dateTime)
		{
			_1 = 6125;
			return false;
		}
		m_dcBase._0024eyc(_1: true, _1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildDemiseCD);
		m_dcBase._0024Fyc(dateTime.AddMinutes(configDataConfigableConstInt));
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyDemiseInterval);
		m_dcBase._0024Gyc(dateTime.AddMinutes(configDataConfigableConstInt2));
		return true;
	}

	public bool _0024fWc(string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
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
		if (!m_dcBase._0024Dyc())
		{
			_1 = 6124;
			return false;
		}
		m_dcBase._0024eyc(false);
		return true;
	}

	public bool _0024FWc(string _1)
	{
		DateTime dateTime = _0024gWc();
		m_dcBase._0024Hyc(_1: true);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildImpeachCD);
		m_dcBase._0024Iyc(dateTime.AddMinutes(configDataConfigableConstInt));
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildApplyImpeachInterval);
		m_dcBase._0024Jyc(dateTime.AddMinutes(configDataConfigableConstInt2));
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.GuildImpeach, 0);
		m_compEventPipeBase._0024vWc(objectGameEvent);
		return true;
	}

	public DateTime _0024gWc()
	{
		return _0024lf.GetCurrDateTime();
	}

	public Random _0024GWc()
	{
		return _0024Lf;
	}

	public void _0024hWc()
	{
		m_dcBase._0024Kyc(DateTime.MinValue);
	}

	public void _0024HWc()
	{
		m_dcBase._0024Nyc();
	}

	public bool _0024iWc()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMemeberFlowFrequentlyCount);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChairmanContinueLessActiveLevelDays);
		if (m_dcBase._0024Oyc() >= configDataConfigableConstInt)
		{
			return m_dcBase._0024qyc() >= configDataConfigableConstInt2;
		}
		return false;
	}

	public void _0024IWc(DateTime _1)
	{
		DateTime dateTime = ((_1.Hour < 5) ? _1.Date.AddHours(5.0) : _1.Date.AddDays(1.0).AddHours(5.0));
		m_dcBase._0024Kyc(dateTime);
		m_dcBase._0024oyc();
		m_dcBase._0024ryc();
		_0024Ug();
		if (_0024mf != null)
		{
			_0024mf();
		}
	}

	public DateTime _0024jWc()
	{
		return m_dcBase._0024lyc();
	}

	public virtual void _0024JWc(DateTime _1)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024TMb(_1);
		m_dcBase._0024Lyc(dateTime);
		List<long> list = new List<long>();
		foreach (GuildMemberInfo item in m_compMembersBase._0024Fxc())
		{
			if (item != null)
			{
				list.Add(item.ActivityPoint);
			}
		}
		list.Sort((long value, long num3) => num3.CompareTo(value));
		long num = 0L;
		for (int num2 = 0; num2 < 20 && num2 < list.Count; num2++)
		{
			num += list.get_Item(num2);
		}
		m_dcBase._0024Uyc(num);
		if (_0024Mf != null)
		{
			_0024Mf();
		}
	}

	public void _0024kWc()
	{
		DateTime dateTime = _0024gWc();
		m_dcBase._0024Fyc(dateTime);
	}

	public void _0024KWc()
	{
		DateTime dateTime = _0024gWc();
		m_dcBase._0024Iyc(dateTime);
	}

	public bool _0024lWc(string _1, out int _1)
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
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
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.GuildDisband);
		m_compEventPipeBase._0024vWc(gameEventDefault);
		_1 = 0;
		return true;
	}

	public bool _0024LWc(string _1, out int _1)
	{
		_1 = 0;
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Jxc(_1);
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
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitMaxNum);
		if (m_dcBase._0024Ryc() >= configDataConfigableConstInt)
		{
			_1 = 6171;
			return false;
		}
		DateTime dateTime = _0024gWc();
		if (m_dcBase._0024Syc() > dateTime)
		{
			_1 = 6172;
			return false;
		}
		return true;
	}

	public virtual void _0024mWc(string _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitCD);
		int num = m_dcBase._0024Ryc() + 1;
		DateTime dateTime = _0024gWc();
		m_dcBase._0024syc(num);
		m_dcBase._0024tyc(dateTime.AddMinutes(configDataConfigableConstInt));
		m_dcBase._0024Vyc(DateTime.Now);
	}

	public int _0024MWc()
	{
		return m_dcBase._0024Ryc();
	}

	public DateTime _0024nWc()
	{
		return m_dcBase._0024Tyc();
	}

	public void _0024NWc(DateTime _1)
	{
		m_dcBase._0024uyc(_1);
	}

	public virtual void OnGuildNameModify(string _1)
	{
		if (_0024nf != null)
		{
			_0024nf(_1);
		}
	}

	public long _0024oWc()
	{
		return m_dcBase._0024vyc();
	}

	public DateTime _0024OWc()
	{
		return m_dcBase._0024wyc();
	}

	protected bool _0024Tg(string _1, string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = 6168;
			return false;
		}
		if (_1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength))
		{
			_1 = 6162;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024Jdb(_1, _1))
		{
			_1 = 6167;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024ug(string _1, string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = 6160;
			return false;
		}
		if (_1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildNameMaxLength))
		{
			_1 = 6161;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024Jdb(_1, _1))
		{
			_1 = 6107;
			return false;
		}
		if (_0024AWc() == _1)
		{
			_1 = 6165;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024Ug()
	{
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024Hxc();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChairmanActiveLevel);
		if (guildMemberInfo.Summary.Level <= configDataConfigableConstInt)
		{
			m_dcBase._0024Pyc();
		}
	}
}
